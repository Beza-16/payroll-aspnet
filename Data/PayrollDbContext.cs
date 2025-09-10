// using Microsoft.EntityFrameworkCore;
// using payroll.web.Models;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading;
// using System.Threading.Tasks;

// namespace payroll.web.Data
// {
//     public class PayrollDbContext : DbContext
//     {
//         public PayrollDbContext(DbContextOptions<PayrollDbContext> options)
//             : base(options)
//         {
//             Console.WriteLine("[PayrollDbContext] Initializing DbContext with options...");
//         }

//         public DbSet<Company> Companies { get; set; } = null!;
//         public DbSet<Branch> Branches { get; set; } = null!;
//         public DbSet<Location> Locations { get; set; } = null!;
//         public DbSet<User> User { get; set; } = null!;
//         public DbSet<PasswordResetToken> PasswordResetTokens { get; set; } = null!;
//         public DbSet<Department> Departments { get; set; } = null!;
//         public DbSet<Designation> Designations { get; set; } = null!;
//         public DbSet<Employee> Employees { get; set; } = null!;
//         public DbSet<WorkArrangement> WorkArrangements { get; set; } = null!;
//         public DbSet<LeaveType> LeaveTypes { get; set; } = null!;
//         public DbSet<Leave> Leaves { get; set; } = null!;
//         public DbSet<Period> Periods { get; set; } = null!;
//         public DbSet<ArrangementType> ArrangementTypes { get; set; } = null!;
//         public DbSet<PensionPlan> PensionPlans { get; set; } = null!;
//         public DbSet<CostSharingType> CostSharingTypes { get; set; } = null!;
//         public DbSet<TaxStatus> TaxStatuses { get; set; } = null!;
//         public DbSet<TerminationReason> TerminationReasons { get; set; } = null!;
//         public DbSet<Attendance> Attendance { get; set; } = null!;
//         public DbSet<Role> Role { get; set; } = null!;
//         public DbSet<Earnings> Earnings { get; set; } = null!;
//         public DbSet<ShiftSchedule> ShiftSchedules { get; set; } = null!;
//         public DbSet<JobGrade> JobGrades { get; set; } = null!;
//         public DbSet<Contract> Contracts { get; set; } = null!;
//         public DbSet<TaxRule> TaxRules { get; set; } = null!;
//         public DbSet<EarningType> EarningTypes { get; set; } = null!;
//         public DbSet<DeductionType> DeductionTypes { get; set; } = null!;
//         public DbSet<Deduction> Deductions { get; set; } = null!;
//         public DbSet<CalendarDetail> CalendarDetail { get; set; } = null!;
//         public DbSet<EmployeeSalaryMapping> EmployeeSalaryMappings { get; set; } = null!;
//         public DbSet<OvertimeRate> OvertimeRates { get; set; } = null!;

//         protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//         {
//             try
//             {
//                 optionsBuilder.EnableDetailedErrors();
//                 if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
//                 {
//                     optionsBuilder.EnableSensitiveDataLogging();
//                     Console.WriteLine("[PayrollDbContext] Sensitive data logging enabled for Development environment.");
//                 }
//                 Console.WriteLine("[PayrollDbContext] Configuring DbContext with connection string...");
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"[PayrollDbContext] Error configuring DbContext: {ex.Message}");
//                 throw new InvalidOperationException("Failed to configure DbContext.", ex);
//             }
//             base.OnConfiguring(optionsBuilder);
//         }

//         protected override void OnModelCreating(ModelBuilder modelBuilder)
//         {
//             try
//             {
//                 Console.WriteLine("[PayrollDbContext] Applying model configurations...");
//                 Console.WriteLine("[PayrollDbContext] Validating Employee Photo column is nvarchar(max)...");

//                 SeedLookupData(modelBuilder);

//                 modelBuilder.Entity<Company>(entity =>
//                 {
//                     entity.ToTable("Companies");
//                     entity.HasKey(e => e.CompanyID);
//                     entity.Property(e => e.CompanyID).ValueGeneratedNever();
//                     entity.Property(e => e.CompanyName).HasMaxLength(150).IsRequired();
//                     entity.Property(e => e.PhoneNumber).HasMaxLength(20);
//                     entity.Property(e => e.Email).HasMaxLength(50);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired();
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired();
//                     entity.Property(e => e.location_id).IsRequired(false);
//                     entity.HasOne(e => e.Location)
//                           .WithMany()
//                           .HasForeignKey(e => e.location_id)
//                           .OnDelete(DeleteBehavior.SetNull);
//                     entity.HasIndex(e => e.CompanyID).IsUnique();
//                 });

//                 modelBuilder.Entity<Employee>(entity =>
//                 {
//                     entity.ToTable("Employee");
//                     entity.HasKey(e => e.EmployeeID);
//                     entity.Property(e => e.EmployeeID).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.CompanyID).IsRequired();
//                     entity.Property(e => e.DepartmentID).IsRequired();
//                     entity.Property(e => e.DesignationID).IsRequired();
//                     entity.Property(e => e.BranchID).IsRequired();
//                     entity.Property(e => e.location_id).IsRequired();
//                     entity.Property(e => e.FullName).HasMaxLength(255).IsRequired();
//                     entity.Property(e => e.PhoneNumber).HasMaxLength(20);
//                     entity.Property(e => e.Email).HasMaxLength(255);
//                     entity.Property(e => e.Photo).HasColumnType("nvarchar(max)").IsRequired(false);
//                     entity.Property(e => e.DOB).HasColumnType("datetime2(7)").IsRequired();
//                     entity.Property(e => e.HireDate).HasColumnType("datetime2(7)").IsRequired();
//                     entity.Property(e => e.Recruitment).HasMaxLength(50);
//                     entity.Property(e => e.RecruitmentType).HasMaxLength(100);
//                     entity.Property(e => e.RecruitmentOption).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.DepartmentType).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.EmploymentType).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UserID).HasColumnType("uniqueidentifier").IsRequired(false);
//                     entity.HasOne(e => e.User)
//                           .WithMany()
//                           .HasForeignKey(e => e.UserID)
//                           .OnDelete(DeleteBehavior.SetNull);
//                     entity.HasOne(e => e.Company)
//                           .WithMany()
//                           .HasForeignKey(e => e.CompanyID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasOne(e => e.Department)
//                           .WithMany()
//                           .HasForeignKey(e => e.DepartmentID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasOne(e => e.Designation)
//                           .WithMany()
//                           .HasForeignKey(e => e.DesignationID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasOne(e => e.Branch)
//                           .WithMany()
//                           .HasForeignKey(e => e.BranchID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasOne(e => e.Location)
//                           .WithMany()
//                           .HasForeignKey(e => e.location_id)
//                           .OnDelete(DeleteBehavior.SetNull);
//                     entity.HasIndex(e => e.UserID).IsUnique();
//                 });

//                 modelBuilder.Entity<Branch>(entity =>
//                 {
//                     entity.ToTable("Branches");
//                     entity.HasKey(e => e.BranchID);
//                     entity.Property(e => e.BranchID).ValueGeneratedNever();
//                     entity.Property(e => e.BranchName).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.PhoneNumber).HasMaxLength(20);
//                     entity.Property(e => e.Email).HasMaxLength(50);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.CompanyID).IsRequired();
//                     entity.Property(e => e.location_id).IsRequired(false);
//                     entity.HasOne(e => e.Company)
//                           .WithMany()
//                           .HasForeignKey(e => e.CompanyID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasOne(e => e.Location)
//                           .WithMany()
//                           .HasForeignKey(e => e.location_id)
//                           .OnDelete(DeleteBehavior.SetNull);
//                     entity.HasMany(e => e.Departments)
//                           .WithOne(d => d.Branch)
//                           .HasForeignKey(d => d.BranchID)
//                           .OnDelete(DeleteBehavior.SetNull);
//                     entity.HasIndex(e => e.BranchID).IsUnique();
//                 });

//                 modelBuilder.Entity<Location>(entity =>
//                 {
//                     entity.ToTable("Locations");
//                     entity.HasKey(e => e.location_id);
//                     entity.Property(e => e.location_id).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.country).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.state_or_region).HasMaxLength(100);
//                     entity.Property(e => e.city).HasMaxLength(100).IsRequired();
//                     entity.Property(e => e.street).HasMaxLength(200);
//                     entity.Property(e => e.latitude).HasColumnType("decimal(9,6)").IsRequired(false);
//                     entity.Property(e => e.longitude).HasColumnType("decimal(9,6)").IsRequired(false);
//                     entity.Property(e => e.created_at).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasIndex(e => e.location_id).IsUnique();
//                 });

//                 modelBuilder.Entity<User>(entity =>
//                 {
//                     entity.ToTable("User");
//                     entity.HasKey(e => e.UserID);
//                     entity.Property(e => e.UserID).HasColumnType("uniqueidentifier").HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.Username).HasMaxLength(50).HasColumnType("nvarchar(50)").IsRequired();
//                     entity.Property(e => e.Email).HasMaxLength(100).HasColumnType("nvarchar(100)").IsRequired();
//                     entity.Property(e => e.PasswordHash).HasColumnType("nvarchar(MAX)").IsRequired();
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.RoleID).HasColumnType("uniqueidentifier").IsRequired(false);
//                     entity.HasOne(e => e.Role)
//                           .WithMany(r => r.Users)
//                           .HasForeignKey(e => e.RoleID)
//                           .IsRequired(false)
//                           .OnDelete(DeleteBehavior.SetNull);
//                     entity.HasIndex(e => e.Username).IsUnique();
//                     entity.HasIndex(e => e.Email).IsUnique();
//                 });

//                 modelBuilder.Entity<PasswordResetToken>(entity =>
//                 {
//                     entity.ToTable("PasswordResetTokens");
//                     entity.HasKey(e => e.Id);
//                     entity.Property(e => e.Id).ValueGeneratedOnAdd();
//                     entity.Property(e => e.Token).HasMaxLength(450).IsRequired();
//                     entity.Property(e => e.UserId).HasColumnType("uniqueidentifier").IsRequired();
//                     entity.Property(e => e.ExpiryDate).HasColumnType("datetime2(7)").IsRequired();
//                     entity.Property(e => e.IsUsed).IsRequired();
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasOne(e => e.User)
//                           .WithMany()
//                           .HasForeignKey(e => e.UserId)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasIndex(e => e.Token).IsUnique();
//                 });

//                 modelBuilder.Entity<Department>(entity =>
//                 {
//                     entity.ToTable("Department");
//                     entity.HasKey(e => e.DepartmentID);
//                     entity.Property(e => e.DepartmentID).ValueGeneratedNever();
//                     entity.Property(e => e.CompanyID).IsRequired();
//                     entity.Property(e => e.BranchID).IsRequired(false);
//                     entity.Property(e => e.DepartmentName).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.Status).IsRequired();
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasOne(d => d.Company)
//                           .WithMany()
//                           .HasForeignKey(d => d.CompanyID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasOne(d => d.Branch)
//                           .WithMany(b => b.Departments)
//                           .HasForeignKey(d => d.BranchID)
//                           .OnDelete(DeleteBehavior.SetNull);
//                     entity.HasIndex(e => e.DepartmentID).IsUnique();
//                 });

