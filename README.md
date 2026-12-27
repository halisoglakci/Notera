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


## 3. Hafta – Şarkı Yönetimi ve Web API

### Haftalık Planda Belirlenen Görevler

- Şarkı ekleme, listeleme, detay görüntüleme, güncelleme ve silme işlemlerinin geliştirilmesi.
- ASP.NET Core Web API üzerinden Songs CRUD endpointlerinin oluşturulması.
- API işlemlerinin Swagger üzerinden test edilmesi.

### Gerçekleştirilen Çalışmalar

Bu haftanın geliştirmeleri Halis Oğlakcı tarafından gerçekleştirildi.

- PostgreSQL veritabanı yerel geliştirme ortamında çalıştırıldı ve Entity Framework Core migration işlemleri uygulandı.
- `SongController.cs` dosyasında `SongsController` sınıfı oluşturularak şarkı yönetimi için REST API geliştirildi.
- Veritabanı işlemlerinde Entity Framework Core ve asenkron metotlar kullanıldı.
- Şarkı yönetimi için aşağıdaki API endpointleri oluşturuldu:

| HTTP Metodu | Endpoint | Görevi |
|---|---|---|
| GET | `/api/songs` | Tüm şarkıları listeleme |
| GET | `/api/songs/{id}` | Belirli bir şarkıyı görüntüleme |
| POST | `/api/songs` | Yeni şarkı ekleme |
| PUT | `/api/songs/{id}` | Mevcut şarkıyı güncelleme |
| DELETE | `/api/songs/{id}` | Şarkı silme |

- Swashbuckle.AspNetCore paketi projeye eklenerek Swagger arayüzü yapılandırıldı.
- API endpointleri Swagger üzerinden test edildi ve işlemlerin PostgreSQL veritabanına doğru şekilde yansıdığı SQL sorgularıyla doğrulandı.
- API işlemlerinde uygun HTTP durum kodlarının döndürülmesi sağlandı.
- Veritabanı parolası `appsettings.json` dosyasından kaldırılarak User Secrets üzerinden yönetilmeye başlandı.

**Şarkı ekleme işlemi – Controllers/SongController.cs**

```csharp
[HttpPost]
public async Task<ActionResult<Song>> CreateSong(Song song)
{
    song.Id = 0;
    song.CreatedAt = DateTime.UtcNow;
    song.Notes = new List<Note>();

    _context.Songs.Add(song);
    await _context.SaveChangesAsync();

    return CreatedAtAction(nameof(GetSong), new { id = song.Id }, song);
}
```

`CreateSong()` metodu, yeni şarkıyı PostgreSQL veritabanına kaydeder ve başarılı işlem sonucunda 201 Created durum kodunu döndürür.

**Swagger yapılandırması – Program.cs**

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

Bu yapı, geliştirme ortamında API endpointlerinin Swagger üzerinden görüntülenmesini ve test edilmesini sağlar.

### Karşılaşılan Sorunlar ve Çözümleri

- PostgreSQL sunucusunun yerel geliştirme ortamında çalıştırılması ve bağlantı ayarlarının yapılandırılması sırasında yaşanan sorunlar `pg_ctl` komutları ve bağlantı ayarlarının düzenlenmesiyle çözüldü.
- Terminal ve PostgreSQL üzerinde Türkçe karakterlerin görüntülenmesinde yaşanan sorunlar UTF-8 karakter kodlaması kullanılarak giderildi.
- Veritabanı parolasının kaynak kod içerisinde tutulmasından kaynaklanan güvenlik riski User Secrets kullanılarak giderildi.


<br>
<br>


## 4. Hafta – MVC Arayüzü ve Proje Sunumu

### Haftalık Planda Belirlenen Görevler

- Şarkı listeleme ve detay sayfalarının oluşturulması.
- Temel responsive arayüz düzenlemelerinin yapılması.
- Çalışan veritabanı ve API yapısının gösterilmesi.
- Müzik tanıma sistemine yönelik ilk testlerin gerçekleştirilmesi.
- Sınıf içi proje sunumunun yapılması.

### Gerçekleştirilen Çalışmalar

Bu haftanın yazılım geliştirmeleri Alper Karan tarafından gerçekleştirildi.

