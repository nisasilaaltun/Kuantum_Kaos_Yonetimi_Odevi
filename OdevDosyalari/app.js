const readline = require('readline');


const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout
});

const ask = (query) => new Promise((resolve) => rl.question(query, resolve));


class KuantumCokusuException extends Error {
    constructor(id) {
        super(`SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR... (Patlayan Nesne ID: ${id})`);
    }
}


class KuantumNesnesi {
    constructor(id, stabilite, tehlike) {
        if (this.constructor === KuantumNesnesi) {
            throw new Error("Abstract class cannot be instantiated.");
        }
        this.id = id;
        this._stabilite = stabilite;
        this.tehlikeSeviyesi = tehlike;
    }

    get stabilite() {
        return this._stabilite;
    }

    set stabilite(value) {
        if (value > 100) this._stabilite = 100;
        else this._stabilite = value;

        if (this._stabilite <= 0) {
            throw new KuantumCokusuException(this.id);
        }
    }

    analizEt() {
        throw new Error("Abstract method implemented.");
    }

    durumBilgisi() {
        return `ID: ${this.id} | Stabilite: %${this.stabilite.toFixed(2)} | Tehlike: ${this.tehlikeSeviyesi}`;
    }
}


const KritikMixin = {
    isKritik: true
};


class VeriPaketi extends KuantumNesnesi {
    constructor(id) {
        super(id, 100, 1);
        this.isKritik = false;
    }

    analizEt() {
        this.stabilite -= 5;
        console.log("Veri içeriği okundu.");
    }
}

class KaranlikMadde extends KuantumNesnesi {
    constructor(id) {
        super(id, 80, 5);
        Object.assign(this, KritikMixin);
    }

    analizEt() {
        this.stabilite -= 15;
        console.log("Karanlık Madde analiz edildi.");
    }

    acilDurumSogutmasi() {
        this.stabilite += 50;
        console.log(`${this.id} soğutuldu.`);
    }
}

class AntiMadde extends KuantumNesnesi {
    constructor(id) {
        super(id, 60, 9);
        Object.assign(this, KritikMixin);
    }

    analizEt() {
        this.stabilite -= 25;
        console.log("Analiz edildi...");
    }

    acilDurumSogutmasi() {
        this.stabilite += 50;
        console.log(`${this.id} soğutuldu.`);
    }
}


async function main() {
    let envanter = [];
    let oyunDevam = true;

    console.log("--- KUANTUM AMBARI VARDİYASI BAŞLADI ---");

    while (oyunDevam) {
        console.log("\nKUANTUM AMBARI KONTROL PANELİ");
        console.log("1. Yeni Nesne Ekle");
        console.log("2. Tüm Envanteri Listele");
        console.log("3. Nesneyi Analiz Et");
        console.log("4. Acil Durum Soğutmasi Yap");
        console.log("5. Çikiş");

        try {
            const secim = await ask("Seçiminiz: ");

            switch (secim) {
                case "1":
                    let tur = Math.floor(Math.random() * 3);
                    let yeniId = "NESNE-" + Math.floor(1000 + Math.random() * 9000);
                    if (tur === 0) envanter.push(new VeriPaketi(yeniId));
                    else if (tur === 1) envanter.push(new KaranlikMadde(yeniId));
                    else envanter.push(new AntiMadde(yeniId));
                    console.log(`${yeniId} eklendi.`);
                    break;

                case "2":
                    console.log("\n--- DURUM RAPORU ---");
                    envanter.forEach(n => console.log(n.durumBilgisi()));
                    break;

                case "3":
                    const aId = await ask("ID Giriniz: ");
                    const aNesne = envanter.find(n => n.id === aId);
                    if (aNesne) {
                        aNesne.analizEt();
                    } else {
                        console.log("Bulunamadi.");
                    }
                    break;

                case "4":
                    const sId = await ask("ID Giriniz: ");
                    const sNesne = envanter.find(n => n.id === sId);
                    if (sNesne) {
                        // Type Checking simulation
                        if (sNesne.isKritik) {
                            sNesne.acilDurumSogutmasi();
                        } else {
                            console.log("HATA: Bu nesne soğutulamaz!");
                        }
                    } else {
                        console.log("Bulunamadi.");
                    }
                    break;

                case "5":
                    oyunDevam = false;
                    rl.close();
                    break;

                default:
                    console.log("Geçersiz seçim.");
            }
        } catch (e) {
            if (e instanceof KuantumCokusuException) {
                console.log("\n*********************************");
                console.log(e.message);
                console.log("*********************************");
                oyunDevam = false;
                rl.close();
            } else {
                console.log("Hata:", e);
            }
        }
    }
}

main();