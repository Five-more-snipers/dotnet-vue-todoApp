# Full-Stack To-Do List App (.NET 8 & Vue 3)

Sebuah aplikasi manajemen tugas sederhana yang dibangun dengan arsitektur modern yang memisahkan *Backend* (RESTful API) dan *Frontend* (Single Page Application). Proyek ini merupakan bagian dari eksplorasi ekosistem .NET Core dan integrasinya dengan framework JavaScript modern.

## 🚀 Tech Stack

### Backend
- **Framework:** .NET 8 (ASP.NET Core Web API)
- **ORM:** Entity Framework Core
- **Database:** In-Memory Database (Development Stage)
- **Documentation:** Swagger / OpenAPI

### Frontend
- **Framework:** Vue.js 3 (Composition API)
- **Build Tool:** Vite
- **HTTP Client:** Native Fetch API

## 📂 Struktur Proyek

Proyek ini menggunakan struktur **Monorepo** untuk memudahkan manajemen kode antara *client* dan *server*:

```text
.
├── backend/            # ASP.NET Core Web API Project
│   ├── Controllers/    # API Endpoints (CRUD Logic)
│   ├── Models/         # Data Schema & DbContext
│   └── Program.cs      # Service Configurations & Middleware
├── frontend/           # Vue.js Project (Vite)
│   ├── src/
│   │   ├── App.vue     # Core Logic & UI
│   │   └── main.js
│   └── package.json
└── README.md


🛠️ Cara Menjalankan Proyek
Prasyarat
.NET 8 SDK

Node.js (Versi LTS direkomendasikan)

1. Jalankan Backend
Masuk ke folder backend: cd backend

Jalankan aplikasi: dotnet run

API akan berjalan di https://localhost:XXXX (Lihat terminal untuk port spesifik).

Buka Swagger di: https://localhost:XXXX/swagger/index.html

2. Jalankan Frontend
Masuk ke folder frontend: cd frontend

Instal dependensi: npm install

Jalankan aplikasi: npm run dev

Buka aplikasi di browser: http://localhost:PORT_VUE

Catatan Penting: Pastikan port API di frontend/src/App.vue sudah disesuaikan dengan port yang berjalan di backend agar koneksi berhasil.

📝 Fitur Saat Ini
[x] Mendapatkan daftar tugas dari API (GET)

[x] Menambah tugas baru secara real-time (POST)

[x] Menghapus tugas dari daftar (DELETE)

[x] Integrasi CORS antara .NET dan Vue.js

[x] Dokumentasi API otomatis dengan Swagger

📈 Rencana Pengembangan (Roadmap)
[ ] Migrasi database dari In-Memory ke PostgreSQL.

[ ] Implementasi fitur Update (Mark as Done).

[ ] Penambahan sistem Authentication menggunakan JWT.

[ ] UI/UX Improvement menggunakan CSS framework seperti Tailwind CSS.

Muhammad Raffi Hakim