using System;
using System.Collections.Generic;

namespace PerpustakaanMini
{
    class Buku
    {
        // Private fields (data hiding)
        private string judul;
        private string pengarang;
        private int tahunTerbit;

        // Properti dengan encapsulation (getter dan setter dengan validasi)
        public string Judul
        {
            get { return judul; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    judul = value;
                else
                    judul = "Judul tidak valid";
            }
        }

        public string Pengarang
        {
            get { return pengarang; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    pengarang = value;
                else
                    pengarang = "Pengarang tidak valid";
            }
        }

        public int TahunTerbit
        {
            get { return tahunTerbit; }
            set
            {
                if (value > 0 && value <= DateTime.Now.Year)
                    tahunTerbit = value;
                else
                    tahunTerbit = 0;
            }
        }

        // Constructor
        public Buku(string judul, string pengarang, int tahunTerbit)
        {
            Judul = judul;
            Pengarang = pengarang;
            TahunTerbit = tahunTerbit;
        }

        // Method untuk menampilkan info buku
        public void TampilkanInfo()
        {
            Console.WriteLine($"Judul: {Judul}, Pengarang: {Pengarang}, Tahun: {TahunTerbit}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Buku> daftarBuku = new List<Buku>();

            // Membuat objek buku
            Buku buku1 = new Buku("Laskar Pelangi", "Andrea Hirata", 2005);
            Buku buku2 = new Buku("Bumi", "Tere Liye", 2014);
            Buku buku3 = new Buku("Harry Potter", "J.K. Rowling", 1997);

            // Menambahkan buku ke daftar
            daftarBuku.Add(buku1);
            daftarBuku.Add(buku2);
            daftarBuku.Add(buku3);

            // Menampilkan daftar buku
            Console.WriteLine("Daftar Buku di Perpustakaan Mini:");
            foreach (var buku in daftarBuku)
            {
                buku.TampilkanInfo();
            }

            Console.ReadKey();
        }
    }
}
