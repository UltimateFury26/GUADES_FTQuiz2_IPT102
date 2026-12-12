using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Models;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Security;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_Data
{
    /// <summary>
    /// Visit recording through Entity Framework. A failed analytics insert must never break the page,
    /// so a database error is swallowed (and traced).
    /// Only accounts with Role = 'User' are recorded (admins and unknown ids are ignored).
    /// </summary>
    public class FTQuiz2_VisitRepository
    {
        private readonly FTQuiz2_Db _db;

        public FTQuiz2_VisitRepository() : this(new FTQuiz2_Db()) { }
        public FTQuiz2_VisitRepository(FTQuiz2_Db db) { _db = db; }

        /// <summary>True when the call completed; false when SQL Server raised an error.</summary>
        public bool TryRecordVisit(int userId)
        {
            try
            {
                bool isUser = _db.Context.Users.Any(u => u.UserId == userId && u.Role == FTQuiz2_Constants.Roles.User);

                if (isUser)
                {
                    _db.Context.PageVisits.Add(new FTQuiz2_PageVisit
                    {
                        UserId = userId,
                        VisitedAt = FTQuiz2_Db.Now()
                    });
                    _db.Context.SaveChanges();
                }

                return true;
            }
            catch (Exception ex) when (IsDatabaseError(ex))
            {
                Trace.TraceWarning("FTQuiz2 visit not recorded: {0}", ex.Message);
                return false;
            }
        }

        // EF can wrap the SqlException (e.g. in a DbUpdateException).
        private static bool IsDatabaseError(Exception ex)
        {
            for (Exception e = ex; e != null; e = e.InnerException)
            {
                if (e is SqlException) { return true; }
            }
            return false;
        }
    }
}
