# Checklist Pengujian Manual

Centang setelah dicoba di Visual Studio 2022 (F5).

## Build dan database
- [ ] Build Solution berhasil tanpa error
- [ ] Saat pertama dijalankan, `Database/notespace.db` terbuat di folder output
- [ ] Menu Settings menampilkan lokasi database
- [ ] Setelah aplikasi ditutup dan dibuka lagi, data masih ada

## Navigasi dan tombol
- [ ] 6 menu sidebar berpindah halaman dan menu aktif berwarna biru
- [ ] Tombol **+ New Note** membuka editor kosong
- [ ] Editor: **Cancel** kembali (catatan baru ke All Notes, catatan lama ke detail)
- [ ] Detail: **Back**, **Favorite/Unfavorite**, **Delete**, **Edit** berfungsi

## Notes (CRUD)
- [ ] Simpan catatan baru dengan judul + isi + kategori, muncul di All Notes
- [ ] Simpan tanpa judul → muncul peringatan "Judul catatan wajib diisi."
- [ ] Judul > 150 karakter ditolak/dibatasi
- [ ] Edit catatan: perubahan tersimpan, tanggal "Diubah" ikut berubah, "Dibuat" tetap
- [ ] Delete → konfirmasi → catatan hilang dari All Notes dan ada di Trash

## Categories
- [ ] Add kategori baru; nama kosong ditolak; nama kembar (huruf besar/kecil beda) ditolak
- [ ] Edit nama kategori (double-click baris atau tombol Edit)
- [ ] Delete kategori: ada konfirmasi, catatan di dalamnya menjadi "Tanpa kategori"
- [ ] **View Notes** membuka All Notes dengan filter kategori terpilih
- [ ] Dropdown Kategori di All Notes/Favorites/Trash memfilter dengan benar

## Search
- [ ] Mengetik judul → hasil langsung tampil
- [ ] Mengetik kata dari isi catatan → hasil tampil
- [ ] Mengetik `%` atau `_` dicari sebagai teks biasa
- [ ] Hasil kosong menampilkan pesan "Tidak ada catatan yang cocok..."
- [ ] Menghapus teks search mengembalikan semua catatan
- [ ] Mengetik di search saat editor terbuka tidak menutup editor

## Favorite dan Trash
- [ ] Klik bintang di kartu → catatan masuk menu Favorites
- [ ] Klik bintang lagi (di Favorites) → catatan hilang dari daftar favorit
- [ ] Trash: **Restore** mengembalikan catatan ke All Notes
- [ ] Trash: **Delete** → konfirmasi → catatan terhapus permanen

## Dashboard
- [ ] Total catatan tidak menghitung isi Trash
- [ ] Jumlah kategori, catatan terbaru, dan ringkasan per kategori sesuai data
