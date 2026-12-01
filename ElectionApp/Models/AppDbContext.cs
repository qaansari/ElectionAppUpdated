using ElectionApp.Helpers;
using Microsoft.EntityFrameworkCore;

namespace ElectionApp.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Party> Parties { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<AssemblyType> AssemblyTypes { get; set; }
        public DbSet<Constituency> Constituencies { get; set; }
        public DbSet<ElectionTemplate> ElectionTemplates { get; set; }
        public DbSet<CandidateConstituency> CandidateConstituenciesMappings { get; set; }
        public DbSet<ResultTemplate> ResultTemplates { get; set; }
        public DbSet<ResultTemplateHistory> ResultTemplateHistories { get; set; }
        public DbSet<CandidateSymbol> CandidateSymbols { get; set; }
        //Updated Models
        public DbSet<Country> Countries { get; set; }
        public DbSet<ProvinceState> ProvinceStates { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Election> Elections { get; set; }
        public DbSet<CandidateConstituencyItem> CandidateConstituencyItems { get; set; }
        public DbSet<ElectionTemplateCandidate> ElectionTemplateCandidates { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                new Role()
                {
                    RoleID = 1,
                    Title = "SA",
                    IsDeleted = false,
                    CreatedDateTime = DateTime.UtcNow,
                },
                 new Role()
                 {
                     RoleID = 2,
                     Title = "User",
                     IsDeleted = false,
                     CreatedDateTime = DateTime.UtcNow,
                 }
            );
            modelBuilder.Entity<User>().HasData(new User()
            {
                UserID = 1,
                FirstName = "Super",
                LastName = "Admin",
                EmailAddress = "admin@dawnnews.tv",
                Password = "goldendays".HashWithSalt(),
                RoleID = 1,
                IsDeleted = false,
                CreatedDateTime = DateTime.UtcNow,
            });
        }
    }
}
