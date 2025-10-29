using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TestUsers.Models;

public partial class KpianalyticsDevContext : DbContext
{
    public KpianalyticsDevContext()
    {
    }

    public KpianalyticsDevContext(DbContextOptions<KpianalyticsDevContext> options)
        : base(options)
    {
    }

    public  DbSet<TestUser> TestUsers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=dev-test-editgenie.ctrglcosg13x.ap-south-1.rds.amazonaws.com;User ID=kpidevapp;Password=Ytrew@18Dec23;Database=KPIAnalyticsDev;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TestUser>(entity =>
        {
            entity.HasKey(e => e.EmpId).HasName("PK__TestUser__AF2DBB9926CED4E1");

            entity.HasIndex(e => e.Username, "UQ__TestUser__536C85E426F038F1").IsUnique();

            entity.Property(e => e.Username).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
