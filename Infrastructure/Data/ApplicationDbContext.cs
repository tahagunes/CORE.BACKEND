using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend.core.Core.Entities;
using backend.core.Core.Interfaces;
using backend.core.Infrastructure.Data.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace backend.core.Infrastructure.Data
{
    // Explicitly specify all generic type parameters for Identity
    public class ApplicationDbContext : IdentityDbContext<
        AppUser,
        IdentityRole<Guid>,
        Guid,
        CustomUserClaim,
        UserRole,
        IdentityUserLogin<Guid>,
        CustomRoleClaim,
        IdentityUserToken<Guid>>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Override SaveChanges to update timestamps
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        // Override SaveChangesAsync to update timestamps
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        // Helper method to update timestamps for modified entities
        private void UpdateTimestamps()
        {
            // Get all entities that are tracked by the context
            var entries = ChangeTracker.Entries()
                .Where(e => (e.Entity is IAuditable || e.Entity is BaseEntity));

            // Current time to ensure consistency
            var utcNow = DateTime.UtcNow;

            foreach (var entry in entries)
            {
                // For added entities, set both CreatedAt and UpdatedAt
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity is IAuditable auditableEntity)
                    {
                        auditableEntity.CreatedAt = utcNow;
                        auditableEntity.UpdatedAt = utcNow;
                    }
                    else if (entry.Entity is BaseEntity baseEntity)
                    {
                        baseEntity.CreatedAt = utcNow;
                        baseEntity.UpdatedAt = utcNow;
                    }
                }
                // For modified entities, update UpdatedAt
                else if (entry.State == EntityState.Modified ||
                        // Important: Also check if any properties are modified, even if state is Unchanged
                        (entry.State == EntityState.Unchanged && entry.Properties.Any(p => p.IsModified)))
                {
                    if (entry.Entity is IAuditable auditableEntity)
                    {
                        auditableEntity.UpdatedAt = utcNow;
                        // Ensure this property is tracked for updates
                        entry.Property("UpdatedAt").IsModified = true;
                    }
                    else if (entry.Entity is BaseEntity baseEntity)
                    {
                        baseEntity.UpdatedAt = utcNow;
                        // Ensure this property is tracked for updates
                        entry.Property("UpdatedAt").IsModified = true;
                    }
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //Identity
            builder.Entity<AppUser>(entity => entity.ToTable("Users", "Identity"));
            builder.Entity<IdentityRole<Guid>>(entity => entity.ToTable("Roles", "Identity"));

            builder.Entity<UserRole>(entity =>
            {
                entity.ToTable("UserRoles", "Identity");

                // Explicitly define the composite primary key
                entity.HasKey(ur => new { ur.UserId, ur.RoleId });

                // Define the relationship to User
                entity.HasOne(ur => ur.User)
                      .WithMany()
                      .HasForeignKey(ur => ur.UserId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);

                // Define the relationship to Role
                entity.HasOne(ur => ur.Role)
                      .WithMany()
                      .HasForeignKey(ur => ur.RoleId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<IdentityUserLogin<Guid>>(entity => entity.ToTable("UserLogins", "Identity"));
            builder.Entity<IdentityUserToken<Guid>>(entity => entity.ToTable("UserTokens", "Identity"));

            builder.Entity<CustomUserClaim>(entity =>
            {
                entity.ToTable("UserClaims", "Identity");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever(); // Otomatik artmasın
            });

            builder.Entity<CustomRoleClaim>(entity =>
            {
                entity.ToTable("RoleClaims", "Identity");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            // Define consistent GUIDs for seed data
            Guid adminRoleId = Guid.Parse("fa1c88f0-e61c-4ccf-8df9-6f4dd4c5d1cc");
            Guid userRoleId = Guid.Parse("7eec7605-6bf0-4759-abd4-5c03abadd9d7");

            Guid adminUserId = Guid.Parse("8e445865-a24d-4543-a6c6-9443d048cdb9");
            Guid regularUserId = Guid.Parse("cde8455b-89ab-4e9b-bfd0-8dfca25939aa");

            // Set current time for seed data timestamps
            DateTime seedTime = DateTime.UtcNow;

            var roleAdmin = new IdentityRole<Guid>
            {
                Id = adminRoleId,
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
            var roleUser = new IdentityRole<Guid>
            {
                Id = userRoleId,
                Name = "User",
                NormalizedName = "USER",
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };

            // Seed roles
            builder.Entity<IdentityRole<Guid>>().HasData(
                roleAdmin,
                roleUser
            );

            var userAdmin = new AppUser
            {
                Id = adminUserId,
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@example.com",
                NormalizedEmail = "ADMIN@EXAMPLE.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                // Note: Set password using User Secrets or Environment Variables in production
                PasswordHash = new PasswordHasher<AppUser>().HashPassword(new AppUser(), "TempPassword123!")
            };
            var userUser = new AppUser
            {
                Id = regularUserId,
                UserName = "user",
                NormalizedUserName = "USER",
                Email = "user@example.com",
                NormalizedEmail = "USER@EXAMPLE.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                // Note: Set password using User Secrets or Environment Variables in production
                PasswordHash = new PasswordHasher<AppUser>().HashPassword(new AppUser(), "TempPassword123!")
            };

            // Seed users
            builder.Entity<AppUser>().HasData(
                userAdmin,
                userUser
            );

            // Seed user roles
            builder.Entity<UserRole>().HasData(
                new UserRole
                {
                    RoleId = roleAdmin.Id,
                    UserId = userAdmin.Id
                },
                new UserRole
                {
                    RoleId = roleUser.Id,
                    UserId = userUser.Id
                }
            );
        }
    }
}