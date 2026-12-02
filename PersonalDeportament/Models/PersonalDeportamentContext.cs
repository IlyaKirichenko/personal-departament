using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PersonalDeportament.Models;

public partial class PersonalDeportamentContext : DbContext
{
    public PersonalDeportamentContext()
    {
    }

    public PersonalDeportamentContext(DbContextOptions<PersonalDeportamentContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Departament> Departaments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeePlacement> EmployeePlacements { get; set; }

    public virtual DbSet<HrOrder> HrOrders { get; set; }

    public virtual DbSet<StaffingTable> StaffingTables { get; set; }

    public virtual DbSet<TimeSheet> TimeSheets { get; set; }

    public virtual DbSet<VacationSchedule> VacationSchedules { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server =. \\SQLEXPRESS;Database=Personal_deportament;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Departament>(entity =>
        {
            entity.Property(e => e.DepartamentId).HasColumnName("DepartamentID");
            entity.Property(e => e.CabinetNumber).HasMaxLength(50);
            entity.Property(e => e.DepartamentName).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(50);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.Gender).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.MiddleName).HasMaxLength(50);
            entity.Property(e => e.MilitaryRecord).HasMaxLength(100);
            entity.Property(e => e.Passport).HasMaxLength(20);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(30);
        });

        modelBuilder.Entity<EmployeePlacement>(entity =>
        {
            entity.HasKey(e => e.PlacementId);

            entity.Property(e => e.PlacementId).HasColumnName("PlacementID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.IsIrregularWork).HasMaxLength(50);
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.PositionId).HasColumnName("PositionID");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeePlacements)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeePlacements_Employees");

            entity.HasOne(d => d.Order).WithMany(p => p.EmployeePlacements)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeePlacements_HR_Orders");

            entity.HasOne(d => d.Position).WithMany(p => p.EmployeePlacements)
                .HasForeignKey(d => d.PositionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeePlacements_StaffingTable");
        });

        modelBuilder.Entity<HrOrder>(entity =>
        {
            entity.HasKey(e => e.OrdersId);

            entity.ToTable("HR_Orders");

            entity.Property(e => e.OrdersId).HasColumnName("OrdersID");
            entity.Property(e => e.Comment).HasMaxLength(50);
            entity.Property(e => e.OrderNumber).HasMaxLength(50);
            entity.Property(e => e.OrderType).HasMaxLength(50);
        });

        modelBuilder.Entity<StaffingTable>(entity =>
        {
            entity.HasKey(e => e.PositionId);

            entity.ToTable("StaffingTable");

            entity.Property(e => e.PositionId).HasColumnName("PositionID");
            entity.Property(e => e.BaseSalary).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DepartamentId).HasColumnName("DepartamentID");
            entity.Property(e => e.PositionName).HasMaxLength(50);
            entity.Property(e => e.StaffUnits).HasMaxLength(50);

            entity.HasOne(d => d.Departament).WithMany(p => p.StaffingTables)
                .HasForeignKey(d => d.DepartamentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StaffingTable_Departaments");
        });

        modelBuilder.Entity<TimeSheet>(entity =>
        {
            entity.ToTable("TimeSheet");

            entity.Property(e => e.TimeSheetId).HasColumnName("TimeSheetID");
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Department).WithMany(p => p.TimeSheets)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimeSheet_Departaments");

            entity.HasOne(d => d.Employee).WithMany(p => p.TimeSheets)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimeSheet_Employees");
        });

        modelBuilder.Entity<VacationSchedule>(entity =>
        {
            entity.HasKey(e => e.VacationId);

            entity.ToTable("VacationSchedule");

            entity.Property(e => e.VacationId).HasColumnName("VacationID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Employee).WithMany(p => p.VacationSchedules)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VacationSchedule_Employees");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
