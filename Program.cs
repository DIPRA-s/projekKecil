using System;
using System.Collections.Generic;

namespace PerpustakaanMini
{
    // --- BASE CLASS ---
    class Buku
    {
        private string judul;
        private string pengarang;
        private int tahunTerbit;

        public string Judul
        {
            get { return judul; }
            set { judul = !string.IsNullOrWhiteSpace(value) ? value : "Judul tidak valid"; }
        }

        public string Pengarang
        {
            get { return pengarang; }
            set { pengarang = !string.IsNullOrWhiteSpace(value) ? value : "Pengarang tidak valid"; }
        }

        public int TahunTerbit
        {
            get { return tahunTerbit; }
            set { tahunTerbit = (value > 0 && value <= DateTime.Now.Year) ? value : 0; }
        }

        // Constructor 1
        public Buku(string judul, string pengarang, int tahunTerbit)
        {
            Judul = judul;
            Pengarang = pengarang;
            TahunTerbit = tahunTerbit;
        }

        // Constructor 2 (Overloading)
        public Buku(string judul, string pengarang)
        {
            Judul = judul;
            Pengarang = pengarang;
            TahunTerbit = DateTime.Now.Year;
        }

        // Virtual method for polymorphism
        public virtual void TampilkanInfo()
        {
            Console.WriteLine($"Judul: {Judul}, Pengarang: {Pengarang}, Tahun: {TahunTerbit}");
        }
    }

    // --- INHERITANCE: Subclass BukuFisik ---
    class BukuFisik : Buku
    {
        public int JumlahHalaman { get; set; }

        public BukuFisik(string judul, string pengarang, int tahunTerbit, int jumlahHalaman)
            : base(judul, pengarang, tahunTerbit)
        {
            JumlahHalaman = jumlahHalaman;
        }

        // Override method
        public override void TampilkanInfo()
        {
            base.TampilkanInfo();
            Console.WriteLine($"Jenis: Buku Fisik, Halaman: {JumlahHalaman}");
        }
    }

    // --- INHERITANCE: Subclass BukuDigital ---
    class BukuDigital : Buku
    {
        public string FormatFile { get; set; }

        public BukuDigital(string judul, string pengarang, int tahunTerbit, string formatFile)
            : base(judul, pengarang, tahunTerbit)
        {
            FormatFile = formatFile;
        }

        // Override method
        public override void TampilkanInfo()
        {
            base.TampilkanInfo();
            Console.WriteLine($"Jenis: Buku Digital, Format: {FormatFile}");
        }
    }

    // --- COMPOSITION: Class Perpustakaan punya banyak Buku ---
    class Perpustakaan
    {
        public string Nama { get; set; }
        public List<Buku> KoleksiBuku { get; set; }

        public Perpustakaan(string nama)
        {
            Nama = nama;
            KoleksiBuku = new List<Buku>();
        }

        public void TambahBuku(Buku buku)
        {
            KoleksiBuku.Add(buku);
        }

        public void TampilkanSemuaBuku()
        {
            Console.WriteLine($"\nDaftar Buku di {Nama}:");
            foreach (var buku in KoleksiBuku)
            {
                buku.TampilkanInfo();
                Console.WriteLine(); // Spasi antar buku
            }
        }
    }

    // --- PROGRAM UTAMA ---
    class Program
    {
        static void Main(string[] args)
        {
            // Membuat perpustakaan (composition)
            Perpustakaan perpustakaan = new Perpustakaan("Perpustakaan Mini");

            // Menambahkan berbagai jenis buku
            Buku buku1 = new Buku("Laskar Pelangi", "Andrea Hirata", 2005);
            Buku buku2 = new Buku("Bumi", "Tere Liye"); // constructor overloading
            BukuFisik bukuFisik = new BukuFisik("Harry Potter", "J.K. Rowling", 1997, 500);
            BukuDigital bukuDigital = new BukuDigital("E-Book C#", "John Doe", 2022, "PDF");

            // Tambahkan ke koleksi perpustakaan
            perpustakaan.TambahBuku(buku1);
            perpustakaan.TambahBuku(buku2);
            perpustakaan.TambahBuku(bukuFisik);
            perpustakaan.TambahBuku(bukuDigital);

            // Tampilkan semua buku
            perpustakaan.TampilkanSemuaBuku();

            Console.ReadKey();
        }
    }
}