- `SongMvcController.cs` dosyası oluşturularak PostgreSQL veritabanındaki şarkıların MVC arayüzünde görüntülenmesi sağlandı.
- Şarkı kütüphanesi oluşturularak şarkı adı, sanatçı ve albüm bilgilerine göre arama özelliği geliştirildi.
- Şarkı detay sayfasında şarkı bilgileri, YouTube videosu ve enstrümanlara ait nota içeriklerinin görüntülenmesi sağlandı.
- YouTube bağlantılarının sayfa içerisinde oynatılabilmesi için embed URL dönüşümü gerçekleştirildi.
- Ana sayfa yeniden tasarlandı ve uygulamanın çalışma aşamalarını açıklayan bölümler oluşturuldu.
- Bootstrap kullanılarak responsive sayfa düzenleri oluşturuldu.
- `_Layout.cshtml` dosyasında navigasyon menüsü, renk paleti ve ortak sayfa tasarımı güncellendi.
- AudD müzik tanıma servisi için `IAudDService` ve `AudDService` yapıları oluşturuldu.
- `/api/recognition/identify` endpointi geliştirilerek ses dosyalarının harici müzik tanıma servisine gönderilebilmesi sağlandı.
- AudD tarafından döndürülen şarkı bilgilerinin PostgreSQL veritabanındaki kayıtlarla eşleştirilmesi için temel algoritma geliştirildi.
- API anahtarının User Secrets üzerinden okunması sağlandı.
- Müzik tanıma istekleri için 10 MB dosya boyutu sınırı, 20 saniye zaman aşımı ve dakikada en fazla 6 istek sınırı tanımlandı.

**Şarkı detaylarının ilişkili verilerle getirilmesi – Controllers/SongMvcController.cs**

```csharp
var song = await _context.Songs
    .AsNoTracking()
    .Include(s => s.Notes)
        .ThenInclude(n => n.Instrument)
    .FirstOrDefaultAsync(s => s.Id == id);
```

`Details()` metodu içerisindeki bu yapı, seçilen şarkının nota kayıtlarını ve bu notalara ait enstrüman bilgilerini ilişkili olarak veritabanından getirir.

**AudD API entegrasyonu – Services/AudDService.cs**

```csharp
using var formData = new MultipartFormDataContent();
formData.Add(new StringContent(apiToken), "api_token");

var streamContent = new StreamContent(audioStream);
streamContent.Headers.ContentType = new MediaTypeHeaderValue(
    string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);

var safeFileName = string.IsNullOrWhiteSpace(fileName) ? "recording.webm" : fileName;
formData.Add(streamContent, "file", safeFileName);

using var response = await _httpClient.PostAsync(AudDEndpoint, formData, cancellationToken);
```

`RecognizeAsync()` metodu içerisindeki bu yapı, ses dosyasını ve API anahtarını multipart/form-data formatında AudD servisine göndererek müzik tanıma işlemini başlatır.

### Karşılaşılan Sorunlar ve Çözümleri

- Harici müzik tanıma servisinde oluşabilecek bağlantı hataları ve zaman aşımı durumları için hata yönetimi geliştirildi.
- AudD API kullanım kotasının kontrolsüz tüketilmesini önlemek amacıyla Rate Limiter mekanizması eklendi.
- Geçersiz veya desteklenmeyen ses dosyalarının işlenmesini önlemek için dosya boyutu ve uzantı kontrolleri oluşturuldu.
- Tanınan şarkıların veritabanındaki kayıtlarla eşleştirilmesinde büyük/küçük harf farklılıklarını azaltmak amacıyla normalizasyon ve kısmi eşleştirme yöntemleri kullanıldı.


<br>
<br>


## 5. Hafta – Müzik Tanıma Sistemi

### Haftalık Planda Belirlenen Görevler

- Ses örneği kaydetme ve dosya yükleme özelliklerinin geliştirilmesi.
- ASP.NET Core üzerinden harici müzik tanıma API entegrasyonunun gerçekleştirilmesi.
- API sonuçlarının işlenmesi.
- Tanınan şarkıların veritabanındaki kayıtlarla eşleştirilmesi.

### Gerçekleştirilen Çalışmalar

**Halis Oğlakcı**

