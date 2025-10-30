using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ZEnergyDAL.EF.Models;

namespace ZEnergyDAL.EF.Contexts;

public partial class EnergyContext : DbContext
{
    public EnergyContext()
    {
    }

    public EnergyContext(DbContextOptions<EnergyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Car> Cars { get; set; }

    public virtual DbSet<ChargingPoint> ChargingPoints { get; set; }

    public virtual DbSet<ChargingSession> ChargingSessions { get; set; }

    public virtual DbSet<Station> Stations { get; set; }

    public virtual DbSet<User> Users { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Car>(entity =>
        {
            entity.HasKey(e => e.CarId).HasName("PK__Cars__68A0342E5B84EB28");

            entity.Property(e => e.Model).HasMaxLength(200);
            entity.Property(e => e.Plate).HasMaxLength(50);

            entity.HasOne(d => d.User).WithMany(p => p.Cars)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Cars__UserId__412EB0B6");
        });

        modelBuilder.Entity<ChargingPoint>(entity =>
        {
            entity.HasKey(e => e.PointId).HasName("PK__Charging__40A977E12B2499B1");

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Available");

            entity.HasOne(d => d.Station).WithMany(p => p.ChargingPoints)
                .HasForeignKey(d => d.StationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChargingP__Stati__46E78A0C");
        });

        modelBuilder.Entity<ChargingSession>(entity =>
        {
            entity.HasKey(e => e.SessionId).HasName("PK__Charging__C9F49290878736FA");

            entity.Property(e => e.EnergyDeliveredKwh).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.EnergyPerMinuteUsed).HasColumnType("decimal(10, 6)");
            entity.Property(e => e.PaymentStatus).HasMaxLength(20);
            entity.Property(e => e.PricePerMinuteAtStart).HasColumnType("decimal(8, 4)");
            entity.Property(e => e.SessionStatus)
                .HasMaxLength(20)
                .HasDefaultValue("Active");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Car).WithMany(p => p.ChargingSessions)
                .HasForeignKey(d => d.CarId)
                .HasConstraintName("FK__ChargingS__CarId__4BAC3F29");

            entity.HasOne(d => d.Point).WithMany(p => p.ChargingSessions)
                .HasForeignKey(d => d.PointId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChargingS__Point__4AB81AF0");

            entity.HasOne(d => d.User).WithMany(p => p.ChargingSessions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__ChargingS__UserI__4CA06362");
        });

        modelBuilder.Entity<Station>(entity =>
        {
            entity.HasKey(e => e.StationId).HasName("PK__Stations__E0D8A6BD443396F3");

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.Latitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CE3021190");

            entity.HasIndex(e => e.Phone, "UQ__Users__5C7E359EF3298047").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534010F60EA").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
