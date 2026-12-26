using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

using YouthClub_Manager.Core.Entities;

namespace YouthClub_Manager.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<Club> Clubs => Set<Club>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Club>(entity =>
            {
                entity.ToTable("Clubs");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name).IsRequired().HasMaxLength(200);

                entity.Property(x => x.ShortName).HasMaxLength(50);

                entity.Property(x => x.Email).HasMaxLength(200);

                entity.Property(x => x.City).HasMaxLength(100);

                entity.Property(x => x.ClubNumber).HasMaxLength(50);
            });
        }
    }
}
