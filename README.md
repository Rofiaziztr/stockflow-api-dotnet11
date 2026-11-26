# StockFlow API (.NET 11)

RESTful Backend API untuk manajemen inventaris gudang dan pemrosesan pesanan secara real-time dengan validasi stok otomatis dan pencatatan *audit log* mutasi barang.

## Tech Stack & Arsitektur
- **Framework:** ASP.NET Core Web API (.NET 11), C#
- **Database & ORM:** SQL Server, Entity Framework Core, ADO.NET (`Microsoft.Data.SqlClient`)
- **Design Patterns:** Repository Pattern, Factory Pattern (`DiscountFactory`), Singleton Pattern (`SystemMetricsTracker`), Dependency Injection
- **Testing & Docs:** NUnit, Moq, SQLite In-Memory, Swagger UI, Postman

## Fitur Utama
1. **Product Management (CRUD):** Pengelolaan katalog barang dengan validasi SKU unik dan batas minimum stok.
2. **Atomic Order Processing:** Pembuatan pesanan dalam satu *Database Transaction* (`BeginTransactionAsync`) yang otomatis mengurangi stok, mencegah *overselling*, dan mencatat mutasi ke `StockLogs`.
3. **Dynamic Discount Calculation (Factory Pattern):** Penentuan diskon otomatis berdasarkan kategori pelanggan (`Regular` 0%, `VIP` 10%, `Wholesale` 20%).
4. **Low-Stock Alert Report (ADO.NET):** Kueri SQL mentah teroptimasi menggunakan `SqlConnection` dan `SqlDataReader` untuk menarik produk dengan stok menipis.
5. **Inbound Restock & Audit Trail:** Penambahan stok barang yang otomatis merekam riwayat `IN`/`OUT`.

## Cara Menjalankan Proyek
1. Pastikan **.NET 11 SDK** dan **SQL Server** (Express/LocalDB) terinstal.
2. Sesuaikan `ConnectionStrings:DefaultConnection` pada `StockFlow.Api/appsettings.json`.
3. Jalankan migrasi database:
   ```bash
   dotnet ef database update --project StockFlow.Api