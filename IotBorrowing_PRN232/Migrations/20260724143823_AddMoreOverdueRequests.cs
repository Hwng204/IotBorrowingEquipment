using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IotBorrowing_PRN232.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreOverdueRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Penalties",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Penalties",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.InsertData(
                table: "BorrowRequests",
                columns: new[] { "Id", "ActualReturnDate", "ApprovedById", "ClassId", "PlanReturnDate", "RequestDate", "ResponsibleStudentId", "Status", "UserId" },
                values: new object[,]
                {
                    { 7, null, 2, 1, new DateTime(2026, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue", 11 },
                    { 8, null, 2, 1, new DateTime(2026, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue", 12 },
                    { 9, null, 2, 2, new DateTime(2026, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue", 17 }
                });

            migrationBuilder.UpdateData(
                table: "Penalties",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BorrowRequestId", "EndDate", "PenaltyReason", "StartDate", "Status", "UserId" },
                values: new object[] { 5, new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Làm rơi hỏng thiết bị khi thực hành", new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Resolved", 17 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 11,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 12,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 13,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 14,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 15,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 16,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 17,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 18,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 19,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 20,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 21,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 22,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 23,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 24,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 25,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 26,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 27,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 28,
                column: "PasswordHash",
                value: "$2a$11$dWTnsg4ooxjPPYzhMaLrTuksg.EWbQ3bUeEnzzDoVUbItimds.KG6");

            migrationBuilder.InsertData(
                table: "BorrowRequestDetail",
                columns: new[] { "Id", "BorrowRequestId", "EquipmentId", "InitialCondition", "Note", "ReturnCondition" },
                values: new object[,]
                {
                    { 8, 7, 14, "Tốt", "Dùng thực hành ESP32", null },
                    { 9, 8, 27, "Tốt", "Đo quang trở LDR", null },
                    { 10, 9, 42, "Tốt", "Điều khiển động cơ Servo SG90", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BorrowRequestDetail",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "BorrowRequestDetail",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "BorrowRequestDetail",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "BorrowRequests",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "BorrowRequests",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "BorrowRequests",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.UpdateData(
                table: "Penalties",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BorrowRequestId", "EndDate", "PenaltyReason", "StartDate", "Status", "UserId" },
                values: new object[] { 1, new DateTime(2026, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mượn quá hạn 6 ngày (Kit Arduino & Sensor Nhiệt)", new DateTime(2026, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 5 });

            migrationBuilder.InsertData(
                table: "Penalties",
                columns: new[] { "Id", "BorrowRequestId", "EndDate", "PenaltyReason", "StartDate", "Status", "UserId" },
                values: new object[,]
                {
                    { 2, 2, new DateTime(2026, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mượn quá hạn 4 ngày (Cảm biến HC-SR04 & ESP8266)", new DateTime(2026, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 6 },
                    { 3, 5, new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Làm rơi hỏng thiết bị khi thực hành", new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Resolved", 17 }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 11,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 12,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 13,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 14,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 15,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 16,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 17,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 18,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 19,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 20,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 21,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 22,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 23,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 24,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 25,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 26,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 27,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 28,
                column: "PasswordHash",
                value: "$2a$11$n1NWChNwa8LAP7C9Hf0gQ.g5NAYfQ2NREk57hIN4puH62d5ftVxJm");
        }
    }
}
