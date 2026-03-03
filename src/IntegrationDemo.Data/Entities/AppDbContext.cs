using IntegrationDemo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace IntegrationDemo.Data;

public class AppDbContext : DbContext
{
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ExternalId)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.HasIndex(e => e.ExternalId)
                  .IsUnique();

            entity.Property(e => e.Name)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(e => e.Email)
                  .HasMaxLength(200);

            entity.Property(e => e.Phone)
                  .HasMaxLength(50);
        });
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ExternalId)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.HasIndex(e => e.ExternalId)
                  .IsUnique();

            entity.Property(e => e.Status)
                  .IsRequired()
                  .HasMaxLength(50);

            // Currency values: choose a real precision/scale
            entity.Property(e => e.TotalAmount)
                  .HasPrecision(18, 2);

            // Relationship: Customer (1) -> (many) Invoices
            entity.HasOne(e => e.Customer)
                  .WithMany(c => c.Invoices)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }

}
