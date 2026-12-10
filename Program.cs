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
    const int KAPASITAS_MAX_1004 = 100;
    const int JUMLAH_KOLOM_1004 = 5;

    const int KOLOM_ID_1004 = 0;
    const int KOLOM_JUDUL_1004 = 1;
    const int KOLOM_MATKUL_1004 = 2;
    const int KOLOM_DEADLINE_1004 = 3;
    const int KOLOM_STATUS_1004 = 4;

    static string[,] data_tugas_1004 = new string[KAPASITAS_MAX_1004, JUMLAH_KOLOM_1004];
    static int jumlah_tugas_1004 = 0;

    static void Main(string[] args_1004)
    {
        bool berjalan_1004 = true;
        int pilihan_menu_1004 = 0;

        Console.WriteLine("==========================");
        Console.WriteLine("Management Tugas Mahasiswa");
        Console.WriteLine("==========================");

        while (berjalan_1004)
        {
            Console.WriteLine("\nSilahkan Pilih Menu Berikut : ");
            Console.WriteLine("1. Tambah Tugas");
            Console.WriteLine("2. Tampilkan Semua Tugas");
            Console.WriteLine("3. Ubah Tugas");
            Console.WriteLine("4. Hapus Tugas");
            Console.WriteLine("5. Cari Tugas");
            Console.WriteLine("6. Filter Tugas");
            Console.WriteLine("7. Keluar");
            Console.Write("Pilih Menu (1-7): ");

            try
            {
                pilihan_menu_1004 = int.Parse(Console.ReadLine() ?? "");
            }
            catch (FormatException)
            {
                Console.WriteLine("\n[Error] Input tidak valid! Masukkan angka antara 1 sampai 7.");
                continue;
            }

            switch (pilihan_menu_1004)
            {
                case 1:
                    TambahTugas();
                    break;
                case 2:
                    TampilkanSemuaTugas();
                    break;
                case 3:
                    UbahTugas();
                    break;
                case 4:
                    HapusTugas();
                    break;
                case 5:
                    CariTugas();
                    break;
                case 6:
                    FilterTugas();
                    break;
                case 7:
                    Console.WriteLine("\nTerima kasih telah menggunakan program ini. :)");
                    berjalan_1004 = false;
                    break;
                default:
                    Console.WriteLine("\n[Peringatan] Pilihan tidak valid! Pilih angka 1 sampai 7.");
                    break;
            }
        }
    }

    static void TambahTugas()
    {
        Console.WriteLine("\n--- TAMBAH TUGAS BARU ---");

        if (jumlah_tugas_1004 >= KAPASITAS_MAX_1004)
        {
            Console.WriteLine("[Peringatan] Penyimpanan penuh! Tidak bisa menambah tugas lagi.");
            return;
        }

        Console.WriteLine("Silahkan Masukan Data Tugas Berikut : ");

        Console.Write("ID Tugas (misal T01)  : ");
        string input_id_1004 = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(input_id_1004))
        {
            Console.WriteLine("[Error] ID Tugas tidak boleh kosong! Penambahan dibatalkan.");
            return;
        }

        for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
        {
            if (data_tugas_1004[i_1004, KOLOM_ID_1004].Trim().ToLower() == input_id_1004.ToLower())
            {
                Console.WriteLine("\n[Error] ID Tugas '" + input_id_1004 + "' sudah terdaftar!");
                Console.WriteLine("[Batal] Sistem otomatis membatalkan penambahan tugas ini.");
                return;
            }
        }

        Console.Write("Judul Tugas           : ");
        string input_judul_1004 = Console.ReadLine() ?? "";

        Console.Write("Mata Kuliah           : ");
        string input_matkul_1004 = Console.ReadLine() ?? "";

        Console.Write("Deadline (dd-mm-yyyy) : ");
        string input_deadline_1004 = Console.ReadLine() ?? "";

        try
        {
            input_deadline_1004 = DateTime.ParseExact(input_deadline_1004.Trim(), "dd-MM-yyyy", null).ToString("dd-MM-yyyy");
        }
        catch (FormatException)
        {
            Console.WriteLine("[Error] Format tanggal salah! Harus format dd-mm-yyyy (contoh: 13-12-2026).");
            return;
        }

        string status_awal_1004 = "Belum Selesai";

        data_tugas_1004[jumlah_tugas_1004, KOLOM_ID_1004] = input_id_1004;
        data_tugas_1004[jumlah_tugas_1004, KOLOM_JUDUL_1004] = input_judul_1004;
        data_tugas_1004[jumlah_tugas_1004, KOLOM_MATKUL_1004] = input_matkul_1004;
        data_tugas_1004[jumlah_tugas_1004, KOLOM_DEADLINE_1004] = input_deadline_1004;
        data_tugas_1004[jumlah_tugas_1004, KOLOM_STATUS_1004] = status_awal_1004;

        jumlah_tugas_1004++;

        Console.WriteLine("\n[Sukses] Tugas berhasil ditambahkan ke daftar!");
    }

    static void TampilkanSemuaTugas()
    {
        Console.WriteLine("\n--- DAFTAR SEMUA TUGAS ---");

        if (jumlah_tugas_1004 == 0)
        {
            Console.WriteLine("[Info] Belum ada data tugas yang tersimpan.");
            return;
        }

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
    }

    static void UbahTugas()
    {
        if (jumlah_tugas_1004 == 0)
        {
            Console.WriteLine("[Info] Belum ada data tugas yang dapat diubah.");
            return;
        }

        Console.WriteLine("\n--- UBAH TUGAS ---");
        Console.WriteLine("Daftar Tugas yang Tersedia:");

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

        Console.Write("Masukkan ID Tugas yang ingin diubah: ");
        string id_tugas_1004 = (Console.ReadLine() ?? "").Trim();

        int index_tugas_1004 = -1;

        for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
        {
            if (data_tugas_1004[i_1004, KOLOM_ID_1004].Trim().ToLower() == id_tugas_1004.ToLower())
            {
                index_tugas_1004 = i_1004;
                break;
            }
        }

        if (index_tugas_1004 == -1)
        {
            Console.WriteLine("[Error] Tugas dengan ID '" + id_tugas_1004 + "' tidak ditemukan.");
            return;
        }

        Console.WriteLine("\nData Tugas Saat Ini:");
        Console.WriteLine("ID Tugas    : " + data_tugas_1004[index_tugas_1004, KOLOM_ID_1004]);
        Console.WriteLine("Judul Tugas : " + data_tugas_1004[index_tugas_1004, KOLOM_JUDUL_1004]);
        Console.WriteLine("Mata Kuliah : " + data_tugas_1004[index_tugas_1004, KOLOM_MATKUL_1004]);
        Console.WriteLine("Deadline    : " + data_tugas_1004[index_tugas_1004, KOLOM_DEADLINE_1004]);
        Console.WriteLine("Status      : " + data_tugas_1004[index_tugas_1004, KOLOM_STATUS_1004]);

        Console.WriteLine("\nMasukkan data baru (kosongkan / tekan ENTER langsung jika tidak ingin mengubah):");

        Console.Write("Judul Tugas Baru             : ");
        string judul_baru_1004 = (Console.ReadLine() ?? "").Trim();

        Console.Write("Mata Kuliah Baru             : ");
        string matkul_baru_1004 = (Console.ReadLine() ?? "").Trim();

        Console.Write("Deadline Baru (dd-mm-yyyy)   : ");
        string deadline_baru_1004 = (Console.ReadLine() ?? "").Trim();

        if (!string.IsNullOrEmpty(deadline_baru_1004))
        {
            try
            {
                deadline_baru_1004 = DateTime.ParseExact(deadline_baru_1004, "dd-MM-yyyy", null).ToString("dd-MM-yyyy");
            }
            catch (FormatException)
            {
                Console.WriteLine("[Peringatan] Format tanggal baru salah! Perubahan deadline dibatalkan.");
                deadline_baru_1004 = "";
            }
        }

        Console.Write("Status Baru (Belum Selesai/Selesai): ");
        string status_baru_1004 = (Console.ReadLine() ?? "").Trim();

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
                status_baru_1004 = "";
            }
        }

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

    static void HapusTugas()
    {
        if (jumlah_tugas_1004 == 0)
        {
            Console.WriteLine("[Info] Belum ada data tugas yang dapat dihapus.");
            return;
        }

        Console.WriteLine("\n--- HAPUS TUGAS ---");
        Console.WriteLine("Daftar Tugas yang Tersedia:");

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

        Console.Write("Masukkan ID Tugas yang ingin dihapus: ");
        string id_tugas_1004 = (Console.ReadLine() ?? "").Trim();

        for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
        {
            if (data_tugas_1004[i_1004, KOLOM_ID_1004].Trim().ToLower() == id_tugas_1004.ToLower())
            {
                for (int j_1004 = i_1004; j_1004 < jumlah_tugas_1004 - 1; j_1004++)
                {
                    for (int k_1004 = 0; k_1004 < JUMLAH_KOLOM_1004; k_1004++)
                    {
                        data_tugas_1004[j_1004, k_1004] = data_tugas_1004[j_1004 + 1, k_1004];
                    }
                }

                jumlah_tugas_1004--;

                Console.WriteLine("\n[Sukses] Tugas dengan ID '" + id_tugas_1004 + "' berhasil dihapus.");
                return;
            }
        }

        Console.WriteLine("\n[Error] ID Tugas '" + id_tugas_1004 + "' tidak ditemukan.");
    }

    static void CariTugas()
    {
        if (jumlah_tugas_1004 == 0)
        {
            Console.WriteLine("[Info] Belum ada data tugas untuk dicari.");
            return;
        }

        Console.WriteLine("\n--- CARI TUGAS ---");
        Console.Write("Masukkan kata kunci pencarian (ID / Judul): ");
        string kata_kunci_1004 = (Console.ReadLine() ?? "").Trim().ToLower();

        bool ditemukan_1004 = false;

        Console.WriteLine("--------------------------------------------------------------------------------------------------------");
        Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |",
            "ID", "JUDUL TUGAS", "MATA KULIAH", "DEADLINE", "STATUS");
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");

        for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
        {
            if (data_tugas_1004[i_1004, KOLOM_ID_1004].ToLower().Contains(kata_kunci_1004) ||
                data_tugas_1004[i_1004, KOLOM_JUDUL_1004].ToLower().Contains(kata_kunci_1004))
            {
                Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |",
                    data_tugas_1004[i_1004, KOLOM_ID_1004],
                    data_tugas_1004[i_1004, KOLOM_JUDUL_1004],
                    data_tugas_1004[i_1004, KOLOM_MATKUL_1004],
                    data_tugas_1004[i_1004, KOLOM_DEADLINE_1004],
                    data_tugas_1004[i_1004, KOLOM_STATUS_1004]);

                ditemukan_1004 = true;
            }
        }
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");

        if (!ditemukan_1004)
        {
            Console.WriteLine("[Info] Tidak ada tugas yang cocok dengan kata kunci '" + kata_kunci_1004 + "'.");
        }
    }

    static void FilterTugas()
    {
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
            case "1":
                Console.WriteLine("\n--- DAFTAR TUGAS (URUT DEADLINE TERDEKAT) ---");

                int[] index_urut_1004 = new int[jumlah_tugas_1004];
                for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
                {
                    index_urut_1004[i_1004] = i_1004;
                }

                string[] format_tanggal_1004 = { "dd-MM-yyyy" };

                for (int i_1004 = 0; i_1004 < jumlah_tugas_1004 - 1; i_1004++)
                {
                    for (int j_1004 = 0; j_1004 < jumlah_tugas_1004 - i_1004 - 1; j_1004++)
                    {
                        DateTime tgl1_1004, tgl2_1004;

                        if (!DateTime.TryParseExact(data_tugas_1004[index_urut_1004[j_1004], KOLOM_DEADLINE_1004],
                            format_tanggal_1004, System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out tgl1_1004))
                        {
                            tgl1_1004 = DateTime.MaxValue;
                        }

                        if (!DateTime.TryParseExact(data_tugas_1004[index_urut_1004[j_1004 + 1], KOLOM_DEADLINE_1004],
                            format_tanggal_1004, System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out tgl2_1004))
                        {
                            tgl2_1004 = DateTime.MaxValue;
                        }

                        if (tgl1_1004 > tgl2_1004)
                        {
                            int temp_1004 = index_urut_1004[j_1004];
                            index_urut_1004[j_1004] = index_urut_1004[j_1004 + 1];
                            index_urut_1004[j_1004 + 1] = temp_1004;
                        }
                    }
                }

                Console.WriteLine("--------------------------------------------------------------------------------------------------------");
                Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} | {3,-15} | {4,-15} |",
                    "ID", "JUDUL TUGAS", "MATA KULIAH", "DEADLINE", "STATUS");
                Console.WriteLine("--------------------------------------------------------------------------------------------------------");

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

            case "2":
                Console.WriteLine("\nPilih Status yang Ingin Ditampilkan:");
                Console.WriteLine("1. Belum Selesai");
                Console.WriteLine("2. Selesai");
                Console.Write("Pilih (1/2): ");
                string status_pilihan_1004 = (Console.ReadLine() ?? "").Trim();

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
                    Console.WriteLine("[Error] Pilihan status tidak valid.");
                    break;
                }

                int[] index_status_1004 = new int[jumlah_tugas_1004];
                int total_cocok_1004 = 0;

                for (int i_1004 = 0; i_1004 < jumlah_tugas_1004; i_1004++)
                {
                    if (data_tugas_1004[i_1004, KOLOM_STATUS_1004].Trim().ToLower() == target_status_1004.ToLower())
                    {
                        index_status_1004[total_cocok_1004] = i_1004;
                        total_cocok_1004++;
                    }
                }

                if (total_cocok_1004 == 0)
                {
                    Console.WriteLine("\n[Info] Tidak ada tugas dengan status '" + target_status_1004 + "'.");
                    break;
                }

                string[] format_tgl_status_1004 = { "dd-MM-yyyy" };

                for (int i_1004 = 0; i_1004 < total_cocok_1004 - 1; i_1004++)
                {
                    for (int j_1004 = 0; j_1004 < total_cocok_1004 - i_1004 - 1; j_1004++)
                    {
                        DateTime tgl1_1004, tgl2_1004;

                        if (!DateTime.TryParseExact(data_tugas_1004[index_status_1004[j_1004], KOLOM_DEADLINE_1004],
                            format_tgl_status_1004, System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out tgl1_1004))
                        {
                            tgl1_1004 = DateTime.MaxValue;
                        }

                        if (!DateTime.TryParseExact(data_tugas_1004[index_status_1004[j_1004 + 1], KOLOM_DEADLINE_1004],
                            format_tgl_status_1004, System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out tgl2_1004))
                        {
                            tgl2_1004 = DateTime.MaxValue;
                        }

                        if (tgl1_1004 > tgl2_1004)
                        {
                            int temp_1004 = index_status_1004[j_1004];
                            index_status_1004[j_1004] = index_status_1004[j_1004 + 1];
                            index_status_1004[j_1004 + 1] = temp_1004;
                        }
                    }
                }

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
