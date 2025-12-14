using Microsoft.EntityFrameworkCore;
using MiniProjectMVC.Models;
using System;
using System.Drawing;

using Microsoft.EntityFrameworkCore;

namespace MiniProjectMVC.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }



        public DbSet<Slide> Slides { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //modelBuilder.Entity<ProductTag>().HasKey(pt => new { pt.ProductId, pt.TagId });
        }
        //public DbSet<Slide> Slides { get; set; }
        //public DbSet<Product> Products { get; set; }
        //public DbSet<Category> Categories { get; set; }
        //public DbSet<ProductImage> ProductImages { get; set; }
        //public DbSet<ProductTag> ProductTags { get; set; }
        //public DbSet<Tag> Tags { get; set; }
    }

}

