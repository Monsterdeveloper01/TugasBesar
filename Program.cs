// ==============================================================
// Tugas Besar - Ujian Akhir Semester (Algoritma dan Pemrograman)
// Kelas            : 26-REG-10
// Kelompok         : 04
// Anggota Kelompok :
// 1. Farel Fadlillah (110012600046)
// 2. Muhammad Rafli AlFatih (110012600191)
// 3. Raganva Dimiano Putra (110012600021)
// 4. Haris Atha Hibatullah (110012600333)
// ==============================================================

using System;


class Program
{
    // =============================================================================
    // DEKLARASI ARRAY 2 DIMENSI (TABEL DATA TUGAS)
    // -----------------------------------------------------------------------------
    // Format: tabel_tugas_1004[baris, kolom]
    // - Baris (0 - 99) : Menampung hingga 100 tugas
    // - Kolom (0 - 4)  : 5 data atribut tugas:
    //   Kolom 0: ID Tugas
    //   Kolom 1: Judul Tugas
    //   Kolom 2: Mata Kuliah
    //   Kolom 3: Deadline
    //   Kolom 4: Status ("Belum Selesai" / "Selesai")
    // =============================================================================
    const int KAPASITAS_MAX_1004 = 100; // Maksimal 100 baris tugas
    const int JUMLAH_KOLOM_1004 = 5;    // 5 kolom data

    // Pengingat nomor kolom agar tidak bingung saat coding:
    const int KOLOM_ID_1004 = 0;
    const int KOLOM_JUDUL_1004 = 1;
    const int KOLOM_MATKUL_1004 = 2;
    const int KOLOM_DEADLINE_1004 = 3;
    const int KOLOM_STATUS_1004 = 4;

    // Tabel Array 2 Dimensi utama (Semua bertipe string)
    static string[,] data_tugas_1004 = new string[KAPASITAS_MAX_1004, JUMLAH_KOLOM_1004];

    // Variabel penghitung berapa banyak baris tugas yang sudah terisi
    // (Awalnya 0, bertambah +1 setiap ada tugas baru yang di-input)
    static int jumlah_tugas_1004 = 0;

    static void Main(string[] args)
    {
        // Variabel kontrol menu dan alur program utama
        bool berjalan_1004 = true;
        int pilihan_menu_1004 = 0;

        // =============================================================================
        // TAMPILAN AWAL DAN PERULANGAN MENU UTAMA
        // =============================================================================
        Console.WriteLine("==========================");
        Console.WriteLine("Management Tugas Mahasiswa");
        Console.WriteLine("==========================");

        // Perulangan 'while' berjalan selama variabel 'berjalan_1004' bernilai true.
        // Loop ini memastikan menu akan selalu muncul kembali setelah suatu fungsi selesai dijalankan.
        while (berjalan_1004)
        {
            // Menampilkan daftar menu pilihan kepada pengguna
            Console.WriteLine("\nSilahkan Pilih Menu Berikut : ");
            Console.WriteLine("1. Tambah Tugas");
            Console.WriteLine("2. Tampilkan Semua Tugas");
            Console.WriteLine("3. Ubah Tugas");
            Console.WriteLine("4. Hapus Tugas");
            Console.WriteLine("5. Cari Tugas");
            Console.WriteLine("6. Filter Tugas");
            Console.WriteLine("7. Keluar");
            Console.Write("Pilih Menu (1-7): ");

            // Penanganan error (Exception Handling) menggunakan try...catch:
            // Jika user menginput huruf/simbol saat diminta angka menu, program tidak akan crash
            try
            {
                pilihan_menu_1004 = int.Parse(Console.ReadLine() ?? "");
            }
            catch (FormatException)
            {
                Console.WriteLine("\n[Error] Input tidak valid! Masukkan angka antara 1 sampai 7.");
                continue; // Kembali ke awal perulangan while untuk menampilkan menu lagi
            }

            // Percabangan (Switch-Case) untuk memanggil fungsi sesuai nomor menu yang dipilih
            switch (pilihan_menu_1004)
            {
                case 1:
                    TambahTugas(); // Memanggil fungsi input tugas baru (Create)
                    break;
                case 2:
                    TampilkanSemuaTugas(); // Memanggil fungsi melihat seluruh tugas (Read)
                    break;
                case 3:
                    UbahTugas(); // Memanggil fungsi mengedit tugas yang ada (Update)
                    break;
                case 4:
                    HapusTugas(); // Memanggil fungsi menghapus tugas (Delete)
                    break;
                case 5:
                    CariTugas(); // Memanggil fungsi pencarian kata kunci (Searching)
                    break;
                case 6:
                    FilterTugas(); // Memanggil fungsi penyaringan & pengurutan (Filtering & Sorting)
                    break;
                case 7:
                    // Keluar dari aplikasi: ubah 'berjalan_1004' jadi false agar loop while berhenti
                    Console.WriteLine("\nTerima kasih telah menggunakan program ini. :)");
                    berjalan_1004 = false;
                    break;
                default:
                    // Jika angka yang diinput di luar range 1-7
                    Console.WriteLine("\n[Peringatan] Pilihan tidak valid! Pilih angka 1 sampai 7.");
                    break;
            }
        }
    }

