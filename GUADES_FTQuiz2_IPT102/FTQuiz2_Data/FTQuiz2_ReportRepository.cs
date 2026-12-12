using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Models;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Security;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_Data
{
    public class FTQuiz2_UserSummary
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }
        public int AdminUsers { get; set; }
        public int NewThisMonth { get; set; }
    }

    /// <summary>usp_Report_ProductSummary: how many products exist and how many are visible to users.</summary>
    public class FTQuiz2_ProductSummary
    {
        public int TotalProducts { get; set; }
        public int PublishedProducts { get; set; }
        public int UnpublishedProducts { get; set; }
    }

    public class FTQuiz2_MonthlySignup
    {
        public string Label { get; set; }
        public int Signups { get; set; }
    }

    public class FTQuiz2_RecentUser
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class FTQuiz2_ContentCount
    {
        public string Section { get; set; }
        public int Items { get; set; }
    }

    public class FTQuiz2_VisitSummary
    {
        public int TotalVisits { get; set; }
        public int UniqueVisitors { get; set; }
        public int VisitsToday { get; set; }
        public int VisitsThisMonth { get; set; }
    }

    public class FTQuiz2_MonthlyVisits
    {
        public string Label { get; set; }
        public int Visits { get; set; }
    }

    /// <summary>
    /// Report gateway (8 methods) on Entity Framework. Each figure is counted with LINQ over the DbSets
    /// (Count, Where, GroupBy); only the month labels and the empty-month filling are done in C#.
    /// </summary>
    public class FTQuiz2_ReportRepository
    {
        private readonly FTQuiz2_Db _db;

        public FTQuiz2_ReportRepository() : this(new FTQuiz2_Db()) { }
        public FTQuiz2_ReportRepository(FTQuiz2_Db db) { _db = db; }

        private static DateTime StartOfThisMonth()
        {
            DateTime now = FTQuiz2_Db.Now();
            return new DateTime(now.Year, now.Month, 1);
        }

        public FTQuiz2_UserSummary GetUserSummary()
        {
            var users = _db.Context.Users;
            DateTime monthStart = StartOfThisMonth();

            return new FTQuiz2_UserSummary
            {
                TotalUsers = users.Count(),
                ActiveUsers = users.Count(u => u.Status == FTQuiz2_Constants.Status.Active),
                InactiveUsers = users.Count(u => u.Status == FTQuiz2_Constants.Status.Inactive),
                AdminUsers = users.Count(u => u.Role == FTQuiz2_Constants.Roles.Admin),
                NewThisMonth = users.Count(u => u.CreatedAt >= monthStart)
            };
        }

        public FTQuiz2_ProductSummary GetProductSummary()
        {
            var products = _db.Context.Products;

            return new FTQuiz2_ProductSummary
            {
                TotalProducts = products.Count(),
                PublishedProducts = products.Count(p => p.IsPublished),
                UnpublishedProducts = products.Count(p => !p.IsPublished)
            };
        }

        /// <summary>Last 12 months (oldest first), including months with zero signups.</summary>
        public List<FTQuiz2_MonthlySignup> GetSignupsByMonth()
        {
            DateTime thisMonth = StartOfThisMonth();
            DateTime first = thisMonth.AddMonths(-11);
            DateTime end = thisMonth.AddMonths(1);

            var counts = _db.Context.Users
                .Where(u => u.CreatedAt >= first && u.CreatedAt < end)
                .GroupBy(u => new { u.CreatedAt.Year, u.CreatedAt.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Count() })
                .ToList();

            var result = new List<FTQuiz2_MonthlySignup>();
            for (int i = 0; i < 12; i++)
            {
                DateTime month = first.AddMonths(i);
                var found = counts.FirstOrDefault(c => c.Year == month.Year && c.Month == month.Month);
                result.Add(new FTQuiz2_MonthlySignup { Label = MonthLabel(month), Signups = found == null ? 0 : found.Total });
            }
            return result;
        }

        /// <summary>The five newest accounts.</summary>
        public List<FTQuiz2_RecentUser> GetRecentUsers()
        {
            return _db.Context.Users
                .OrderByDescending(u => u.CreatedAt).ThenByDescending(u => u.UserId)
                .Take(5)
                .Select(u => new FTQuiz2_RecentUser
                {
                    UserId = u.UserId, Username = u.Username, Email = u.Email,
                    Role = u.Role, Status = u.Status, CreatedAt = u.CreatedAt
                })
                .ToList();
        }

        public List<FTQuiz2_ContentCount> GetContentSummary()
        {
            var ctx = _db.Context;

            return new List<FTQuiz2_ContentCount>
            {
                new FTQuiz2_ContentCount { Section = "Business profile (About)",    Items = ctx.BusinessProfiles.Count() },
                new FTQuiz2_ContentCount { Section = "Contact information",         Items = ctx.ContactInfos.Count() },
                new FTQuiz2_ContentCount { Section = "Owners / company information", Items = ctx.Owners.Count() },
                new FTQuiz2_ContentCount { Section = "Products (published)",        Items = ctx.Products.Count(p => p.IsPublished) },
                new FTQuiz2_ContentCount { Section = "Products (unpublished)",      Items = ctx.Products.Count(p => !p.IsPublished) },
                new FTQuiz2_ContentCount { Section = "Announcements (published)",   Items = ctx.Posts.Count(p => p.IsPublished) },
                new FTQuiz2_ContentCount { Section = "Announcements (draft)",       Items = ctx.Posts.Count(p => !p.IsPublished) }
            };
        }

        // Writer. Lets database errors through; use FTQuiz2_VisitRepository.TryRecordVisit on public pages.
        // Only accounts with Role = 'User' are recorded.
        public void RecordVisit(int userId)
        {
            bool isUser = _db.Context.Users.Any(u => u.UserId == userId && u.Role == FTQuiz2_Constants.Roles.User);
            if (!isUser) { return; }

            _db.Context.PageVisits.Add(new FTQuiz2_PageVisit { UserId = userId, VisitedAt = FTQuiz2_Db.Now() });
            _db.Context.SaveChanges();
        }

        public FTQuiz2_VisitSummary GetVisitSummary()
        {
            var visits = _db.Context.PageVisits;
            DateTime today = FTQuiz2_Db.Now().Date;
            DateTime tomorrow = today.AddDays(1);
            DateTime monthStart = StartOfThisMonth();

            return new FTQuiz2_VisitSummary
            {
                TotalVisits = visits.Count(),
                UniqueVisitors = visits.Select(v => v.UserId).Distinct().Count(),
                VisitsToday = visits.Count(v => v.VisitedAt >= today && v.VisitedAt < tomorrow),
                VisitsThisMonth = visits.Count(v => v.VisitedAt >= monthStart)
            };
        }

        /// <summary>Last 12 months (oldest first), including months with zero visits.</summary>
        public List<FTQuiz2_MonthlyVisits> GetVisitsByMonth()
        {
            DateTime thisMonth = StartOfThisMonth();
            DateTime first = thisMonth.AddMonths(-11);
            DateTime end = thisMonth.AddMonths(1);

            var counts = _db.Context.PageVisits
                .Where(v => v.VisitedAt >= first && v.VisitedAt < end)
                .GroupBy(v => new { v.VisitedAt.Year, v.VisitedAt.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Count() })
                .ToList();

            var result = new List<FTQuiz2_MonthlyVisits>();
            for (int i = 0; i < 12; i++)
            {
                DateTime month = first.AddMonths(i);
                var found = counts.FirstOrDefault(c => c.Year == month.Year && c.Month == month.Month);
                result.Add(new FTQuiz2_MonthlyVisits { Label = MonthLabel(month), Visits = found == null ? 0 : found.Total });
            }
            return result;
        }

        // "Jan 2026", the same label the old procedures produced.
        private static string MonthLabel(DateTime month)
        {
            return month.ToString("MMM yyyy", CultureInfo.InvariantCulture);
        }
    }
}
