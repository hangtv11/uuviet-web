using Microsoft.EntityFrameworkCore;
using UuViet.Entity.Postgres;

namespace DuringTest
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Users> Users { get; set; }
        public DbSet<Majors> Majors { get; set; }
        public DbSet<Programs> Programs { get; set; }
        public DbSet<Schools> Schools { get; set; }
        public DbSet<Scholarships> Scholarships { get; set; }
        public DbSet<ProgramScholarships> ProgramScholarships { get; set; }
        public DbSet<Applications> Applications { get; set; }
        public DbSet<Documents> Documents { get; set; }
        public DbSet<News> News { get; set; }
        public DbSet<Consultations> Consultations { get; set; }
        public DbSet<Events> Events { get; set; }
        public DbSet<EventRegistrations> EventRegistrations { get; set; }
        public DbSet<Faqs> Faqs { get; set; }
        public DbSet<Testimonials> Testimonials { get; set; }
        public DbSet<Tags> Tags { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<ReportRegister> ReportRegisters { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<RoleConfig> RoleConfigs { get; set; }
        public DbSet<MenuConfig> MenuConfigs { get; set; }
        public DbSet<RoleMenu> RoleMenus { get; set; }
        public DbSet<HomeConfig> HomeConfigs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Unique indexes
            modelBuilder.Entity<Users>()
                .HasIndex(u => u.Username)
                .IsUnique();
            modelBuilder.Entity<Users>()
                .HasIndex(u => u.Email)
                .IsUnique();
            modelBuilder.Entity<Schools>()
                .HasIndex(s => s.SchoolName)
                .IsUnique();
            modelBuilder.Entity<News>()
                .HasIndex(n => n.Slug)
                .IsUnique();

            // Indexes for performance
            modelBuilder.Entity<Programs>()
                .HasIndex(p => p.UniversityId);
            modelBuilder.Entity<Programs>()
                .HasIndex(p => p.MajorId);
            modelBuilder.Entity<Applications>()
                .HasKey(a => a.ApplicationId);
            modelBuilder.Entity<Applications>()
                .HasIndex(a => a.UserId);
            modelBuilder.Entity<Applications>()
                .HasIndex(a => a.ProgramId);
            modelBuilder.Entity<Applications>()
                .HasIndex(a => a.ScholarshipId);
            modelBuilder.Entity<Documents>()
                .HasKey(d => d.DocumentId);
            modelBuilder.Entity<Consultations>()
                .HasKey(e => e.CounselorId);
            modelBuilder.Entity<Consultations>()
                .HasIndex(c => c.UserId);
            modelBuilder.Entity<Consultations>()
                .HasIndex(c => c.CounselorId);
            modelBuilder.Entity<Events>()
                .HasIndex(e => e.OrganizerId);
            modelBuilder.Entity<EventRegistrations>()
                .HasKey(e => e.RegistrationId);
            modelBuilder.Entity<EventRegistrations>()
                .HasIndex(er => er.EventId);
            modelBuilder.Entity<EventRegistrations>()
                .HasIndex(er => er.UserId);
            modelBuilder.Entity<Events>()
                .HasKey(e => e.EventId);
            modelBuilder.Entity<Faqs>()
                .HasKey(f => f.FaqId);
            modelBuilder.Entity<Majors>()
                .HasKey(m => m.MajorId);
            modelBuilder.Entity<News>()
                .HasKey(n => n.NewsId);
            modelBuilder.Entity<ProgramScholarships>()
                .HasKey(e => e.Id);
            modelBuilder.Entity<Programs>()
                .HasKey(p => p.ProgramId);
            modelBuilder.Entity<Scholarships>()
                .HasKey(s => s.ScholarshipId);
            modelBuilder.Entity<Testimonials>()
                .HasKey(t => t.TestimonialId);
            modelBuilder.Entity<Testimonials>()
                .HasIndex(t => t.UserId);
            modelBuilder.Entity<Testimonials>()
                .HasIndex(t => t.UniversityId);
            modelBuilder.Entity<Testimonials>()
                .HasIndex(t => t.ProgramId);
            modelBuilder.Entity<Schools>()
                .HasKey(s => s.SchoolId);
            modelBuilder.Entity<Users>()
                .HasKey(u => u.UserId);
            modelBuilder.Entity<Tags>()
                .HasKey(u => u.TagId);
            modelBuilder.Entity<Categories>()
                .HasKey(u => u.Id);
            modelBuilder.Entity<ReportRegister>()
                .HasKey(u => u.ReportId);
            modelBuilder.Entity<Campaign>()
                .HasKey(u => u.CampaignId);

            modelBuilder.Entity<RoleConfig>().HasKey(x => x.RoleId);
            modelBuilder.Entity<MenuConfig>().HasKey(x => x.MenuId);
            modelBuilder.Entity<RoleMenu>().HasKey(x => new {x.MenuId, x.RoleId});
            modelBuilder.Entity<HomeConfig>().HasKey(x => new {x.Id});

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<HomeConfig>()
            .Property(x => x.ConfigJson)
            .HasColumnType("jsonb");
        }
    }
}