//                 modelBuilder.Entity<Designation>(entity =>
//                 {
//                     entity.ToTable("Designation");
//                     entity.HasKey(e => e.DesignationID);
//                     entity.Property(e => e.DesignationID).ValueGeneratedNever();
//                     entity.Property(e => e.DepartmentID).IsRequired();
//                     entity.Property(e => e.DesignationName).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.Status).IsRequired();
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasOne(d => d.DepartmentNavigation)
//                           .WithMany()
//                           .HasForeignKey(d => d.DepartmentID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasIndex(e => e.DesignationID).IsUnique();
//                 });

//                 modelBuilder.Entity<WorkArrangement>(entity =>
//                 {
//                     entity.ToTable("WorkArrangement");
//                     entity.HasKey(wa => wa.WorkArrangementID);
//                     entity.Property(wa => wa.WorkArrangementID).HasDefaultValueSql("NEWID()");
//                     entity.Property(wa => wa.EmployeeID).IsRequired();
//                     entity.Property(wa => wa.PensionRate).HasColumnType("decimal(5,2)").IsRequired(false);
//                     entity.Property(wa => wa.StandardDailyHours)
//                           .HasColumnType("decimal(4,2)")
//                           .IsRequired(false)
//                           .HasDefaultValue(8m);
//                     entity.Property(wa => wa.StartDate).HasColumnType("date").IsRequired();
//                     entity.Property(wa => wa.EndDate).HasColumnType("date").IsRequired(false);
//                     entity.Property(wa => wa.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(wa => wa.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasOne(wa => wa.Employee)
//                           .WithMany()
//                           .HasForeignKey(wa => wa.EmployeeID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                 });

//                 modelBuilder.Entity<LeaveType>(entity =>
//                 {
//                     entity.ToTable("LeaveType");
//                     entity.HasKey(e => e.LeaveTypeID);
//                     entity.Property(e => e.LeaveTypeID).ValueGeneratedOnAdd();
//                     entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.Description).HasColumnType("nvarchar(max)");
//                     entity.Property(e => e.LeaveWithPay).IsRequired(false);
//                     entity.Property(e => e.MedicalApproval).IsRequired(false);
//                     entity.Property(e => e.HRApprovalRequired).IsRequired(false);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasIndex(e => e.Name).IsUnique();
//                 });

//                 modelBuilder.Entity<Leave>(entity =>
//                 {
//                     entity.ToTable("Leave");
//                     entity.HasKey(e => e.LeaveID);
//                     entity.Property(e => e.LeaveID).ValueGeneratedOnAdd();
//                     entity.Property(e => e.EmployeeID).IsRequired();
//                     entity.Property(e => e.LeaveTypeID).IsRequired();
//                     entity.Property(e => e.StartDate).HasColumnType("datetime").IsRequired();
//                     entity.Property(e => e.EndDate).HasColumnType("datetime").IsRequired();
//                     entity.Property(e => e.NumberOfDays).IsRequired();
//                     entity.Property(e => e.IsHalfDay).IsRequired(false);
//                     entity.Property(e => e.LeaveDescription).HasColumnType("nvarchar(max)");
//                     entity.Property(e => e.MedicalDocument).HasColumnType("nvarchar(max)");
//                     entity.Property(e => e.AttachmentFilePath).HasColumnType("nvarchar(max)");
//                     entity.Property(e => e.Status).IsRequired();
//                     entity.Property(e => e.RejectionReason).HasColumnType("nvarchar(max)");
//                     entity.Property(e => e.ApprovedBy).IsRequired(false);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETUTCDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime").IsRequired(false);
//                     entity.HasOne(e => e.Employee)
//                         .WithMany()
//                         .HasForeignKey(e => e.EmployeeID)
//                         .OnDelete(DeleteBehavior.Restrict)
//                         .HasConstraintName("FK_Leave_Employee");
//                     entity.HasOne(e => e.LeaveType)
//                         .WithMany()
//                         .HasForeignKey(e => e.LeaveTypeID)
//                         .OnDelete(DeleteBehavior.Restrict)
//                         .HasConstraintName("FK_Leave_LeaveType");
//                     entity.HasOne(e => e.ApprovedByUser)
//                         .WithMany()
//                         .HasForeignKey(e => e.ApprovedBy)
//                         .OnDelete(DeleteBehavior.Restrict)
//                         .HasConstraintName("FK_Leave_User_ApprovedBy");
//                 });

//                 modelBuilder.Entity<Period>(entity =>
//                 {
//                     entity.ToTable("Periods");
//                     entity.HasKey(e => e.PeriodID);
//                     entity.Property(e => e.PeriodID).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.PeriodName).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.PeriodSequence).IsRequired(false);
//                     entity.Property(e => e.StartDate).HasColumnType("datetime2(7)").IsRequired();
//                     entity.Property(e => e.EndDate).HasColumnType("datetime2(7)").IsRequired();
//                     entity.Property(e => e.CalendarType).HasMaxLength(20).IsRequired().HasDefaultValue("Gregorian");
//                     entity.Property(e => e.CutoffDay).IsRequired();
//                     entity.Property(e => e.Status).HasConversion<int>().IsRequired().HasDefaultValue(0);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.IsLocked).HasColumnType("bit").IsRequired().HasDefaultValue(false);
//                     entity.Property(e => e.LockedAt).HasColumnType("datetime").IsRequired(false);
//                     entity.Property(e => e.LockedBy).HasColumnType("uniqueidentifier").IsRequired(false);
//                     entity.HasIndex(e => e.PeriodName).IsUnique();
//                 });

//                 modelBuilder.Entity<CalendarDetail>(entity =>
//                 {
//                     entity.ToTable("CalendarDetail");
//                     entity.HasKey(e => e.CalendarDetailID);
//                     entity.Property(e => e.CalendarDetailID).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.PeriodID).IsRequired();
//                     entity.Property(e => e.CalendarDate).HasColumnType("date").IsRequired();
//                     entity.Property(e => e.DayName).HasColumnType("varchar(20)").IsRequired();
//                     entity.Property(e => e.IsWorkingDay).IsRequired().HasDefaultValue(true);
//                     entity.Property(e => e.IsWeekend).IsRequired().HasDefaultValue(false);
//                     entity.Property(e => e.IsPublicHoliday).IsRequired().HasDefaultValue(false);
//                     entity.Property(e => e.Description).HasColumnType("nvarchar(200)").IsRequired(false);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired(false);
//                     entity.HasOne(e => e.Period)
//                           .WithMany()
//                           .HasForeignKey(e => e.PeriodID)
//                           .OnDelete(DeleteBehavior.Cascade)
//                           .HasConstraintName("FK_CalendarDetail_Period");
//                     entity.HasIndex(e => new { e.PeriodID, e.CalendarDate }).IsUnique();
//                 });

//                 modelBuilder.Entity<Earnings>(entity =>
//                 {
//                     entity.ToTable("Earnings");
//                     entity.HasKey(e => e.EarningID);
//                     entity.Property(e => e.EarningID).HasColumnType("uniqueidentifier").HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.EmployeeID).HasColumnType("uniqueidentifier").IsRequired();
//                     entity.Property(e => e.PeriodID).HasColumnType("uniqueidentifier").IsRequired();
//                     entity.Property(e => e.EarningTypeID).HasColumnType("uniqueidentifier").IsRequired();
//                     entity.Property(e => e.Amount).HasColumnType("DECIMAL(10,2)").IsRequired().HasDefaultValue(0.00m);
//                     entity.Property(e => e.StartDate).HasColumnType("date").IsRequired(false);
//                     entity.Property(e => e.EndDate).HasColumnType("date").IsRequired(false);
//                     entity.Property(e => e.Status).HasMaxLength(50).IsRequired().HasDefaultValue("Active");
//                     entity.Property(e => e.Remarks).HasColumnType("NVARCHAR(MAX)").IsRequired(false);
//                     entity.Property(e => e.Taxability).HasMaxLength(50).IsRequired().HasDefaultValue("Taxable");
//                     entity.Property(e => e.IsBasic).HasColumnType("bit").IsRequired().HasDefaultValue(false);
//                     entity.HasOne(e => e.Employee)
//                           .WithMany()
//                           .HasForeignKey(e => e.EmployeeID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasOne(e => e.Period)
//                           .WithMany()
//                           .HasForeignKey(e => e.PeriodID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasOne(e => e.EarningType)
//                           .WithMany()
//                           .HasForeignKey(e => e.EarningTypeID)
//                           .OnDelete(DeleteBehavior.Restrict);
//                     entity.HasIndex(e => e.EarningID).IsUnique();
//                 });

//                 modelBuilder.Entity<EarningType>(entity =>
//                 {
//                     entity.ToTable("EarningType");
//                     entity.HasKey(e => e.EarningTypeID);
//                     entity.Property(e => e.EarningTypeID).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
//                     entity.Property(e => e.Description).HasMaxLength(255).IsRequired(false);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasIndex(e => e.EarningTypeID).IsUnique();
//                 });

//                 modelBuilder.Entity<DeductionType>(entity =>
//                 {
//                     entity.ToTable("DeductionType");
//                     entity.HasKey(e => e.DeductionTypeID);
//                     entity.Property(e => e.DeductionTypeID).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.DeductionTypeName).HasMaxLength(100).IsRequired();
//                     entity.Property(e => e.IsTaxable).IsRequired().HasDefaultValue(false);
//                     entity.Property(e => e.Description).HasColumnType("NVARCHAR(255)").IsRequired(false);
//                     entity.Property(e => e.CalculationRule).HasColumnType("NVARCHAR(255)").IsRequired(false);
//                     entity.Property(e => e.IsFixedAmount).IsRequired().HasDefaultValue(false);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasIndex(e => e.DeductionTypeID).IsUnique();
//                     entity.HasIndex(e => e.DeductionTypeName).IsUnique();
//                 });

