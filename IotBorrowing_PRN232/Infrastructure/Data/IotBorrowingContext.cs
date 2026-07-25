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
    public virtual DbSet<EquipmentType> EquipmentTypes { get; set; }
    public virtual DbSet<Class> Classes { get; set; }
    public virtual DbSet<Equipment> Equipment { get; set; }
    public virtual DbSet<Penalty> Penalties { get; set; }
    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Data Source=8-NGUYENHUUHUNG\\HUNG;Initial Catalog=IotBorrowing_PRN232;Integrated Security=True;Trust Server Certificate=True");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ==========================================
        // 1. ĐỊNH NGHĨA QUAN HỆ & THUỘC TÍNH CHI TIẾT (SCHEMA MAPPING)
        // ==========================================

        // 1.1 Bảng Users
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC075AD88C0D");

            entity.HasIndex(e => e.CodeIdentify, "UQ__Users__8CD63A34C987B84C").IsUnique();
            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534CA0DABC8").IsUnique();

            entity.Property(e => e.CodeIdentify).HasMaxLength(50).IsUnicode(false);
            entity.Property(e => e.Email).HasMaxLength(100).IsUnicode(false);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255).IsUnicode(false);
            entity.Property(e => e.Role).HasMaxLength(20).IsUnicode(false);
            entity.Property(e => e.Status).HasMaxLength(20).IsUnicode(false);

            entity.HasMany(d => d.ClassesNavigation).WithMany(p => p.Students)
                .UsingEntity<Dictionary<string, object>>(
                    "StudentClass",
                    r => r.HasOne<Class>().WithMany()
                        .HasForeignKey("ClassId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_StudentClasses_Classes"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("StudentId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_StudentClasses_Students"),
                    j =>
                    {
                        j.HasKey("StudentId", "ClassId").HasName("PK__StudentC__2E74B9E5E5236DF4");
                        j.ToTable("StudentClasses");
                    });
        });

        // 1.2 Bảng Classes
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Classes__3214EC07C71D3F5C");

            entity.HasIndex(e => e.ClassCode, "UQ__Classes__2ECD4A555F7AC96D").IsUnique();

            entity.Property(e => e.ClassCode).HasMaxLength(50).IsUnicode(false);
            entity.Property(e => e.ClassName).HasMaxLength(150);

            entity.HasOne(d => d.Teacher).WithMany(p => p.Classes)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Classes_Teachers");
        });

        // 1.3 Bảng Categories
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC0739B2A5CB");

            entity.Property(e => e.Code).HasMaxLength(20).IsUnicode(false);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Image).HasMaxLength(500).IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        // 1.4 Bảng EquipmentType (Bảng Mới - Cấp 2)
        modelBuilder.Entity<EquipmentType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_EquipmentTypes");

            entity.Property(e => e.Code).HasMaxLength(20).IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Description);
            entity.Property(e => e.Image);
            entity.Property(e => e.Specification);

            entity.HasOne(d => d.Category).WithMany(p => p.EquipmentTypes)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EquipmentTypes_Categories");
        });

        // 1.5 Bảng Equipment (Thiết bị vật lý dán nhãn - Cấp 3)
        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Equipmen__3214EC07D7055F89");

            entity.HasIndex(e => e.AssetCode, "UQ__Equipmen__2DDE5240A249C53C").IsUnique();

            entity.Property(e => e.AssetCode).HasMaxLength(50).IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Status).HasMaxLength(20).IsUnicode(false);

            entity.HasOne(d => d.EquipmentType).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.EquipmentTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Equipment_EquipmentTypes");
        });

        // 1.6 Bảng BorrowRequests
        modelBuilder.Entity<BorrowRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BorrowRe__3214EC07ADF91EAD");

            entity.Property(e => e.ActualReturnDate).HasColumnType("datetime");
            entity.Property(e => e.PlanReturnDate).HasColumnType("datetime");
            entity.Property(e => e.RequestDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(20).IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.BorrowRequestUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BorrowRequests_Users");

            entity.HasOne(d => d.Class).WithMany(p => p.BorrowRequests)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_BorrowRequests_Classes");

            entity.HasOne(d => d.ApprovedBy).WithMany(p => p.BorrowRequestApprovedBies)
                .HasForeignKey(d => d.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BorrowRequests_Staff");

            entity.HasOne(d => d.ResponsibleStudent).WithMany(p => p.BorrowRequestResponsibleStudents)
                .HasForeignKey(d => d.ResponsibleStudentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_BorrowRequests_ResponsibleStudent");
        });

        // 1.7 Bảng BorrowRequestDetail
        modelBuilder.Entity<BorrowRequestDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BorrowRe__3214EC074BD00303");

            entity.ToTable("BorrowRequestDetail");

            entity.Property(e => e.InitialCondition).HasMaxLength(255);
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.ReturnCondition).HasMaxLength(255);

            entity.HasOne(d => d.BorrowRequest).WithMany(p => p.BorrowRequestDetails)
                .HasForeignKey(d => d.BorrowRequestId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Detail_Requests");

            entity.HasOne(d => d.Equipment).WithMany(p => p.BorrowRequestDetails)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Detail_Equipment");
        });

        // 1.8 Bảng Penalties
        modelBuilder.Entity<Penalty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Penaltie__3214EC072E0F6945");

            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.PenaltyReason).HasMaxLength(255);
            entity.Property(e => e.StartDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(20).IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.Penalties)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Penalties_Users");

            entity.HasOne(d => d.BorrowRequest).WithMany(p => p.Penalties)
                .HasForeignKey(d => d.BorrowRequestId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Penalties_Requests");
        });

        // ==========================================
        // 2. SEED DATA SECTION
        // ==========================================

        string passwordDefault = "123456";
        string defaultHash = BCrypt.Net.BCrypt.HashPassword(passwordDefault);

        // 2.1 Seed 4 Categories (Danh mục Cấp 1)
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Code = "MCU", Name = "Microcontrollers & Development Boards", Description = "Mạch vi điều khiển và mạch phát triển trung tâm", Image = "https://placehold.co/600x400/png?text=Microcontrollers" },
            new Category { Id = 2, Code = "SS", Name = "Sensors Module", Description = "Các module cảm biến đo đạc thông số môi trường vật lý", Image = "https://placehold.co/600x400/png?text=Sensors" },
            new Category { Id = 3, Code = "ACT", Name = "Actuators & Displays", Description = "Động cơ, rơ-le và các loại màn hình hiển thị thông tin", Image = "https://placehold.co/600x400/png?text=Actuators+and+Displays" },
            new Category { Id = 4, Code = "PWR", Name = "Power & Communication Modules", Description = "Module nguồn, mạch sạc và module truyền thông kết nối internet", Image = "https://placehold.co/600x400/png?text=Power+and+Comms" }
        );

        // 2.2 Seed 15 EquipmentTypes (Loại/Mẫu sản phẩm Cấp 2)
        modelBuilder.Entity<EquipmentType>().HasData(
            // Category 1 (MCU)
            new EquipmentType { Id = 1, CategoryId = 1, Code = "ARD", Name = "Arduino Uno R3 Kit", Description = "Mạch vi điều khiển trung tâm lập trình C/C++ chuẩn IoT", Image = "https://placehold.co/600x400/png?text=Arduino+Uno+R3", Specification = "ATmega328P, Operating Voltage 5V, Input 7-12V, 14 Digital I/O Pins, 6 Analog Inputs, Clock 16MHz" },
            new EquipmentType { Id = 2, CategoryId = 1, Code = "ESP8266", Name = "NodeMCU ESP8266 Wi-Fi v3", Description = "Mạch vi điều khiển tích hợp Wi-Fi 2.4GHz giá rẻ", Image = "https://placehold.co/600x400/png?text=NodeMCU+ESP8266", Specification = "ESP-12E Module, Tensilica 32-bit LX106, 80MHz, Wi-Fi 802.11 b/g/n, Flash 4MB" },
            new EquipmentType { Id = 3, CategoryId = 1, Code = "ESP32", Name = "ESP32 WROOM Board", Description = "Mạch giao tiếp mạnh mẽ tích hợp cả Wi-Fi và Bluetooth Dual Core", Image = "https://placehold.co/600x400/png?text=ESP32+WROOM", Specification = "Dual-core Xtensa 32-bit LX6, 240MHz, Wi-Fi & Bluetooth v4.2 BR/EDR and BLE, SRAM 520KB" },
            new EquipmentType { Id = 4, CategoryId = 1, Code = "RASP", Name = "Raspberry Pi 4 Model B (4GB)", Description = "Máy tính nhúng mini tốc độ cao chạy hệ điều hành Linux", Image = "https://placehold.co/600x400/png?text=Raspberry+Pi+4", Specification = "Broadcom BCM2711, Quad core Cortex-A72 1.5GHz, 4GB LPDDR4, Dual micro-HDMI 4K" },

            // Category 2 (SS - Sensor)
            new EquipmentType { Id = 5, CategoryId = 2, Code = "NN", Name = "DHT11 Temp & Humidity Sensor", Description = "Cảm biến đo nhiệt độ và độ ẩm không khí cơ bản", Image = "https://placehold.co/600x400/png?text=DHT11+Sensor", Specification = "Humidity 20-90% (5% accuracy), Temp 0-50C (2C accuracy), Sampling 1Hz" },
            new EquipmentType { Id = 6, CategoryId = 2, Code = "NN2", Name = "DHT22 High Precision Sensor", Description = "Cảm biến nhiệt độ độ ẩm chính xác cao", Image = "https://placehold.co/600x400/png?text=DHT22+Sensor", Specification = "Humidity 0-100% (2-5% accuracy), Temp -40 to 80C (0.5C accuracy)" },
            new EquipmentType { Id = 7, CategoryId = 2, Code = "SR", Name = "HC-SR04 Ultrasonic Sensor", Description = "Cảm biến sóng siêu âm đo khoảng cách không tiếp xúc", Image = "https://placehold.co/600x400/png?text=HC-SR04+Ultrasonic", Specification = "Power Supply 5V DC, Ranging Distance 2cm-400cm, Resolution 0.3cm, Measuring Angle 15 degree" },
            new EquipmentType { Id = 8, CategoryId = 2, Code = "PIR", Name = "HC-SR501 Motion PIR Sensor", Description = "Cảm biến hồng ngoại phát hiện chuyển động con người", Image = "https://placehold.co/600x400/png?text=PIR+Motion+Sensor", Specification = "Operating Voltage 4.5V-20V, Sensing Angle <110 degree, Distance 3-7 meters" },

            // Category 3 (ACT - Actuators & Displays)
            new EquipmentType { Id = 9, CategoryId = 3, Code = "SG90", Name = "Servo Motor SG90 micro 9g", Description = "Động cơ Servo loại nhỏ góc quay 180 độ", Image = "https://placehold.co/600x400/png?text=SG90+Servo", Specification = "Operating Speed 0.12sec/60degree, Stall Torque 1.8kg/cm, Voltage 4.8V" },
            new EquipmentType { Id = 10, CategoryId = 3, Code = "MG996", Name = "Servo Motor MG996R Metal Gear", Description = "Động cơ Servo bánh răng kim loại lực kéo lớn", Image = "https://placehold.co/600x400/png?text=MG996R+Servo", Specification = "Stall Torque 10kg/cm, Operating Voltage 4.8V-7.2V, Metal Gear" },
            new EquipmentType { Id = 11, CategoryId = 3, Code = "LCD1602", Name = "LCD 1602 Display with I2C", Description = "Màn hình LCD 16x2 tích hợp mạch giao tiếp I2C tiện lợi", Image = "https://placehold.co/600x400/png?text=LCD1602+I2C", Specification = "16 characters x 2 lines, HD44780, I2C Address 0x27 or 0x3F, 5V DC" },
            new EquipmentType { Id = 12, CategoryId = 3, Code = "OLED", Name = "0.96 inch I2C OLED Display", Description = "Màn hình hiển thị OLED 0.96 inch độ phân giải cao", Image = "https://placehold.co/600x400/png?text=OLED+Display", Specification = "Resolution 128x64, Controller SSD1306, I2C Interface, 3.3V-5V" },

            // Category 4 (PWR - Power & Comms)
            new EquipmentType { Id = 13, CategoryId = 4, Code = "HC05", Name = "HC-05 Bluetooth Module", Description = "Module truyền thông không dây Bluetooth chuẩn RS232 Serial", Image = "https://placehold.co/600x400/png?text=HC-05+Bluetooth", Specification = "Bluetooth Protocol v2.0+EDR, Frequency 2.4GHz ISM, Power 3.3V-5V" },
            new EquipmentType { Id = 14, CategoryId = 4, Code = "MB102", Name = "MB102 Breadboard Power Supply", Description = "Module nguồn cắm Breadboard ngõ ra 3.3V và 5V", Image = "https://placehold.co/600x400/png?text=MB102+Power", Specification = "Input 6.5V-12V DC, Output 3.3V / 5V, Max Current 700mA" },
            new EquipmentType { Id = 15, CategoryId = 4, Code = "LM2596", Name = "LM2596 DC-DC Buck Converter", Description = "Module hạ áp DC-DC điều chỉnh điện áp ngõ ra linh hoạt", Image = "https://placehold.co/600x400/png?text=LM2596+Buck", Specification = "Input 4V-35V, Output 1.23V-30V, Output Current 3A max, Efficiency 92%" }
        );

        // 2.3 Seed Equipments (Gọn nhẹ: 5 món cho mỗi EquipmentType = 75 thiết bị tổng cộng)
        var typeCodeMappings = new Dictionary<int, (string catCode, string typeCode, string name)>
        {
            { 1, ("MCU", "ARD", "Arduino Uno R3 Kit") },
            { 2, ("MCU", "ESP8266", "NodeMCU ESP8266 Wi-Fi v3") },
            { 3, ("MCU", "ESP32", "ESP32 WROOM Board") },
            { 4, ("MCU", "RASP", "Raspberry Pi 4 Model B (4GB)") },
            { 5, ("SS", "NN", "DHT11 Temp & Humidity Sensor") },
            { 6, ("SS", "NN2", "DHT22 High Precision Sensor") },
            { 7, ("SS", "SR", "HC-SR04 Ultrasonic Sensor") },
            { 8, ("SS", "PIR", "HC-SR501 Motion PIR Sensor") },
            { 9, ("ACT", "SG90", "Servo Motor SG90 micro 9g") },
            { 10, ("ACT", "MG996", "Servo Motor MG996R Metal Gear") },
            { 11, ("ACT", "LCD1602", "LCD 1602 Display with I2C") },
            { 12, ("ACT", "OLED", "0.96 inch I2C OLED Display") },
            { 13, ("PWR", "HC05", "HC-05 Bluetooth Module") },
            { 14, ("PWR", "MB102", "MB102 Breadboard Power Supply") },
            { 15, ("PWR", "LM2596", "LM2596 DC-DC Buck Converter") }
        };

        var equipments = new List<Equipment>();
        int equipmentIdCounter = 1;

        foreach (var kvp in typeCodeMappings)
        {
            int typeId = kvp.Key;
            string catCode = kvp.Value.catCode;
            string typeCode = kvp.Value.typeCode;
            string typeName = kvp.Value.name;

            for (int i = 1; i <= 5; i++)
            {
                string status = (i == 1) ? "Maintenance" : ((i == 2) ? "Borrowed" : "Available");
                string numStr = i.ToString("D3");

                equipments.Add(new Equipment
                {
                    Id = equipmentIdCounter++,
                    AssetCode = $"{catCode}-{typeCode}-{numStr}",
                    Name = $"{typeName} #{numStr}",
                    Status = status,
                    EquipmentTypeId = typeId
                });
            }
        }
        modelBuilder.Entity<Equipment>().HasData(equipments);

        // 2.4 Seed Core Accounts
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, FullName = "System Administrator", Email = "admin@iotborrow.com", PasswordHash = defaultHash, Role = "Admin", CodeIdentify = "ADM001", Status = "Active" },
            new User { Id = 2, FullName = "Inventory Staff", Email = "staff@iotborrow.com", PasswordHash = defaultHash, Role = "Staff", CodeIdentify = "STF001", Status = "Active" },
            new User { Id = 3, FullName = "Dr. Nguyen Van Giao", Email = "giaonv@fpt.edu.vn", PasswordHash = defaultHash, Role = "Teacher", CodeIdentify = "TCH001", Status = "Active" },
            new User { Id = 4, FullName = "Mrs. Tran Thi Huong", Email = "huongtt@fpt.edu.vn", PasswordHash = defaultHash, Role = "Teacher", CodeIdentify = "TCH002", Status = "Active" }
        );

        // 2.5 Seed Classes
        modelBuilder.Entity<Class>().HasData(
            new Class { Id = 1, ClassName = "Lớp kỹ thuật phần mềm SE1801", ClassCode = "SE1801", TeacherId = 3 },
            new Class { Id = 2, ClassName = "Lớp kỹ thuật phần mềm SE1802", ClassCode = "SE1802", TeacherId = 4 }
        );

        // 2.6 Seed Students
        var students = new List<User>();
        int studentIdx = 1;
        for (int i = 1; i <= 12; i++)
        {
            students.Add(new User { Id = 4 + i, FullName = $"Student SE One {i}", Email = $"student{studentIdx}@fpt.edu.vn", PasswordHash = defaultHash, Role = "User", CodeIdentify = $"HE180{studentIdx:D3}", Status = "Active" });
            studentIdx++;
        }
        for (int i = 1; i <= 12; i++)
        {
            students.Add(new User { Id = 16 + i, FullName = $"Student SE Two {i}", Email = $"student{studentIdx}@fpt.edu.vn", PasswordHash = defaultHash, Role = "User", CodeIdentify = $"HE180{studentIdx:D3}", Status = "Active" });
            studentIdx++;
        }
        modelBuilder.Entity<User>().HasData(students);

        // 2.7 Seed StudentClasses
        var studentClassRelations = new List<object>();
        for (int id = 5; id <= 16; id++) studentClassRelations.Add(new { StudentId = id, ClassId = 1 });
        for (int id = 17; id <= 28; id++) studentClassRelations.Add(new { StudentId = id, ClassId = 2 });

        modelBuilder.Entity("StudentClass").HasData(studentClassRelations);

        // 2.8 Seed BorrowRequests với đầy đủ các trạng thái (Overdue, Pending, Approved, Completed, Rejected)
        modelBuilder.Entity<BorrowRequest>().HasData(
            new BorrowRequest { Id = 1, UserId = 5, ClassId = 1, ApprovedById = 2, RequestDate = new DateTime(2026, 7, 10), PlanReturnDate = new DateTime(2026, 7, 18), Status = "Overdue" },
            new BorrowRequest { Id = 2, UserId = 6, ClassId = 1, ApprovedById = 2, RequestDate = new DateTime(2026, 7, 12), PlanReturnDate = new DateTime(2026, 7, 20), Status = "Overdue" },
            new BorrowRequest { Id = 3, UserId = 7, ClassId = 1, ApprovedById = 2, RequestDate = new DateTime(2026, 7, 22), PlanReturnDate = new DateTime(2026, 7, 29), Status = "Approved" },
            new BorrowRequest { Id = 4, UserId = 8, ClassId = 1, ApprovedById = null, RequestDate = new DateTime(2026, 7, 24), PlanReturnDate = new DateTime(2026, 7, 31), Status = "Pending" },
            new BorrowRequest { Id = 5, UserId = 9, ClassId = 1, ApprovedById = 2, RequestDate = new DateTime(2026, 7, 1), PlanReturnDate = new DateTime(2026, 7, 8), ActualReturnDate = new DateTime(2026, 7, 7), Status = "Completed" },
            new BorrowRequest { Id = 6, UserId = 10, ClassId = 1, ApprovedById = 2, RequestDate = new DateTime(2026, 7, 5), PlanReturnDate = new DateTime(2026, 7, 12), Status = "Rejected" },
            new BorrowRequest { Id = 7, UserId = 11, ClassId = 1, ApprovedById = 2, RequestDate = new DateTime(2026, 7, 8), PlanReturnDate = new DateTime(2026, 7, 15), Status = "Overdue" },
            new BorrowRequest { Id = 8, UserId = 12, ClassId = 1, ApprovedById = 2, RequestDate = new DateTime(2026, 7, 11), PlanReturnDate = new DateTime(2026, 7, 19), Status = "Overdue" },
            new BorrowRequest { Id = 9, UserId = 17, ClassId = 2, ApprovedById = 2, RequestDate = new DateTime(2026, 7, 13), PlanReturnDate = new DateTime(2026, 7, 21), Status = "Overdue" }
        );

        // 2.9 Seed BorrowRequestDetail liên kết thiết bị với đơn mượn
        modelBuilder.Entity<BorrowRequestDetail>().HasData(
            new BorrowRequestDetail { Id = 1, BorrowRequestId = 1, EquipmentId = 2, InitialCondition = "Tốt", Note = "Dùng thực hành IoT" },
            new BorrowRequestDetail { Id = 2, BorrowRequestId = 1, EquipmentId = 22, InitialCondition = "Tốt", Note = "Đo nhiệt độ độ ẩm" },
            new BorrowRequestDetail { Id = 3, BorrowRequestId = 2, EquipmentId = 7, InitialCondition = "Tốt", Note = "Làm đồ án môn học" },
            new BorrowRequestDetail { Id = 4, BorrowRequestId = 2, EquipmentId = 32, InitialCondition = "Tốt", Note = "Đo khoảng cách siêu âm" },
            new BorrowRequestDetail { Id = 5, BorrowRequestId = 3, EquipmentId = 12, InitialCondition = "Mới", Note = "Thực hành Wi-Fi Bluetooth" },
            new BorrowRequestDetail { Id = 6, BorrowRequestId = 4, EquipmentId = 17, InitialCondition = "Mới", Note = "Đăng ký mượn mới" },
            new BorrowRequestDetail { Id = 7, BorrowRequestId = 5, EquipmentId = 3, InitialCondition = "Tốt", ReturnCondition = "Bình thường", Note = "Đã hoàn thành mượn trả" },
            new BorrowRequestDetail { Id = 8, BorrowRequestId = 7, EquipmentId = 14, InitialCondition = "Tốt", Note = "Dùng thực hành ESP32" },
            new BorrowRequestDetail { Id = 9, BorrowRequestId = 8, EquipmentId = 27, InitialCondition = "Tốt", Note = "Đo quang trở LDR" },
            new BorrowRequestDetail { Id = 10, BorrowRequestId = 9, EquipmentId = 42, InitialCondition = "Tốt", Note = "Điều khiển động cơ Servo SG90" }
        );

        // 2.10 Seed Penalties (Để trống các đơn quá hạn để người dùng có thể tự do bấm Đánh Phạt thử nghiệm)
        modelBuilder.Entity<Penalty>().HasData(
            new Penalty { Id = 1, UserId = 17, BorrowRequestId = 5, StartDate = new DateTime(2026, 6, 1), EndDate = new DateTime(2026, 6, 15), PenaltyReason = "Làm rơi hỏng thiết bị khi thực hành", Status = "Resolved" }
        );
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}