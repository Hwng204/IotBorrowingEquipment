# 🚀 Running Instructions — IoT Borrowing Management System

## 📦 Tech Stack

| Component | Technology | Version |
|-----------|-----------|---------|
| Backend API | ASP.NET Core Web API | .NET 8.0 |
| ORM | Entity Framework Core + SQL Server | 8.0.10 |
| Authentication | JWT Bearer Token | - |
| Query Extension | OData | 9.0.0 |
| Real-time | gRPC Server Streaming | 2.80.0 |
| Frontend | Angular | 21.2.x |
| CSS Framework | Bootstrap 5 | 5.3.x |
| gRPC Client | .NET Console App (NotificationClient) | .NET 8.0 |

---

## ✅ Prerequisites

Đảm bảo máy tính đã cài đặt đủ các công cụ sau:

| Tool | Version | Kiểm tra |
|------|---------|---------|
| .NET SDK | **8.0** | `dotnet --version` |
| Node.js | >= 18.x | `node --version` |
| npm | >= 10.x | `npm --version` |
| Angular CLI | >= 21.x | `ng version` |
| SQL Server | 2019 hoặc mới hơn (LocalDB/Express OK) | SSMS |
| EF Core CLI | 8.x | `dotnet ef --version` |

> Nếu chưa có EF Core CLI: `dotnet tool install --global dotnet-ef`

---

## 📁 Cấu Trúc Dự Án

```
IotBorrowingManagement/
├── IotBorrowing_PRN232/          ← Backend ASP.NET Core (Port 5034 REST, 5035 gRPC)
├── iot-borrowing-client/         ← Frontend Angular 21 (Port 4200)
├── NotificationClient/           ← gRPC Console Client (port 5035)
└── IotBorrowing_Postman_Collection.json  ← Postman Collection test API
```

---

## 🗄️ Bước 1 — Cấu Hình Database

### 1.1 Sửa Connection String

Mở file `IotBorrowing_PRN232/appsettings.json` và cập nhật `Data Source` theo tên SQL Server instance trên máy của bạn:

```json
{
  "ConnectionStrings": {
    "MyCnn": "Data Source=<TÊN_SERVER>\\<TÊN_INSTANCE>;Initial Catalog=IotBorrowing_PRN232;Integrated Security=True;Trust Server Certificate=True"
  }
}
```

**Ví dụ phổ biến:**
- LocalDB: `Data Source=(localdb)\\MSSQLLocalDB`
- SQL Server Express: `Data Source=.\\SQLEXPRESS`
- Tên đặt riêng: `Data Source=LAPTOP-ABC\\SQLSERVER2019`

### 1.2 Tạo Database và Seed Data

Mở terminal tại thư mục gốc dự án và chạy:

```bash
cd IotBorrowingManagement

dotnet ef database update --project IotBorrowing_PRN232/IotBorrowing_PRN232.csproj
```

> Lệnh này sẽ tự động:
> - Tạo database `IotBorrowing_PRN232`
> - Áp dụng 2 migration (`Init3TierFull`, `AddMoreOverdueRequests`)
> - Chèn toàn bộ seed data (28 users, 4 categories, 15 equipment types, 75 equipment, ...)

### 1.3 Reset Database (khi cần chạy lại từ đầu)

```bash
# Xóa database cũ:
sqlcmd -S "<TÊN_SERVER>" -E -Q "DROP DATABASE IF EXISTS [IotBorrowing_PRN232];"

# Tạo lại từ đầu:
dotnet ef database update --project IotBorrowing_PRN232/IotBorrowing_PRN232.csproj
```

---

## ⚙️ Bước 2 — Chạy Backend API

Mở **Terminal 1**, di chuyển vào thư mục backend và chạy:

```bash
cd IotBorrowingManagement/IotBorrowing_PRN232

dotnet watch run
```

Hoặc nếu không cần hot-reload:
```bash
dotnet run
```

**Kết quả thành công:**
```
Now listening on: http://localhost:5034   ← REST API + OData
Now listening on: http://localhost:5035   ← gRPC Native HTTP/2
Application started. Press Ctrl+C to shut down.
```

| Port | Mục đích |
|------|---------|
| `http://localhost:5034` | REST API, OData, Swagger |
| `http://localhost:5035` | gRPC Server Streaming (Native H2C) |

> **Swagger UI**: http://localhost:5034/swagger

---

## 🖥️ Bước 3 — Chạy Frontend Angular

Mở **Terminal 2** (song song với Terminal 1):

```bash
cd IotBorrowingManagement/iot-borrowing-client

npm install     # Lần đầu hoặc sau khi pull code mới

ng serve
```

**Kết quả thành công:**
```
✔ Compiled successfully.
Local:   http://localhost:4200/
```

Truy cập ứng dụng tại: **http://localhost:4200**

---

## 📡 Bước 4 — Chạy gRPC Notification Client (Tùy chọn)

> Client này demo chức năng **nhận thông báo phạt real-time** qua gRPC Server Streaming.
> Phải khởi động Backend (Bước 2) **trước** khi chạy Client.

