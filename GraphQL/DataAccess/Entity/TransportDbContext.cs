using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.Entity;

public partial class TransportDbContext : DbContext
{
    public TransportDbContext()
    {
    }

    public TransportDbContext(DbContextOptions<TransportDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Driver> Drivers { get; set; }

    public virtual DbSet<TripSheet> TripSheets { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Конфигурация из DI (AddDbContext) имеет приоритет; строка ниже — запасной
        // вариант для design-time (dotnet ef) и прямого создания контекста.
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5434;Database=TransportDB;Username=user;Password=DB_PASSWORD");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("clients_pkey");

            entity.ToTable("clients");

            entity.HasIndex(e => e.Email, "clients_email_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(254)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(200)
                .HasColumnName("full_name");
            entity.Property(e => e.Phone)
                .HasMaxLength(32)
                .HasColumnName("phone");
        });

        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("drivers_pkey");

            entity.ToTable("drivers");

            entity.HasIndex(e => e.LicenseNumber, "drivers_license_number_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DateOfBirth).HasColumnName("date_of_birth");
            entity.Property(e => e.Email)
                .HasMaxLength(254)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasColumnName("first_name");
            entity.Property(e => e.HiredOn).HasColumnName("hired_on");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .HasColumnName("last_name");
            entity.Property(e => e.LicenseCategory)
                .HasMaxLength(32)
                .HasColumnName("license_category");
            entity.Property(e => e.LicenseNumber)
                .HasMaxLength(32)
                .HasColumnName("license_number");
            entity.Property(e => e.LicenseValidUntil).HasColumnName("license_valid_until");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(100)
                .HasColumnName("middle_name");
            entity.Property(e => e.Phone)
                .HasMaxLength(32)
                .HasColumnName("phone");
        });

        modelBuilder.Entity<TripSheet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("trip_sheets_pkey");

            entity.ToTable("trip_sheets");

            entity.HasIndex(e => e.ClientId, "trip_sheets_client_idx");

            entity.HasIndex(e => new { e.DriverId, e.ServiceDate }, "trip_sheets_driver_date_idx");

            entity.HasIndex(e => e.ServiceDate, "trip_sheets_service_date_idx");

            entity.HasIndex(e => e.SheetNumber, "trip_sheets_sheet_number_key").IsUnique();

            entity.HasIndex(e => new { e.VehicleId, e.ServiceDate }, "trip_sheets_vehicle_date_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DepartureAt).HasColumnName("departure_at");
            entity.Property(e => e.DriverId).HasColumnName("driver_id");
            entity.Property(e => e.FuelConsumedL)
                .HasPrecision(10, 2)
                .HasColumnName("fuel_consumed_l");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.OdometerEndKm)
                .HasPrecision(12, 1)
                .HasColumnName("odometer_end_km");
            entity.Property(e => e.OdometerStartKm)
                .HasPrecision(12, 1)
                .HasColumnName("odometer_start_km");
            entity.Property(e => e.ReturnAt).HasColumnName("return_at");
            entity.Property(e => e.RouteDescription).HasColumnName("route_description");
            entity.Property(e => e.ServiceDate).HasColumnName("service_date");
            entity.Property(e => e.SheetNumber)
                .HasMaxLength(40)
                .HasColumnName("sheet_number");
            entity.Property(e => e.VehicleId).HasColumnName("vehicle_id");

            entity.HasOne(d => d.Client).WithMany(p => p.TripSheets)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("trip_sheets_client_id_fkey");

            entity.HasOne(d => d.Driver).WithMany(p => p.TripSheets)
                .HasForeignKey(d => d.DriverId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("trip_sheets_driver_id_fkey");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.TripSheets)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("trip_sheets_vehicle_id_fkey");
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("vehicles_pkey");

            entity.ToTable("vehicles");

            entity.HasIndex(e => e.RegistrationNumber, "vehicles_registration_number_key").IsUnique();

            entity.HasIndex(e => e.Vin, "vehicles_vin_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.FuelRateLPer100km)
                .HasPrecision(8, 3)
                .HasColumnName("fuel_rate_l_per_100km");
            entity.Property(e => e.FuelType)
                .HasMaxLength(40)
                .HasColumnName("fuel_type");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Make)
                .HasMaxLength(100)
                .HasColumnName("make");
            entity.Property(e => e.ManufactureYear).HasColumnName("manufacture_year");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .HasColumnName("model");
            entity.Property(e => e.RegistrationNumber)
                .HasMaxLength(20)
                .HasColumnName("registration_number");
            entity.Property(e => e.TankCapacityL)
                .HasPrecision(8, 2)
                .HasColumnName("tank_capacity_l");
            entity.Property(e => e.VehicleType)
                .HasMaxLength(80)
                .HasColumnName("vehicle_type");
            entity.Property(e => e.Vin)
                .HasMaxLength(17)
                .HasColumnName("vin");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