//                 modelBuilder.Entity<Deduction>(entity =>
//                 {
//                     entity.ToTable("Deductions");
//                     entity.HasKey(e => e.DeductionID);
//                     entity.Property(e => e.DeductionID).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.EmployeeID).IsRequired();
//                     entity.Property(e => e.PeriodID).IsRequired();
//                     entity.Property(e => e.DeductionTypeID).IsRequired();
//                     entity.Property(e => e.Amount).HasColumnType("DECIMAL(10,2)").IsRequired().HasDefaultValue(0.00m);
//                     entity.Property(e => e.StartDate).HasColumnType("date").IsRequired(false);
//                     entity.Property(e => e.EndDate).HasColumnType("date").IsRequired(false);
//                     entity.Property(e => e.Status).HasMaxLength(50).IsRequired().HasDefaultValue("Active");
//                     entity.Property(e => e.Remarks).HasColumnType("NVARCHAR(MAX)").IsRequired(false);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasOne(e => e.Employee)
//                           .WithMany()
//                           .HasForeignKey(e => e.EmployeeID)
//                           .OnDelete(DeleteBehavior.Cascade)
//                           .IsRequired();
//                     entity.HasOne(e => e.Period)
//                           .WithMany()
//                           .HasForeignKey(e => e.PeriodID)
//                           .OnDelete(DeleteBehavior.Cascade)
//                           .IsRequired();
//                     entity.HasOne(e => e.DeductionType)
//                           .WithMany()
//                           .HasForeignKey(e => e.DeductionTypeID)
//                           .OnDelete(DeleteBehavior.Restrict)
//                           .IsRequired();
//                     entity.HasIndex(e => e.DeductionID).IsUnique();
//                     entity.HasIndex(e => e.EmployeeID);
//                     entity.HasIndex(e => e.PeriodID);
//                     entity.HasIndex(e => e.DeductionTypeID);
//                 });

//                 modelBuilder.Entity<OvertimeRate>(entity =>
//                 {
//                     entity.ToTable("OvertimeRate");
//                     entity.HasKey(e => e.OvertimeRateID);
//                     entity.Property(e => e.OvertimeRateID).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.DayType).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.StartTime).HasColumnType("time(7)").IsRequired();
//                     entity.Property(e => e.EndTime).HasColumnType("time(7)").IsRequired();
//                     entity.Property(e => e.Multiplier).HasColumnType("decimal(5,2)").IsRequired();
//                     entity.Property(e => e.CreatedBy).IsRequired();
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime").IsRequired(false);
//                     entity.HasOne(e => e.User)
//                           .WithMany()
//                           .HasForeignKey(e => e.CreatedBy)
//                           .OnDelete(DeleteBehavior.Restrict);
//                     entity.HasIndex(e => e.OvertimeRateID).IsUnique();
//                     entity.HasIndex(e => new { e.DayType, e.StartTime, e.EndTime }).IsUnique();
//                 });

//                 modelBuilder.Entity<ArrangementType>(entity =>
//                 {
//                     entity.ToTable("ArrangementType");
//                     entity.HasKey(e => e.TypeID);
//                     entity.Property(e => e.TypeID).ValueGeneratedOnAdd();
//                     entity.Property(e => e.Description).HasMaxLength(100).IsRequired();
//                     entity.HasIndex(e => e.TypeID).IsUnique();
//                 });

//                 modelBuilder.Entity<PensionPlan>(entity =>
//                 {
//                     entity.ToTable("PensionPlan");
//                     entity.HasKey(e => e.PlanID);
//                     entity.Property(e => e.PlanID).ValueGeneratedOnAdd();
//                     entity.Property(e => e.Description).HasMaxLength(100).IsRequired();
//                     entity.HasIndex(e => e.PlanID).IsUnique();
//                 });

//                 modelBuilder.Entity<CostSharingType>(entity =>
//                 {
//                     entity.ToTable("CostSharingType");
//                     entity.HasKey(e => e.TypeID);
//                     entity.Property(e => e.TypeID).ValueGeneratedOnAdd();
//                     entity.Property(e => e.Description).HasMaxLength(100).IsRequired();
//                     entity.HasIndex(e => e.TypeID).IsUnique();
//                 });

//                 modelBuilder.Entity<TaxStatus>(entity =>
//                 {
//                     entity.ToTable("TaxStatus");
//                     entity.HasKey(e => e.StatusID);
//                     entity.Property(e => e.StatusID).ValueGeneratedOnAdd();
//                     entity.Property(e => e.Description).HasMaxLength(100).IsRequired();
//                     entity.HasIndex(e => e.StatusID).IsUnique();
//                 });

//                 modelBuilder.Entity<TaxRule>(entity =>
//                 {
//                     entity.ToTable("TaxRules");
//                     entity.HasKey(e => e.TaxRuleId);
//                     entity.Property(e => e.TaxRuleId).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.Country).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.MinIncome).HasColumnType("decimal(18,2)").IsRequired();
//                     entity.Property(e => e.MaxIncome).HasColumnType("decimal(18,2)").IsRequired();
//                     entity.Property(e => e.Rate).HasColumnType("decimal(5,2)").IsRequired();
//                     entity.Property(e => e.ActiveFrom).HasColumnType("date").IsRequired();
//                     entity.Property(e => e.ActiveTo).HasColumnType("date").IsRequired(false);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasIndex(e => new { e.Country, e.MinIncome, e.MaxIncome, e.ActiveFrom }).IsUnique();
//                 });

//                 modelBuilder.Entity<TerminationReason>(entity =>
//                 {
//                     entity.ToTable("TerminationReason");
//                     entity.HasKey(e => e.ReasonID);
//                     entity.Property(e => e.ReasonID).ValueGeneratedOnAdd();
//                     entity.Property(e => e.Description).HasMaxLength(100).IsRequired();
//                     entity.HasIndex(e => e.ReasonID).IsUnique();
//                 });

//                 modelBuilder.Entity<Attendance>(entity =>
//                 {
//                     entity.ToTable("Attendance");
//                     entity.HasKey(a => a.AttendanceID);
//                     entity.Property(a => a.AttendanceID).HasDefaultValueSql("NEWID()");
//                     entity.Property(a => a.EmployeeID).IsRequired();
//                     entity.Property(a => a.PeriodID).IsRequired();
//                     entity.Property(a => a.ShiftID).IsRequired(false);
//                     entity.Property(a => a.InTime).HasColumnType("time(7)").IsRequired();
//                     entity.Property(a => a.OutTime).HasColumnType("time(7)").IsRequired(false);
//                     entity.Property(a => a.Status).IsRequired().HasDefaultValue(0).HasComment("0=Absent, 1=Present, 2=Late, 3=On Leave, 4=Half Day, 5=Early Leave");
//                     entity.Property(a => a.WorkHours).HasColumnType("decimal(5,2)").IsRequired().HasDefaultValue(0);
//                     entity.Property(a => a.LateMinutes).IsRequired().HasDefaultValue(0);
//                     entity.Property(a => a.EarlyLeaveMinutes).IsRequired().HasDefaultValue(0);
//                     entity.Property(a => a.OvertimeHours).HasColumnType("decimal(5,2)").IsRequired().HasDefaultValue(0);
//                     entity.Property(a => a.Date).HasColumnType("date").IsRequired();
//                     entity.Property(a => a.InLatitude).HasColumnType("decimal(10,8)").IsRequired(false);
//                     entity.Property(a => a.InLongitude).HasColumnType("decimal(11,8)").IsRequired(false);
//                     entity.Property(a => a.OutLatitude).HasColumnType("decimal(10,8)").IsRequired(false);
//                     entity.Property(a => a.OutLongitude).HasColumnType("decimal(11,8)").IsRequired(false);
//                     entity.Property(a => a.TimeInPhotoURL).HasColumnType("nvarchar(max)").IsRequired(false);
//                     entity.Property(a => a.TimeOutPhotoURL).HasColumnType("nvarchar(max)").IsRequired(false);
//                     entity.Property(a => a.Notes).HasColumnType("nvarchar(max)").IsRequired(false);
//                     entity.Property(a => a.ApprovalStatus).IsRequired().HasDefaultValue(0).HasComment("0=Pending, 1=Approved, 2=Rejected");
//                     entity.Property(a => a.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(a => a.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasOne(a => a.Employee)
//                           .WithMany()
//                           .HasForeignKey(a => a.EmployeeID)
//                           .OnDelete(DeleteBehavior.Restrict);
//                     entity.HasOne(a => a.Period)
//                           .WithMany()
//                           .HasForeignKey(a => a.PeriodID)
//                           .OnDelete(DeleteBehavior.Restrict);
//                     entity.HasOne(a => a.ShiftSchedule)
//                           .WithMany()
//                           .HasForeignKey(a => a.ShiftID)
//                           .OnDelete(DeleteBehavior.SetNull);
//                     entity.HasIndex(a => new { a.EmployeeID, a.Date }).IsUnique();
//                 });

//                 modelBuilder.Entity<Role>(entity =>
//                 {
//                     entity.ToTable("Role");
//                     entity.HasKey(e => e.RoleID);
//                     entity.Property(e => e.RoleID).HasColumnType("uniqueidentifier").HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.Status).IsRequired();
//                     entity.Property(e => e.CreatedDate).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedDate).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.RoleName).HasMaxLength(50).IsRequired();
//                     entity.HasMany(r => r.Users)
//                           .WithOne(u => u.Role)
//                           .HasForeignKey(u => u.RoleID)
//                           .IsRequired(false)
//                           .OnDelete(DeleteBehavior.SetNull);
//                     entity.HasIndex(e => e.RoleID).IsUnique();
//                 });

//                 modelBuilder.Entity<EmployeeSalaryMapping>(entity =>
//                 {
//                     entity.ToTable("EmployeeSalaryMapping");
//                     entity.HasKey(e => e.MappingID);
//                     entity.Property(e => e.MappingID).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.EmployeeID).IsRequired();
//                     entity.Property(e => e.EarningID).IsRequired(false);
//                     entity.Property(e => e.DeductionID).IsRequired(false);
//                     entity.Property(e => e.Amount).HasColumnType("DECIMAL(18,2)").HasDefaultValue(0);
//                     entity.Property(e => e.StartDate).HasColumnType("datetime").IsRequired(false);
//                     entity.Property(e => e.EndDate).HasColumnType("datetime").IsRequired(false);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETUTCDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETUTCDATE()");
//                     entity.HasOne(e => e.Employee)
//                           .WithMany()
//                           .HasForeignKey(e => e.EmployeeID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasOne(e => e.Earning)
//                           .WithMany()
//                           .HasForeignKey(e => e.EarningID)
//                           .OnDelete(DeleteBehavior.Restrict);
//                     entity.HasOne(e => e.Deduction)
//                           .WithMany()
//                           .HasForeignKey(e => e.DeductionID)
//                           .OnDelete(DeleteBehavior.Restrict);
//                     entity.HasIndex(e => e.MappingID).IsUnique();
//                     entity.ToTable(tb => tb.HasCheckConstraint("CHK_OneComponent", "[EarningID] IS NOT NULL OR [DeductionID] IS NOT NULL"));
//                     entity.ToTable(tb => tb.HasCheckConstraint("CHK_ValidDates", "[StartDate] IS NULL OR [EndDate] IS NULL OR [StartDate] <= [EndDate]"));
//                 });

//                 modelBuilder.Entity<ShiftSchedule>(entity =>
//                 {
//                     entity.ToTable("ShiftSchedule");
//                     entity.HasKey(e => e.ShiftID);
//                     entity.Property(e => e.ShiftID).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.EmployeeID).IsRequired();
//                     entity.Property(e => e.ShiftType).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.StartTime).HasColumnType("time(7)").IsRequired(false);
//                     entity.Property(e => e.EndTime).HasColumnType("time(7)").IsRequired(false);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasOne(e => e.Employee)
//                           .WithMany()
//                           .HasForeignKey(e => e.EmployeeID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasIndex(e => e.ShiftID).IsUnique();
//                 });

