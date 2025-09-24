using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Add DbSets for your models (tables)
        public DbSet<GatePass> GatePass { get; set; }

        // You can add more DbSets later, example:
        // public DbSet<User> Users { get; set; }
        // public DbSet<Approver> Approvers { get; set; }
    }
}
