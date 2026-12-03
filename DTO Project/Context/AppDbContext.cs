using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using DTO_Project.Modelo;
using Microsoft.EntityFrameworkCore.Internal;

namespace DTO_Project.Context
{
    internal class AppDbContext: DbContext
    {
        public DbSet<Element> Elements { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Enemy> Enemies { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Inventario> Inventarios { get; set; }
        public DbSet<Moves> Moves { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=rpg.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Opcional: Personalizar el nombre de la columna discriminadora o los valores
            modelBuilder.Entity<Characters>()
                .HasDiscriminator<string>("CharType")
                .HasValue<Player>("Player")
                .HasValue<Enemy>("Enemy");
        }
    }
}