- Ana sayfaya ses dosyası yükleme formu ve mikrofon ile ses kaydetme alanı eklendi.
- `recognition.js` dosyası oluşturularak frontend ve backend arasındaki müzik tanıma entegrasyonu gerçekleştirildi.
- MediaRecorder API kullanılarak tarayıcı üzerinden ses kaydetme özelliği geliştirildi.
- Ses kaydının 10 saniye sonunda otomatik veya kullanıcı tarafından manuel olarak durdurulması sağlandı.
- Kaydedilen ses parçalarının birleştirilerek ses dosyasına dönüştürülmesi sağlandı.
- Mikrofon kayıtları ve yüklenen ses dosyaları için ortak API gönderim fonksiyonu oluşturuldu.
- Tanınan şarkının adı, sanatçısı ve albüm bilgilerinin sonuç kartında görüntülenmesi sağlandı.
- Veritabanında eşleşen şarkılar için detay sayfasına yönlendirme özelliği geliştirildi.
- Müzik tanıma işlemi sırasında butonların devre dışı bırakılması ve kullanıcıya işlem durumunun bildirilmesi sağlandı.
- Veritabanı eşleştirme algoritması boşluk farklılıklarını da dikkate alacak şekilde geliştirildi.

**Alper Karan**

- Dördüncü haftada oluşturulan AudD backend altyapısıyla beşinci haftanın müzik tanıma entegrasyonuna temel oluşturuldu.
- Ses dosyalarının AudD API'ye gönderilmesi ve dönen JSON yanıtlarının işlenmesi sağlandı.
- API anahtarının User Secrets üzerinden yönetilmesi sağlandı.
- Dosya doğrulama, istek sınırlandırma ve hata yönetimi mekanizmaları hazırlandı.
- Tanınan şarkıların veritabanındaki kayıtlarla eşleştirilmesi için temel algoritma oluşturuldu.

**Ses dosyasının backend'e gönderilmesi – wwwroot/js/recognition.js**

```javascript
const formData = new FormData();
formData.append("audioFile", audioFile);

const response = await fetch("/api/recognition/identify", {
    method: "POST",
    body: formData,
});
```

`recognizeAudio()` fonksiyonu içerisindeki bu yapı, mikrofon ile kaydedilen veya kullanıcı tarafından yüklenen ses dosyasının ortak müzik tanıma endpointine gönderilmesini sağlar.

**Veritabanı eşleştirme iyileştirmesi – Services/AudDService.cs**

```csharp
var compactTitle = normalizedTitle.Replace(" ", "");
var compactArtist = normalizedArtist.Replace(" ", "");

matchedSong ??= await _context.Songs
    .AsNoTracking()
    .FirstOrDefaultAsync(s =>
        s.Title.ToLower().Replace(" ", "") == compactTitle &&
        s.Artist.ToLower().Replace(" ", "") == compactArtist,
        cancellationToken);
```

`RecognizeAsync()` metodu içerisindeki bu yapı, şarkı ve sanatçı adlarındaki boşluk farklılıklarını yok sayarak veritabanı eşleştirmesinin daha başarılı gerçekleştirilmesini sağlar.

### Karşılaşılan Sorunlar ve Çözümleri

- Mikrofon ile kaydedilen ses dosyalarının parametre içeren MIME türleri nedeniyle oluşan hata, `MediaTypeHeaderValue.Parse()` kullanılarak çözüldü.
- AudD tarafından döndürülen şarkı ve sanatçı adlarındaki boşluk farklılıklarından kaynaklanan eşleştirme sorunları normalizasyon algoritmasının geliştirilmesiyle giderildi.
- Mikrofon erişimi ve ses kaydı sırasında oluşabilecek hatalar için hata yönetimi ve mikrofon kaynaklarının serbest bırakılması mekanizmaları oluşturuldu.
- API istek sınırının aşılması durumunda kullanıcıya bilgilendirme mesajı gösterilmesi sağlandı.


<br>
<br>


## 6. Hafta – Enstrüman ve Nota Sistemi

### Haftalık Planda Belirlenen Görevler

- Enstrüman ve nota yönetimi için API endpointlerinin geliştirilmesi.
- Şarkıların enstrümanlara ait nota içerikleriyle ilişkilendirilmesi.
- Enstrüman seçim arayüzünün oluşturulması.
- Nota içeriklerinin web arayüzünde görüntülenmesi.

### Gerçekleştirilen Çalışmalar

**Halis Oğlakcı**

