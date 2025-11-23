
//4kkatmandan olusan bir mimarı kuracaz
//düzenli modüler oluyor
//katmanları solution sağtık yapıp class library olarak oluşturucaz 
//ilki entity katmanı projeye  ait olan entityler olacak
//veri tabanı ile ilgili sınıfların tutulduğu katman

//ikincisi data access katmanı veri tabanı işlemlerinin yapıldığı katman

//üçüncüsü businesslayer katmanı iş kurallarının yazıldığı katman,lojik sorguların yazıldığı katman

//dördüncüsü presentation/UI katmanı kullanıcı arayüzünün yazıldığı katman
//winforms,asp.net,blazor,angular react vs   kullanabilirsin ben winforms kullanıcam


//prjeye katman ekleme için solution explorer dan sağ tıklayıp add new project diyoruz 
//sonra proje türü olarak class library seçiyoruz
//sonra projeye isim veriyoruz mesela entity layer
//sonra projeye sağ tıklayıp add referance diyoruz ve diğer katmanları seçiyoruz

//concrete klasörü c# de somut ifadeler içindir genelde sınıflar burada tutulur
//katagori ürün müşteri sipariş  4tablomuz olacak   
//sql üzerinde tabloları olusturmıcaz c# üzerinde sınıfları oluşturucaz.
//bu olaya code first deniyor

//category sınıfı oluşturucaz
// category id,adı, durumu sütünları karşılıgı burda olacak

//normalde veri tabanından veri çekmek istediğimizde sqlde tablo olusturup c# da query bazlı çekiyorduk
//ama code first de önce c# da sınıfları oluşturup sonra bu sınıfl üzerinden veri tabanı tablolarını oluşturuyoruz
//tablo>query>c# kodu
//c# class oluşturup ordan veri tabanı tablosu oluşturuyoruz
//class-->veri tabanı tablosu
//property-->sütun(column)

//access modifier erişim belirleyici(public,private,internal,protected)-->
//classların erişim belirleyicisi
//public:her yerden erişilebilir
//private:sadece tanımlandığı sınıf içerisinden erişilebilir
//internal:sadece tanımlandığı proje/katman içerisinden erişilebilir
//protected:sadece tanımlandığı sınıfta ve o sınıftan kalıtım alan sınıflardan erişilebilir

/*
 field,variable,property
    field:alan,veri tutucu
örnek:
    private int x;  //field
direk olarak class ın içinde tanımlanırSA değere (değişkenlere) field denir üzerine gelinde field yazar

    variable:değişken
örnek: bir değer metodun içinde tanımlanırsa değişkene variable denir

    void metod1()
    {
        int z = 5; //variable
    }
    property:özellik
örnek:
    public int y { get; set; } //property
 */

/* codefirst yaklaşımında değerler veri tabanına gçönderilirken property olarak kullanılır
 * get almak set ise değer atamak için kullanılır


 */
//classlar ilgili tablolara ait sütünları yada ilgili propertyleri tutar
//herbir classı sadece o sınıfla ilgili olan propertlerle eşleştirmeliyiz
//bunada solid prensipleri içinde single responsibility principle tek sorumluluk ilkesi olarak geçer
//her sınıfın tek bir görevi olmalı
//

/*
 solıd prensipleri
    S:Single Responsibility Principle (Tek Sorumluluk İLKESİ)-->her sınıfın tek bir görevi olmalı 
     // bir metod,sınıf yada modülün bağlı oldugu alanda  sadece bir tane sorumluluğu olmalı tek işlem yapmalı
     //örnegin =bir metodun toplamamı yapıyor sadece toplama yapmalı hem aritmetik işlemler hemde veri tabanı işlemleri yapmamalı
      //bir sınıf hem customer bilgilerini tutup hemde ürün bilgilerini tutmamalıayrı tutulmalı

    O:Open/Closed Principle (Açık/Kapalı Prensibi)
    L:Liskov Substitution Principle (Liskov Yerine Geçme Prensibi)
    I:Interface Segregation Principle (Arayüz Ayrımı Prensibi)
    D:Dependency Inversion Principle (Bağımlılıkların Tersine Çevrilmesi Prensibi)
 */
// TABLOLAR İÇİN AYRI AYRI CLASSLAR OLUŞTURDUK,PROPERTYLERİ TANIMLADIK, 
// İLŞKİLERİ TANIMLADIK, SONRA CONTEXT OLUŞTURDUK,DATABASE BAĞLANTISını kurduk
//migration(göç)--> vstudio dan database oluşturup değer taşıma işlemi göç ettirme işlemi
//vsiualdan sqle veritabanı oluşturma işlemi arasında migration işlemi yapılır

//migration baglantısı işlemi için--c#dan database ekleme güncelleme işlemi
//package manager console açılır 
//default project kısmından data access layer seçilir.Context sınıfının bulunduğu katman seçilir
//enable-migrations  migration işlemlerini aktif etmek
//AutomaticMigrationsEnabled true yapılır. yönlendiriyor otomatik
//sonra update-database yazılır ve veri tabanı oluşturulur
//dataaccesslayer katmanında migrations/configuration.cs olusr.codfirstle geldi
//sqlde tablolar ve kolonlar gelmiştir sonradan bir kolon eklersek c#da
//tekrar aktifleştirmeye gerek yok direk add-migration komutu ile ekleyebiliriz
//add - migration mig1 yazdık mig1 istediğimiz isim olabilir
//202511222332283_mig1 .cs dosyası oluşur
//bu  cs dosyasında up ve down methodları oluşur
//up methodu veritabanında yapılacak değişiklikleri içerir down methodu ise yapılan değişiklikleri geri almak için kullanılır
//update-database komutu ile veritabanına yansıtılır


//migration yaptıktan sonra abstract klasörü oluşturucaz not 2de 