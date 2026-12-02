# NoteSpace – Personal Notes Manager

Aplikasi desktop Windows untuk mencatat secara pribadi: menyimpan, mengelola, mengedit, menghapus, dan mencari catatan. Dibuat dengan **C# .NET 8**, **Windows Forms**, dan **SQLite** (offline, tanpa layanan cloud atau API berbayar).

## Fitur

| Area | Fitur |
|---|---|
| Dashboard | Total catatan, jumlah kategori, 5 catatan terbaru, ringkasan catatan per kategori |
| Notes | Buat, lihat detail, edit, hapus catatan; tanggal dibuat dan diubah tersimpan otomatis |
| Categories | Tambah, ubah, hapus kategori; setiap catatan punya satu kategori; filter catatan per kategori |
| Search | Cari berdasarkan judul dan isi, hasil tampil langsung saat mengetik; bisa digabung dengan filter kategori |
| Favorites | Tandai/lepas favorit (bintang di kartu atau tombol di detail), daftar khusus favorit |
| Trash | Catatan terhapus masuk Trash; bisa dipulihkan (Restore) atau dihapus permanen |
| Settings | Informasi lokasi database dan versi aplikasi |

Kategori bawaan saat pertama kali dijalankan: Personal, Work, Study, Ideas, Important.

## Teknologi

- C# / .NET 8 (Windows)
- Windows Forms (UI dibuat lewat kode, tanpa designer)
- SQLite lewat `Microsoft.Data.Sqlite`
- Visual Studio 2022

## Arsitektur

Simple layered architecture:

```
Forms / Controls   (tampilan)
      ↓
Services           (validasi dan aturan sederhana)
      ↓
Data               (query SQLite, semua memakai parameter)
      ↓
Models             (Note, Category, DashboardSummary)
```

## Struktur folder

```
NoteSpace/
├── NoteSpace.sln
├── NoteSpace/
│   ├── Forms/       MainForm, DashboardView, NotesListView, NoteEditorView,
│   │                NoteDetailView, CategoriesView, CategoryDialog, PlaceholderView
│   ├── Models/      Note, Category, DashboardSummary
│   ├── Data/        DatabaseHelper, NoteRepository, CategoryRepository
│   ├── Services/    NoteService, CategoryService, DashboardService
│   ├── Controls/    Theme, RoundedPanel, AppButton, SidebarButton, NoteCard
│   ├── Resources/
│   └── Program.cs
├── Database/
│   └── notespace.db      (skema awal + 5 kategori bawaan)
├── Screenshots/
└── README.md
```

## Database

File `notespace.db` dibuat **otomatis** saat aplikasi pertama kali dijalankan, di folder `Database` di samping file `.exe`.
File `Database/notespace.db` di repository ini hanya contoh skema awal.

**Notes**: `Id`, `Title`, `Content`, `CategoryId`, `IsFavorite`, `IsDeleted`, `CreatedAt`, `UpdatedAt`
**Categories**: `Id`, `CategoryName` (unik), `CreatedAt`

Menghapus kategori tidak menghapus catatannya; catatan menjadi "tanpa kategori".

## Instalasi

**Persyaratan:** Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), Visual Studio 2022 dengan workload **.NET desktop development**.

1. Ekstrak `NoteSpace.zip` (atau clone repository).
2. Buka `NoteSpace.sln` di Visual Studio 2022.
3. Tunggu NuGet restore selesai (butuh internet satu kali untuk mengunduh `Microsoft.Data.Sqlite`).
4. Tekan **F5** untuk menjalankan.

Lewat command line:

```
dotnet run --project NoteSpace/NoteSpace.csproj
```

Membuat versi siap pakai (folder `publish`):

```
dotnet publish NoteSpace/NoteSpace.csproj -c Release -r win-x64 --self-contained false -o publish
```

## Panduan penggunaan

1. **Dashboard**: ringkasan catatan dan kategori.
2. **Membuat catatan**: klik **+ New Note**, isi judul (wajib), pilih kategori, tulis isi, klik **Save**.
3. **Melihat/mengedit**: di **All Notes**, klik kartu catatan untuk membuka detail, lalu **Edit**.
4. **Menghapus**: di halaman detail klik **Delete**; catatan pindah ke **Trash**.
5. **Favorit**: klik bintang pada kartu, atau tombol **Favorite** di detail. Lihat semuanya di menu **Favorites**.
6. **Mencari**: ketik di kotak **Search notes...** di header; gunakan dropdown **Kategori** untuk memfilter.
7. **Kategori**: menu **Categories** untuk Add, Edit, Delete, atau **View Notes** (menampilkan catatan kategori itu).
8. **Trash**: **Restore** untuk memulihkan, **Delete** untuk menghapus permanen (tidak bisa dibatalkan).

## Screenshot

Tambahkan screenshot di folder `Screenshots/` (lihat daftar yang disarankan di `Screenshots/README.md`).

## Catatan

- Data tersimpan lokal di SQLite; tidak ada koneksi internet saat aplikasi berjalan.
- Semua query memakai parameter untuk mencegah SQL injection.