- `InstrumentController.cs` ve `NoteController.cs` dosyaları oluşturularak enstrüman ve nota yönetimi için CRUD API işlemleri geliştirildi.
- Şarkıya ait enstrümanların listelenmesi ve seçilen enstrümana ait nota içeriğinin getirilmesi için özel API endpointleri oluşturuldu.
- Nota içeriklerinin MusicXML formatında saklanmasına karar verildi.
- Nota ekleme ve güncelleme işlemlerinde temel MusicXML format kontrolü geliştirildi.
- Geçersiz şarkı ve enstrüman ID'lerinin kullanılmasını ve aynı şarkı-enstrüman çifti için tekrarlı nota eklenmesini önleyen kontroller oluşturuldu.
- Nota kaydı bulunan enstrümanların API üzerinden yanlışlıkla silinmesi engellendi.
- `Instrument.cs` modeline `ImageUrl` alanı eklendi ve `AddInstrumentImageUrl` migration işlemi oluşturuldu.
- Gitar, piyano ve bağlama için enstrüman görselleri projeye eklendi.
- `DbSeeder.cs` dosyası oluşturularak başlangıç şarkılarının, enstrümanların ve örnek MusicXML içeriklerinin otomatik eklenmesi sağlandı.
- `Program.cs` dosyasında uygulama başlatıldığında Seeder işleminin çalıştırılması sağlandı.

**Alper Karan**

- Şarkı detay sayfasında enstrüman seçim kartları oluşturuldu.
- Şarkıya ait enstrümanların API üzerinden dinamik olarak getirilmesi sağlandı.
- Enstrüman kartlarında enstrüman adı, görseli ve karar sesi bilgilerinin görüntülenmesi sağlandı.
- OpenSheetMusicDisplay (OSMD) kütüphanesi projeye entegre edildi.
- Seçilen enstrümana ait MusicXML içeriğinin API üzerinden alınarak porte üzerinde görselleştirilmesi sağlandı.
- İlk enstrümanın otomatik seçilmesi ve aktif enstrüman kartının vurgulanması sağlandı.
- Nota görüntüleme alanına yakınlaştırma, uzaklaştırma ve yakınlaştırmayı sıfırlama özellikleri eklendi.
- Ham MusicXML içeriğinin görüntülenebilmesi için kaynak gösterme butonu oluşturuldu.
- Nota yükleme, boş içerik ve hata durumları için kullanıcı bilgilendirme mekanizmaları geliştirildi.

**Geliştirilen API endpointleri**

| HTTP Metodu | Endpoint | Görevi |
|---|---|---|
| GET | `/api/instruments` | Enstrümanları listeleme |
| GET | `/api/instruments/{id}` | Enstrüman detayını getirme |
| POST | `/api/instruments` | Enstrüman ekleme |
| PUT | `/api/instruments/{id}` | Enstrüman güncelleme |
| DELETE | `/api/instruments/{id}` | Enstrüman silme |
| GET | `/api/notes` | Notaları listeleme |
| GET | `/api/notes/{id}` | Nota detayını getirme |
| GET | `/api/notes/song/{songId}` | Şarkıya ait enstrümanları ve nota bilgilerini listeleme |
| GET | `/api/notes/song/{songId}/instrument/{instrumentId}` | Seçilen enstrümana ait notayı getirme |
| POST | `/api/notes` | Nota ekleme |
| PUT | `/api/notes/{id}` | Nota güncelleme |
| DELETE | `/api/notes/{id}` | Nota silme |

**Otomatik başlangıç verilerinin oluşturulması – Data/DbSeeder.cs**

```csharp
var exists = await context.Notes.AnyAsync(n =>
    n.SongId == testSong.Id &&
    n.InstrumentId == dbInstrument.Id);

if (!exists)
{
    context.Notes.Add(new Note
    {
        SongId = testSong.Id,
        InstrumentId = dbInstrument.Id,
        Key = "C",
        Content = CreateSampleMusicXml(instrument.Name)
    });
}
```

`SeedAsync()` metodu içerisindeki bu yapı, mevcut kayıtları kontrol ederek tekrarlı nota eklenmesini önler. Şarkı ve enstrüman ID'lerinin dinamik olarak alınması sayesinde farklı yerel veritabanlarında doğru ilişkiler kurulur. `CreateSampleMusicXml()` metodu ile örnek nota içerikleri MusicXML formatında oluşturulur.

**MusicXML nota görselleştirme – Views/Songs/Details.cshtml**

```javascript
if (!osmd) {
    osmd = new opensheetmusicdisplay.OpenSheetMusicDisplay(osmdCanvas, {
        autoResize: true,
        backend: "svg",
        drawTitle: true,
        drawPartNames: true
    });
}

await osmd.load(musicXml);
osmd.Zoom = currentZoom;
osmd.render();
```

