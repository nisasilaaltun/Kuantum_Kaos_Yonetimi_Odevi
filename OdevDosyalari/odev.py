import random
from abc import ABC, abstractmethod

# --- ÖZEL HATA ---
class KuantumCokusuException(Exception):
    def __init__(self, nesne_id):
        super().__init__(f"SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR... (Patlayan Nesne ID: {nesne_id})")

# --- ARAYÜZ (Simülasyon) ---
class IKritik(ABC):
    @abstractmethod
    def acil_durum_sogutmasi(self):
        pass

# --- SOYUT SINIF ---
class KuantumNesnesi(ABC):
    def __init__(self, id, stabilite, tehlike):
        self.id = id
        self._stabilite = stabilite  # Encapsulation için _ kullanıyoruz
        self.tehlike_seviyesi = tehlike

    @property
    def stabilite(self):
        return self._stabilite

    @stabilite.setter
    def stabilite(self, value):
        if value > 100:
            self._stabilite = 100
        else:
            self._stabilite = value
        
        if self._stabilite <= 0:
            raise KuantumCokusuException(self.id)

    @abstractmethod
    def analiz_et(self):
        pass

    def durum_bilgisi(self):
        return f"ID: {self.id} | Stabilite: %{self.stabilite:.2f} | Tehlike: {self.tehlike_seviyesi}"

# --- ALT SINIFLAR ---
class VeriPaketi(KuantumNesnesi):
    def __init__(self, id):
        super().__init__(id, 100, 1)

    def analiz_et(self):
        self.stabilite -= 5
        print("Veri içeriği okundu.")

class KaranlikMadde(KuantumNesnesi, IKritik):
    def __init__(self, id):
        super().__init__(id, 80, 5)

    def analiz_et(self):
        self.stabilite -= 15
        print("Karanlık Madde analiz edildi.")

    def acil_durum_sogutmasi(self):
        self.stabilite += 50
        print(f"{self.id} soğutuldu.")

class AntiMadde(KuantumNesnesi, IKritik):
    def __init__(self, id):
        super().__init__(id, 60, 9)

    def analiz_et(self):
        self.stabilite -= 25
        print("Evrenin dokusu titriyor...")

    def acil_durum_sogutmasi(self):
        self.stabilite += 50
        print(f"{self.id} soğutuldu.")

# --- MAIN LOOP ---
def main():
    envanter = []
    oyun_devam = True
    print("--- KUANTUM AMBARI VARDİYASI BAŞLADI ---")

    while oyun_devam:
        print("\nKUANTUM AMBARI KONTROL PANELİ")
        print("1. Yeni Nesne Ekle")
        print("2. Tüm Envanteri Listele")
        print("3. Nesneyi Analiz Et")
        print("4. Acil Durum Soğutması Yap")
        print("5. Çıkış")
        
        secim = input("Seçiminiz: ")

        try:
            if secim == "1":
                tur = random.randint(1, 3)
                yeni_id = f"NESNE-{random.randint(1000, 9999)}"
                if tur == 1: envanter.append(VeriPaketi(yeni_id))
                elif tur == 2: envanter.append(KaranlikMadde(yeni_id))
                else: envanter.append(AntiMadde(yeni_id))
                print(f"{yeni_id} eklendi.")

            elif secim == "2":
                print("\n--- DURUM RAPORU ---")
                for item in envanter:
                    print(item.durum_bilgisi())

            elif secim == "3":
                aid = input("ID Giriniz: ")
                bulundu = False
                for item in envanter:
                    if item.id == aid:
                        item.analiz_et()
                        bulundu = True
                        break
                if not bulundu: print("Nesne bulunamadı.")

            elif secim == "4":
                sid = input("ID Giriniz: ")
                bulundu = False
                for item in envanter:
                    if item.id == sid:
                        # Type Checking (isinstance)
                        if isinstance(item, IKritik):
                            item.acil_durum_sogutmasi()
                        else:
                            print("HATA: Bu nesne soğutulamaz! (IKritik değil)")
                        bulundu = True
                        break
                if not bulundu: print("Nesne bulunamadı.")

            elif secim == "5":
                oyun_devam = False
            else:
                print("Geçersiz Seçim")

        except KuantumCokusuException as e:
            print("\n*********************************")
            print(str(e))
            print("*********************************")
            oyun_devam = False

if __name__ == "__main__":
    main()
