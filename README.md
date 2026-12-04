# Kuantum Kaos Yönetimi

Kuantum Kaos Yönetimi, kuantum nesnelerinin envanterini takip etmek, nesnelerin stabilite durumlarını analiz etmek ve kritik nesneler için acil durum soğutması gerçekleştirmek amacıyla geliştirilmiş konsol tabanlı bir uygulamadır.

Proje; Nesne Yönelimli Programlama (OOP) kavramlarını farklı programlama dillerinde uygulamayı amaçlar. Aynı temel senaryo Java, C#, JavaScript ve Python dillerinde gerçekleştirilmiştir.

## Projenin Amacı

Kuantum ambarında bulunan farklı türdeki nesnelerin yönetilmesini sağlamak ve nesnelerin stabilitesi sıfıra veya altına düştüğünde özel bir hata mekanizmasıyla sistem çöküşünü yönetmek.

## Özellikler

- Rastgele tür ve benzersiz bir ID ile kuantum nesnesi oluşturma
- Envanterdeki nesneleri ve durum bilgilerini listeleme
- Seçilen nesneyi analiz ederek stabilitesini azaltma
- Kritik nesneler için acil durum soğutması uygulayarak stabiliteyi artırma
- Stabilite değerini %100 ile sınırlandırma
- Stabilite sıfıra veya altına düştüğünde `KuantumCokusuException` özel hatasını fırlatma ve simülasyonu sonlandırma
- Nesne türüne göre soğutma işleminin uygulanabilirliğini kontrol etme

## Kuantum Nesne Türleri

| Nesne Türü | Başlangıç Stabilitesi | Tehlike Seviyesi | Analiz Sonrası Stabilite Değişimi | Acil Soğutma |
|---|---:|---:|---:|---|
| Veri Paketi | %100 | 1 | -5 | Uygulanamaz |
| Karanlık Madde | %80 | 5 | -15 | +50 |
| Anti Madde | %60 | 9 | -25 | +50 |

Soğutma işlemi yalnızca `IKritik` arayüzünü uygulayan Karanlık Madde ve Anti Madde nesnelerinde kullanılabilir.

## Kullanılan OOP Kavramları

- **Soyutlama (Abstraction):** `KuantumNesnesi` soyut sınıfı ve analiz metodu
- **Kalıtım (Inheritance):** `VeriPaketi`, `KaranlikMadde` ve `AntiMadde` sınıflarının `KuantumNesnesi` sınıfından türetilmesi
- **Çok Biçimlilik (Polymorphism):** Farklı nesne türlerinin kendi `AnalizEt` / `analiz_et` davranışlarını gerçekleştirmesi
- **Arayüz (Interface):** Kritik nesneler için `IKritik` yapısı
- **Kapsülleme (Encapsulation):** Stabilite değerinin kontrollü özellik/getter-setter yapısıyla yönetilmesi
- **Özel Hata Yönetimi:** Stabilite kritik seviyeye düştüğünde `KuantumCokusuException` kullanılması

## Kullanılan Teknolojiler

- Java
- C#
- JavaScript (Node.js)
- Python 3

## Proje Yapısı

```text
Kuantum_Kaos_Yonetimi_Odevi-main/
├── OdevDosyalari/
│   ├── Main.java
│   ├── Program.cs
│   ├── app.js
│   └── odev.py
└── README.md
```

## Çalıştırma

İlgili dili çalıştırmak için bilgisayarınızda o dilin çalışma ortamının kurulu olması gerekir.

### Python

```bash
python OdevDosyalari/odev.py
```

### Java

```bash
cd OdevDosyalari
javac Main.java
java Main
```

### JavaScript (Node.js)

```bash
node OdevDosyalari/app.js
```

### C#

`Program.cs` dosyasını bir C# Console Application projesine ekleyerek Visual Studio veya .NET CLI üzerinden çalıştırabilirsiniz.

## Kullanım

Program başlatıldığında konsolda aşağıdaki menü görüntülenir:

1. Yeni Nesne Ekle
2. Tüm Envanteri Listele
3. Nesneyi Analiz Et
4. Acil Durum Soğutması Yap
5. Çıkış

Analiz veya soğutma işlemi için envanterde bulunan nesnenin ID bilgisi girilir. Nesne bulunamazsa kullanıcıya bilgi verilir. Soğutma işlemi kritik olmayan Veri Paketi üzerinde gerçekleştirilemez.

## Not

Bu proje, kuantum nesnelerini konu alan kurgusal bir senaryo üzerinden nesne yönelimli programlama ve hata yönetimi konularını örneklendiren bir konsol uygulamasıdır.