    // =============================================================================
    // FUNGSI 1: TAMBAH TUGAS (CREATE)
    // Menambahkan baris tugas baru ke dalam tabel Array 2 Dimensi
    // =============================================================================
    static void TambahTugas()
    {
        Console.WriteLine("\n--- TAMBAH TUGAS BARU ---");

        // 1. Cek apakah kapasitas penyimpanan array masih tersedia
        if (jumlah_tugas_1004 >= KAPASITAS_MAX_1004)
        {
            Console.WriteLine("[Peringatan] Penyimpanan penuh! Tidak bisa menambah tugas lagi.");
            return; // Hentikan fungsi
        }

        Console.WriteLine("Silahkan Masukan Data Tugas Berikut : ");

        // 2. Minta input ID Tugas dan hapus spasi di awal/akhir (.Trim())
        Console.Write("ID Tugas (misal T01)  : ");
        string input_id_1004 = (Console.ReadLine() ?? "").Trim();

        // ---------------------------------------------------------------------
        // VALIDASI ID TUGAS (MENCEGAH DUPLIKAT & KOSONG):
        // ---------------------------------------------------------------------
        
        // Cek jika user mengosongkan ID Tugas
        if (string.IsNullOrWhiteSpace(input_id_1004))
        {
            Console.WriteLine("[Error] ID Tugas tidak boleh kosong! Penambahan dibatalkan.");
            return;
        }

        // Cek apakah ID Tugas sudah pernah ada di dalam tabel (Duplikat)
        for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
        {
            // Bandingkan ID yang diinput dengan ID yang sudah tersimpan di baris ke-i
            if (data_tugas_1004[i_1004, KOLOM_ID_1004].Trim().ToLower() == input_id_1004.ToLower())
            {
                Console.WriteLine("\n[Error] ID Tugas '" + input_id_1004 + "' sudah terdaftar!");
                Console.WriteLine("[Batal] Sistem otomatis membatalkan penambahan tugas ini.");
                return; // Langsung hentikan fungsi TambahTugas() agar data tidak tersimpan
            }
        }

        // 3. Minta input Judul Tugas
        Console.Write("Judul Tugas           : ");
        string input_judul_1004 = Console.ReadLine() ?? "";

        // 4. Minta input Nama Mata Kuliah
        Console.Write("Mata Kuliah           : ");
        string input_matkul_1004 = Console.ReadLine() ?? "";

        // 5. Minta input Tanggal Deadline
        Console.Write("Deadline (dd-mm-yyyy) : ");
        string input_deadline_1004 = Console.ReadLine() ?? "";

        // Validasi format tanggal menggunakan try...catch (Exception Handling):
        // Memastikan user memasukkan tanggal dengan format resmi "dd-MM-yyyy"
        try
        {
            input_deadline_1004 = DateTime.ParseExact(input_deadline_1004.Trim(), "dd-MM-yyyy", null).ToString("dd-MM-yyyy");
        }
        catch (FormatException)
        {
            Console.WriteLine("[Error] Format tanggal salah! Harus format dd-mm-yyyy (contoh: 13-12-2026).");
            return; // Batalkan input karena format tanggal salah
        }

        // 6. Atur status awal untuk tugas baru secara otomatis
        string status_awal_1004 = "Belum Selesai";

        // 7. Simpan seluruh data ke dalam tabel Array 2 Dimensi pada baris ke-[jumlah_tugas_1004]
        data_tugas_1004[jumlah_tugas_1004, KOLOM_ID_1004] = input_id_1004;
        data_tugas_1004[jumlah_tugas_1004, KOLOM_JUDUL_1004] = input_judul_1004;
        data_tugas_1004[jumlah_tugas_1004, KOLOM_MATKUL_1004] = input_matkul_1004;
        data_tugas_1004[jumlah_tugas_1004, KOLOM_DEADLINE_1004] = input_deadline_1004;
        data_tugas_1004[jumlah_tugas_1004, KOLOM_STATUS_1004] = status_awal_1004;

        // 8. Tambahkan penghitung baris tugas sebanyak +1 agar tugas berikutnya masuk ke baris selanjutnya
        jumlah_tugas_1004++;

        Console.WriteLine("\n[Sukses] Tugas berhasil ditambahkan ke daftar!");
    }

