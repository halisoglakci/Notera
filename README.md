# Notera
BLM4581 Ağ Tabanlı Teknolojiler ve Uygulamaları Dersi Kapmasında Yapacağımız Proje


Drive: https://drive.google.com/drive/folders/1wiHNSs7pB4ySxKe5tf1hxLaWBxjMnEsd

<br>
<br>


## 1. Hafta – Planlama ve Proje Kurulumu

### Haftalık Planda Belirlenen Görevler

- Proje plan belgesinin düzenlenmesi.
- GitHub deposunun ve Google Drive klasörünün hazırlanması.
- ASP.NET Core MVC proje iskeletinin oluşturulması.
- README ve .gitignore dosyalarının hazırlanması.
- Veritabanı tablo taslağının gözden geçirilmesi.
- AudD API hakkında teknik araştırma yapılması.

### Gerçekleştirilen Çalışmalar

- Projenin amacı, kapsamı, kullanılacak teknolojiler ve dokuz haftalık geliştirme planı belirlendi.
- Halis tarafından Notera GitHub deposu oluşturuldu ve README ile `.gitignore` dosyaları hazırlandı.
- Proje belgelerinin ve haftalık çalışmaların paylaşılabilmesi için Google Drive klasörü hazırlandı.
- Alper tarafından .NET 10 kullanılarak `Notera.Web` isimli ASP.NET Core MVC projesinin temel yapısı oluşturuldu.
- Model, View ve Controller katmanlarından oluşan MVC mimarisinin temel altyapısı hazırlandı.
- `Program.cs` dosyasında MVC servisleri ve varsayılan yönlendirme yapısı yapılandırıldı.
- Halis tarafından `Views/Home/Index.cshtml` dosyasındaki varsayılan ana sayfa kaldırılarak Notera'ya özel karşılama ekranı tasarlandı.
- Ana sayfaya uygulamanın amacını açıklayan metinler ve müzik tanıma butonunun ilk görsel taslağı eklendi.
- `_Layout.cshtml` dosyasında uygulama başlığı ve marka adı Notera'ya uygun şekilde düzenlendi.
- Veritabanında kullanılacak tablolar ve ilişkiler üzerine planlama yapıldı.
- Müzik tanıma özelliğinde kullanılabilecek AudD API hakkında teknik araştırma yapıldı.

### Karşılaşılan Sorunlar ve Çözümleri

- ASP.NET Core MVC'nin varsayılan başlangıç arayüzünün proje amacına uygun olmaması nedeniyle ana sayfa ve ortak sayfa düzeni Notera'ya özel olarak düzenlendi.
- Web ve mobil projelerinin daha düzenli yönetilebilmesi için ayrı GitHub depoları kullanılmasına karar verildi.


<br>
<br>


## 2. Hafta – Veritabanı Altyapısı

### Haftalık Planda Belirlenen Görevler

- PostgreSQL bağlantısının kurulması.
- Entity Framework Core paketlerinin eklenmesi.
- Temel veri modellerinin oluşturulması.
- Tablolar arasındaki ilişkilerin tanımlanması.
- İlk migration işlemlerinin gerçekleştirilmesi.

### Gerçekleştirilen Çalışmalar

Bu haftanın geliştirmeleri Alper Karan tarafından gerçekleştirildi.

- PostgreSQL üzerinde `NoteraDb` veritabanı için bağlantı altyapısı hazırlandı.
- Entity Framework Core ve Npgsql paketleri projeye eklenerek ASP.NET Core ile PostgreSQL arasındaki veri erişim altyapısı oluşturuldu.
- `Data/AppDbContext.cs` dosyası oluşturularak veritabanı tablolarının uygulama üzerinden yönetilmesi sağlandı.
- Projenin temel veri modelleri oluşturuldu:

| Model | Görevi |
|---|---|
| `Song.cs` | Şarkı adı, sanatçı, albüm ve YouTube bağlantısı bilgilerinin saklanması. |
| `Instrument.cs` | Enstrüman adı ve açıklamasının saklanması. |
| `Note.cs` | Şarkıya ve enstrümana ait nota içeriğinin ve karar sesinin saklanması. |

- Songs, Instruments ve Notes tabloları arasındaki bire-çok ilişkiler tanımlandı.
- Her nota kaydının bir şarkıya ve bir enstrümana bağlı olması sağlandı.
- İlişkili şarkı veya enstrüman silindiğinde ilgili nota kayıtlarının da silinmesini sağlayan Cascade Delete yapısı oluşturuldu.
- `InitialCreate` isimli ilk migration oluşturularak veritabanı tablolarının, birincil anahtarların ve yabancı anahtarların oluşturulmasına yönelik altyapı tamamlandı.

**PostgreSQL bağlantısı – Program.cs**

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
```

Bu yapı, PostgreSQL bağlantı bilgilerini uygulamanın yapılandırmasından alarak Entity Framework Core üzerinden veritabanı erişimini sağlar.

**Tablolar arasındaki ilişkiler – Models/Note.cs**

```csharp
public int SongId { get; set; }
public Song? Song { get; set; }

public int InstrumentId { get; set; }
public Instrument? Instrument { get; set; }
```

Bu yapı, her nota kaydının ilgili şarkı ve enstrüman ile ilişkilendirilmesini sağlar. Böylece bir şarkıya farklı enstrümanlar için nota içerikleri eklenebilir.

### Karşılaşılan Sorunlar ve Çözümleri

Bu hafta kapsamında belgelenmiş önemli bir teknik sorun bulunmamaktadır.


<br>
<br>


