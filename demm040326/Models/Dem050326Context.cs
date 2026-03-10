using Microsoft.EntityFrameworkCore;

namespace demm040326.Models
{
    public class Dem050326Context : DbContext
    {
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<Status> Statuses { get; set; } = null!;
        public DbSet<OrgTechType> OrgTechTypes { get; set; } = null!;
        public DbSet<ProblemDescryption> ProblemDescryptions { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Reguest> Reguests { get; set; } = null!;
        public DbSet<Comment> Comments { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "server=91.222.238.6;user=rover_user;password=root123;database=dem10.03.26";
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // User -> Role
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.IdType);

            // Reguest -> OrgTechType
            modelBuilder.Entity<Reguest>()
                .HasOne(r => r.OrgTechType)
                .WithMany(o => o.Reguests)
                .HasForeignKey(r => r.IdOrgTechType);

            // Reguest -> ProblemDescryption
            modelBuilder.Entity<Reguest>()
                .HasOne(r => r.ProblemDescryption)
                .WithMany(p => p.Reguests)
                .HasForeignKey(r => r.IdProblemDescryption);

            // Reguest -> Status
            modelBuilder.Entity<Reguest>()
                .HasOne(r => r.Status)
                .WithMany(s => s.Reguests)
                .HasForeignKey(r => r.IdStatus);

            // Reguest -> Master (User), может быть null
            modelBuilder.Entity<Reguest>()
                .HasOne(r => r.Master)
                .WithMany(u => u.MasterReguests)
                .HasForeignKey(r => r.IdMaster)
                .OnDelete(DeleteBehavior.SetNull);

            // Reguest -> Client (User)
            modelBuilder.Entity<Reguest>()
                .HasOne(r => r.Client)
                .WithMany(u => u.ClientReguests)
                .HasForeignKey(r => r.IdClient)
                .OnDelete(DeleteBehavior.Restrict);

            // Comment -> Master (User)
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Master)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.IdMaster)
                .OnDelete(DeleteBehavior.Restrict);

            // Comment -> Reguest
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Reguest)
                .WithMany(r => r.Comments)
                .HasForeignKey(c => c.IdRequest)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