    // =============================================================================
    // FUNGSI 2: TAMPILKAN SEMUA TUGAS (READ)
    // Menampilkan seluruh baris tugas dalam format tabel konsol yang rapi
    // =============================================================================
    static void TampilkanSemuaTugas()
    {
        Console.WriteLine("\n--- DAFTAR SEMUA TUGAS ---");

        // 1. Cek apakah ada data tugas: jika tabel masih 0, hentikan fungsi
        if (jumlah_tugas_1004 == 0)
        {
            Console.WriteLine("[Info] Belum ada data tugas yang tersimpan.");
            return;
        }

        // 2. Cetak Header Tabel
        //    Format {0,-5} artinya kolom ke-0 rata kiri selebar 5 karakter
        //    Format {1,-30} artinya kolom ke-1 rata kiri selebar 30 karakter, dst.
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");
        Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |", 
            "ID", "JUDUL TUGAS", "MATA KULIAH", "DEADLINE", "STATUS");
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");

        // 3. Loop membaca baris dari baris index 0 sampai baris sebelum jumlah_tugas_1004
        for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
        {
            // Ambil data dari Array 2 Dimensi pada baris ke-i_1004
            string id_1004 = data_tugas_1004[i_1004, KOLOM_ID_1004];
            string judul_1004 = data_tugas_1004[i_1004, KOLOM_JUDUL_1004];
            string matkul_1004 = data_tugas_1004[i_1004, KOLOM_MATKUL_1004];
            string deadline_1004 = data_tugas_1004[i_1004, KOLOM_DEADLINE_1004];
            string status_1004 = data_tugas_1004[i_1004, KOLOM_STATUS_1004];

            // Cetak data baris tersebut ke dalam tabel
            Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |",
                id_1004, judul_1004, matkul_1004, deadline_1004, status_1004);
        }
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");
    }

    // =============================================================================
    // FUNGSI 3: UBAH TUGAS (UPDATE)
    // Mencari tugas berdasarkan ID lalu memperbarui informasi yang diinginkan
    // =============================================================================
    static void UbahTugas()
    {
        // 1. Cek apakah ada data tugas: jika tabel masih 0, batalkan proses ubah
        if (jumlah_tugas_1004 == 0)
        {
            Console.WriteLine("[Info] Belum ada data tugas yang dapat diubah.");
            return;
        }

        Console.WriteLine("\n--- UBAH TUGAS ---");
        Console.WriteLine("Daftar Tugas yang Tersedia:");

        // 2. Tampilkan tabel daftar tugas saat ini agar user tahu ID yang tersedia
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");
        Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |", 
            "ID", "JUDUL TUGAS", "MATA KULIAH", "DEADLINE", "STATUS");
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");

        for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
        {
            string id_1004 = data_tugas_1004[i_1004, KOLOM_ID_1004];
            string judul_1004 = data_tugas_1004[i_1004, KOLOM_JUDUL_1004];
            string matkul_1004 = data_tugas_1004[i_1004, KOLOM_MATKUL_1004];
            string deadline_1004 = data_tugas_1004[i_1004, KOLOM_DEADLINE_1004];
            string status_1004 = data_tugas_1004[i_1004, KOLOM_STATUS_1004];
  
            Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |",
                id_1004, judul_1004, matkul_1004, deadline_1004, status_1004);
        }
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");

        // 3. Minta input ID Tugas yang ingin diubah
        Console.Write("Masukkan ID Tugas yang ingin diubah: ");
        string id_tugas_1004 = (Console.ReadLine() ?? "").Trim();

        // ---------------------------------------------------------------------
        // PENCARIAN BARIS TUGAS BERDASARKAN ID (LINEAR SEARCH):
        // ---------------------------------------------------------------------
        
        // Siapkan penampung nomor baris. Awalnya -1 sebagai tanda "Belum Ketemu"
        int index_tugas_1004 = -1;

        // Loop memeriksa tabel baris demi baris dari atas (baris 0) sampai bawah
        for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
        {
            // Bandingkan ID baris ke-i dengan ID yang diketik user
            if (data_tugas_1004[i_1004, KOLOM_ID_1004].Trim().ToLower() == id_tugas_1004.ToLower())
            {
                index_tugas_1004 = i_1004; // Ketemu! Simpan nomor barisnya
                break;                     // Hentikan loop karena data sudah ditemukan
            }
        }

        // Pengecekan: jika index masih -1, berarti ID tidak ada di dalam array
        if (index_tugas_1004 == -1)
        {
            Console.WriteLine("[Error] Tugas dengan ID '" + id_tugas_1004 + "' tidak ditemukan.");
            return; // Batalkan proses ubah dan keluar dari fungsi
        }

        // 4. Jika ditemukan, tampilkan detail data lama tugas tersebut
        Console.WriteLine("\nData Tugas Saat Ini:");
        Console.WriteLine("ID Tugas    : " + data_tugas_1004[index_tugas_1004, KOLOM_ID_1004]);
        Console.WriteLine("Judul Tugas : " + data_tugas_1004[index_tugas_1004, KOLOM_JUDUL_1004]);
        Console.WriteLine("Mata Kuliah : " + data_tugas_1004[index_tugas_1004, KOLOM_MATKUL_1004]);
        Console.WriteLine("Deadline    : " + data_tugas_1004[index_tugas_1004, KOLOM_DEADLINE_1004]);
        Console.WriteLine("Status      : " + data_tugas_1004[index_tugas_1004, KOLOM_STATUS_1004]);

        // 5. Minta input data baru dari pengguna (bisa dikosongkan jika tidak ingin diubah)
        Console.WriteLine("\nMasukkan data baru (kosongkan / tekan ENTER langsung jika tidak ingin mengubah):");
        
        Console.Write("Judul Tugas Baru             : ");
        string judul_baru_1004 = (Console.ReadLine() ?? "").Trim();

        Console.Write("Mata Kuliah Baru             : ");
        string matkul_baru_1004 = (Console.ReadLine() ?? "").Trim();

        Console.Write("Deadline Baru (dd-mm-yyyy)   : ");
        string deadline_baru_1004 = (Console.ReadLine() ?? "").Trim();

        // Validasi format tanggal baru (hanya jika user mengetik deadline baru)
        if (!string.IsNullOrEmpty(deadline_baru_1004))
        {
            try
            {
                deadline_baru_1004 = DateTime.ParseExact(deadline_baru_1004, "dd-MM-yyyy", null).ToString("dd-MM-yyyy");
            }
            catch (FormatException)
            {
                Console.WriteLine("[Peringatan] Format tanggal baru salah! Perubahan deadline dibatalkan.");
                deadline_baru_1004 = ""; // Dikosongkan agar deadline lama tidak rusak
            }
        }

        Console.Write("Status Baru (Belum Selesai/Selesai): ");
        string status_baru_1004 = (Console.ReadLine() ?? "").Trim();

        // Validasi status baru (hanya jika user mengetik status baru)
        if (!string.IsNullOrEmpty(status_baru_1004))
        {
            try
            {
                status_baru_1004 = status_baru_1004.ToLower() switch
                {
                    "belum selesai" => "Belum Selesai",
                    "selesai" => "Selesai",
                    _ => throw new FormatException()
                };
            }
            catch (FormatException)
            {
                Console.WriteLine("[Peringatan] Format status salah! Harus 'Belum Selesai' atau 'Selesai'. Perubahan status dibatalkan.");
                status_baru_1004 = ""; // Dikosongkan agar status lama tidak rusak
            }
        }

        // -----------------------------------------------------------------------------
        // PROSES PENYIMPANAN DATA BARU:
        // Menggunakan '!string.IsNullOrEmpty(...)':
        // - Jika user mengisi data baru: array diperbarui dengan data baru.
        // - Jika user menekan ENTER (kosong): blok if dilewati, data lama tetap dipertahankan.
        // -----------------------------------------------------------------------------

        if (!string.IsNullOrEmpty(judul_baru_1004))
        {
            data_tugas_1004[index_tugas_1004, KOLOM_JUDUL_1004] = judul_baru_1004;
        }

        if (!string.IsNullOrEmpty(matkul_baru_1004))
        {
            data_tugas_1004[index_tugas_1004, KOLOM_MATKUL_1004] = matkul_baru_1004;
        }

        if (!string.IsNullOrEmpty(deadline_baru_1004))
        {
            data_tugas_1004[index_tugas_1004, KOLOM_DEADLINE_1004] = deadline_baru_1004;
        }

        if (!string.IsNullOrEmpty(status_baru_1004)) 
        {
            data_tugas_1004[index_tugas_1004, KOLOM_STATUS_1004] = status_baru_1004;
        }   
        
        Console.WriteLine("\n[Sukses] Data tugas berhasil diperbarui.");
    }

    // =============================================================================
    // FUNGSI 4: HAPUS TUGAS (DELETE)
    // Menghapus baris tugas dan menggeser baris di bawahnya naik ke atas (Array Shifting)
    // =============================================================================
    static void HapusTugas()
    {
        // 1. Cek apakah ada data tugas: jika tabel masih 0, hentikan fungsi
        if (jumlah_tugas_1004 == 0)
        {
            Console.WriteLine("[Info] Belum ada data tugas yang dapat dihapus.");
            return;
        }   
        
        Console.WriteLine("\n--- HAPUS TUGAS ---");
        Console.WriteLine("Daftar Tugas yang Tersedia:");

        // 2. Tampilkan tabel agar user dapat melihat ID tugas yang ingin dihapus
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");
        Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |", 
            "ID", "JUDUL TUGAS", "MATA KULIAH", "DEADLINE", "STATUS");
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");

        for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
        {
            string id_1004 = data_tugas_1004[i_1004, KOLOM_ID_1004];
            string judul_1004 = data_tugas_1004[i_1004, KOLOM_JUDUL_1004];
            string matkul_1004 = data_tugas_1004[i_1004, KOLOM_MATKUL_1004];
            string deadline_1004 = data_tugas_1004[i_1004, KOLOM_DEADLINE_1004];
            string status_1004 = data_tugas_1004[i_1004, KOLOM_STATUS_1004];
  
            Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |",
                id_1004, judul_1004, matkul_1004, deadline_1004, status_1004);
        }
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");

        // 3. Minta input ID Tugas yang ingin dihapus
        Console.Write("Masukkan ID Tugas yang ingin dihapus: ");
        string id_tugas_1004 = (Console.ReadLine() ?? "").Trim();
        
        // -----------------------------------------------------------------------------
        // ALGORITMA PENGHAPUSAN ELEMEN ARRAY (SHIFTING / PERGESERAN BARIS):
        // Pada Array murni, kita tidak bisa langsung melenyapkan satu kotak memori di tengah.
        // Solusinya: Timpa baris yang dihapus dengan baris di bawahnya (baris bawah geser naik).
        // -----------------------------------------------------------------------------

        // 4. Loop memeriksa baris demi baris dari baris 0 sampai baris tugas terakhir
        for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
        {
            // Cek apakah ID di baris ke-i_1004 cocok dengan ID yang ingin dihapus
            if (data_tugas_1004[i_1004, KOLOM_ID_1004].Trim().ToLower() == id_tugas_1004.ToLower())
            {
                // 5. Loop pergeseran baris (Shifting):
                //    Dimulai dari baris yang dihapus (j_1004 = i_1004) sampai baris sebelum terakhir (jumlah_tugas_1004 - 1).
                //    Kenapa sampai '- 1'? Karena kita mengambil data dari baris di bawahnya (j_1004 + 1).
                //    Jika sampai baris paling ujung, '+ 1' akan melewati batas array (IndexOutOfRangeException).
                for (int j_1004 = i_1004; j_1004 < jumlah_tugas_1004 - 1; j_1004++)
                {
                    // 6. Loop kolom (k_1004 dari 0 sampai 4):
                    //    Salin setiap isi kolom (ID, Judul, Matkul, Deadline, Status)
                    //    dari baris bawah (j_1004 + 1) untuk menimpa baris atasnya (j_1004)
                    for (int k_1004 = 0; k_1004 < JUMLAH_KOLOM_1004; k_1004++)
                    {
                        data_tugas_1004[j_1004, k_1004] = data_tugas_1004[j_1004 + 1, k_1004];
                    }
                }

                // 7. Kurangi penghitung total tugas aktif (-1) karena 1 tugas telah dihapus
                jumlah_tugas_1004--;

                // 8. Tampilkan pesan berhasil dan langsung akhiri fungsi HapusTugas()
                Console.WriteLine("\n[Sukses] Tugas dengan ID '" + id_tugas_1004 + "' berhasil dihapus.");
                return;
            }
        }

        // 9. Jika seluruh baris sudah diperiksa tapi ID tidak ditemukan:
        Console.WriteLine("\n[Error] ID Tugas '" + id_tugas_1004 + "' tidak ditemukan.");
    }

    // =============================================================================
    // FUNGSI 5: CARI TUGAS (SEARCHING - LINEAR SEARCH)
    // Mencari tugas berdasarkan kata kunci (ID atau Judul) tanpa terpengaruh huruf besar/kecil
    // =============================================================================
    static void CariTugas()
    {
        // 1. Cek apakah ada data tugas: jika kosong, hentikan fungsi
        if (jumlah_tugas_1004 == 0)
        {
            Console.WriteLine("[Info] Belum ada data tugas untuk dicari.");
            return;
        }

        Console.WriteLine("\n--- CARI TUGAS ---");
        Console.Write("Masukkan kata kunci pencarian (ID / Judul): ");
        // Ambil kata kunci pencarian, hilangkan spasi liar, dan ubah ke huruf kecil (.ToLower())
        string kata_kunci_1004 = (Console.ReadLine() ?? "").Trim().ToLower();

        // Variabel penanda (flag) untuk mencatat apakah ada tugas yang cocok
        bool ditemukan_1004 = false;

        Console.WriteLine("--------------------------------------------------------------------------------------------------------");
        Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |", 
            "ID", "JUDUL TUGAS", "MATA KULIAH", "DEADLINE", "STATUS");
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");

        // 2. Telusuri seluruh baris tabel dari baris 0 sampai jumlah_tugas_1004 - 1
        for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
        {
            // 3. Pencocokan String (.Contains):
            //    Mengecek apakah kata kunci terkandung di dalam ID ATAU di dalam Judul Tugas
            if (data_tugas_1004[i_1004, KOLOM_ID_1004].ToLower().Contains(kata_kunci_1004) ||
                data_tugas_1004[i_1004, KOLOM_JUDUL_1004].ToLower().Contains(kata_kunci_1004))
            {
                // 4. Jika cocok, cetak baris tugas tersebut ke dalam tabel
                Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |",
                    data_tugas_1004[i_1004, KOLOM_ID_1004],
                    data_tugas_1004[i_1004, KOLOM_JUDUL_1004],
                    data_tugas_1004[i_1004, KOLOM_MATKUL_1004],
                    data_tugas_1004[i_1004, KOLOM_DEADLINE_1004],
                    data_tugas_1004[i_1004, KOLOM_STATUS_1004]);
                
                ditemukan_1004 = true; // Tandai bahwa ada minimal 1 tugas yang cocok
            }
        }
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");

        // 5. Jika setelah loop selesai ternyata tidak ada satu pun tugas yang cocok
        if (!ditemukan_1004)
        {
            Console.WriteLine("[Info] Tidak ada tugas yang cocok dengan kata kunci '" + kata_kunci_1004 + "'.");
        }
    }

    // =============================================================================
    // FUNGSI 6: FILTER TUGAS (FILTERING & SORTING)
    // -----------------------------------------------------------------------------
    // Memiliki 2 opsi:
    // 1. Mengurutkan tugas berdasarkan deadline terdekat (Algoritma Bubble Sort)
    // 2. Menyaring tugas berdasarkan status tertentu ("Belum Selesai" / "Selesai")
    // =============================================================================
    static void FilterTugas()
    {
        // 1. Cek apakah ada data: jika tabel masih kosong, hentikan fungsi
        if (jumlah_tugas_1004 == 0)
        {
            Console.WriteLine("[Info] Belum ada data tugas untuk difilter.");
            return;
        }

        Console.WriteLine("\n--- FILTER TUGAS ---");
        Console.WriteLine("1. Urutkan berdasarkan Deadline terdekat");
        Console.WriteLine("2. Filter berdasarkan Status (Belum Selesai / Selesai)");
        Console.Write("Pilih opsi filter (1/2): ");
        string pilihan_1004 = (Console.ReadLine() ?? "").Trim();

        switch (pilihan_1004)
        {
            // =========================================================================
            // OPSI 1: MENGURUTKAN DEADLINE TERDEKAT (ALGORITMA BUBBLE SORT)
            // =========================================================================
            case "1":
                Console.WriteLine("\n--- DAFTAR TUGAS (URUT DEADLINE TERDEKAT) ---");

                // ---------------------------------------------------------------------
                // ILUSTRASI CARA KERJA ARRAY 'index_urut_1004':
                // ---------------------------------------------------------------------
                // Misalkan ada 3 tugas yang tersimpan di memori:
                // - Baris [0] : Tugas Alpro     (Deadline: 25-12-2026)
                // - Baris [1] : Kuis Matdis     (Deadline: 05-12-2026) -> Paling Dekat!
                // - Baris [2] : Laporan Fisika  (Deadline: 15-12-2026)
                //
                // Daripada menukar baris tabel 'data_tugas_1004' langsung (yang berat & merusak urutan ID),
                // kita buat array kecil 'index_urut_1004' berisi nomor barisnya saja:
                // Nilai Awal: index_urut_1004 = [0, 1, 2]
                // ---------------------------------------------------------------------
                int[] index_urut_1004 = new int[jumlah_tugas_1004];
                for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
                {
                    index_urut_1004[i_1004] = i_1004; // Mengisi angka: [0, 1, 2, ...]
                }

                // Format penulisan tanggal yang diharapkan dari user
                string[] format_tanggal_1004 = { "dd-MM-yyyy" };

                // ---------------------------------------------------------------------
                // PENJELASAN PERULANGAN BUBBLE SORT:
                // ---------------------------------------------------------------------
                // 1. Loop Luar (i_1004):
                //    Menentukan berapa kali penyisiran/putaran (Pass) harus dilakukan.
                //    Untuk N data, maksimal butuh N-1 kali putaran.
                //
                // 2. Loop Dalam (j_1004):
                //    Bertugas membandingkan 2 data yang bersebelahan: baris j dan baris j + 1.
                //    Kenapa batasnya '< jumlah_tugas - i - 1'?
                //    Karena di setiap putaran, data yang deadlinenya paling lama akan otomatis
                //    "mengapung" ke posisi paling akhir, jadi tidak perlu dicek ulang.
                //
                // CONTOH PROSES PERGESERAN DENGAN DATA DI ATAS:
                // - Cek 1: Bandingkan index[0] (25 Des) vs index[1] (05 Des)
                //          Karena 25 Des > 05 Des -> TUKAR!
                //          index_urut_1004 berubah jadi: [1, 0, 2]
                //
                // - Cek 2: Bandingkan index[1] (25 Des) vs index[2] (15 Des)
                //          Karena 25 Des > 15 Des -> TUKAR!
                //          index_urut_1004 berubah jadi: [1, 2, 0]
                //
                // HASIL AKHIR:
                // index_urut_1004 = [1, 2, 0]
                // Saat dicetak, sistem membaca: Baris 1 dulu (05 Des), lalu Baris 2 (15 Des), lalu Baris 0 (25 Des).
                // ---------------------------------------------------------------------
                for (int i_1004 = 0; i_1004 < jumlah_tugas_1004 - 1; i_1004++)
                {
                    for (int j_1004 = 0; j_1004 < jumlah_tugas_1004 - i_1004 - 1; j_1004++)
                    {           
                        DateTime tgl1_1004, tgl2_1004;

                        // Konversi string deadline baris j menjadi tipe DateTime agar bisa dibandingkan
                        if (!DateTime.TryParseExact(data_tugas_1004[index_urut_1004[j_1004], KOLOM_DEADLINE_1004],
                            format_tanggal_1004, System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out tgl1_1004))
                        {
                            // Jika format tanggal salah/gagal dikonversi, beri nilai tanggal maksimum
                            // agar tugas tersebut otomatis ditaruh di urutan paling belakang
                            tgl1_1004 = DateTime.MaxValue;
                        }

                        // Konversi string deadline baris j + 1
                        if (!DateTime.TryParseExact(data_tugas_1004[index_urut_1004[j_1004 + 1], KOLOM_DEADLINE_1004],
                            format_tanggal_1004, System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out tgl2_1004))
                        {
                            tgl2_1004 = DateTime.MaxValue;
                        }

                        // PROSES SWAP (TUKAR POSISI INDEKS):
                        // Jika tanggal tugas ke-j lebih lama daripada tugas ke-(j+1), tukar nomor barisnya
                        if (tgl1_1004 > tgl2_1004)
                        {
                            int temp_1004 = index_urut_1004[j_1004];
                            index_urut_1004[j_1004] = index_urut_1004[j_1004 + 1];
                            index_urut_1004[j_1004 + 1] = temp_1004;
                        }
                    }
                }

                // Cetak tabel hasil pengurutan:
                Console.WriteLine("--------------------------------------------------------------------------------------------------------");
                Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |", 
                    "ID", "JUDUL TUGAS", "MATA KULIAH", "DEADLINE", "STATUS");
                Console.WriteLine("--------------------------------------------------------------------------------------------------------");

                // Loop membaca baris sesuai urutan indeks yang telah diurutkan
                for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
                {
                    int baris_1004 = index_urut_1004[i_1004];
                    Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |",
                        data_tugas_1004[baris_1004, KOLOM_ID_1004],
                        data_tugas_1004[baris_1004, KOLOM_JUDUL_1004],
                        data_tugas_1004[baris_1004, KOLOM_MATKUL_1004],
                        data_tugas_1004[baris_1004, KOLOM_DEADLINE_1004],
                        data_tugas_1004[baris_1004, KOLOM_STATUS_1004]);
                }
                Console.WriteLine("--------------------------------------------------------------------------------------------------------");
                break;

            // =========================================================================
            // OPSI 2: FILTER DATA BERDASARKAN STATUS (DAN DIURUT DEADLINE TERDEKAT)
            // =========================================================================
            case "2":
                // 1. Tampilkan submenu untuk memilih status mana yang ingin dilihat
                Console.WriteLine("\nPilih Status yang Ingin Ditampilkan:");
                Console.WriteLine("1. Belum Selesai");
                Console.WriteLine("2. Selesai");
                Console.Write("Pilih (1/2): ");
                string status_pilihan_1004 = (Console.ReadLine() ?? "").Trim();

                // 2. Terjemahkan pilihan angka (1 atau 2) menjadi teks status yang sebenarnya
                string target_status_1004 = "";
                if (status_pilihan_1004 == "1")
                {
                    target_status_1004 = "Belum Selesai";
                }
                else if (status_pilihan_1004 == "2")
                {
                    target_status_1004 = "Selesai";
                }
                else
                {
                    // Validasi: jika user mengetik selain angka 1 atau 2, hentikan proses filter
                    Console.WriteLine("[Error] Pilihan status tidak valid.");
                    break;
                }

                // 3. Kumpulkan nomor baris tugas-tugas yang statusnya cocok ke dalam array sementara
                int[] index_status_1004 = new int[jumlah_tugas_1004];
                int total_cocok_1004 = 0;

                for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
                {
                    // Jika status di baris ke-i sesuai dengan status yang dicari
                    if (data_tugas_1004[i_1004, KOLOM_STATUS_1004].Trim().ToLower() == target_status_1004.ToLower())
                    {
                        index_status_1004[total_cocok_1004] = i_1004; // Catat nomor barisnya
                        total_cocok_1004++;                          // Tambah jumlah data yang cocok
                    }
                }

                // 4. Jika tidak ada tugas dengan status tersebut, beri tahu user
                if (total_cocok_1004 == 0)
                {
                    Console.WriteLine("\n[Info] Tidak ada tugas dengan status '" + target_status_1004 + "'.");
                    break;
                }

                // 5. Urutkan tugas yang statusnya cocok tadi berdasarkan DEADLINE TERDEKAT (Bubble Sort)
                string[] format_tgl_status_1004 = { "dd-MM-yyyy" };

                for (int i_1004 = 0; i_1004 < total_cocok_1004 - 1; i_1004++)
                {
                    for (int j_1004 = 0; j_1004 < total_cocok_1004 - i_1004 - 1; j_1004++)
                    {
                        DateTime tgl1_1004, tgl2_1004;

                        // Konversi deadline baris j
                        if (!DateTime.TryParseExact(data_tugas_1004[index_status_1004[j_1004], KOLOM_DEADLINE_1004],
                            format_tgl_status_1004, System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out tgl1_1004))
                        {
                            tgl1_1004 = DateTime.MaxValue;
                        }

                        // Konversi deadline baris j + 1
                        if (!DateTime.TryParseExact(data_tugas_1004[index_status_1004[j_1004 + 1], KOLOM_DEADLINE_1004],
                            format_tgl_status_1004, System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out tgl2_1004))
                        {
                            tgl2_1004 = DateTime.MaxValue;
                        }

                        // Jika tanggal tugas baris j lebih lama daripada j + 1, tukar posisi index (Swap)
                        if (tgl1_1004 > tgl2_1004)
                        {
                            int temp_1004 = index_status_1004[j_1004];
                            index_status_1004[j_1004] = index_status_1004[j_1004 + 1];
                            index_status_1004[j_1004 + 1] = temp_1004;
                        }
                    }
                }

                // 6. Cetak tabel hasil filter status (yang sudah terurut dari deadline terdekat)
                Console.WriteLine("\n--- DAFTAR TUGAS STATUS: " + target_status_1004.ToUpper() + " (URUT DEADLINE TERDEKAT) ---");
                Console.WriteLine("--------------------------------------------------------------------------------------------------------");
                Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |", 
                    "ID", "JUDUL TUGAS", "MATA KULIAH", "DEADLINE", "STATUS");
                Console.WriteLine("--------------------------------------------------------------------------------------------------------");

                for (int i_1004 = 0; i_1004 < total_cocok_1004; i_1004++)
                {
                    int baris_1004 = index_status_1004[i_1004];
                    Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |",
                        data_tugas_1004[baris_1004, KOLOM_ID_1004],
                        data_tugas_1004[baris_1004, KOLOM_JUDUL_1004],
                        data_tugas_1004[baris_1004, KOLOM_MATKUL_1004],
                        data_tugas_1004[baris_1004, KOLOM_DEADLINE_1004],
                        data_tugas_1004[baris_1004, KOLOM_STATUS_1004]);
                }
                Console.WriteLine("--------------------------------------------------------------------------------------------------------");
                break;

            default:
                Console.WriteLine("[Error] Pilihan menu tidak valid.");
                break;
        }
    }

}
