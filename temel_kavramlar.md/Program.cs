namespace temel_kavramlar.md
{
    internal class Program
    {
        /*
        #BİLGİSAYAR BİLİMİ TEMELLERİ#
        => bilgisayarların nasıl çalıştığını ve yazılım–donanım etkileşimini
        anlamak için gereken ana kavramlardan oluşur.

  
        #CPU (Central Processing Unit): Bilgisayarın “beyni”, tüm hesaplamaları yapar.

        #Çekirdek (Core): CPU içindeki bağımsız işlem birimi.
             4 çekirdekli CPU → aynı anda 4 işlem yürütülebilir.

        #Soket (Socket): CPU’nun anakarta takıldığı fiziksel yuva.
            Aynı soket ≠ aynı CPU uyumluluğu (nesil farkı olabilir).

        #Önbellek (Cache): CPU’ya çok yakın, çok hızlı ama küçük bellek.
        Sık kullanılan verileri tutar.

        #Cache Miss
        CPU’nun aradığı veriyi cache’te bulamaması durumu.
        Türleri:
            Cold Miss: Veri ilk kez isteniyor.
            Capacity Miss: Cache küçük kaldı.
            Conflict Miss: Adres çakışması.
                👉 Cache miss = performans düşüşü
        #Hafıza (Memory – RAM)
        -Programlar çalışırken kullanılan geçici bellek
        -Hızlı ama kalıcı değil
        -Elektrik kesilirse veri silinir
        --> CPU → Cache → RAM → Disk (hız sıralaması)

        #Disk (Harddisk) : Kalıcı depolamadır.
        Türleri:
        HDD: Mekanik, yavaş
        SSD: Hızlı
        NVMe: Çok hızlı
        !!Programlar diskten RAM’e yüklenerek çalışır.

        #Swap/ Paging
        🔹 Paging
        -RAM, sayfalara (page) bölünür
        -Programlar sayfa sayfa RAM’e alınır.
        🔹 Swap
        -RAM dolunca, kullanılmayan veriler diskteki swap alanına taşınır.
        -Disk yavaş olduğu için:
            Fazla swap → sistem yavaşlar.

        #İşletim Sistemi (Windows, Linux, macOS)
        Donanım ile yazılım arasında köprü
        Görevleri:
        -CPU yönetimi
        -Bellek yönetimi
        -Dosya sistemi
        -Süreç yönetimi

        #Thread,Process
        🔹 Process (Süreç)
        -Çalışan bir program
        -Kendi bellek alanı vardır.
        🔹 Thread (İş Parçacığı)
        -Process içindeki daha küçük çalışma birimi
        -Aynı bellek alanını paylaşırlar.
        -Thread oluşturmak process’e göre daha ucuzdur.

        #Paralel Çalışan Programlar
        -Birden fazla çekirdeği aynı anda kullanır.
        Amaç:
        -Daha hızlı işlemdir.
        -Büyük problemleri bölmektir.
        -->Türleri:cData Parallelism,Task Parallelism
        ⚠️ Sorunlar: Race Condition,Deadlock,Senkronizasyon ihtiyacı

        #MPI, OpenMP Programları
        🔹 MPI (Message Passing Interface)
        -Dağıtık sistemler
        -Farklı bilgisayarlar arası haberleşme
        -Bellek paylaşımı yok
        -Süper bilgisayarlarda yaygın
        🔹 OpenMP
        -Paylaşımlı bellek
        -Tek bilgisayarda çok çekirdek
        -Derleyici direktifleri ile kolay paralellik

        #Executable (.exe), Binary, Betik (Script)
        -Executable (.exe): Çalıştırılabilir dosya (Windows)
        -Binary: Makine dili (0–1)
        -Script (Betik):Yorumlanır (Python, Bash) ve çalışmak için yorumlayıcı gerekir.

        #Yol (Path): Dosyanın sistemdeki adresidir.
        Türleri
        Absolute Path:
        --> C:\Program Files\App\app.exe
        -Relative Path:
        --> ./app.exe
        -PATH değişkeni:Komutların nerede aranacağını belirler
     
        #CPU-saat, İşlemci-saat, Çekirdek-saat
        -CPU-saat:Bir CPU’nun 1 saat çalışması
        Çekirdek-saat: 1 çekirdeğin 1 saat çalışması.
        -->Örnek: 4 çekirdek × 2 saat = 8 çekirdek-saat
        📌 Özellikle:
        Bulut bilişim,Süper bilgisayarlar,Faturalandırma.

         */



    }
}
