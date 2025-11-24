using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ConsoleApp15.Models;
using Microsoft.EntityFrameworkCore;

namespace EfSqlDemo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Teachers> Teachers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=AGA\\SQLEXPRESS;Database=ConsoleApp15;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}


