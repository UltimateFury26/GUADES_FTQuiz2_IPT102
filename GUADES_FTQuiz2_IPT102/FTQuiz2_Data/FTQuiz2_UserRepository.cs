using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Models;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Security;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_Data
{
    /// <summary>
    /// The account columns the app reads. The LINQ queries project into this class so PasswordHash and
    /// PasswordSalt are never selected from the database (EF cannot project into a mapped entity).
    /// </summary>
    internal class FTQuiz2_UserRow
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }

        public FTQuiz2_User ToUser()
        {
            return new FTQuiz2_User
            {
                UserId = UserId, Username = Username, Email = Email, Phone = Phone,
                Role = Role, Status = Status, CreatedAt = CreatedAt, LastLoginAt = LastLoginAt
            };
        }
    }

    /// <summary>
    /// One-for-one port of source Data/UserRepository.cs (9 methods).
    /// GetById, GetUsers, SetUserStatus and DeleteUser use Entity Framework (LINQ, Attach, Remove, SaveChanges).
    /// Register, Login, UpdateAccount and ChangePassword stay on their stored procedures on purpose:
    /// password hashing and the SQL e-mail / phone validation functions must run inside SQL Server (ADR-002).
    /// Passwords are only ever passed in as parameters; they are never logged
    /// and no hash/salt is read here.
    /// </summary>
    public class FTQuiz2_UserRepository
    {
        private readonly FTQuiz2_Db _db;

        public FTQuiz2_UserRepository() : this(new FTQuiz2_Db()) { }
        public FTQuiz2_UserRepository(FTQuiz2_Db db) { _db = db; }

        // 0 = OK, 1 = username taken, 2 = email taken, 3 = invalid input
        public FTQuiz2_RegisterResult Register(string username, string email, string phone, string password)
        {
            return _db.QuerySingle<FTQuiz2_RegisterResult>("usp_User_Register",
                FTQuiz2_Db.P("@Username", username),
                FTQuiz2_Db.P("@Email", email),
                FTQuiz2_Db.P("@Phone", phone),
                FTQuiz2_Db.P("@Password", password));
        }

        // 0 = OK, 1 = invalid credentials, 2 = inactive
        public FTQuiz2_LoginResult Login(string identifier, string password)
        {
            return _db.QuerySingle<FTQuiz2_LoginResult>("usp_User_Login",
                FTQuiz2_Db.P("@Identifier", identifier),
                FTQuiz2_Db.P("@Password", password));
        }

        // null when the user does not exist (source: Rows.Count == 0 -> null)
        public FTQuiz2_User GetById(int userId)
        {
            FTQuiz2_UserRow row = _db.Context.Users.AsNoTracking()
                .Where(u => u.UserId == userId)
                .Select(u => new FTQuiz2_UserRow
                {
                    UserId = u.UserId, Username = u.Username, Email = u.Email, Phone = u.Phone,
                    Role = u.Role, Status = u.Status, CreatedAt = u.CreatedAt, LastLoginAt = u.LastLoginAt
                })
                .FirstOrDefault();
            return row == null ? null : row.ToUser();
        }

        // 0 = OK, 1 = email taken, 2 = not found, 3 = invalid
        public int UpdateAccount(int userId, string email, string phone)
        {
            return _db.QuerySingle<FTQuiz2_CodeResult>("usp_User_UpdateAccount",
                FTQuiz2_Db.P("@UserId", userId),
                FTQuiz2_Db.P("@Email", email),
                FTQuiz2_Db.P("@Phone", phone)).ResultCode;
        }

        // 0 = OK, 1 = wrong current, 2 = not found, 3 = weak
        public int ChangePassword(int userId, string currentPassword, string newPassword)
        {
            return _db.QuerySingle<FTQuiz2_CodeResult>("usp_User_ChangePassword",
                FTQuiz2_Db.P("@UserId", userId),
                FTQuiz2_Db.P("@CurrentPassword", currentPassword),
                FTQuiz2_Db.P("@NewPassword", newPassword)).ResultCode;
        }

        // Newest first. Null/blank search or status = no filter. Search matches username, email or phone.
        public List<FTQuiz2_User> GetUsers(string search, string status)
        {
            string term = FTQuiz2_Db.NullIfBlank(search);
            string wantedStatus = FTQuiz2_Db.NullIfBlank(status);

            IQueryable<FTQuiz2_User> query = _db.Context.Users.AsNoTracking();

            if (wantedStatus != null) { query = query.Where(u => u.Status == wantedStatus); }

            if (term != null)
            {
                query = query.Where(u => u.Username.Contains(term) || u.Email.Contains(term) || u.Phone.Contains(term));
            }

            return query
                .OrderByDescending(u => u.CreatedAt).ThenByDescending(u => u.UserId)
                .Select(u => new FTQuiz2_UserRow
                {
                    UserId = u.UserId, Username = u.Username, Email = u.Email, Phone = u.Phone,
                    Role = u.Role, Status = u.Status, CreatedAt = u.CreatedAt, LastLoginAt = u.LastLoginAt
                })
                .ToList()
                .Select(r => r.ToUser())
                .ToList();
        }

        // 0 = OK, 1 = not found, 2 = cannot act on self, 3 = cannot act on admin,
        // 4 = invalid status, 5 = not an admin
        public int SetUserStatus(int actingAdminId, int userId, string status)
        {
            if (status != FTQuiz2_Constants.Status.Active && status != FTQuiz2_Constants.Status.Inactive)
            {
                return FTQuiz2_Constants.AdminActionCodes.InvalidStatus;
            }

            int? refused = CheckAdminAction(actingAdminId, userId);
            if (refused.HasValue) { return refused.Value; }

            // Update only the Status column: attach a stub with the key and mark that one property as changed,
            // so the password hash and salt are never read or rewritten.
            var user = new FTQuiz2_User { UserId = userId, Status = status };
            _db.Context.Users.Attach(user);
            _db.Context.Entry(user).Property(u => u.Status).IsModified = true;
            _db.Context.SaveChanges();

            return FTQuiz2_Constants.AdminActionCodes.Ok;
        }

        // 0 = OK, 1 = not found, 2 = cannot act on self, 3 = cannot act on admin, 5 = not an admin
        public int DeleteUser(int actingAdminId, int userId)
        {
            int? refused = CheckAdminAction(actingAdminId, userId);
            if (refused.HasValue) { return refused.Value; }

            // The key is enough to delete. The database removes the user's PageVisits (ON DELETE CASCADE).
            var user = new FTQuiz2_User { UserId = userId };
            _db.Context.Users.Attach(user);
            _db.Context.Users.Remove(user);

            try
            {
                _db.Context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                return FTQuiz2_Constants.AdminActionCodes.UserNotFound;     // already deleted by someone else
            }

            return FTQuiz2_Constants.AdminActionCodes.Ok;
        }

        // The admin rules shared by SetUserStatus and DeleteUser. Returns the refusal code, or null when allowed:
        // the caller must be an active Admin, cannot act on themselves, and the target must exist and be a User.
        private int? CheckAdminAction(int actingAdminId, int userId)
        {
            var users = _db.Context.Users;

            bool callerIsAdmin = users.Any(u => u.UserId == actingAdminId
                                             && u.Role == FTQuiz2_Constants.Roles.Admin
                                             && u.Status == FTQuiz2_Constants.Status.Active);
            if (!callerIsAdmin) { return FTQuiz2_Constants.AdminActionCodes.NotAnAdmin; }

            if (userId == actingAdminId) { return FTQuiz2_Constants.AdminActionCodes.CannotActOnSelf; }

            string targetRole = users.Where(u => u.UserId == userId).Select(u => u.Role).FirstOrDefault();
            if (targetRole == null) { return FTQuiz2_Constants.AdminActionCodes.UserNotFound; }
            if (targetRole == FTQuiz2_Constants.Roles.Admin) { return FTQuiz2_Constants.AdminActionCodes.CannotActOnAdmin; }

            return null;
        }
    }
}
