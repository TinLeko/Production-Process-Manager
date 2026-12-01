using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PPM.Api.Models;

namespace PPM.Api.Data
{
    public class ApplicationDBContext :  DbContext
    {
        public ApplicationDBContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
            
        }

        public DbSet<User> Users { get; set; }
        public DbSet<WorkPosition> WorkPositions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<PipelineStep> PipelineSteps { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<UserRole>(e =>
            {
                e.Property(r => r.Name).HasMaxLength(20).IsRequired();
                e.HasIndex(r => r.Name).IsUnique();
                e.HasData(
                    new UserRole { Id = 1, Name = "Admin" },
                    new UserRole { Id = 2, Name = "User" });
            });

            builder.Entity<WorkPosition>(e =>
            {
                e.Property(w => w.Name).HasMaxLength(100).IsRequired();
                e.Property(w => w.Description).HasMaxLength(1000).IsRequired();
                e.HasIndex(w => w.Name).IsUnique();
            });

            builder.Entity<User>(e =>
            {
                e.Property(u => u.FirstName).HasMaxLength(50).IsRequired();
                e.Property(u => u.LastName).HasMaxLength(50).IsRequired();
                e.Property(u => u.Email).HasMaxLength(255).IsRequired();
                e.Property(u => u.Password).HasMaxLength(512).IsRequired();
                e.HasIndex(u => u.Email).IsUnique();
                e.HasOne(u => u.Role)
                    .WithMany(r => r.Users)
                    .HasForeignKey(u => u.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(u => u.WorkPosition)
                    .WithMany(w => w.Users)
                    .HasForeignKey(u => u.WorkPositionId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<PipelineStep>(e =>
            {
                e.Property(s => s.ActionKey).HasMaxLength(100).IsRequired();
                e.HasIndex(s => new { s.WorkPositionId, s.Order });
                e.HasOne(s => s.WorkPosition)
                    .WithMany(w => w.PipelineSteps)
                    .HasForeignKey(s => s.WorkPositionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}