//                 modelBuilder.Entity<JobGrade>(entity =>
//                 {
//                     entity.ToTable("JobGrade");
//                     entity.HasKey(e => e.JobGradeID);
//                     entity.Property(e => e.JobGradeID).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.EmployeeID).IsRequired();
//                     entity.Property(e => e.Grade).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.SalaryScale).HasColumnType("decimal(18,2)").IsRequired();
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasOne(e => e.Employee)
//                           .WithMany()
//                           .HasForeignKey(e => e.EmployeeID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasIndex(e => e.JobGradeID).IsUnique();
//                 });

//                 modelBuilder.Entity<Contract>(entity =>
//                 {
//                     entity.ToTable("Contract");
//                     entity.HasKey(e => e.ContractID);
//                     entity.Property(e => e.ContractID).HasDefaultValueSql("NEWID()");
//                     entity.Property(e => e.EmployeeID).IsRequired();
//                     entity.Property(e => e.ContractType).HasMaxLength(50).IsRequired();
//                     entity.Property(e => e.ProbationPeriod).IsRequired(false);
//                     entity.Property(e => e.StartDate).HasColumnType("datetime2(7)").IsRequired();
//                     entity.Property(e => e.EndDate).HasColumnType("datetime2(7)").IsRequired(false);
//                     entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
//                     entity.HasOne(e => e.Employee)
//                           .WithMany()
//                           .HasForeignKey(e => e.EmployeeID)
//                           .OnDelete(DeleteBehavior.Cascade);
//                     entity.HasIndex(e => e.ContractID).IsUnique();
//                 });
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"[PayrollDbContext] Error in OnModelCreating: {ex.Message}");
//                 throw new InvalidOperationException("Failed to apply model configurations.", ex);
//             }
//         }

//         private void SeedLookupData(ModelBuilder modelBuilder)
//         {
//             try
//             {
//                 Console.WriteLine("[PayrollDbContext] Seeding lookup data...");

//                 var eatNow = DateTime.UtcNow.AddHours(3); // Adjust to EAT (UTC+3)

//                 modelBuilder.Entity<TaxRule>().HasData(
//                     new TaxRule { TaxRuleId = Guid.NewGuid(), Country = "Ethiopia", MinIncome = 0m, MaxIncome = 2000m, Rate = 0m, ActiveFrom = new DateTime(2025, 7, 1), CreatedAt = eatNow, UpdatedAt = eatNow },
//                     new TaxRule { TaxRuleId = Guid.NewGuid(), Country = "Ethiopia", MinIncome = 2001m, MaxIncome = 4000m, Rate = 0.15m, ActiveFrom = new DateTime(2025, 7, 1), CreatedAt = eatNow, UpdatedAt = eatNow },
//                     new TaxRule { TaxRuleId = Guid.NewGuid(), Country = "Ethiopia", MinIncome = 4001m, MaxIncome = 7000m, Rate = 0.20m, ActiveFrom = new DateTime(2025, 7, 1), CreatedAt = eatNow, UpdatedAt = eatNow },
//                     new TaxRule { TaxRuleId = Guid.NewGuid(), Country = "Ethiopia", MinIncome = 7001m, MaxIncome = 10000m, Rate = 0.25m, ActiveFrom = new DateTime(2025, 7, 1), CreatedAt = eatNow, UpdatedAt = eatNow },
//                     new TaxRule { TaxRuleId = Guid.NewGuid(), Country = "Ethiopia", MinIncome = 10001m, MaxIncome = 14000m, Rate = 0.30m, ActiveFrom = new DateTime(2025, 7, 1), CreatedAt = eatNow, UpdatedAt = eatNow },
//                     new TaxRule { TaxRuleId = Guid.NewGuid(), Country = "Ethiopia", MinIncome = 14001m, MaxIncome = decimal.MaxValue, Rate = 0.35m, ActiveFrom = new DateTime(2025, 7, 1), CreatedAt = eatNow, UpdatedAt = eatNow }
//                 );

//                 modelBuilder.Entity<Role>().HasData(
//                     new Role { RoleID = Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5"), RoleName = "Admin", Status = 1, CreatedDate = eatNow, UpdatedDate = eatNow },
//                     new Role { RoleID = Guid.Parse("1E09BBAE-44EE-469F-BCF4-15B22BBD4F83"), RoleName = "Employee", Status = 1, CreatedDate = eatNow, UpdatedDate = eatNow },
//                     new Role { RoleID = Guid.Parse("33333333-3333-3333-3333-333333333333"), RoleName = "Manager", Status = 1, CreatedDate = eatNow, UpdatedDate = eatNow }
//                 );

//                 modelBuilder.Entity<EarningType>().HasData(
//                     new EarningType { EarningTypeID = Guid.NewGuid(), Name = "Basic Salary", Description = "Base salary for the employee", CreatedAt = eatNow, UpdatedAt = eatNow },
//                     new EarningType { EarningTypeID = Guid.NewGuid(), Name = "Overtime", Description = "Compensation for overtime hours", CreatedAt = eatNow, UpdatedAt = eatNow },
//                     new EarningType { EarningTypeID = Guid.NewGuid(), Name = "Bonus", Description = "Performance or holiday bonus", CreatedAt = eatNow, UpdatedAt = eatNow },
//                     new EarningType { EarningTypeID = Guid.NewGuid(), Name = "Allowance", Description = "Additional allowances", CreatedAt = eatNow, UpdatedAt = eatNow }
//                 );

//                 modelBuilder.Entity<DeductionType>().HasData(
//                     new DeductionType { DeductionTypeID = Guid.NewGuid(), DeductionTypeName = "Income Tax", IsTaxable = true, Description = "Income tax deduction based on tax rules", CalculationRule = "Percentage", IsFixedAmount = false, CreatedAt = eatNow, UpdatedAt = eatNow },
//                     new DeductionType { DeductionTypeID = Guid.NewGuid(), DeductionTypeName = "Pension Contribution", IsTaxable = false, Description = "Employee pension contribution", CalculationRule = "Percentage", IsFixedAmount = false, CreatedAt = eatNow, UpdatedAt = eatNow },
//                     new DeductionType { DeductionTypeID = Guid.NewGuid(), DeductionTypeName = "Health Insurance", IsTaxable = false, Description = "Health insurance premium", CalculationRule = "Fixed", IsFixedAmount = true, CreatedAt = eatNow, UpdatedAt = eatNow },
//                     new DeductionType { DeductionTypeID = Guid.NewGuid(), DeductionTypeName = "Loan Repayment", IsTaxable = false, Description = "Repayment of employee loans", CalculationRule = "Fixed", IsFixedAmount = true, CreatedAt = eatNow, UpdatedAt = eatNow }
//                 );

//                 modelBuilder.Entity<OvertimeRate>().HasData(
//                     new OvertimeRate
//                     {
//                         OvertimeRateID = Guid.NewGuid(),
//                         DayType = "Normal",
//                         StartTime = new TimeSpan(6, 0, 0), // 6:00 AM
//                         EndTime = new TimeSpan(22, 0, 0), // 10:00 PM
//                         Multiplier = 1.50m,
//                         CreatedBy = Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5"), // Admin UserID
//                         CreatedAt = eatNow,
//                         UpdatedAt = null
//                     },
//                     new OvertimeRate
//                     {
//                         OvertimeRateID = Guid.NewGuid(),
//                         DayType = "Normal",
//                         StartTime = new TimeSpan(22, 0, 0), // 10:00 PM
//                         EndTime = new TimeSpan(6, 0, 0), // 6:00 AM
//                         Multiplier = 1.75m,
//                         CreatedBy = Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5"),
//                         CreatedAt = eatNow,
//                         UpdatedAt = null
//                     },
//                     new OvertimeRate
//                     {
//                         OvertimeRateID = Guid.NewGuid(),
//                         DayType = "Rest",
//                         StartTime = new TimeSpan(0, 0, 0), // 12:00 AM
//                         EndTime = new TimeSpan(23, 59, 59), // 11:59:59 PM
//                         Multiplier = 2.00m,
//                         CreatedBy = Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5"),
//                         CreatedAt = eatNow,
//                         UpdatedAt = null
//                     },
//                     new OvertimeRate
//                     {
//                         OvertimeRateID = Guid.NewGuid(),
//                         DayType = "Public Holiday",
//                         StartTime = new TimeSpan(0, 0, 0), // 12:00 AM
//                         EndTime = new TimeSpan(23, 59, 59), // 11:59:59 PM
//                         Multiplier = 2.50m,
//                         CreatedBy = Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5"),
//                         CreatedAt = eatNow,
//                         UpdatedAt = null
//                     }
//                 );
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"[PayrollDbContext] Error seeding data: {ex.Message}");
//                 throw new InvalidOperationException("Failed to seed lookup data.", ex);
//             }
//         }

//         public async Task<WorkArrangement?> GetActiveWorkArrangementAsync(Guid employeeId, CancellationToken cancellationToken = default)
//         {
//             try
//             {
//                 Console.WriteLine($"[PayrollDbContext] Retrieving active work arrangement for employee {employeeId}...");
//                 return await WorkArrangements
//                     .Include(wa => wa.Employee)
//                     .FirstOrDefaultAsync(wa => wa.EmployeeID == employeeId && wa.EndDate == null, cancellationToken);
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"[PayrollDbContext] Error retrieving active work arrangement for employee {employeeId}: {ex.Message}");
//                 throw new InvalidOperationException("Failed to retrieve active work arrangement.", ex);
//             }
//         }

//         public async Task<IEnumerable<WorkArrangement>> GetWorkArrangementHistoryAsync(Guid employeeId, CancellationToken cancellationToken = default)
//         {
//             try
//             {
//                 Console.WriteLine($"[PayrollDbContext] Retrieving work arrangement history for employee {employeeId}...");
//                 return await WorkArrangements
//                     .Include(wa => wa.Employee)
//                     .Where(wa => wa.EmployeeID == employeeId)
//                     .OrderByDescending(wa => wa.StartDate)
//                     .ToListAsync(cancellationToken);
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"[PayrollDbContext] Error retrieving work arrangement history for employee {employeeId}: {ex.Message}");
//                 throw new InvalidOperationException("Failed to retrieve work arrangement history.", ex);
//             }
//         }

//         public async Task<IEnumerable<WorkArrangement>> GetActiveWorkArrangementsAsync(CancellationToken cancellationToken = default)
//         {
//             try
//             {
//                 Console.WriteLine("[PayrollDbContext] Retrieving all active work arrangements...");
//                 return await WorkArrangements
//                     .Include(wa => wa.Employee)
//                     .Where(wa => wa.EndDate == null)
//                     .OrderBy(wa => wa.Employee != null ? wa.Employee.FullName : string.Empty)
//                     .ToListAsync(cancellationToken);
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"[PayrollDbContext] Error retrieving active work arrangements: {ex.Message}");
//                 throw new InvalidOperationException("Failed to retrieve active work arrangements.", ex);
//             }
//         }

