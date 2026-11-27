# Panduan & Petunjuk Pembuatan Tugas Besar (TUBES)
**Mata Kuliah:** Algoritma dan Pemrograman (Pengganti UAS)  
**Kelas:** 26-REG-10 (Kode Urut: 10)  
**Kelompok:** 04  
**Suffix Variabel Wajib:** `_1004`  
**Media Antarmuka:** Terminal / CLI (Command Line Interface)  
**Struktur Data Utama:** Array / List  

---

## 1. Identitas & Ketentuan Utama

### A. Informasi Kelompok & Penamaan
- **Kelas:** `26-REG-10`
- **Kelompok:** `04`
- **Aturan Penamaan Variabel:**  
  Setiap variabel yang dideklarasikan di dalam program **WAJIB** menyertakan akhiran `_1004`.  
  *Contoh:* `data_barang_1004`, `pilihan_menu_1004`, `keyword_cari_1004`, `index_1004`, dll.
- **Header Komentar Program:**  
  Wajib diletakkan di baris paling atas dari file kode sumber:
  ```python
  # ==============================================================
  # Tugas Besar - Ujian Akhir Semester (Algoritma dan Pemrograman)
  # Kelas            : 26-REG-10
  # Kelompok         : 04
  # Anggota Kelompok :
  # 1. [Nama Anggota 1] ([NIM 1])
  # 2. [Nama Anggota 2] ([NIM 2])
  # 3. [Nama Anggota 3] ([NIM 3])
  # 4. [Nama Anggota 4] ([NIM 4])
  # 5. [Nama Anggota 5] ([NIM 5])
  # ==============================================================
  ```

---

## 2. Spesifikasi Teknis Program (Terminal & Array)

Aplikasi dibangun menggunakan bahasa Python berbasis **Terminal/CLI** dengan penyimpanan data utama berbasis **Array (List)**.

### A. Komponen Wajib (Sesuai Rubrik 45 Poin Teknis)

| No | Komponen Teknis | Penjelasan & Implementasi Terminal | Bobot Poin |
| :---: | :--- | :--- | :---: |
| 1 | **CRUD** (*Create, Read, Update, Delete*) | Manipulasi elemen di dalam array: penambahan data baru, menampilkan daftar tabel data di terminal, mengubah field data, dan menghapus data berdasarkan index/ID. | **10** |
| 2 | **Searching** | Algoritma pencarian (Linear Search / Binary Search) di dalam array berdasarkan ID, nama, atau kata kunci tertentu. Menampilkan data jika ditemukan atau pesan jika tidak ada. | **10** |
| 3 | **Filtering** | Algoritma penyaringan elemen array berdasarkan kriteria khusus (misal: filter berdasarkan kategori, status aktif/nonaktif, rentang harga, dsb.). | **10** |
| 4 | **Fungsi (Functions)** | Kode program dipecah secara modular menjadi fungsi-fungsi dengan parameter dan return value yang jelas (misal: fungsi cetak menu, fungsi validasi, fungsi hitung total, dsb.). | **5** |
| 5 | **Array (List)** | Penggunaan array/list (bisa array 2 dimensi atau list of objects/dictionaries/tuples) sebagai media penyimpanan data transaksi atau master data program. | **5** |
| 6 | **Exception Handling** | Penanganan alur alternatif error (`try...except`) untuk mencegah program crash saat input tidak valid (misal: input teks saat diminta integer, pemilihan menu di luar opsi, index out of range). | **5** |

---

## 3. Struktur Data Array yang Direkomendasikan

Karena data disimpan dalam Array dan ditampilkan di Terminal, bentuk struktur data yang umum dan rapi adalah **Array 2 Dimensi (List of Lists)** atau **Array of Dictionaries**:

### Opsi: Array of Lists (List 2D)
```python
# Format: [id, nama, kategori, harga, stok]
data_produk_1004 = [
    ["PRD001", "Kopi Susu Gula Aren", "Minuman", 18000, 25],
    ["PRD002", "Croissant Butter", "Makanan", 22000, 10],
    ["PRD003", "Teh Earl Grey", "Minuman", 15000, 30]
]
```

### Opsi: Array of Dictionaries (Lebih mudah dibaca & diakses)
```python
data_produk_1004 = [
    {"id_1004": "P01", "nama_1004": "Buku Tulis", "kategori_1004": "ATK", "harga_1004": 5000, "stok_1004": 50},
    {"id_1004": "P02", "nama_1004": "Pulpen Gel", "kategori_1004": "ATK", "harga_1004": 3500, "stok_1004": 100}
]
```

---

## 4. Pola Desain Antarmuka Terminal (CLI)

Tampilan terminal harus intuitif, rapi, dan mudah dinavigasikan oleh pengguna:
1. **Header & Garis Pembatas:** Gunakan karakter pembatas seperti `=`, `-`, atau tabel ASCII agar data rapi.
2. **Menu Utama Berulang (Looping):** Menggunakan perulangan `while True:` sampai pengguna memilih opsi keluar.
3. **Pembersihan Layar Opsional:** Bisa memanfaatkan fungsi clear terminal sederhana agar tampilan bersih saat berpindah menu.
4. **Validasi Input:** Selalu bungkus input numerik dengan blok `try...except ValueError` agar program tidak berhenti tiba-tiba ketika pengguna salah ketik.

