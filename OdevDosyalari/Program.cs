using System;
using System.Collections.Generic;

namespace KuantumKaos
{
    
    public class KuantumCokusuException : Exception
    {
        public KuantumCokusuException(string id)
            : base($"SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR... (Patlayan Nesne ID: {id})") { }
    }

    
    public interface IKritik
    {
        void AcilDurumSogutmasi();
    }

    
    public abstract class KuantumNesnesi
    {
        public string ID { get; set; }
        private double _stabilite;
        public int TehlikeSeviyesi { get; set; }

        public double Stabilite
        {
            get { return _stabilite; }
            set
            {
                
                if (value > 100) _stabilite = 100;
                else _stabilite = value;

                
                if (_stabilite <= 0)
                {
                    throw new KuantumCokusuException(ID);
                }
            }
        }

        public KuantumNesnesi(string id, double stabilite, int tehlike)
        {
            ID = id;
            _stabilite = stabilite;
            TehlikeSeviyesi = tehlike;
        }

       
        public abstract void AnalizEt();

        public string DurumBilgisi()
        {
            return $"ID: {ID} | Stabilite: %{Stabilite:F2} | Tehlike: {TehlikeSeviyesi}";
        }
    }

    

    
    public class VeriPaketi : KuantumNesnesi
    {
        public VeriPaketi(string id) : base(id, 100, 1) { }

        public override void AnalizEt()
        {
            Stabilite -= 5;
            Console.WriteLine("Veri içeriği okundu.");
        }
    }

    
    public class KaranlikMadde : KuantumNesnesi, IKritik
    {
        public KaranlikMadde(string id) : base(id, 80, 5) { }

        public override void AnalizEt()
        {
            Stabilite -= 15;
            Console.WriteLine("Karanlık Madde analiz edildi.");
        }

        public void AcilDurumSogutmasi()
        {
            Stabilite += 50;
            Console.WriteLine($"{ID} soğutuldu. Stabilite arttı.");
        }
    }

    
    public class AntiMadde : KuantumNesnesi, IKritik
    {
        public AntiMadde(string id) : base(id, 60, 9) { }

        public override void AnalizEt()
        {
            Stabilite -= 25;
            Console.WriteLine("Analiz edildi...");
        }

        public void AcilDurumSogutmasi()
        {
            Stabilite += 50;
            Console.WriteLine($"{ID} soğutuldu. Kritik seviye düşürüldü.");
        }
    }

   
    class Program
    {
        static void Main(string[] args)
        {
            List<KuantumNesnesi> envanter = new List<KuantumNesnesi>();
            Random rnd = new Random();
            bool oyunDevam = true;

            Console.WriteLine("--- KUANTUM AMBARI VARDİYASI BAŞLADI ---");

            while (oyunDevam)
            {
                Console.WriteLine("\nKUANTUM AMBARI KONTROL PANELİ");
                Console.WriteLine("1. Yeni Nesne Ekle (Veri/Karanlık/Anti Madde)");
                Console.WriteLine("2. Tüm Envanteri Listele");
                Console.WriteLine("3. Nesneyi Analiz Et");
                Console.WriteLine("4. Acil Durum Soğutması Yap");
                Console.WriteLine("5. Çıkış");
                Console.Write("Seçiminiz: ");

                
                string secim = Console.ReadLine().Trim();

                try
                {
                    switch (secim)
                    {
                        case "1":
                           
                            int tur = rnd.Next(1, 4);
                            string yeniId = "NESNE-" + rnd.Next(1000, 9999);

                            if (tur == 1) envanter.Add(new VeriPaketi(yeniId));
                            else if (tur == 2) envanter.Add(new KaranlikMadde(yeniId));
                            else envanter.Add(new AntiMadde(yeniId));

                            Console.WriteLine($"\n>> BAŞARILI: {yeniId} ambara eklendi.");
                            break;

                        case "2":
                            Console.WriteLine("\n--- DURUM RAPORU ---");
                            if (envanter.Count == 0) Console.WriteLine("Depo şu an boş.");
                            foreach (var item in envanter)
                            {
                                Console.WriteLine(item.DurumBilgisi());
                            }
                            break;

                        case "3":
                            Console.Write("Analiz edilecek ID'yi girin (Örn: NESNE-1234): ");
                            string aId = Console.ReadLine().Trim(); 

                            var analizNesne = envanter.Find(x => x.ID == aId);

                            if (analizNesne != null)
                            {
                                analizNesne.AnalizEt();
                                Console.WriteLine($"Güncel Stabilite: %{analizNesne.Stabilite}");
                            }
                            else
                            {
                                
                                Console.WriteLine($"\n[HATA] '{aId}' bulunamadı.");
                                Console.WriteLine("Mevcut ID Listesi (Kopyalarken dikkat et):");
                                foreach (var n in envanter) Console.WriteLine(" -> " + n.ID);
                            }
                            break;

                        case "4":
                            Console.Write("Soğutulacak ID'yi girin: ");
                            string sId = Console.ReadLine().Trim(); 

                            var sogutNesne = envanter.Find(x => x.ID == sId);

                            if (sogutNesne != null)
                            {
                                
                                if (sogutNesne is IKritik kritikNesne)
                                {
                                    kritikNesne.AcilDurumSogutmasi();
                                }
                                else
                                {
                                    Console.WriteLine("\n[UYARI] Bu nesne soğutulamaz! (IKritik tipinde değil)");
                                }
                            }
                            else
                            {
                                
                                Console.WriteLine($"\n[HATA] '{sId}' bulunamadı.");
                                Console.WriteLine("Mevcut ID Listesi:");
                                foreach (var n in envanter) Console.WriteLine(" -> " + n.ID);
                            }
                            break;

                        case "5":
                            oyunDevam = false;
                            Console.WriteLine("Vardiya sonlandırıldı. Güle güle!");
                            break;

                        default:
                            Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                            break;
                    }
                }
                catch (KuantumCokusuException ex)
                {
                    
                    Console.WriteLine("\n*********************************");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("*********************************");
                    oyunDevam = false; 
                }
                catch (Exception ex)
                {
                    
                    Console.WriteLine($"Beklenmedik hata: {ex.Message}");
                }
            }
            // Program kapanmadan önce beklesin
            Console.WriteLine("Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}