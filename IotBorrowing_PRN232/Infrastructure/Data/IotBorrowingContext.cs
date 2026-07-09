using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class IotBorrowingContext : DbContext
{
    public IotBorrowingContext()
    {
    }

    public IotBorrowingContext(DbContextOptions<IotBorrowingContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BorrowRequest> BorrowRequests { get; set; }

    public virtual DbSet<BorrowRequestDetail> BorrowRequestDetails { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=8-NGUYENHUUHUNG\\HUNG;Initial Catalog=IotBorrowing_PRN232;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BorrowRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BorrowRe__3214EC07E46D1E59");

            entity.Property(e => e.ActualReturnDate).HasColumnType("datetime");
            entity.Property(e => e.PlanReturnDate).HasColumnType("datetime");
            entity.Property(e => e.RequestDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.ApprovedBy).WithMany(p => p.BorrowRequestApprovedBies)
                .HasForeignKey(d => d.ApprovedById)
                .HasConstraintName("FK_BorrowRequests_Staff");

            entity.HasOne(d => d.User).WithMany(p => p.BorrowRequestUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BorrowRequests_Users");
        });

        modelBuilder.Entity<BorrowRequestDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BorrowRe__3214EC0737A50CF9");

            entity.ToTable("BorrowRequestDetail");

            entity.Property(e => e.InitialCondition).HasMaxLength(255);
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.ReturnCondition).HasMaxLength(255);

            entity.HasOne(d => d.BorrowRequest).WithMany(p => p.BorrowRequestDetails)
                .HasForeignKey(d => d.BorrowRequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detail_Requests");

            entity.HasOne(d => d.Equipment).WithMany(p => p.BorrowRequestDetails)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detail_Equipment");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC07DE4FB58E");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Image)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Equipmen__3214EC07E874FEE4");

            entity.HasIndex(e => e.AssetCode, "UQ__Equipmen__2DDE5240D890FAFD").IsUnique();

            entity.Property(e => e.AssetCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Category).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Equipment_Categories");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC0734C74540");

            entity.HasIndex(e => e.CodeIdentify, "UQ__Users__8CD63A3476322642").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Users__A9D1053493F30004").IsUnique();

            entity.Property(e => e.CodeIdentify)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
