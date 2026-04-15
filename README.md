# TUGAS MEMBUAT REST API

REST API untuk sistem e-commerce sederhana yang dibangun menggunakan **C# ASP.NET Core Web API** dengan database **PostgreSQL**. API ini menyediakan operasi CRUD lengkap untuk mengelola data pelanggan, produk, dan pesanan.

---

## Deskripsi Project
Project ini merupakan implementasi REST API e-commerce yang mencakup:
- Manajemen Customers (pelanggan)
- Manajemen Products (produk)
- Manajemen Orders (pesanan)

Setiap resource memiliki operasi CRUD lengkap (Create, Read, Update, Delete) dengan format response JSON yang konsisten dan parameterized query untuk mencegah SQL Injection.

---

## Teknologi yang Digunakan

| Komponen | Teknologi | Versi |
|---|---|---|
| Bahasa Pemrograman | C# | .NET 8.0 |
| Framework | ASP.NET Core Web API | 8.0 |
| Database | PostgreSQL | 16+ |
| ORM / Query | Dapper | 2.1.28 |
| Driver Database | Npgsql | 8.0.3 |
| Dokumentasi API | Swagger (Swashbuckle) | 6.6.2 |
| IDE | Visual Studio | 2022 |
| API Testing | Postman | Latest |

---

## Langkah Instalasi & Cara Menjalankan

### Langkah-langkah
Pastikan sudah terinstall:
- [PostgreSQL 16+]
- [Visual Studio 2022] (dengan workload ASP.NET and web development)

### 1. Clone Repository
### 2. Import Database
### 3. Konfigurasi Connection String
Buka file `EcommerceAPI/appsettings.json` dan sesuaikan connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ecommerce_db;Username=postgres;Password=(isi password postgresql)"
  }
}
```

### 4. Restore NuGet Packages
Buka **Package Manager Console** di Visual Studio dan jalankan:
```bash
dotnet restore
```

### 5. Jalankan Project

## Cara Import Database

### Menggunakan pgAdmin
1. Buka **pgAdmin 4**
2. Klik kanan **Databases → Create → Database**
3. Beri nama database: `ecommerce_db` lalu klik **Save**
4. Klik database `ecommerce_db` → klik **Query Tool**
5. Klik **Open File** → pilih file `database.sql`
6. Klik **▶ Run** (F5)
7. Pastikan muncul pesan **"Query returned successfully"**

## 📡 Daftar Endpoint

Base URL: `https://localhost:7018`

### Customers

| Method | URL | Deskripsi | Status Code |
|---|---|---|---|
| GET | `/api/customers` | Ambil semua data customers | 200 OK |
| GET | `/api/customers/{id}` | Ambil customer berdasarkan ID | 200 OK / 404 |
| POST | `/api/customers` | Tambah customer baru | 201 Created |
| PUT | `/api/customers/{id}` | Update data customer | 200 OK / 404 |
| DELETE | `/api/customers/{id}` | Hapus customer | 200 OK / 404 |

**Contoh Body POST/PUT Customers:**
```json
{
  "name": "Muhammad Ilham Fajri",
  "email": "ifajri653@gmail.com",
  "phone": "085159454544",
  "address": "Jl. Brawijaya 160 Mangli"
}
```

---

### Products

| Method | URL | Deskripsi | Status Code |
|---|---|---|---|
| GET | `/api/products` | Ambil semua data products | 200 OK |
| GET | `/api/products/{id}` | Ambil product berdasarkan ID | 200 OK / 404 |
| POST | `/api/products` | Tambah product baru | 201 Created |
| PUT | `/api/products/{id}` | Update data product | 200 OK / 404 |
| DELETE | `/api/products/{id}` | Hapus product | 200 OK / 404 |

**Contoh Body POST/PUT Products:**
```json
{
  "name": "Laptop ASUS VivoBook",
  "description": "Laptop 14 inch, RAM 8GB, SSD 512GB",
  "price": 8500000,
  "stock": 15,
  "category": "Elektronik"
}
```

---

### Orders

| Method | URL | Deskripsi | Status Code |
|---|---|---|---|
| GET | `/api/orders` | Ambil semua data orders | 200 OK |
| GET | `/api/orders/{id}` | Ambil order berdasarkan ID | 200 OK / 404 |
| POST | `/api/orders` | Buat order baru | 201 Created |
| PUT | `/api/orders/{id}` | Update status order | 200 OK / 404 |
| DELETE | `/api/orders/{id}` | Hapus order | 200 OK / 404 |

**Contoh Body POST Orders:**
```json
{
  "customerId": 1,
  "notes": "Tolong dikemas dengan aman"
}
```

**Contoh Body PUT Orders:**
```json
{
  "status": "processing",
  "notes": "Tolong dikemas dengan aman"
}
```

**Status Order yang tersedia:** `pending`, `processing`, `shipped`, `delivered`, `cancelled`

---

## Struktur Project

```
EcommerceAPI/
├── Controllers/
│   ├── CustomersController.cs
│   ├── ProductsController.cs
│   └── OrdersController.cs
├── Models/
│   ├── Customer.cs
│   ├── Product.cs
│   └── Order.cs
├── DTOs/
│   ├── CustomerDto.cs
│   ├── ProductDto.cs
│   └── OrderDto.cs
├── Repositories/
│   ├── CustomerRepository.cs
│   ├── ProductRepository.cs
│   └── OrderRepository.cs
├── Database/
│   └── DbContext.cs
├── appsettings.json
├── Program.cs
└── database.sql
```

---

## Video Presentasi

[Link Video Presentasi] (Menyusul)

---