Mở **Terminal 3**:

```bash
cd IotBorrowingManagement/NotificationClient

dotnet run
```

**Kết quả thành công:**
```
========================================
    IoT Lab Notification Client (gRPC)
========================================
Connecting to gRPC Server at http://localhost:5035...
Waiting for notifications...
```

Mỗi khi Staff tạo Penalty mới qua API, màn hình này sẽ hiển thị alert ngay lập tức.

---

## 🔑 Tài Khoản Seed Mặc Định

> **Tất cả tài khoản đều dùng password: `123456`**

| Role | Email | User ID |
|------|-------|---------|
| **Admin** | admin@iotborrow.com | 1 |
| **Staff** | staff@iotborrow.com | 2 |
| **Teacher** | giaonv@fpt.edu.vn | 3 |
| **Teacher** | huongtt@fpt.edu.vn | 4 |
| **Student (SE1801)** | student1@fpt.edu.vn → student12@fpt.edu.vn | 5–16 |
| **Student (SE1802)** | student13@fpt.edu.vn → student24@fpt.edu.vn | 17–28 |

---

## 📊 Seed Data Tổng Quan

| Bảng | Số Bản Ghi | Ghi Chú |
|------|-----------|---------|
| Users | 28 | 1 Admin, 1 Staff, 2 Teacher, 24 Student |
| Categories | 4 | MCU, Sensors, Actuators, Power & Comms |
| EquipmentTypes | 15 | Arduino, ESP8266, ESP32, Raspberry Pi, DHT11... |
| Equipment | 75 | 5 thiết bị / loại (Maintenance, Borrowed, Available) |
| Classes | 2 | SE1801 (Teacher Giao), SE1802 (Teacher Huong) |
| BorrowRequests | 9 | Overdue×5, Approved×1, Pending×1, Completed×1, Rejected×1 |
| BorrowRequestDetails | 10 | Thiết bị gắn với đơn mượn |
| Penalties | 1 | 1 penalty Resolved sẵn |

---

## 🧪 Bước 5 — Test API với Postman

### Import Collection

1. Mở **Postman** → **Import**
2. Chọn file: `IotBorrowing_Postman_Collection.json` (ở thư mục gốc)

### Chạy Collection Runner

1. Nhấp vào Collection **"IotBorrowing PRN232 API (Role-Based)"**
2. Nhấn **Run collection**
3. Giữ thứ tự mặc định
4. Nhấn **Run IotBorrowing PRN232 API**

**Thứ tự folder phải chạy đúng:**

| # | Folder | Mô tả |
|---|--------|-------|
| 0 | `0. Auth - Login All Roles` | Login và lưu token tự động — **chạy trước tiên** |
| 1 | `1. Public APIs (No Auth)` | API công khai |
| 2 | `2. Student (User Role)` | Tạo đơn mượn, xem lịch sử |
| 3 | `3. Teacher Role` | Mượn thiết bị cho lớp |
| 4 | `4. Staff Role` | Duyệt/từ chối đơn, trả thiết bị, phạt |
| 5 | `5. Admin Role` | CRUD Category/EquipmentType/Class, quản lý User |

> **Lưu ý**: Các thao tác Approve/Reject/Return/Cancel chỉ thực hiện được **1 lần** trên mỗi đơn.  
> Reset DB nếu cần chạy lại toàn bộ.

---

## ⚠️ Lưu Ý Quan Trọng

### ❌ Lỗi MSB3026 — File .exe bị lock

Nếu `dotnet watch` báo lỗi *"file is locked by IotBorrowing_PRN232"*, chỉ có **1 nguyên nhân**:  
đang chạy song song 2 tiến trình backend cùng lúc.

**Cách xử lý:**
```bash
taskkill /F /IM IotBorrowing_PRN232.exe
```
Sau đó lưu bất kỳ file nào trong project để trigger rebuild.

**Nguyên tắc:** Chỉ dùng **1 terminal** chạy backend duy nhất (`dotnet watch` hoặc `dotnet run`, không cần cả hai).

### ⚠️ Windows Authentication vs SQL Authentication

Connection String mặc định dùng **Windows Authentication** (`Integrated Security=True`).  
Nếu máy dùng **SQL Authentication**, sửa thành:

```
Data Source=...;Initial Catalog=IotBorrowing_PRN232;User Id=sa;Password=YourPassword;Trust Server Certificate=True
```

---

## 🔄 Quy Trình Khởi Động Đầy Đủ (Tóm Tắt)

```
Bước 1: dotnet ef database update --project IotBorrowing_PRN232/IotBorrowing_PRN232.csproj

Terminal 1:  cd IotBorrowing_PRN232   &&  dotnet watch run   → http://localhost:5034
Terminal 2:  cd iot-borrowing-client  &&  ng serve           → http://localhost:4200
Terminal 3:  cd NotificationClient    &&  dotnet run         → gRPC client (tùy chọn)

Browser:     http://localhost:4200    (ứng dụng chính)
Postman:     Import & Run Collection  (test API)
```