//         public async Task<bool> HasActiveWorkArrangementAsync(Guid employeeId, CancellationToken cancellationToken = default)
//         {
//             try
//             {
//                 Console.WriteLine($"[PayrollDbContext] Checking active work arrangement for employee {employeeId}...");
//                 return await WorkArrangements
//                     .AnyAsync(wa => wa.EmployeeID == employeeId && wa.EndDate == null, cancellationToken);
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"[PayrollDbContext] Error checking active work arrangement for employee {employeeId}: {ex.Message}");
//                 throw new InvalidOperationException("Failed to check active work arrangement.", ex);
//             }
//         }
//     }
// }


using Microsoft.EntityFrameworkCore;
using payroll.web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace payroll.web.Data
{
    public class PayrollDbContext : DbContext
    {
        public PayrollDbContext(DbContextOptions<PayrollDbContext> options)
            : base(options)
        {
            Console.WriteLine("[PayrollDbContext] Initializing DbContext with options...");
        }

        public DbSet<Company> Companies { get; set; } = null!;
        public DbSet<Branch> Branches { get; set; } = null!;
        public DbSet<Location> Locations { get; set; } = null!;
        public DbSet<User> User { get; set; } = null!;
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Designation> Designations { get; set; } = null!;
        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<WorkArrangement> WorkArrangements { get; set; } = null!;
        public DbSet<LeaveType> LeaveTypes { get; set; } = null!;
        public DbSet<Leave> Leaves { get; set; } = null!;
        public DbSet<Period> Periods { get; set; } = null!;
        public DbSet<ArrangementType> ArrangementTypes { get; set; } = null!;
        public DbSet<PensionPlan> PensionPlans { get; set; } = null!;
        public DbSet<CostSharingType> CostSharingTypes { get; set; } = null!;
        public DbSet<TaxStatus> TaxStatuses { get; set; } = null!;
        public DbSet<TerminationReason> TerminationReasons { get; set; } = null!;
        public DbSet<Attendance> Attendance { get; set; } = null!;
        public DbSet<Role> Role { get; set; } = null!;
        public DbSet<Earnings> Earnings { get; set; } = null!;
        public DbSet<ShiftSchedule> ShiftSchedules { get; set; } = null!;
        public DbSet<JobGrade> JobGrades { get; set; } = null!;
        public DbSet<Contract> Contracts { get; set; } = null!;
        public DbSet<TaxRule> TaxRules { get; set; } = null!;
        public DbSet<EarningType> EarningTypes { get; set; } = null!;
        public DbSet<DeductionType> DeductionTypes { get; set; } = null!;
        public DbSet<Deduction> Deductions { get; set; } = null!;
        public DbSet<CalendarDetail> CalendarDetail { get; set; } = null!;
        public DbSet<EmployeeSalaryMapping> EmployeeSalaryMappings { get; set; } = null!;
        public DbSet<OvertimeRate> OvertimeRates { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            try
            {
                optionsBuilder.EnableDetailedErrors();
                if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
                {
                    optionsBuilder.EnableSensitiveDataLogging();
                    Console.WriteLine("[PayrollDbContext] Sensitive data logging enabled for Development environment.");
                }
                Console.WriteLine("[PayrollDbContext] Configuring DbContext with connection string...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContext] Error configuring DbContext: {ex.Message}");
                throw new InvalidOperationException("Failed to configure DbContext.", ex);
            }
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            try
            {
                Console.WriteLine("[PayrollDbContext] Applying model configurations...");
                Console.WriteLine("[PayrollDbContext] Validating Employee Photo column is nvarchar(max)...");

                SeedLookupData(modelBuilder);

                modelBuilder.Entity<Company>(entity =>
                {
                    entity.ToTable("Companies");
                    entity.HasKey(e => e.CompanyID);
                    entity.Property(e => e.CompanyID).ValueGeneratedNever();
                    entity.Property(e => e.CompanyName).HasMaxLength(150).IsRequired();
                    entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                    entity.Property(e => e.Email).HasMaxLength(50);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired();
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired();
                    entity.Property(e => e.location_id).IsRequired(false);
                    entity.HasOne(e => e.Location)
                          .WithMany()
                          .HasForeignKey(e => e.location_id)
                          .OnDelete(DeleteBehavior.SetNull);
                    entity.HasIndex(e => e.CompanyID).IsUnique();
                });

                modelBuilder.Entity<Employee>(entity =>
                {
                    entity.ToTable("Employee");
                    entity.HasKey(e => e.EmployeeID);
                    entity.Property(e => e.EmployeeID).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.CompanyID).IsRequired();
                    entity.Property(e => e.DepartmentID).IsRequired();
                    entity.Property(e => e.DesignationID).IsRequired();
                    entity.Property(e => e.BranchID).IsRequired();
                    entity.Property(e => e.location_id).IsRequired();
                    entity.Property(e => e.FullName).HasMaxLength(255).IsRequired();
                    entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                    entity.Property(e => e.Email).HasMaxLength(255);
                    entity.Property(e => e.Photo).HasColumnType("nvarchar(max)").IsRequired(false);
                    entity.Property(e => e.DOB).HasColumnType("datetime2(7)").IsRequired();
                    entity.Property(e => e.HireDate).HasColumnType("datetime2(7)").IsRequired();
                    entity.Property(e => e.Recruitment).HasMaxLength(50);
                    entity.Property(e => e.RecruitmentType).HasMaxLength(100);
                    entity.Property(e => e.RecruitmentOption).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.DepartmentType).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.EmploymentType).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UserID).HasColumnType("uniqueidentifier").IsRequired(false);
                    entity.HasOne(e => e.User)
                          .WithMany()
                          .HasForeignKey(e => e.UserID)
                          .OnDelete(DeleteBehavior.SetNull);
                    entity.HasOne(e => e.Company)
                          .WithMany()
                          .HasForeignKey(e => e.CompanyID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasOne(e => e.Department)
                          .WithMany()
                          .HasForeignKey(e => e.DepartmentID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasOne(e => e.Designation)
                          .WithMany()
                          .HasForeignKey(e => e.DesignationID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasOne(e => e.Branch)
                          .WithMany()
                          .HasForeignKey(e => e.BranchID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasOne(e => e.Location)
                          .WithMany()
                          .HasForeignKey(e => e.location_id)
                          .OnDelete(DeleteBehavior.SetNull);
                    entity.HasIndex(e => e.UserID).IsUnique();
                });

                modelBuilder.Entity<Branch>(entity =>
                {
                    entity.ToTable("Branches");
                    entity.HasKey(e => e.BranchID);
                    entity.Property(e => e.BranchID).ValueGeneratedNever();
                    entity.Property(e => e.BranchName).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                    entity.Property(e => e.Email).HasMaxLength(50);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.CompanyID).IsRequired();
                    entity.Property(e => e.location_id).IsRequired(false);
                    entity.HasOne(e => e.Company)
                          .WithMany()
                          .HasForeignKey(e => e.CompanyID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasOne(e => e.Location)
                          .WithMany()
                          .HasForeignKey(e => e.location_id)
                          .OnDelete(DeleteBehavior.SetNull);
                    entity.HasMany(e => e.Departments)
                          .WithOne(d => d.Branch)
                          .HasForeignKey(d => d.BranchID)
                          .OnDelete(DeleteBehavior.SetNull);
                    entity.HasIndex(e => e.BranchID).IsUnique();
                });

                modelBuilder.Entity<Location>(entity =>
                {
                    entity.ToTable("Locations");
                    entity.HasKey(e => e.location_id);
                    entity.Property(e => e.location_id).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.country).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.state_or_region).HasMaxLength(100);
                    entity.Property(e => e.city).HasMaxLength(100).IsRequired();
                    entity.Property(e => e.street).HasMaxLength(200);
                    entity.Property(e => e.latitude).HasColumnType("decimal(9,6)").IsRequired(false);
                    entity.Property(e => e.longitude).HasColumnType("decimal(9,6)").IsRequired(false);
                    entity.Property(e => e.created_at).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasIndex(e => e.location_id).IsUnique();
                });

                modelBuilder.Entity<User>(entity =>
                {
                    entity.ToTable("User");
                    entity.HasKey(e => e.UserID);
                    entity.Property(e => e.UserID).HasColumnType("uniqueidentifier").HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.Username).HasMaxLength(50).HasColumnType("nvarchar(50)").IsRequired();
                    entity.Property(e => e.Email).HasMaxLength(100).HasColumnType("nvarchar(100)").IsRequired();
                    entity.Property(e => e.PasswordHash).HasColumnType("nvarchar(MAX)").IsRequired();
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.RoleID).HasColumnType("uniqueidentifier").IsRequired(false);
                    entity.HasOne(e => e.Role)
                          .WithMany(r => r.Users)
                          .HasForeignKey(e => e.RoleID)
                          .IsRequired(false)
                          .OnDelete(DeleteBehavior.SetNull);
                    entity.HasIndex(e => e.Username).IsUnique();
                    entity.HasIndex(e => e.Email).IsUnique();
                });

                modelBuilder.Entity<PasswordResetToken>(entity =>
                {
                    entity.ToTable("PasswordResetTokens");
                    entity.HasKey(e => e.Id);
                    entity.Property(e => e.Id).ValueGeneratedOnAdd();
                    entity.Property(e => e.Token).HasMaxLength(450).IsRequired();
                    entity.Property(e => e.UserId).HasColumnType("uniqueidentifier").IsRequired();
                    entity.Property(e => e.ExpiryDate).HasColumnType("datetime2(7)").IsRequired();
                    entity.Property(e => e.IsUsed).IsRequired();
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasOne(e => e.User)
                          .WithMany()
                          .HasForeignKey(e => e.UserId)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasIndex(e => e.Token).IsUnique();
                });

                modelBuilder.Entity<Department>(entity =>
                {
                    entity.ToTable("Department");
                    entity.HasKey(e => e.DepartmentID);
                    entity.Property(e => e.DepartmentID).ValueGeneratedNever();
                    entity.Property(e => e.CompanyID).IsRequired();
                    entity.Property(e => e.BranchID).IsRequired(false);
                    entity.Property(e => e.DepartmentName).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.Status).IsRequired();
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasOne(d => d.Company)
                          .WithMany()
                          .HasForeignKey(d => d.CompanyID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasOne(d => d.Branch)
                          .WithMany(b => b.Departments)
                          .HasForeignKey(d => d.BranchID)
                          .OnDelete(DeleteBehavior.SetNull);
                    entity.HasIndex(e => e.DepartmentID).IsUnique();
                });

                modelBuilder.Entity<Designation>(entity =>
                {
                    entity.ToTable("Designation");
                    entity.HasKey(e => e.DesignationID);
                    entity.Property(e => e.DesignationID).ValueGeneratedNever();
                    entity.Property(e => e.DepartmentID).IsRequired();
                    entity.Property(e => e.DesignationName).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.Status).IsRequired();
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasOne(d => d.DepartmentNavigation)
                          .WithMany()
                          .HasForeignKey(d => d.DepartmentID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasIndex(e => e.DesignationID).IsUnique();
                });

                modelBuilder.Entity<WorkArrangement>(entity =>
                {
                    entity.ToTable("WorkArrangement");
                    entity.HasKey(wa => wa.WorkArrangementID);
                    entity.Property(wa => wa.WorkArrangementID).HasDefaultValueSql("NEWID()");
                    entity.Property(wa => wa.EmployeeID).IsRequired();
                    entity.Property(wa => wa.PensionRate).HasColumnType("decimal(5,2)").IsRequired(false);
                    entity.Property(wa => wa.StandardDailyHours)
                          .HasColumnType("decimal(4,2)")
                          .IsRequired(false)
                          .HasDefaultValue(8m);
                    entity.Property(wa => wa.StartDate).HasColumnType("date").IsRequired();
                    entity.Property(wa => wa.EndDate).HasColumnType("date").IsRequired(false);
                    entity.Property(wa => wa.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(wa => wa.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasOne(wa => wa.Employee)
                          .WithMany()
                          .HasForeignKey(wa => wa.EmployeeID)
                          .OnDelete(DeleteBehavior.Cascade);
                });

                modelBuilder.Entity<LeaveType>(entity =>
                {
                    entity.ToTable("LeaveType");
                    entity.HasKey(e => e.LeaveTypeID);
                    entity.Property(e => e.LeaveTypeID).ValueGeneratedOnAdd();
                    entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.Description).HasColumnType("nvarchar(max)");
                    entity.Property(e => e.LeaveWithPay).IsRequired(false);
                    entity.Property(e => e.MedicalApproval).IsRequired(false);
                    entity.Property(e => e.HRApprovalRequired).IsRequired(false);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasIndex(e => e.Name).IsUnique();
                });

                modelBuilder.Entity<Leave>(entity =>
                {
                    entity.ToTable("Leave");
                    entity.HasKey(e => e.LeaveID);
                    entity.Property(e => e.LeaveID).ValueGeneratedOnAdd();
                    entity.Property(e => e.EmployeeID).IsRequired();
                    entity.Property(e => e.LeaveTypeID).IsRequired();
                    entity.Property(e => e.StartDate).HasColumnType("datetime").IsRequired();
                    entity.Property(e => e.EndDate).HasColumnType("datetime").IsRequired();
                    entity.Property(e => e.NumberOfDays).IsRequired();
                    entity.Property(e => e.IsHalfDay).IsRequired(false);
                    entity.Property(e => e.LeaveDescription).HasColumnType("nvarchar(max)");
                    entity.Property(e => e.MedicalDocument).HasColumnType("nvarchar(max)");
                    entity.Property(e => e.AttachmentFilePath).HasColumnType("nvarchar(max)");
                    entity.Property(e => e.Status).IsRequired();
                    entity.Property(e => e.RejectionReason).HasColumnType("nvarchar(max)");
                    entity.Property(e => e.ApprovedBy).IsRequired(false);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETUTCDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime").IsRequired(false);
                    entity.HasOne(e => e.Employee)
                        .WithMany()
                        .HasForeignKey(e => e.EmployeeID)
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("FK_Leave_Employee");
                    entity.HasOne(e => e.LeaveType)
                        .WithMany()
                        .HasForeignKey(e => e.LeaveTypeID)
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("FK_Leave_LeaveType");
                    entity.HasOne(e => e.ApprovedByUser)
                        .WithMany()
                        .HasForeignKey(e => e.ApprovedBy)
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("FK_Leave_User_ApprovedBy");
                });

                modelBuilder.Entity<Period>(entity =>
                {
                    entity.ToTable("Periods");
                    entity.HasKey(e => e.PeriodID);
                    entity.Property(e => e.PeriodID).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.PeriodName).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.PeriodSequence).IsRequired(false);
                    entity.Property(e => e.StartDate).HasColumnType("datetime2(7)").IsRequired();
                    entity.Property(e => e.EndDate).HasColumnType("datetime2(7)").IsRequired();
                    entity.Property(e => e.CalendarType).HasMaxLength(20).IsRequired().HasDefaultValue("Gregorian");
                    entity.Property(e => e.CutoffDay).IsRequired();
                    entity.Property(e => e.Status).HasConversion<int>().IsRequired().HasDefaultValue(0);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.IsLocked).HasColumnType("bit").IsRequired().HasDefaultValue(false);
                    entity.Property(e => e.LockedAt).HasColumnType("datetime").IsRequired(false);
                    entity.Property(e => e.LockedBy).HasColumnType("uniqueidentifier").IsRequired(false);
                    entity.HasIndex(e => e.PeriodName).IsUnique();
                });

                modelBuilder.Entity<CalendarDetail>(entity =>
                {
                    entity.ToTable("CalendarDetail");
                    entity.HasKey(e => e.CalendarDetailID);
                    entity.Property(e => e.CalendarDetailID).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.PeriodID).IsRequired();
                    entity.Property(e => e.CalendarDate).HasColumnType("date").IsRequired();
                    entity.Property(e => e.DayName).HasColumnType("varchar(20)").IsRequired();
                    entity.Property(e => e.IsWorkingDay).IsRequired().HasDefaultValue(true);
                    entity.Property(e => e.IsWeekend).IsRequired().HasDefaultValue(false);
                    entity.Property(e => e.IsPublicHoliday).IsRequired().HasDefaultValue(false);
                    entity.Property(e => e.Description).HasColumnType("nvarchar(200)").IsRequired(false);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired(false);
                    entity.HasOne(e => e.Period)
                          .WithMany()
                          .HasForeignKey(e => e.PeriodID)
                          .OnDelete(DeleteBehavior.Cascade)
                          .HasConstraintName("FK_CalendarDetail_Period");
                    entity.HasIndex(e => new { e.PeriodID, e.CalendarDate }).IsUnique();
                });

                modelBuilder.Entity<Earnings>(entity =>
                {
                    entity.ToTable("Earnings");
                    entity.HasKey(e => e.EarningID);
                    entity.Property(e => e.EarningID).HasColumnType("uniqueidentifier").HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.EmployeeID).HasColumnType("uniqueidentifier").IsRequired();
                    entity.Property(e => e.PeriodID).HasColumnType("uniqueidentifier").IsRequired();
                    entity.Property(e => e.EarningTypeID).HasColumnType("uniqueidentifier").IsRequired();
                    entity.Property(e => e.Amount).HasColumnType("DECIMAL(18,2)").IsRequired().HasDefaultValue(0.00m);
                    entity.Property(e => e.StartDate).HasColumnType("date").IsRequired(false);
                    entity.Property(e => e.EndDate).HasColumnType("date").IsRequired(false);
                    entity.Property(e => e.Status).HasMaxLength(50).IsRequired().HasDefaultValue("Draft");
                    entity.Property(e => e.Remarks).HasColumnType("NVARCHAR(MAX)").IsRequired(false);
                    entity.Property(e => e.IsBasic).HasColumnType("bit").IsRequired().HasDefaultValue(false);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasOne(e => e.Employee)
                          .WithMany()
                          .HasForeignKey(e => e.EmployeeID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasOne(e => e.Period)
                          .WithMany()
                          .HasForeignKey(e => e.PeriodID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasOne(e => e.EarningType)
                          .WithMany()
                          .HasForeignKey(e => e.EarningTypeID)
                          .OnDelete(DeleteBehavior.Restrict);
                    entity.HasIndex(e => e.EarningID).IsUnique();
                });

                modelBuilder.Entity<EarningType>(entity =>
                {
                    entity.ToTable("EarningType");
                    entity.HasKey(e => e.EarningTypeID);
                    entity.Property(e => e.EarningTypeID).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.EarningTypeName).HasMaxLength(100).HasColumnType("NVARCHAR(100)").IsRequired();
                    entity.Property(e => e.IsTaxable).HasColumnType("bit").IsRequired().HasDefaultValue(false);
                    entity.Property(e => e.Description).HasColumnType("NVARCHAR(255)").IsRequired(false);
                    entity.Property(e => e.CalculationRule).HasColumnType("NVARCHAR(50)").IsRequired(false);
                    entity.Property(e => e.IsFixedAmount).HasColumnType("bit").IsRequired().HasDefaultValue(false);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime").IsRequired(false);
                    entity.HasIndex(e => e.EarningTypeID).IsUnique();
                    entity.HasIndex(e => e.EarningTypeName).IsUnique();
                });

                modelBuilder.Entity<DeductionType>(entity =>
                {
                    entity.ToTable("DeductionType");
                    entity.HasKey(e => e.DeductionTypeID);
                    entity.Property(e => e.DeductionTypeID).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.DeductionTypeName).HasMaxLength(100).IsRequired();
                    entity.Property(e => e.IsTaxable).IsRequired().HasDefaultValue(false);
                    entity.Property(e => e.Description).HasColumnType("NVARCHAR(255)").IsRequired(false);
                    entity.Property(e => e.CalculationRule).HasColumnType("NVARCHAR(255)").IsRequired(false);
                    entity.Property(e => e.IsFixedAmount).IsRequired().HasDefaultValue(false);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasIndex(e => e.DeductionTypeID).IsUnique();
                    entity.HasIndex(e => e.DeductionTypeName).IsUnique();
                });

                modelBuilder.Entity<Deduction>(entity =>
                {
                    entity.ToTable("Deductions");
                    entity.HasKey(e => e.DeductionID);
                    entity.Property(e => e.DeductionID).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.EmployeeID).IsRequired();
                    entity.Property(e => e.PeriodID).IsRequired();
                    entity.Property(e => e.DeductionTypeID).IsRequired();
                    entity.Property(e => e.Amount).HasColumnType("DECIMAL(18,2)").IsRequired().HasDefaultValue(0.00m);
                    entity.Property(e => e.StartDate).HasColumnType("date").IsRequired(false);
                    entity.Property(e => e.EndDate).HasColumnType("date").IsRequired(false);
                    entity.Property(e => e.Status).HasMaxLength(50).IsRequired().HasDefaultValue("Draft");
                    entity.Property(e => e.Remarks).HasColumnType("NVARCHAR(MAX)").IsRequired(false);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasOne(e => e.Employee)
                          .WithMany()
                          .HasForeignKey(e => e.EmployeeID)
                          .OnDelete(DeleteBehavior.Cascade)
                          .IsRequired();
                    entity.HasOne(e => e.Period)
                          .WithMany()
                          .HasForeignKey(e => e.PeriodID)
                          .OnDelete(DeleteBehavior.Cascade)
                          .IsRequired();
                    entity.HasOne(e => e.DeductionType)
                          .WithMany()
                          .HasForeignKey(e => e.DeductionTypeID)
                          .OnDelete(DeleteBehavior.Restrict)
                          .IsRequired();
                    entity.HasIndex(e => e.DeductionID).IsUnique();
                    entity.HasIndex(e => e.EmployeeID);
                    entity.HasIndex(e => e.PeriodID);
                    entity.HasIndex(e => e.DeductionTypeID);
                });

                modelBuilder.Entity<OvertimeRate>(entity =>
                {
                    entity.ToTable("OvertimeRate");
                    entity.HasKey(e => e.OvertimeRateID);
                    entity.Property(e => e.OvertimeRateID).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.DayType).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.StartTime).HasColumnType("time(7)").IsRequired();
                    entity.Property(e => e.EndTime).HasColumnType("time(7)").IsRequired();
                    entity.Property(e => e.Multiplier).HasColumnType("decimal(5,2)").IsRequired();
                    entity.Property(e => e.CreatedBy).IsRequired();
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime").IsRequired(false);
                    entity.HasOne(e => e.User)
                          .WithMany()
                          .HasForeignKey(e => e.CreatedBy)
                          .OnDelete(DeleteBehavior.Restrict);
                    entity.HasIndex(e => e.OvertimeRateID).IsUnique();
                    entity.HasIndex(e => new { e.DayType, e.StartTime, e.EndTime }).IsUnique();
                });

                modelBuilder.Entity<ArrangementType>(entity =>
                {
                    entity.ToTable("ArrangementType");
                    entity.HasKey(e => e.TypeID);
                    entity.Property(e => e.TypeID).ValueGeneratedOnAdd();
                    entity.Property(e => e.Description).HasMaxLength(100).IsRequired();
                    entity.HasIndex(e => e.TypeID).IsUnique();
                });

                modelBuilder.Entity<PensionPlan>(entity =>
                {
                    entity.ToTable("PensionPlan");
                    entity.HasKey(e => e.PlanID);
                    entity.Property(e => e.PlanID).ValueGeneratedOnAdd();
                    entity.Property(e => e.Description).HasMaxLength(100).IsRequired();
                    entity.HasIndex(e => e.PlanID).IsUnique();
                });

                modelBuilder.Entity<CostSharingType>(entity =>
                {
                    entity.ToTable("CostSharingType");
                    entity.HasKey(e => e.TypeID);
                    entity.Property(e => e.TypeID).ValueGeneratedOnAdd();
                    entity.Property(e => e.Description).HasMaxLength(100).IsRequired();
                    entity.HasIndex(e => e.TypeID).IsUnique();
                });

                modelBuilder.Entity<TaxStatus>(entity =>
                {
                    entity.ToTable("TaxStatus");
                    entity.HasKey(e => e.StatusID);
                    entity.Property(e => e.StatusID).ValueGeneratedOnAdd();
                    entity.Property(e => e.Description).HasMaxLength(100).IsRequired();
                    entity.HasIndex(e => e.StatusID).IsUnique();
                });

                modelBuilder.Entity<TaxRule>(entity =>
                {
                    entity.ToTable("TaxRules");
                    entity.HasKey(e => e.TaxRuleId);
                    entity.Property(e => e.TaxRuleId).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.Country).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.MinIncome).HasColumnType("decimal(18,2)").IsRequired();
                    entity.Property(e => e.MaxIncome).HasColumnType("decimal(18,2)").IsRequired();
                    entity.Property(e => e.Rate).HasColumnType("decimal(5,2)").IsRequired();
                    entity.Property(e => e.ActiveFrom).HasColumnType("date").IsRequired();
                    entity.Property(e => e.ActiveTo).HasColumnType("date").IsRequired(false);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasIndex(e => new { e.Country, e.MinIncome, e.MaxIncome, e.ActiveFrom }).IsUnique();
                });

                modelBuilder.Entity<TerminationReason>(entity =>
                {
                    entity.ToTable("TerminationReason");
                    entity.HasKey(e => e.ReasonID);
                    entity.Property(e => e.ReasonID).ValueGeneratedOnAdd();
                    entity.Property(e => e.Description).HasMaxLength(100).IsRequired();
                    entity.HasIndex(e => e.ReasonID).IsUnique();
                });

                modelBuilder.Entity<Attendance>(entity =>
                {
                    entity.ToTable("Attendance");
                    entity.HasKey(a => a.AttendanceID);
                    entity.Property(a => a.AttendanceID).HasDefaultValueSql("NEWID()");
                    entity.Property(a => a.EmployeeID).IsRequired();
                    entity.Property(a => a.PeriodID).IsRequired();
                    entity.Property(a => a.ShiftID).IsRequired(false);
                    entity.Property(a => a.InTime).HasColumnType("time(7)").IsRequired();
                    entity.Property(a => a.OutTime).HasColumnType("time(7)").IsRequired(false);
                    entity.Property(a => a.Status).IsRequired().HasDefaultValue(0).HasComment("0=Absent, 1=Present, 2=Late, 3=On Leave, 4=Half Day, 5=Early Leave");
                    entity.Property(a => a.WorkHours).HasColumnType("decimal(5,2)").IsRequired().HasDefaultValue(0);
                    entity.Property(a => a.LateMinutes).IsRequired().HasDefaultValue(0);
                    entity.Property(a => a.EarlyLeaveMinutes).IsRequired().HasDefaultValue(0);
                    entity.Property(a => a.OvertimeHours).HasColumnType("decimal(5,2)").IsRequired().HasDefaultValue(0);
                    entity.Property(a => a.Date).HasColumnType("date").IsRequired();
                    entity.Property(a => a.InLatitude).HasColumnType("decimal(10,8)").IsRequired(false);
                    entity.Property(a => a.InLongitude).HasColumnType("decimal(11,8)").IsRequired(false);
                    entity.Property(a => a.OutLatitude).HasColumnType("decimal(10,8)").IsRequired(false);
                    entity.Property(a => a.OutLongitude).HasColumnType("decimal(11,8)").IsRequired(false);
                    entity.Property(a => a.TimeInPhotoURL).HasColumnType("nvarchar(max)").IsRequired(false);
                    entity.Property(a => a.TimeOutPhotoURL).HasColumnType("nvarchar(max)").IsRequired(false);
                    entity.Property(a => a.Notes).HasColumnType("nvarchar(max)").IsRequired(false);
                    entity.Property(a => a.ApprovalStatus).IsRequired().HasDefaultValue(0).HasComment("0=Pending, 1=Approved, 2=Rejected");
                    entity.Property(a => a.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(a => a.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasOne(a => a.Employee)
                          .WithMany()
                          .HasForeignKey(a => a.EmployeeID)
                          .OnDelete(DeleteBehavior.Restrict);
                    entity.HasOne(a => a.Period)
                          .WithMany()
                          .HasForeignKey(a => a.PeriodID)
                          .OnDelete(DeleteBehavior.Restrict);
                    entity.HasOne(a => a.ShiftSchedule)
                          .WithMany()
                          .HasForeignKey(a => a.ShiftID)
                          .OnDelete(DeleteBehavior.SetNull);
                    entity.HasIndex(a => new { a.EmployeeID, a.Date }).IsUnique();
                });

                modelBuilder.Entity<Role>(entity =>
                {
                    entity.ToTable("Role");
                    entity.HasKey(e => e.RoleID);
                    entity.Property(e => e.RoleID).HasColumnType("uniqueidentifier").HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.Status).IsRequired();
                    entity.Property(e => e.CreatedDate).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedDate).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.RoleName).HasMaxLength(50).IsRequired();
                    entity.HasMany(r => r.Users)
                          .WithOne(u => u.Role)
                          .HasForeignKey(u => u.RoleID)
                          .IsRequired(false)
                          .OnDelete(DeleteBehavior.SetNull);
                    entity.HasIndex(e => e.RoleID).IsUnique();
                });

                modelBuilder.Entity<EmployeeSalaryMapping>(entity =>
                {
                    entity.ToTable("EmployeeSalaryMapping");
                    entity.HasKey(e => e.MappingID);
                    entity.Property(e => e.MappingID).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.EmployeeID).IsRequired();
                    entity.Property(e => e.EarningID).IsRequired(false);
                    entity.Property(e => e.DeductionID).IsRequired(false);
                    entity.Property(e => e.Amount).HasColumnType("DECIMAL(18,2)").HasDefaultValue(0);
                    entity.Property(e => e.StartDate).HasColumnType("datetime").IsRequired(false);
                    entity.Property(e => e.EndDate).HasColumnType("datetime").IsRequired(false);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETUTCDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETUTCDATE()");
                    entity.HasOne(e => e.Employee)
                          .WithMany()
                          .HasForeignKey(e => e.EmployeeID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasOne(e => e.Earning)
                          .WithMany()
                          .HasForeignKey(e => e.EarningID)
                          .OnDelete(DeleteBehavior.Restrict);
                    entity.HasOne(e => e.Deduction)
                          .WithMany()
                          .HasForeignKey(e => e.DeductionID)
                          .OnDelete(DeleteBehavior.Restrict);
                    entity.HasIndex(e => e.MappingID).IsUnique();
                    entity.ToTable(tb => tb.HasCheckConstraint("CHK_OneComponent", "[EarningID] IS NOT NULL OR [DeductionID] IS NOT NULL"));
                    entity.ToTable(tb => tb.HasCheckConstraint("CHK_ValidDates", "[StartDate] IS NULL OR [EndDate] IS NULL OR [StartDate] <= [EndDate]"));
                });

                modelBuilder.Entity<ShiftSchedule>(entity =>
                {
                    entity.ToTable("ShiftSchedule");
                    entity.HasKey(e => e.ShiftID);
                    entity.Property(e => e.ShiftID).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.EmployeeID).IsRequired();
                    entity.Property(e => e.ShiftType).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.StartTime).HasColumnType("time(7)").IsRequired(false);
                    entity.Property(e => e.EndTime).HasColumnType("time(7)").IsRequired(false);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasOne(e => e.Employee)
                          .WithMany()
                          .HasForeignKey(e => e.EmployeeID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasIndex(e => e.ShiftID).IsUnique();
                });

                modelBuilder.Entity<JobGrade>(entity =>
                {
                    entity.ToTable("JobGrade");
                    entity.HasKey(e => e.JobGradeID);
                    entity.Property(e => e.JobGradeID).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.EmployeeID).IsRequired();
                    entity.Property(e => e.Grade).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.SalaryScale).HasColumnType("decimal(18,2)").IsRequired();
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasOne(e => e.Employee)
                          .WithMany()
                          .HasForeignKey(e => e.EmployeeID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasIndex(e => e.JobGradeID).IsUnique();
                });

                modelBuilder.Entity<Contract>(entity =>
                {
                    entity.ToTable("Contract");
                    entity.HasKey(e => e.ContractID);
                    entity.Property(e => e.ContractID).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.EmployeeID).IsRequired();
                    entity.Property(e => e.ContractType).HasMaxLength(50).IsRequired();
                    entity.Property(e => e.ProbationPeriod).IsRequired(false);
                    entity.Property(e => e.StartDate).HasColumnType("datetime2(7)").IsRequired();
                    entity.Property(e => e.EndDate).HasColumnType("datetime2(7)").IsRequired(false);
                    entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)").IsRequired().HasDefaultValueSql("GETDATE()");
                    entity.HasOne(e => e.Employee)
                          .WithMany()
                          .HasForeignKey(e => e.EmployeeID)
                          .OnDelete(DeleteBehavior.Cascade);
                    entity.HasIndex(e => e.ContractID).IsUnique();
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContext] Error in OnModelCreating: {ex.Message}");
                throw new InvalidOperationException("Failed to apply model configurations.", ex);
            }
        }

        private void SeedLookupData(ModelBuilder modelBuilder)
        {
            try
            {
                Console.WriteLine("[PayrollDbContext] Seeding lookup data...");

                var eatNow = DateTime.UtcNow.AddHours(3); // Adjust to EAT (UTC+3)

                modelBuilder.Entity<TaxRule>().HasData(
                    new TaxRule { TaxRuleId = Guid.NewGuid(), Country = "Ethiopia", MinIncome = 0m, MaxIncome = 2000m, Rate = 0m, ActiveFrom = new DateTime(2025, 7, 1), CreatedAt = eatNow, UpdatedAt = eatNow },
                    new TaxRule { TaxRuleId = Guid.NewGuid(), Country = "Ethiopia", MinIncome = 2001m, MaxIncome = 4000m, Rate = 0.15m, ActiveFrom = new DateTime(2025, 7, 1), CreatedAt = eatNow, UpdatedAt = eatNow },
                    new TaxRule { TaxRuleId = Guid.NewGuid(), Country = "Ethiopia", MinIncome = 4001m, MaxIncome = 7000m, Rate = 0.20m, ActiveFrom = new DateTime(2025, 7, 1), CreatedAt = eatNow, UpdatedAt = eatNow },
                    new TaxRule { TaxRuleId = Guid.NewGuid(), Country = "Ethiopia", MinIncome = 7001m, MaxIncome = 10000m, Rate = 0.25m, ActiveFrom = new DateTime(2025, 7, 1), CreatedAt = eatNow, UpdatedAt = eatNow },
                    new TaxRule { TaxRuleId = Guid.NewGuid(), Country = "Ethiopia", MinIncome = 10001m, MaxIncome = 14000m, Rate = 0.30m, ActiveFrom = new DateTime(2025, 7, 1), CreatedAt = eatNow, UpdatedAt = eatNow },
                    new TaxRule { TaxRuleId = Guid.NewGuid(), Country = "Ethiopia", MinIncome = 14001m, MaxIncome = decimal.MaxValue, Rate = 0.35m, ActiveFrom = new DateTime(2025, 7, 1), CreatedAt = eatNow, UpdatedAt = eatNow }
                );

                modelBuilder.Entity<Role>().HasData(
                    new Role { RoleID = Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5"), RoleName = "Admin", Status = 1, CreatedDate = eatNow, UpdatedDate = eatNow },
                    new Role { RoleID = Guid.Parse("1E09BBAE-44EE-469F-BCF4-15B22BBD4F83"), RoleName = "Employee", Status = 1, CreatedDate = eatNow, UpdatedDate = eatNow },
                    new Role { RoleID = Guid.Parse("33333333-3333-3333-3333-333333333333"), RoleName = "Manager", Status = 1, CreatedDate = eatNow, UpdatedDate = eatNow }
                );

                modelBuilder.Entity<EarningType>().HasData(
                    new EarningType 
                    { 
                        EarningTypeID = Guid.NewGuid(), 
                        EarningTypeName = "Basic Salary", 
                        Description = "Base salary for the employee", 
                        IsTaxable = true, 
                        IsFixedAmount = true, 
                        CalculationRule = null, 
                        CreatedAt = eatNow, 
                        UpdatedAt = eatNow 
                    },
                    new EarningType 
                    { 
                        EarningTypeID = Guid.NewGuid(), 
                        EarningTypeName = "Overtime", 
                        Description = "Compensation for overtime hours", 
                        IsTaxable = true, 
                        IsFixedAmount = false, 
                        CalculationRule = "Based on hours worked", 
                        CreatedAt = eatNow, 
                        UpdatedAt = eatNow 
                    },
                    new EarningType 
                    { 
                        EarningTypeID = Guid.NewGuid(), 
                        EarningTypeName = "Bonus", 
                        Description = "Performance or holiday bonus", 
                        IsTaxable = true, 
                        IsFixedAmount = true, 
                        CalculationRule = null, 
                        CreatedAt = eatNow, 
                        UpdatedAt = eatNow 
                    },
                    new EarningType 
                    { 
                        EarningTypeID = Guid.NewGuid(), 
                        EarningTypeName = "Allowance", 
                        Description = "Additional allowances", 
                        IsTaxable = false, 
                        IsFixedAmount = false, 
                        CalculationRule = "Based on specific criteria", 
                        CreatedAt = eatNow, 
                        UpdatedAt = eatNow 
                    }
                );

                modelBuilder.Entity<DeductionType>().HasData(
                    new DeductionType { DeductionTypeID = Guid.NewGuid(), DeductionTypeName = "Income Tax", IsTaxable = true, Description = "Income tax deduction based on tax rules", CalculationRule = "Percentage", IsFixedAmount = false, CreatedAt = eatNow, UpdatedAt = eatNow },
                    new DeductionType { DeductionTypeID = Guid.NewGuid(), DeductionTypeName = "Pension Contribution", IsTaxable = false, Description = "Employee pension contribution", CalculationRule = "Percentage", IsFixedAmount = false, CreatedAt = eatNow, UpdatedAt = eatNow },
                    new DeductionType { DeductionTypeID = Guid.NewGuid(), DeductionTypeName = "Health Insurance", IsTaxable = false, Description = "Health insurance premium", CalculationRule = "Fixed", IsFixedAmount = true, CreatedAt = eatNow, UpdatedAt = eatNow },
                    new DeductionType { DeductionTypeID = Guid.NewGuid(), DeductionTypeName = "Loan Repayment", IsTaxable = false, Description = "Repayment of employee loans", CalculationRule = "Fixed", IsFixedAmount = true, CreatedAt = eatNow, UpdatedAt = eatNow }
                );

                modelBuilder.Entity<OvertimeRate>().HasData(
                    new OvertimeRate
                    {
                        OvertimeRateID = Guid.NewGuid(),
                        DayType = "Normal",
                        StartTime = new TimeSpan(6, 0, 0), // 6:00 AM
                        EndTime = new TimeSpan(22, 0, 0), // 10:00 PM
                        Multiplier = 1.50m,
                        CreatedBy = Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5"), // Admin UserID
                        CreatedAt = eatNow,
                        UpdatedAt = null
                    },
                    new OvertimeRate
                    {
                        OvertimeRateID = Guid.NewGuid(),
                        DayType = "Normal",
                        StartTime = new TimeSpan(22, 0, 0), // 10:00 PM
                        EndTime = new TimeSpan(6, 0, 0), // 6:00 AM
                        Multiplier = 1.75m,
                        CreatedBy = Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5"),
                        CreatedAt = eatNow,
                        UpdatedAt = null
                    },
                    new OvertimeRate
                    {
                        OvertimeRateID = Guid.NewGuid(),
                        DayType = "Rest",
                        StartTime = new TimeSpan(0, 0, 0), // 12:00 AM
                        EndTime = new TimeSpan(23, 59, 59), // 11:59:59 PM
                        Multiplier = 2.00m,
                        CreatedBy = Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5"),
                        CreatedAt = eatNow,
                        UpdatedAt = null
                    },
                    new OvertimeRate
                    {
                        OvertimeRateID = Guid.NewGuid(),
                        DayType = "Public Holiday",
                        StartTime = new TimeSpan(0, 0, 0), // 12:00 AM
                        EndTime = new TimeSpan(23, 59, 59), // 11:59:59 PM
                        Multiplier = 2.50m,
                        CreatedBy = Guid.Parse("3BBB0200-87A6-4CE7-BC99-C2D7055627F5"),
                        CreatedAt = eatNow,
                        UpdatedAt = null
                    }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContext] Error seeding data: {ex.Message}");
                throw new InvalidOperationException("Failed to seed lookup data.", ex);
            }
        }

        public async Task<WorkArrangement?> GetActiveWorkArrangementAsync(Guid employeeId, CancellationToken cancellationToken = default)
        {
            try
            {
                Console.WriteLine($"[PayrollDbContext] Retrieving active work arrangement for employee {employeeId}...");
                return await WorkArrangements
                    .Include(wa => wa.Employee)
                    .FirstOrDefaultAsync(wa => wa.EmployeeID == employeeId && wa.EndDate == null, cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContext] Error retrieving active work arrangement for employee {employeeId}: {ex.Message}");
                throw new InvalidOperationException("Failed to retrieve active work arrangement.", ex);
            }
        }

        public async Task<IEnumerable<WorkArrangement>> GetWorkArrangementHistoryAsync(Guid employeeId, CancellationToken cancellationToken = default)
        {
            try
            {
                Console.WriteLine($"[PayrollDbContext] Retrieving work arrangement history for employee {employeeId}...");
                return await WorkArrangements
                    .Include(wa => wa.Employee)
                    .Where(wa => wa.EmployeeID == employeeId)
                    .OrderByDescending(wa => wa.StartDate)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContext] Error retrieving work arrangement history for employee {employeeId}: {ex.Message}");
                throw new InvalidOperationException("Failed to retrieve work arrangement history.", ex);
            }
        }

        public async Task<IEnumerable<WorkArrangement>> GetActiveWorkArrangementsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                Console.WriteLine("[PayrollDbContext] Retrieving all active work arrangements...");
                return await WorkArrangements
                    .Include(wa => wa.Employee)
                    .Where(wa => wa.EndDate == null)
                    .OrderBy(wa => wa.Employee != null ? wa.Employee.FullName : string.Empty)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContext] Error retrieving active work arrangements: {ex.Message}");
                throw new InvalidOperationException("Failed to retrieve active work arrangements.", ex);
            }
        }

        public async Task<bool> HasActiveWorkArrangementAsync(Guid employeeId, CancellationToken cancellationToken = default)
        {
            try
            {
                Console.WriteLine($"[PayrollDbContext] Checking active work arrangement for employee {employeeId}...");
                return await WorkArrangements
                    .AnyAsync(wa => wa.EmployeeID == employeeId && wa.EndDate == null, cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PayrollDbContext] Error checking active work arrangement for employee {employeeId}: {ex.Message}");
                throw new InvalidOperationException("Failed to check active work arrangement.", ex);
            }
        }
    }
}