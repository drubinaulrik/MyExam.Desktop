using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MyExam.Desktop.Models.DbSqliteModels;

public partial class RestaurantsContext : DbContext
{
    public RestaurantsContext()
    {
    }

    public RestaurantsContext(DbContextOptions<RestaurantsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Restaurant> Restaurants { get; set; }

    public virtual DbSet<Restaurant> Restaurants1 { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlite("Data Source=restaurants.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("restaurants");
        });

        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("restaurant");

            entity.Property(e => e.Id).HasColumnType("INT");
            entity.Property(e => e.Income).HasColumnType("INT");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
