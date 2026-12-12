using System;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_Models
{
    /// <summary>dbo.SiteText: one editable piece of public website wording.</summary>
    public class FTQuiz2_SiteText
    {
        public string TextKey { get; set; }          // NVARCHAR(100) NOT NULL, PK
        public string TextValue { get; set; }        // NVARCHAR(1000) NOT NULL
        public DateTime UpdatedAt { get; set; }      // DATETIME2(0) NOT NULL
    }
}
