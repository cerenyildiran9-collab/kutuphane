namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             ﻿﻿===== KÜTÜPHANE SİSTEMİ =====
1. Yeni Kitap Ekle
2. Tüm Kitapları Listele
3. Kitap Ara (Ada göre)
4. Kitap Sil
5. Üye Ekle
6. Üyeleri Listele
7. Kitap Ödünç Ver
8. Ödünç Alınan Kitapları Listele
0. Çıkış
=============================
Seçiminiz:


Kullanılacak Yapılar ve Konular:

Class: Kitap, Uye, Kutuphane

List<T>: Kitap ve üye listeleri

If-Else: Kullanıcı seçimleri, doğrulamalar

Döngüler: Menü tekrarı, listeleme

Metotlar: Her işlem için ayrı metotlar

Try-Catch: Hata yönetimi (opsiyonel, zorluk arttırmak için)

Algoritmik düşünme: Arama, silme, koşullu listeleme

🧠 Algoritma Adımları:

Kitap sınıfını oluştur (ISBN, Ad, Yazar, Durum (Ödünçte mi?)).

Uye sınıfını oluştur (UyeNo, AdSoyad, AldigiKitaplar listesi).

Kutuphane sınıfı içinde List<Kitap> ve List<Uye> tanımla.

Menü yapısını oluştur.

Seçilen menüye göre ilgili metodu çağır.

Her işlem için:

Kitap ekleme: Kullanıcıdan bilgiler al, listeye ekle.

Listeleme: Kitap listesini ekrana yaz.

Arama: Ada göre kitap ara ve sonucu göster.

Silme: Kitap adı veya ISBN ile sil.

Üye ekleme / listeleme: Benzer şekilde üyeleri yönet.

Ödünç verme: Kitap müsaitse üyeye ata, durumu “ödünçte” yap.
             
             
             
             
             */
            List<Kitap> kitaps = new List<Kitap>();


            while (true)
            {
                Console.WriteLine("1-Kitap ekle \n2-Kitap Listele\n3Kitap Sil\n4-Kitap Ara\n5-Üye Ekleme/n6-ödünç Verme/nSeçiminiz:");
                int secim = Convert.ToInt32(Console.ReadLine());

                if (secim == 1)
                {
                    Kitap.ekle(kitaps);
                }
                else if (secim == 2)
                {
                    Kitap.kitaplistele(kitaps);
                }
                else if (secim == 3)
                {
                    Kitap.Sil(kitaps);

                }
                else if (secim == 4)
                {
                    Kitap.kitapara(kitaps);
                }
                else if (secim == 5)
                {
                    Kitap.üyeekleme(kitaps);
                }
                else if (secim == 6)
                {
                    Kitap.oduncverme(kitaps);
                }
            }

        }
    }


    class Kitap
    {
        int Barkod;
        string YazarAdi;
        string KitapAdi;
        bool oduncmu;

        public static void ekle(List<Kitap> kitaplar)
        {
            Kitap kitap = new Kitap();

            Console.WriteLine("Barkod:");
            kitap.Barkod = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Kitap Adı:");
            kitap.KitapAdi = Console.ReadLine();

            Console.WriteLine("Yazar Adı:");
            kitap.YazarAdi = Console.ReadLine();

            Console.WriteLine("Kitap Ödünç mü:");
            string cevap = Console.ReadLine();

            kitap.oduncmu = (cevap == "E");

            kitaplar.Add(kitap);

        }

        public static void kitaplistele(List<Kitap> kitaplar)
        {
            foreach (var item in kitaplar)
            {
                Console.WriteLine(item.Barkod);
                Console.WriteLine(item.KitapAdi);
                Console.WriteLine(item.YazarAdi);
            }

        }


        public static void Sil(List<Kitap> kitaplar)
        {
            kitaplistele(kitaplar);
            Console.WriteLine("Silinecek Kitap Barkod:");
            int barkod = Convert.ToInt32(Console.ReadLine());

            Kitap silinecek = kitaplar.Where(i => i.Barkod == barkod).FirstOrDefault();

            if (silinecek != null)
            {
                kitaplar.Remove(silinecek);
            }
            else
            {
                Console.WriteLine("Kitap Bulunamadı.");
            }

        }
        public static void kitapara(List<Kitap> kitaplar)
        {
            Console.WriteLine("Kitap adı:");
            string ad = Console.ReadLine();

        }
        public static void üyeekleme(List<Kitap> kitaplar) { }
        public static void oduncverme(List<Kitap> kitaplar) { }



    }
    class üye
    {
        internal string Ad;
        internal string Soyad;


        public üye(List<üye> üyes)
        {
            Console.WriteLine("Ad:");
            Ad = Console.ReadLine();

            Console.WriteLine("Soyad:");
            Soyad = Console.ReadLine();

        }

        class kütüphane
        {
            List<üye> üyes = new List<üye>();
            List<Kitap> kitaps = new List<Kitap>();

        }





    }
}
