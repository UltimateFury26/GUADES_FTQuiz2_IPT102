using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Data.FTQuiz2_Configurations;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Helpers;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Models;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_Data
{
    /// <summary>
    /// The Entity Framework 6 context for MoguMogu_DB (Code First, mapped with the Fluent API configurations).
    /// The repositories query and save through these DbSets with LINQ and SaveChanges().
    /// </summary>
    public class FTQuiz2_PortfolioDbContext : DbContext
    {
        /// <summary>
        /// MoguMogu_DB already exists and is owned by GUADES_QuizScript_IPT102.sql.
        /// EF must never create, drop or auto-migrate it (ADR-001).
        /// </summary>
        static FTQuiz2_PortfolioDbContext()
        {
            Database.SetInitializer<FTQuiz2_PortfolioDbContext>(null);
        }

        // Same connection name FTQuiz2_AppSettings reads ("FTQuiz2_PortfolioDb" -> Initial Catalog=MoguMogu_DB).
        public FTQuiz2_PortfolioDbContext()
            : base("name=" + FTQuiz2_AppSettings.ConnectionName)
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;

            // The forms are validated in the view models and the database enforces its own NOT NULL / length /
            // CHECK constraints. Leaving EF's second validation pass off means a bad value is reported by
            // SQL Server (a SqlException inside the DbUpdateException) exactly as the old procedures did,
            // which the controllers already handle.
            Configuration.ValidateOnSaveEnabled = false;
        }

        public DbSet<FTQuiz2_User> Users { get; set; }
        public DbSet<FTQuiz2_Post> Posts { get; set; }
        public DbSet<FTQuiz2_PageVisit> PageVisits { get; set; }

        // Mogu Mogu business content.
        public DbSet<FTQuiz2_BusinessProfile> BusinessProfiles { get; set; }
        public DbSet<FTQuiz2_ContactInfo> ContactInfos { get; set; }
        public DbSet<FTQuiz2_OwnerInfo> Owners { get; set; }
        public DbSet<FTQuiz2_Product> Products { get; set; }
        public DbSet<FTQuiz2_SiteText> SiteTexts { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Every table is mapped explicitly (ToTable in each configuration).
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            modelBuilder.Configurations.Add(new FTQuiz2_UserConfiguration());
            modelBuilder.Configurations.Add(new FTQuiz2_PostConfiguration());
            modelBuilder.Configurations.Add(new FTQuiz2_PageVisitConfiguration());
            modelBuilder.Configurations.Add(new FTQuiz2_BusinessProfileConfiguration());
            modelBuilder.Configurations.Add(new FTQuiz2_ContactInfoConfiguration());
            modelBuilder.Configurations.Add(new FTQuiz2_OwnerInfoConfiguration());
            modelBuilder.Configurations.Add(new FTQuiz2_ProductConfiguration());
            modelBuilder.Configurations.Add(new FTQuiz2_SiteTextConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
