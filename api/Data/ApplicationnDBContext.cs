using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace api.Data
{
    public class ApplicationnDBContext : IdentityDbContext<AppUser>
    {
        public ApplicationnDBContext(DbContextOptions dbContextOptions) 
        : base(dbContextOptions)
        {
            
        }

        public DbSet<api.Models.Stock> Stocks { get; set; }
        public DbSet<api.Models.Comment> Comments { get; set; }
        public DbSet<api.Models.Portfolio> Portfolios { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Portfolio>(x => x.HasKey(p => new { p.AppUserId, p.StockId }));
            modelBuilder.Entity<Portfolio>()
                .HasOne(p => p.AppUser)
                .WithMany(u => u.Portfolios)
                .HasForeignKey(p => p.AppUserId);
            modelBuilder.Entity<Portfolio>()
                .HasOne(p => p.Stock)       
                .WithMany(s => s.Portfolios)
                .HasForeignKey(p => p.StockId); 
                
        

            List<IdentityRole> roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    // Keep seed values fixed and aligned with the migration snapshot.
                    Id = "6b931c65-ed03-441f-af4b-35f73b3c5e53",
                    ConcurrencyStamp = "6824f625-c156-4d74-9ff0-267194d144ec",
                    Name = "User",
                    NormalizedName = "USER"
                },
                new IdentityRole
                {
                    Id = "540ac6f2-5ea9-45f4-9131-f03694d46627",
                    ConcurrencyStamp = "d6683390-220f-4d75-8ec2-7e5c735480da",
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                }
            };
            modelBuilder.Entity<IdentityRole>().HasData(roles);
        }
        
        
    }
}
