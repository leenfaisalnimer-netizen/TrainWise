using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TrainWise.Models;

namespace TrainWise.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<InstructorProfile> InstructorProfiles { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // REQUIRED so Identity tables are configured

            // ---------- ONE-TO-MANY: Department -> Courses ----------
            builder.Entity<Course>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Courses)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- ONE-TO-ONE: ApplicationUser <-> InstructorProfile ----------
            builder.Entity<InstructorProfile>()
                .HasOne(i => i.ApplicationUser)
                .WithOne()
                .HasForeignKey<InstructorProfile>(i => i.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------- ONE-TO-ONE: ApplicationUser <-> StudentProfile ----------
            builder.Entity<StudentProfile>()
                .HasOne(s => s.ApplicationUser)
                .WithOne()
                .HasForeignKey<StudentProfile>(s => s.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------- MANY-TO-MANY #1: BRIDGE MODEL (Enrollment, extra fields) ----------
            // StudentProfile <-> Course through Enrollment
            builder.Entity<Enrollment>()
                .HasOne(e => e.StudentProfile)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // a student cannot enroll in the same course twice
            builder.Entity<Enrollment>()
                .HasIndex(e => new { e.StudentProfileId, e.CourseId })
                .IsUnique();

            // ---------- MANY-TO-MANY #2: SHADOW JOIN TABLE (no extra fields) ----------
            // Course <-> InstructorProfile. EF creates the join table automatically.
            builder.Entity<Course>()
                .HasMany(c => c.Instructors)
                .WithMany(i => i.Courses)
                .UsingEntity(j => j.ToTable("CourseInstructors"));

            // ---------- SEED DATA ----------
            builder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Information Technology" },
                new Department { Id = 2, Name = "Business & Management" }
            );
        }
    }
}