`selectInstrument()` fonksiyonu içerisindeki bu yapı, API üzerinden alınan MusicXML içeriğini OpenSheetMusicDisplay kullanarak görsel nota gösterimine dönüştürür.

### Karşılaşılan Sorunlar ve Çözümleri

- Farklı nota gösterim biçimlerinin ortak bir arayüzde görüntülenebilmesi için MusicXML formatı standart olarak belirlendi.
- MusicXML içeriklerinin ham metin olarak görüntülenmesi yerine OpenSheetMusicDisplay kütüphanesi kullanılarak porte üzerinde görselleştirilmesi sağlandı.
- Farklı geliştirme ortamlarında şarkı ve enstrüman ID'lerinin değişebilmesi nedeniyle Seeder içerisinde sabit ID yerine dinamik ID kullanıldı.
- Uygulamanın yeniden başlatılması sırasında başlangıç verilerinin tekrarlı eklenmesini önlemek için `AnyAsync()` kontrolleri kullanıldı.
- Geçersiz XML içeriklerinin nota olarak kaydedilmesini önlemek amacıyla temel MusicXML format doğrulaması geliştirildi.


<br>
<br>


## 7. Hafta – Kullanıcı Yönetimi ve Favoriler

### Haftalık Planda Belirlenen Görevler

- Kullanıcı kayıt ve giriş sisteminin geliştirilmesi.
- Kimlik doğrulama ve rol tabanlı yetkilendirme işlemlerinin gerçekleştirilmesi.
- Kullanıcıların şarkıları favorilerine ekleyebilmesi ve kaldırabilmesi.
- Favori şarkıların kullanıcıya özel listelenmesi.

### Gerçekleştirilen Çalışmalar

**Halis Oğlakcı**

- ASP.NET Core Identity altyapısı projeye entegre edildi.
- ApplicationUser modeli oluşturuldu ve Identity tabloları migration ile PostgreSQL veritabanına eklendi.
- Kullanıcı kayıt, giriş ve çıkış işlemleri geliştirildi.
- Cookie tabanlı oturum yönetimi gerçekleştirildi.
- Admin ve User rolleri oluşturularak rol tabanlı yetkilendirme sağlandı.
- Şarkı, enstrüman ve nota API'lerindeki veri değiştirme işlemleri yönetici yetkisiyle sınırlandırıldı.
- CSRF koruması, parola güvenlik kuralları, hesap kilitleme ve form doğrulamaları uygulandı.
- Yönetici hesap bilgilerinin User Secrets üzerinden yönetilmesi sağlandı.
- Ana sayfa, şarkı kütüphanesi, şarkı detay ve nota görüntüleme arayüzleri yenilendi.

**Rol Tabanlı Yetkilendirme ve CSRF Koruması – `SongController.cs`**

```csharp
[HttpPost]
[Authorize(Roles = "Admin")]
[ValidateAntiForgeryToken]
public async Task<ActionResult<Song>> CreateSong(
    Song song,
    [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
```

CreateSong metodunda şarkı ekleme işlemi yalnızca yönetici yetkisine sahip kullanıcılarla sınırlandırıldı ve CSRF token doğrulaması eklendi.

**Alper Karan**

- Favorite modeli oluşturularak kullanıcı ve şarkı tablolarıyla ilişkilendirildi.
- Favoriler tablosu migration ile PostgreSQL veritabanına eklendi.
- Favori ekleme, kaldırma, listeleme ve favori durumunu kontrol etme API'leri geliştirildi.
- Kullanıcıya özel favoriler sayfası oluşturuldu.
- Şarkı detay sayfasına favori ekleme ve kaldırma butonları eklendi.
- Navigasyon menüsüne oturum açmış kullanıcılar için Favoriler bağlantısı eklendi.
- Favoriler API'sinde Cookie ve JWT kimlik doğrulama desteği sağlanarak web ve mobil uygulamaların ortak favoriler altyapısını kullanması sağlandı.

**Tekrarlı Favori Kayıtlarının Engellenmesi – `AppDbContext.cs`**

```csharp
entity.HasIndex(f => new { f.UserId, f.SongId }).IsUnique();
```

OnModelCreating metodunda UserId ve SongId alanları üzerinde benzersiz bileşik indeks oluşturularak aynı kullanıcının aynı şarkıyı birden fazla kez favorilerine eklemesi engellendi.

