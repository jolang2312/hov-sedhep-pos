# HovSedhep POS System

Sistem Point of Sale (POS) restoran HovSedhep berbasis C# WinForms & EF6 lengkap dengan pemilihan meja (table seating), pemesanan menu, transaksi, dan riwayat order.

## Fitur Utama
- **Manajemen Meja & Seating:** Penempatan pelanggan ke meja restoran melalui AssignTable & mejaUC.
- **Katalog Menu & Pemesanan:** Tampilan menu interaktif berbasis UserControl untuk pencatatan order.
- **Transaksi & Riwayat Order:** Pengolahan pembayaran dan peninjauan riwayat pesanan.

## Tech Stack
- **Bahasa & Framework:** C#, .NET Framework WinForms
- **Database / Backend:** SQL Server, Entity Framework 6 & Typed DataSet
- **Autentikasi & Tools:** Visual Studio, Custom UserControls (mejaUC, MenuUC, HistroyUc)

## Struktur Projek
```text
HovSedhep/
├── HovSedhep-PosSystem.cs      # Entry UI sistem POS
├── MainMenu.cs / MenuUC.cs     # Menu & katalog hidangan
├── Table Seating.cs / mejaUC.cs# Pengaturan meja restoran
├── HistroyForm.cs / HistroyUc.cs
├── Model1.edmx                 # Entitas EF6 restoran
└── HovSedhep-jolang-smkn1kepanjen.csproj
```

## Cara Menjalankan / Build
1. Buka file `.sln` / `.slnx` atau `.csproj` menggunakan **Visual Studio** (dengan workload *.NET Desktop Development*).
2. Jika projek terhubung ke SQL Server, siapkan database lokal dan sesuaikan connection string di `App.config` atau kelas koneksi.
3. Jalankan **Restore NuGet Packages** jika diperlukan, lalu tekan **F5** atau klik **Start** untuk mem-build dan menjalankan aplikasi.
