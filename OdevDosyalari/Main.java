import java.util.ArrayList;
import java.util.List;
import java.util.Random;
import java.util.Scanner;

// --- ÖZEL HATA ---
class KuantumCokusuException extends RuntimeException {
    public KuantumCokusuException(String id) {
        super("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR... (Patlayan Nesne ID: " + id + ")");
    }
}


interface IKritik {
    void AcilDurumSogutmasi();
}


abstract class KuantumNesnesi {
    protected String id;
    protected double stabilite;
    protected int tehlikeSeviyesi;

    public KuantumNesnesi(String id, double stabilite, int tehlike) {
        this.id = id;
        this.stabilite = stabilite;
        this.tehlikeSeviyesi = tehlike;
    }

    public String getId() { return id; }

    public double getStabilite() { return stabilite; }

    public void setStabilite(double value) {
        if (value > 100) this.stabilite = 100;
        else this.stabilite = value;

        if (this.stabilite <= 0) {
            throw new KuantumCokusuException(this.id);
        }
    }

    public abstract void AnalizEt();

    public String DurumBilgisi() {
        return "ID: " + id + " | Stabilite: %" + String.format("%.2f", stabilite) + " | Tehlike: " + tehlikeSeviyesi;
    }
}


class VeriPaketi extends KuantumNesnesi {
    public VeriPaketi(String id) { super(id, 100, 1); }

    @Override
    public void AnalizEt() {
        setStabilite(getStabilite() - 5);
        System.out.println("Veri içeriği okundu.");
    }
}

class KaranlikMadde extends KuantumNesnesi implements IKritik {
    public KaranlikMadde(String id) { super(id, 80, 5); }

    @Override
    public void AnalizEt() {
        setStabilite(getStabilite() - 15);
        System.out.println("Karanlık Madde analiz edildi.");
    }

    @Override
    public void AcilDurumSogutmasi() {
        setStabilite(getStabilite() + 50);
        System.out.println(id + " soğutuldu.");
    }
}

class AntiMadde extends KuantumNesnesi implements IKritik {
    public AntiMadde(String id) { super(id, 60, 9); }

    @Override
    public void AnalizEt() {
        setStabilite(getStabilite() - 25);
        System.out.println("Analiz edildi.");
    }

    @Override
    public void AcilDurumSogutmasi() {
        setStabilite(getStabilite() + 50);
        System.out.println(id + " soğutuldu.");
    }
}


public class Main {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        List<KuantumNesnesi> envanter = new ArrayList<>();
        Random rnd = new Random();
        boolean oyunDevam = true;

        System.out.println("--- KUANTUM AMBARI VARDİYASI BAŞLADI ---");

        while (oyunDevam) {
            System.out.println("\nKUANTUM AMBARI KONTROL PANELİ");
            System.out.println("1. Yeni Nesne Ekle");
            System.out.println("2. Tüm Envanteri Listele");
            System.out.println("3. Nesneyi Analiz Et");
            System.out.println("4. Acil Durum Soğutması Yap");
            System.out.println("5. Çıkış");
            System.out.print("Seçiminiz: ");

            String secim = scanner.next();

            try {
                switch (secim) {
                    case "1":
                        int tur = rnd.nextInt(3);
                        String yeniId = "NESNE-" + (1000 + rnd.nextInt(9000));
                        if (tur == 0) envanter.add(new VeriPaketi(yeniId));
                        else if (tur == 1) envanter.add(new KaranlikMadde(yeniId));
                        else envanter.add(new AntiMadde(yeniId));
                        System.out.println(yeniId + " eklendi.");
                        break;
                    case "2":
                        System.out.println("\n--- DURUM RAPORU ---");
                        for (KuantumNesnesi n : envanter) {
                            System.out.println(n.DurumBilgisi());
                        }
                        break;
                    case "3":
                        System.out.print("ID giriniz: ");
                        String aId = scanner.next();
                        boolean bulundu = false;
                        for (KuantumNesnesi n : envanter) {
                            if (n.getId().equals(aId)) {
                                n.AnalizEt();
                                bulundu = true;
                                break;
                            }
                        }
                        if (!bulundu) System.out.println("Bulunamadı.");
                        break;
                    case "4":
                        System.out.print("ID giriniz: ");
                        String sId = scanner.next();
                        boolean sBulundu = false;
                        for (KuantumNesnesi n : envanter) {
                            if (n.getId().equals(sId)) {
                                // Type Checking
                                if (n instanceof IKritik) {
                                    ((IKritik) n).AcilDurumSogutmasi();
                                } else {
                                    System.out.println("HATA: Bu nesne soğutulamaz!");
                                }
                                sBulundu = true;
                                break;
                            }
                        }
                        if (!sBulundu) System.out.println("Bulunamadı.");
                        break;
                    case "5":
                        oyunDevam = false;
                        break;
                    default:
                        System.out.println("Geçersiz.");
                }
            } catch (KuantumCokusuException e) {
                System.out.println("\n*********************************");
                System.out.println(e.getMessage().toUpperCase());
                System.out.println("*********************************");
                oyunDevam = false;
            }
        }
        scanner.close();
    }
}