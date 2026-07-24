using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IotBorrowing_PRN232.Migrations
{
    /// <inheritdoc />
    public partial class Init3TierFull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Image = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Categori__3214EC0739B2A5CB", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    Role = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    CodeIdentify = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Users__3214EC075AD88C0D", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EquipmentTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Specification = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquipmentTypes_Categories",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Classes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    ClassName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TeacherId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Classes__3214EC07C71D3F5C", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Classes_Teachers",
                        column: x => x.TeacherId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Equipment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    EquipmentTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Equipmen__3214EC07D7055F89", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Equipment_EquipmentTypes",
                        column: x => x.EquipmentTypeId,
                        principalTable: "EquipmentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BorrowRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: true),
                    RequestDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    PlanReturnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ActualReturnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Status = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    ApprovedById = table.Column<int>(type: "int", nullable: true),
                    ResponsibleStudentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__BorrowRe__3214EC07ADF91EAD", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BorrowRequests_Classes",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_BorrowRequests_ResponsibleStudent",
                        column: x => x.ResponsibleStudentId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BorrowRequests_Staff",
                        column: x => x.ApprovedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BorrowRequests_Users",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentClasses",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__StudentC__2E74B9E5E5236DF4", x => new { x.StudentId, x.ClassId });
                    table.ForeignKey(
                        name: "FK_StudentClasses_Classes",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentClasses_Students",
                        column: x => x.StudentId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BorrowRequestDetail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BorrowRequestId = table.Column<int>(type: "int", nullable: false),
                    EquipmentId = table.Column<int>(type: "int", nullable: false),
                    InitialCondition = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ReturnCondition = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__BorrowRe__3214EC074BD00303", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Detail_Equipment",
                        column: x => x.EquipmentId,
                        principalTable: "Equipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Detail_Requests",
                        column: x => x.BorrowRequestId,
                        principalTable: "BorrowRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Penalties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    BorrowRequestId = table.Column<int>(type: "int", nullable: false),
                    PenaltyReason = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Penaltie__3214EC072E0F6945", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Penalties_Requests",
                        column: x => x.BorrowRequestId,
                        principalTable: "BorrowRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Penalties_Users",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Code", "Description", "Image", "Name" },
                values: new object[,]
                {
                    { 1, "MCU", "Mạch vi điều khiển và mạch phát triển trung tâm", "https://placehold.co/600x400/png?text=Microcontrollers", "Microcontrollers & Development Boards" },
                    { 2, "SS", "Các module cảm biến đo đạc thông số môi trường vật lý", "https://placehold.co/600x400/png?text=Sensors", "Sensors Module" },
                    { 3, "ACT", "Động cơ, rơ-le và các loại màn hình hiển thị thông tin", "https://placehold.co/600x400/png?text=Actuators+and+Displays", "Actuators & Displays" },
                    { 4, "PWR", "Module nguồn, mạch sạc và module truyền thông kết nối internet", "https://placehold.co/600x400/png?text=Power+and+Comms", "Power & Communication Modules" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CodeIdentify", "Email", "FullName", "PasswordHash", "Role", "Status" },
                values: new object[,]
                {
                    { 1, "ADM001", "admin@iotborrow.com", "System Administrator", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "Admin", "Active" },
                    { 2, "STF001", "staff@iotborrow.com", "Inventory Staff", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "Staff", "Active" },
                    { 3, "TCH001", "giaonv@fpt.edu.vn", "Dr. Nguyen Van Giao", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "Teacher", "Active" },
                    { 4, "TCH002", "huongtt@fpt.edu.vn", "Mrs. Tran Thi Huong", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "Teacher", "Active" },
                    { 5, "HE180001", "student1@fpt.edu.vn", "Student SE One 1", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 6, "HE180002", "student2@fpt.edu.vn", "Student SE One 2", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 7, "HE180003", "student3@fpt.edu.vn", "Student SE One 3", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 8, "HE180004", "student4@fpt.edu.vn", "Student SE One 4", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 9, "HE180005", "student5@fpt.edu.vn", "Student SE One 5", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 10, "HE180006", "student6@fpt.edu.vn", "Student SE One 6", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 11, "HE180007", "student7@fpt.edu.vn", "Student SE One 7", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 12, "HE180008", "student8@fpt.edu.vn", "Student SE One 8", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 13, "HE180009", "student9@fpt.edu.vn", "Student SE One 9", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 14, "HE180010", "student10@fpt.edu.vn", "Student SE One 10", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 15, "HE180011", "student11@fpt.edu.vn", "Student SE One 11", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 16, "HE180012", "student12@fpt.edu.vn", "Student SE One 12", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 17, "HE180013", "student13@fpt.edu.vn", "Student SE Two 1", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 18, "HE180014", "student14@fpt.edu.vn", "Student SE Two 2", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 19, "HE180015", "student15@fpt.edu.vn", "Student SE Two 3", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 20, "HE180016", "student16@fpt.edu.vn", "Student SE Two 4", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 21, "HE180017", "student17@fpt.edu.vn", "Student SE Two 5", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 22, "HE180018", "student18@fpt.edu.vn", "Student SE Two 6", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 23, "HE180019", "student19@fpt.edu.vn", "Student SE Two 7", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 24, "HE180020", "student20@fpt.edu.vn", "Student SE Two 8", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 25, "HE180021", "student21@fpt.edu.vn", "Student SE Two 9", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 26, "HE180022", "student22@fpt.edu.vn", "Student SE Two 10", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 27, "HE180023", "student23@fpt.edu.vn", "Student SE Two 11", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" },
                    { 28, "HE180024", "student24@fpt.edu.vn", "Student SE Two 12", "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm", "User", "Active" }
                });

            migrationBuilder.InsertData(
                table: "Classes",
                columns: new[] { "Id", "ClassCode", "ClassName", "TeacherId" },
                values: new object[,]
                {
                    { 1, "SE1801", "Lớp kỹ thuật phần mềm SE1801", 3 },
                    { 2, "SE1802", "Lớp kỹ thuật phần mềm SE1802", 4 }
                });

            migrationBuilder.InsertData(
                table: "EquipmentTypes",
                columns: new[] { "Id", "CategoryId", "Code", "Description", "Image", "Name", "Specification" },
                values: new object[,]
                {
                    { 1, 1, "ARD", "Mạch vi điều khiển trung tâm lập trình C/C++ chuẩn IoT", "https://placehold.co/600x400/png?text=Arduino+Uno+R3", "Arduino Uno R3 Kit", "ATmega328P, Operating Voltage 5V, Input 7-12V, 14 Digital I/O Pins, 6 Analog Inputs, Clock 16MHz" },
                    { 2, 1, "ESP8266", "Mạch vi điều khiển tích hợp Wi-Fi 2.4GHz giá rẻ", "https://placehold.co/600x400/png?text=NodeMCU+ESP8266", "NodeMCU ESP8266 Wi-Fi v3", "ESP-12E Module, Tensilica 32-bit LX106, 80MHz, Wi-Fi 802.11 b/g/n, Flash 4MB" },
                    { 3, 1, "ESP32", "Mạch giao tiếp mạnh mẽ tích hợp cả Wi-Fi và Bluetooth Dual Core", "https://placehold.co/600x400/png?text=ESP32+WROOM", "ESP32 WROOM Board", "Dual-core Xtensa 32-bit LX6, 240MHz, Wi-Fi & Bluetooth v4.2 BR/EDR and BLE, SRAM 520KB" },
                    { 4, 1, "RASP", "Máy tính nhúng mini tốc độ cao chạy hệ điều hành Linux", "https://placehold.co/600x400/png?text=Raspberry+Pi+4", "Raspberry Pi 4 Model B (4GB)", "Broadcom BCM2711, Quad core Cortex-A72 1.5GHz, 4GB LPDDR4, Dual micro-HDMI 4K" },
                    { 5, 2, "NN", "Cảm biến đo nhiệt độ và độ ẩm không khí cơ bản", "https://placehold.co/600x400/png?text=DHT11+Sensor", "DHT11 Temp & Humidity Sensor", "Humidity 20-90% (5% accuracy), Temp 0-50C (2C accuracy), Sampling 1Hz" },
                    { 6, 2, "NN2", "Cảm biến nhiệt độ độ ẩm chính xác cao", "https://placehold.co/600x400/png?text=DHT22+Sensor", "DHT22 High Precision Sensor", "Humidity 0-100% (2-5% accuracy), Temp -40 to 80C (0.5C accuracy)" },
                    { 7, 2, "SR", "Cảm biến sóng siêu âm đo khoảng cách không tiếp xúc", "https://placehold.co/600x400/png?text=HC-SR04+Ultrasonic", "HC-SR04 Ultrasonic Sensor", "Power Supply 5V DC, Ranging Distance 2cm-400cm, Resolution 0.3cm, Measuring Angle 15 degree" },
                    { 8, 2, "PIR", "Cảm biến hồng ngoại phát hiện chuyển động con người", "https://placehold.co/600x400/png?text=PIR+Motion+Sensor", "HC-SR501 Motion PIR Sensor", "Operating Voltage 4.5V-20V, Sensing Angle <110 degree, Distance 3-7 meters" },
                    { 9, 3, "SG90", "Động cơ Servo loại nhỏ góc quay 180 độ", "https://placehold.co/600x400/png?text=SG90+Servo", "Servo Motor SG90 micro 9g", "Operating Speed 0.12sec/60degree, Stall Torque 1.8kg/cm, Voltage 4.8V" },
                    { 10, 3, "MG996", "Động cơ Servo bánh răng kim loại lực kéo lớn", "https://placehold.co/600x400/png?text=MG996R+Servo", "Servo Motor MG996R Metal Gear", "Stall Torque 10kg/cm, Operating Voltage 4.8V-7.2V, Metal Gear" },
                    { 11, 3, "LCD1602", "Màn hình LCD 16x2 tích hợp mạch giao tiếp I2C tiện lợi", "https://placehold.co/600x400/png?text=LCD1602+I2C", "LCD 1602 Display with I2C", "16 characters x 2 lines, HD44780, I2C Address 0x27 or 0x3F, 5V DC" },
                    { 12, 3, "OLED", "Màn hình hiển thị OLED 0.96 inch độ phân giải cao", "https://placehold.co/600x400/png?text=OLED+Display", "0.96 inch I2C OLED Display", "Resolution 128x64, Controller SSD1306, I2C Interface, 3.3V-5V" },
                    { 13, 4, "HC05", "Module truyền thông không dây Bluetooth chuẩn RS232 Serial", "https://placehold.co/600x400/png?text=HC-05+Bluetooth", "HC-05 Bluetooth Module", "Bluetooth Protocol v2.0+EDR, Frequency 2.4GHz ISM, Power 3.3V-5V" },
                    { 14, 4, "MB102", "Module nguồn cắm Breadboard ngõ ra 3.3V và 5V", "https://placehold.co/600x400/png?text=MB102+Power", "MB102 Breadboard Power Supply", "Input 6.5V-12V DC, Output 3.3V / 5V, Max Current 700mA" },
                    { 15, 4, "LM2596", "Module hạ áp DC-DC điều chỉnh điện áp ngõ ra linh hoạt", "https://placehold.co/600x400/png?text=LM2596+Buck", "LM2596 DC-DC Buck Converter", "Input 4V-35V, Output 1.23V-30V, Output Current 3A max, Efficiency 92%" }
                });

            migrationBuilder.InsertData(
                table: "BorrowRequests",
                columns: new[] { "Id", "ActualReturnDate", "ApprovedById", "ClassId", "PlanReturnDate", "RequestDate", "ResponsibleStudentId", "Status", "UserId" },
                values: new object[,]
                {
                    { 1, null, 2, 1, new DateTime(2026, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue", 5 },
                    { 2, null, 2, 1, new DateTime(2026, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue", 6 },
                    { 3, null, 2, 1, new DateTime(2026, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Approved", 7 },
                    { 4, null, null, 1, new DateTime(2026, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Pending", 8 },
                    { 5, new DateTime(2026, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, new DateTime(2026, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Completed", 9 },
                    { 6, null, 2, 1, new DateTime(2026, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Rejected", 10 }
                });

            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "Id", "AssetCode", "EquipmentTypeId", "Name", "Status" },
                values: new object[,]
                {
                    { 1, "MCU-ARD-001", 1, "Arduino Uno R3 Kit #001", "Maintenance" },
                    { 2, "MCU-ARD-002", 1, "Arduino Uno R3 Kit #002", "Borrowed" },
                    { 3, "MCU-ARD-003", 1, "Arduino Uno R3 Kit #003", "Available" },
                    { 4, "MCU-ARD-004", 1, "Arduino Uno R3 Kit #004", "Available" },
                    { 5, "MCU-ARD-005", 1, "Arduino Uno R3 Kit #005", "Available" },
                    { 6, "MCU-ESP8266-001", 2, "NodeMCU ESP8266 Wi-Fi v3 #001", "Maintenance" },
                    { 7, "MCU-ESP8266-002", 2, "NodeMCU ESP8266 Wi-Fi v3 #002", "Borrowed" },
                    { 8, "MCU-ESP8266-003", 2, "NodeMCU ESP8266 Wi-Fi v3 #003", "Available" },
                    { 9, "MCU-ESP8266-004", 2, "NodeMCU ESP8266 Wi-Fi v3 #004", "Available" },
                    { 10, "MCU-ESP8266-005", 2, "NodeMCU ESP8266 Wi-Fi v3 #005", "Available" },
                    { 11, "MCU-ESP32-001", 3, "ESP32 WROOM Board #001", "Maintenance" },
                    { 12, "MCU-ESP32-002", 3, "ESP32 WROOM Board #002", "Borrowed" },
                    { 13, "MCU-ESP32-003", 3, "ESP32 WROOM Board #003", "Available" },
                    { 14, "MCU-ESP32-004", 3, "ESP32 WROOM Board #004", "Available" },
                    { 15, "MCU-ESP32-005", 3, "ESP32 WROOM Board #005", "Available" },
                    { 16, "MCU-RASP-001", 4, "Raspberry Pi 4 Model B (4GB) #001", "Maintenance" },
                    { 17, "MCU-RASP-002", 4, "Raspberry Pi 4 Model B (4GB) #002", "Borrowed" },
                    { 18, "MCU-RASP-003", 4, "Raspberry Pi 4 Model B (4GB) #003", "Available" },
                    { 19, "MCU-RASP-004", 4, "Raspberry Pi 4 Model B (4GB) #004", "Available" },
                    { 20, "MCU-RASP-005", 4, "Raspberry Pi 4 Model B (4GB) #005", "Available" },
                    { 21, "SS-NN-001", 5, "DHT11 Temp & Humidity Sensor #001", "Maintenance" },
                    { 22, "SS-NN-002", 5, "DHT11 Temp & Humidity Sensor #002", "Borrowed" },
                    { 23, "SS-NN-003", 5, "DHT11 Temp & Humidity Sensor #003", "Available" },
                    { 24, "SS-NN-004", 5, "DHT11 Temp & Humidity Sensor #004", "Available" },
                    { 25, "SS-NN-005", 5, "DHT11 Temp & Humidity Sensor #005", "Available" },
                    { 26, "SS-NN2-001", 6, "DHT22 High Precision Sensor #001", "Maintenance" },
                    { 27, "SS-NN2-002", 6, "DHT22 High Precision Sensor #002", "Borrowed" },
                    { 28, "SS-NN2-003", 6, "DHT22 High Precision Sensor #003", "Available" },
                    { 29, "SS-NN2-004", 6, "DHT22 High Precision Sensor #004", "Available" },
                    { 30, "SS-NN2-005", 6, "DHT22 High Precision Sensor #005", "Available" },
                    { 31, "SS-SR-001", 7, "HC-SR04 Ultrasonic Sensor #001", "Maintenance" },
                    { 32, "SS-SR-002", 7, "HC-SR04 Ultrasonic Sensor #002", "Borrowed" },
                    { 33, "SS-SR-003", 7, "HC-SR04 Ultrasonic Sensor #003", "Available" },
                    { 34, "SS-SR-004", 7, "HC-SR04 Ultrasonic Sensor #004", "Available" },
                    { 35, "SS-SR-005", 7, "HC-SR04 Ultrasonic Sensor #005", "Available" },
                    { 36, "SS-PIR-001", 8, "HC-SR501 Motion PIR Sensor #001", "Maintenance" },
                    { 37, "SS-PIR-002", 8, "HC-SR501 Motion PIR Sensor #002", "Borrowed" },
                    { 38, "SS-PIR-003", 8, "HC-SR501 Motion PIR Sensor #003", "Available" },
                    { 39, "SS-PIR-004", 8, "HC-SR501 Motion PIR Sensor #004", "Available" },
                    { 40, "SS-PIR-005", 8, "HC-SR501 Motion PIR Sensor #005", "Available" },
                    { 41, "ACT-SG90-001", 9, "Servo Motor SG90 micro 9g #001", "Maintenance" },
                    { 42, "ACT-SG90-002", 9, "Servo Motor SG90 micro 9g #002", "Borrowed" },
                    { 43, "ACT-SG90-003", 9, "Servo Motor SG90 micro 9g #003", "Available" },
                    { 44, "ACT-SG90-004", 9, "Servo Motor SG90 micro 9g #004", "Available" },
                    { 45, "ACT-SG90-005", 9, "Servo Motor SG90 micro 9g #005", "Available" },
                    { 46, "ACT-MG996-001", 10, "Servo Motor MG996R Metal Gear #001", "Maintenance" },
                    { 47, "ACT-MG996-002", 10, "Servo Motor MG996R Metal Gear #002", "Borrowed" },
                    { 48, "ACT-MG996-003", 10, "Servo Motor MG996R Metal Gear #003", "Available" },
                    { 49, "ACT-MG996-004", 10, "Servo Motor MG996R Metal Gear #004", "Available" },
                    { 50, "ACT-MG996-005", 10, "Servo Motor MG996R Metal Gear #005", "Available" },
                    { 51, "ACT-LCD1602-001", 11, "LCD 1602 Display with I2C #001", "Maintenance" },
                    { 52, "ACT-LCD1602-002", 11, "LCD 1602 Display with I2C #002", "Borrowed" },
                    { 53, "ACT-LCD1602-003", 11, "LCD 1602 Display with I2C #003", "Available" },
                    { 54, "ACT-LCD1602-004", 11, "LCD 1602 Display with I2C #004", "Available" },
                    { 55, "ACT-LCD1602-005", 11, "LCD 1602 Display with I2C #005", "Available" },
                    { 56, "ACT-OLED-001", 12, "0.96 inch I2C OLED Display #001", "Maintenance" },
                    { 57, "ACT-OLED-002", 12, "0.96 inch I2C OLED Display #002", "Borrowed" },
                    { 58, "ACT-OLED-003", 12, "0.96 inch I2C OLED Display #003", "Available" },
                    { 59, "ACT-OLED-004", 12, "0.96 inch I2C OLED Display #004", "Available" },
                    { 60, "ACT-OLED-005", 12, "0.96 inch I2C OLED Display #005", "Available" },
                    { 61, "PWR-HC05-001", 13, "HC-05 Bluetooth Module #001", "Maintenance" },
                    { 62, "PWR-HC05-002", 13, "HC-05 Bluetooth Module #002", "Borrowed" },
                    { 63, "PWR-HC05-003", 13, "HC-05 Bluetooth Module #003", "Available" },
                    { 64, "PWR-HC05-004", 13, "HC-05 Bluetooth Module #004", "Available" },
                    { 65, "PWR-HC05-005", 13, "HC-05 Bluetooth Module #005", "Available" },
                    { 66, "PWR-MB102-001", 14, "MB102 Breadboard Power Supply #001", "Maintenance" },
                    { 67, "PWR-MB102-002", 14, "MB102 Breadboard Power Supply #002", "Borrowed" },
                    { 68, "PWR-MB102-003", 14, "MB102 Breadboard Power Supply #003", "Available" },
                    { 69, "PWR-MB102-004", 14, "MB102 Breadboard Power Supply #004", "Available" },
                    { 70, "PWR-MB102-005", 14, "MB102 Breadboard Power Supply #005", "Available" },
                    { 71, "PWR-LM2596-001", 15, "LM2596 DC-DC Buck Converter #001", "Maintenance" },
                    { 72, "PWR-LM2596-002", 15, "LM2596 DC-DC Buck Converter #002", "Borrowed" },
                    { 73, "PWR-LM2596-003", 15, "LM2596 DC-DC Buck Converter #003", "Available" },
                    { 74, "PWR-LM2596-004", 15, "LM2596 DC-DC Buck Converter #004", "Available" },
                    { 75, "PWR-LM2596-005", 15, "LM2596 DC-DC Buck Converter #005", "Available" }
                });

            migrationBuilder.InsertData(
                table: "StudentClasses",
                columns: new[] { "ClassId", "StudentId" },
                values: new object[,]
                {
                    { 1, 5 },
                    { 1, 6 },
                    { 1, 7 },
                    { 1, 8 },
                    { 1, 9 },
                    { 1, 10 },
                    { 1, 11 },
                    { 1, 12 },
                    { 1, 13 },
                    { 1, 14 },
                    { 1, 15 },
                    { 1, 16 },
                    { 2, 17 },
                    { 2, 18 },
                    { 2, 19 },
                    { 2, 20 },
                    { 2, 21 },
                    { 2, 22 },
                    { 2, 23 },
                    { 2, 24 },
                    { 2, 25 },
                    { 2, 26 },
                    { 2, 27 },
                    { 2, 28 }
                });

            migrationBuilder.InsertData(
                table: "BorrowRequestDetail",
                columns: new[] { "Id", "BorrowRequestId", "EquipmentId", "InitialCondition", "Note", "ReturnCondition" },
                values: new object[,]
                {
                    { 1, 1, 2, "Tốt", "Dùng thực hành IoT", null },
                    { 2, 1, 22, "Tốt", "Đo nhiệt độ độ ẩm", null },
                    { 3, 2, 7, "Tốt", "Làm đồ án môn học", null },
                    { 4, 2, 32, "Tốt", "Đo khoảng cách siêu âm", null },
                    { 5, 3, 12, "Mới", "Thực hành Wi-Fi Bluetooth", null },
                    { 6, 4, 17, "Mới", "Đăng ký mượn mới", null },
                    { 7, 5, 3, "Tốt", "Đã hoàn thành mượn trả", "Bình thường" }
                });

            migrationBuilder.InsertData(
                table: "Penalties",
                columns: new[] { "Id", "BorrowRequestId", "EndDate", "PenaltyReason", "StartDate", "Status", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mượn quá hạn 6 ngày (Kit Arduino & Sensor Nhiệt)", new DateTime(2026, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 5 },
                    { 2, 2, new DateTime(2026, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mượn quá hạn 4 ngày (Cảm biến HC-SR04 & ESP8266)", new DateTime(2026, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 6 },
                    { 3, 5, new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Làm rơi hỏng thiết bị khi thực hành", new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Resolved", 17 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRequestDetail_BorrowRequestId",
                table: "BorrowRequestDetail",
                column: "BorrowRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRequestDetail_EquipmentId",
                table: "BorrowRequestDetail",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRequests_ApprovedById",
                table: "BorrowRequests",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRequests_ClassId",
                table: "BorrowRequests",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRequests_ResponsibleStudentId",
                table: "BorrowRequests",
                column: "ResponsibleStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRequests_UserId",
                table: "BorrowRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Classes_TeacherId",
                table: "Classes",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "UQ__Classes__2ECD4A555F7AC96D",
                table: "Classes",
                column: "ClassCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_EquipmentTypeId",
                table: "Equipment",
                column: "EquipmentTypeId");

            migrationBuilder.CreateIndex(
                name: "UQ__Equipmen__2DDE5240A249C53C",
                table: "Equipment",
                column: "AssetCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentTypes_CategoryId",
                table: "EquipmentTypes",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Penalties_BorrowRequestId",
                table: "Penalties",
                column: "BorrowRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Penalties_UserId",
                table: "Penalties",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentClasses_ClassId",
                table: "StudentClasses",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "UQ__Users__8CD63A34C987B84C",
                table: "Users",
                column: "CodeIdentify",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Users__A9D10534CA0DABC8",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BorrowRequestDetail");

            migrationBuilder.DropTable(
                name: "Penalties");

            migrationBuilder.DropTable(
                name: "StudentClasses");

            migrationBuilder.DropTable(
                name: "Equipment");

            migrationBuilder.DropTable(
                name: "BorrowRequests");

            migrationBuilder.DropTable(
                name: "EquipmentTypes");

            migrationBuilder.DropTable(
                name: "Classes");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
