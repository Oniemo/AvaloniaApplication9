using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;
using Npgsql.EntityFrameworkCore.PostgreSQL;

namespace AvaloniaApplication9.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Product => Set<Product>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5432;Database=Product;Username=postgres;Password=ROOT");
        }
    }

    public record Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public double Price { get; set; }
        public string Category { get; set; } = "";
    }
}