---

## 5. Tahapan Pengerjaan Proyek (Roadmap)

```
[Tahap 1: Tema & Rancangan] ──> [Tahap 2: Flowchart & Pseudocode] ──> [Tahap 3: Coding Terminal & Array]
                                                                                │
[Tahap 6: Pengumpulan Zip]  <── [Tahap 5: Slide & Video Youtube]  <── [Tahap 4: Testing & Aturan Suffix]
```

### Langkah 1: Penentuan Kasus / Tema Aplikasi
Pilih tema dunia nyata yang sederhana namun memenuhi seluruh kriteria CRUD, Search, dan Filter:
- *Contoh 1:* Sistem Manajemen Inventaris & Kasir Kafe / Minimarket.
- *Contoh 2:* Sistem Manajemen Rental Kendaraan / Perlengkapan Camping.
- *Contoh 3:* Sistem Pendaftaran & Antrean Pasien Klinik Kesehatan.
- *Contoh 4:* Sistem Inventaris Perpustakaan & Peminjaman Buku.

### Langkah 2: Perancangan Dokumen (Nilai: 15 Poin)
1. **Flowchart (10 Poin):**
   - Diagram alir alur kerja sistem dari mulai program dibuka, pemilihan menu, proses penambahan, pencarian, penyaringan, update, hingga hapus.
2. **Pseudocode (5 Poin):**
   - Penulisan logika algoritma terstruktur sebelum dituangkan ke bahasa Python.

### Langkah 3: Implementasi Kode Sumber (Nilai: 45 + 10 Poin)
1. Tulis kode dengan menerapkan seluruh kaidah fungsi modular.
2. Pastikan **setiap variabel** menggunakan akhiran `_1004`.
3. Buat fitur:
   - **Create:** Tambah record data ke dalam array.
   - **Read:** Cetak tabel data rapi di terminal.
   - **Update:** Edit data yang sudah ada berdasarkan ID / index array.
   - **Delete:** Hapus data dari array berdasarkan ID / index array.
   - **Search:** Cari data berdasarkan kata kunci / ID.
   - **Filter:** Saring data berdasarkan kategori / rentang nilai.
   - **Exception:** Tangani input salah, index tidak ditemukan, dll.

### Langkah 4: Pengujian & Audit Kode
- Pastikan tidak ada bug fatal (*program crash* saat dijalankan).
- Periksa seluruh variabel: tidak boleh ada variabel yang lupa diberi suffix `_1004`.
- Pastikan tidak ada duplikasi kode dari kelompok lain.

### Langkah 5: Presentasi & Video (Nilai: 30 Poin)
1. **File Presentasi (5 Poin):** Slide PPT / PDF yang memuat latar belakang masalah, alur sistem, penjelasan fitur, dan pembagian tugas kelompok.
2. **Video YouTube (10 Poin):** Durasi **5 – 10 menit**, berisi demo aplikasi di terminal dan penjelasan kode oleh anggota kelompok.
3. **Penguasaan Materi (15 Poin):** Seluruh anggota harus memahami kode dan fungsi masing-masing untuk sesi tanya jawab presentasi.

---

## 6. Berkas & Struktur Folder Pengumpulan

Sebelum dikumpulkan, struktur folder di dalam file arsip diatur sebagai berikut:

```text
UAS_26-REG-10_04/
├── Code/
│   └── main_1004.py (atau file modul .py lainnya)
├── Docs/
│   ├── flowchart.png / .pdf
│   ├── pseudocode.md / .pdf
│   └── readme.md
├── Presentasi/
│   └── Presentasi_Kelompok_04.pptx / .pdf
└── Link_Youtube.txt
```

### Format Pengumpulan:
- **Nama File Arsip:** `UAS_26-REG-10_04.zip` (atau `.rar`)
- **Batas Waktu:** **13 Desember 2026 pukul 23.59** di LMS Telkom University.

---

## 7. Checklist Kelayakan Sebelum Pengumpulan

- [ ] Variabel seluruhnya sudah berakhiran `_1004`.
- [ ] Header identitas kelompok sudah lengkap di bagian paling atas kode.
- [ ] CRUD berfungsi 100% tanpa error.
- [ ] Fitur Searching berfungsi (menampilkan data atau notifikasi data tidak ditemukan).
- [ ] Fitur Filtering berfungsi sesuai kriteria yang ditentukan.
- [ ] Menggunakan Array (List) untuk penyimpanan data.
- [ ] Menggunakan Exception Handling (`try...except`) pada setiap input rentan.
- [ ] Terdapat file Flowchart & Pseudocode.
- [ ] Terdapat file Slide Presentasi.
- [ ] Terdapat file tautan (link) YouTube video demo (5–10 menit).
- [ ] File di-zip dengan format `UAS_26-REG-10_04.zip`.
