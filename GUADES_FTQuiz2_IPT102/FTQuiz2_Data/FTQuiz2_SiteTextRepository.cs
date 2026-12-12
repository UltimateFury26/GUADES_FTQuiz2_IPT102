using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Models;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_Data
{
    /// <summary>dbo.SiteText on Entity Framework.</summary>
    public class FTQuiz2_SiteTextRepository
    {
        private readonly FTQuiz2_Db _db = new FTQuiz2_Db();

        public Dictionary<string, string> GetAll()
        {
            return _db.Context.SiteTexts.AsNoTracking().ToDictionary(t => t.TextKey, t => t.TextValue);
        }

        /// <summary>Inserts or updates every entry in one SaveChanges.</summary>
        public void Save(IDictionary<string, string> texts)
        {
            var rows = _db.Context.SiteTexts.ToList().ToDictionary(t => t.TextKey);
            foreach (var pair in texts)
            {
                FTQuiz2_SiteText row;
                if (!rows.TryGetValue(pair.Key, out row))
                {
                    row = new FTQuiz2_SiteText { TextKey = pair.Key, UpdatedAt = FTQuiz2_Db.Now() };
                    _db.Context.SiteTexts.Add(row);
                }
                if (row.TextValue != pair.Value)
                {
                    row.TextValue = pair.Value;
                    row.UpdatedAt = FTQuiz2_Db.Now();
                }
            }
            _db.Context.SaveChanges();
        }
    }
}
