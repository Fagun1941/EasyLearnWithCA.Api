using EasyLearnWithCA.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<CategoryCourse> CategoryCourses { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<CategoryCourse>()
                .HasMany(c => c.Courses)
                .WithOne(c => c.CategoryCourse)
                .HasForeignKey(c => c.CategoryCourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Course>()
               .HasOne(c => c.Teacher)
               .WithMany()
               .HasForeignKey(c => c.TeacherId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Course>()
               .ToTable("Courses", b => b.IsTemporal(
                   t =>
                   {
                       t.HasPeriodStart("ValidFrom");
                       t.HasPeriodEnd("ValidTo");
                       t.UseHistoryTable("ProductsHistory");
                   }));
        }
    }
}