### Karşılaşılan Sorunlar ve Çözümleri

- Yerel HTTP geliştirme ortamında güvenli Cookie ayarları nedeniyle antiforgery hatasıyla karşılaşıldı. Cookie güvenlik politikası yerel HTTP/HTTPS uyumunu sağlayacak şekilde güncellendi.
- Web ve mobil uygulamaların farklı kimlik doğrulama yöntemleri kullanması nedeniyle Favoriler API'si her iki kimlik doğrulama yöntemini destekleyecek şekilde düzenlendi.


<br>
<br>


## 8. Hafta – Yönetici Paneli ve Veri Yönetimi

### Haftalık Planda Belirlenen Görevler

- Yönetici panelinin oluşturulması.
- Şarkı, enstrüman ve nota yönetim işlemlerinin geliştirilmesi.
- Form doğrulamalarının ve yetkilendirme kontrollerinin gerçekleştirilmesi.
- Web arayüzünün farklı ekran boyutlarına uyumluluğunun kontrol edilmesi.

### Gerçekleştirilen Çalışmalar

**Halis Oğlakcı**

- Yalnızca Admin rolüne sahip kullanıcıların erişebildiği yönetici paneli oluşturuldu.
- Toplam şarkı, enstrüman ve nota sayılarının veritabanından dinamik olarak getirildiği yönetim ekranı geliştirildi.
- Şarkı ekleme, listeleme, düzenleme, silme ve arama işlemleri gerçekleştirildi.
- Şarkı yönetim formlarına zorunlu alan, karakter sınırı ve YouTube bağlantısı doğrulamaları eklendi.
- Veri değiştiren işlemlerde AntiForgeryToken ile CSRF koruması sağlandı.
- Yönetici paneli ve şarkı detay ekranlarında responsive tasarım iyileştirmeleri yapıldı.
- Nota görüntüleme ekranındaki yakınlaştırma kontrolleri düzenlendi.

**Sunucu Taraflı Form Doğrulaması – `AdminSongController.cs`**

```csharp
if (!ModelState.IsValid)
{
    return View(model);
}
```

`Create()` metodu içerisinde kullanılan bu yapı ile doğrulama kurallarına uymayan verilerin veritabanına kaydedilmesi engellendi.

**Alper Karan**

- Enstrüman ekleme, listeleme, düzenleme, silme ve arama işlemleri geliştirildi.
- Enstrüman adı, açıklaması ve görsel bilgilerinin yönetilebildiği formlar oluşturuldu.
- Nota ekleme, listeleme, düzenleme, silme ve arama işlemleri gerçekleştirildi.
- Şarkı, enstrüman ve ton bilgilerinin belirlenebildiği nota yönetim ekranları oluşturuldu.
- MusicXML dosyası yükleme ve doğrudan XML içeriği girme özellikleri eklendi.
- Dosya uzantısı, dosya boyutu ve XML içerik doğrulamaları gerçekleştirildi.
- Enstrüman ve nota yönetim ekranları mevcut yönetici paneli tasarımına entegre edildi.

**MusicXML Dosya Doğrulaması – `AdminNoteController.cs`**

```csharp
var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

if (!AllowedExtensions.Contains(extension))
{
    return (false, null, "Sadece .musicxml veya .xml uzantılı dosyalar yüklenebilir.");
}

if (file.Length > MaxFileSizeBytes)
{
    return (false, null, "Dosya boyutu en fazla 5 MB olabilir.");
}
```

`ValidateAndReadMusicXmlAsync()` metodu ile yalnızca desteklenen uzantılara sahip ve 5 MB sınırını aşmayan dosyaların işlenmesi sağlandı.

### Karşılaşılan Sorunlar ve Çözümleri

- **Form doğrulaması:** Tarayıcının karakter sınırını aşan girişleri otomatik olarak kesmesi nedeniyle doğrulama mesajlarının gösterilmesinde sorun yaşandı. İstemci ve sunucu taraflı doğrulamalar düzenlenerek hatalı girişlerin kaydedilmesi engellendi.
- **Nota görüntüleme:** Küçük ekranlarda notaların üst üste gelmesi ve yakınlaştırma yüzdesinin güncellenmemesi sorunları, minimum görüntüleme genişliği, yatay kaydırma ve `updateZoom()` metodu ile giderildi.
- **MusicXML dosya kontrolü:** Geçersiz dosyaların sisteme kaydedilmesini önlemek için dosya uzantısı, boyutu, XML sözdizimi ve kök etiket kontrolleri eklendi.
- **Responsive tasarım:** Yönetim tablolarının ve nota görüntüleme alanlarının küçük ekranlarda taşması, yatay kaydırma ve CSS düzenlemeleri ile giderildi.


