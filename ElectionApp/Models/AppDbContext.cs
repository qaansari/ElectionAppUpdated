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
            modelBuilder.Entity<City>()
                .HasOne(c => c.Country)
                .WithMany(co => co.Cities)
                .HasForeignKey(c => c.CountryID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<City>()
                .HasOne(c => c.ProvinceState)
                .WithMany(p => p.Cities)
                .HasForeignKey(c => c.ProvinceStateID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Constituency>()
                .HasOne(c => c.City)
                .WithMany(ci => ci.Constituencies)
                .HasForeignKey(c => c.CityID)
                .OnDelete(DeleteBehavior.NoAction);

            // Unique composite indexes on junction tables
            modelBuilder.Entity<CandidateConstituencyItem>()
                .HasIndex(x => new { x.CandidateConstituencyID, x.CandidateID })
                .IsUnique();

            modelBuilder.Entity<ElectionTemplateCandidate>()
                .HasIndex(x => new { x.ElectionTemplateID, x.CandidateID })
                .IsUnique();

            // Seed default Country, Provinces, Default City, and Default Election
            var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Country>().HasData(new Country
            {
                CountryID = 1,
                Name = "Pakistan",
                UrduName = "پاکستان",
                IsoCode = "PK",
                IsActive = true,
                CreatedByUserID = 1,
                CreatedDateTime = seedDate,
                IsDeleted = false
            });

            modelBuilder.Entity<ProvinceState>().HasData(
                new ProvinceState { ProvinceStateID = 1, CountryID = 1, Name = "Punjab", UrduName = "پنجاب", ShortCode = "PB", CreatedByUserID = 1, CreatedDateTime = seedDate },
                new ProvinceState { ProvinceStateID = 2, CountryID = 1, Name = "Sindh", UrduName = "سندھ", ShortCode = "SD", CreatedByUserID = 1, CreatedDateTime = seedDate },
                new ProvinceState { ProvinceStateID = 3, CountryID = 1, Name = "Khyber Pakhtunkhwa", UrduName = "خیبر پختونخوا", ShortCode = "KP", CreatedByUserID = 1, CreatedDateTime = seedDate },
                new ProvinceState { ProvinceStateID = 4, CountryID = 1, Name = "Balochistan", UrduName = "بلوچستان", ShortCode = "BA", CreatedByUserID = 1, CreatedDateTime = seedDate },
                new ProvinceState { ProvinceStateID = 5, CountryID = 1, Name = "Islamabad Capital Territory", UrduName = "اسلام آباد", ShortCode = "ICT", CreatedByUserID = 1, CreatedDateTime = seedDate }
            );

            modelBuilder.Entity<City>().HasData(new City
            {
                CityID = 1,
                CountryID = 1,
                ProvinceStateID = null,
                Name = "General / Unassigned",
                UrduName = "عمومی",
                CreatedByUserID = 1,
                CreatedDateTime = seedDate,
                IsDeleted = false
            });

            modelBuilder.Entity<Election>().HasData(new Election
            {
                ElectionID = 1,
                CountryID = 1,
                Title = "General Election 2024",
                UrduTitle = "عام انتخابات 2024",
                ElectionDate = new DateTime(2024, 2, 8),
                IsCurrent = true,
                CreatedByUserID = 1,
                CreatedDateTime = seedDate,
                IsDeleted = false
            });
        }
    }
}
