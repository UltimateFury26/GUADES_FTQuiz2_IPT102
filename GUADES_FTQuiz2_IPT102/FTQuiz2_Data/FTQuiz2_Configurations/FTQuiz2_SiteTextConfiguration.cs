using System.Data.Entity.ModelConfiguration;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Models;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_Data.FTQuiz2_Configurations
{
    public class FTQuiz2_SiteTextConfiguration : EntityTypeConfiguration<FTQuiz2_SiteText>
    {
        public FTQuiz2_SiteTextConfiguration()
        {
            ToTable("SiteText", "dbo");
            HasKey(t => t.TextKey);
            Property(t => t.TextKey).HasMaxLength(100);
            Property(t => t.TextValue).IsRequired().HasMaxLength(1000);
        }
    }
}