<br>
<br>


## 9. Hafta – Entegrasyon, Test ve Projenin Tamamlanması

### Haftalık Planda Belirlenen Görevler

- Geliştirilen modüllerin entegrasyonunun tamamlanması.
- Uygulamanın fonksiyonel testlerinin gerçekleştirilmesi.
- Kullanıcı yetkilendirme ve veri güvenliği kontrollerinin yapılması.
- Tespit edilen sorunların giderilmesi.
- Proje dokümantasyonunun ve GitHub deposunun düzenlenmesi.

### Gerçekleştirilen Çalışmalar

**Halis Oğlakcı**

- ASP.NET Core Web API ve PostgreSQL bağlantıları kontrol edildi.
- Kullanıcı kayıt, giriş, çıkış ve rol tabanlı yetkilendirme işlemleri test edildi.
- Yetkisiz API erişimleri ve CSRF koruması kontrol edildi.
- Yönetici panelindeki şarkı CRUD işlemleri ve form doğrulamaları test edildi.
- Ses dosyası yükleme, mikrofonla kayıt ve AudD müzik tanıma işlemleri kontrol edildi.
- Tanınan şarkıların Notera veritabanıyla eşleştirilmesi test edildi.

**Alper Karan**

- Şarkı listeleme, arama ve detay ekranları kontrol edildi.
- Favoriye ekleme, favoriden çıkarma ve favorileri listeleme işlemleri test edildi.
- Enstrüman seçimi ve MusicXML nota görüntüleme işlemleri kontrol edildi.
- Nota yakınlaştırma, uzaklaştırma ve yatay kaydırma özellikleri test edildi.
- Enstrüman ve nota yönetim ekranlarının entegrasyonu kontrol edildi.

**Ortak Çalışmalar**

- Uygulamanın farklı ekran boyutlarındaki görünümü kontrol edildi.
- Web uygulaması, API ve veritabanı arasındaki entegrasyon testleri gerçekleştirildi.
- Projenin son derleme ve GitHub senkronizasyon kontrolleri yapıldı.
- Haftalık çalışmalar README dosyasında dokümante edildi.

### Gerçekleştirilen Testler ve Sonuçları

| Test Edilen Özellik | Sonuç |
|---|---|
| PostgreSQL ve Web API bağlantısı | Başarılı |
| Kullanıcı kayıt, giriş ve çıkış işlemleri | Başarılı |
| Admin ve User rol kontrolleri | Başarılı |
| Misafir kullanıcının herkese açık şarkı API'sine erişimi | HTTP 200 |
| Misafir kullanıcının yetkisiz veri ekleme isteği | HTTP 401 |
| Normal kullanıcının yetkisiz veri ekleme isteği | HTTP 403 |
| CSRF token olmadan yönetici isteği | HTTP 400 |
| Geçerli CSRF token ile şarkı ekleme | HTTP 201 |
| Yönetici paneli ve şarkı CRUD işlemleri | Başarılı |
| Form doğrulamaları | Başarılı |
| Ses dosyası yükleyerek müzik tanıma | Başarılı |
| Mikrofonla müzik tanıma | Başarılı |
| Tanınan şarkının veritabanıyla eşleştirilmesi | Başarılı |
| Arşivde bulunmayan şarkıların sonuçlarının gösterilmesi | Başarılı |
| Şarkı listeleme, arama ve detay ekranları | Başarılı |
| Favori işlemleri | Başarılı |
| Enstrüman seçimi | Başarılı |
| MusicXML nota görüntüleme | Başarılı |
| Nota yakınlaştırma ve yatay kaydırma | Başarılı |
| Responsive tasarım kontrolleri | Başarılı |
| Projenin son derleme işlemi | Başarılı |
| GitHub senkronizasyonu | Başarılı |

Gerçekleştirilen entegrasyon ve fonksiyonel testler sonucunda uygulamanın temel özelliklerinin birlikte çalıştığı doğrulandı. Projenin son derleme işlemi başarıyla tamamlandı.
