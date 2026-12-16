# Ornis — Van Gölü Havzası Kuş Gözlem ve Göç Kayıt Sistemi

Van Gölü Havzası'nda kuş gözlemcilerinin gördükleri türleri, yeri, zamanı ve sayısıyla kaydettiği masaüstü uygulaması.
Her kullanıcı kendi geçmiş gözlemlerini görür; sistem bir türün beklenen göç döneminin dışında görülmesini "olağandışı kayıt" olarak işaretler.
Bilgisayarda yerel çalışan bir yapay zekâ modeli (Ollama), kullanıcının yüklediği kuş fotoğrafından ya da serbest tarifinden ("sazlıkta, kafası siyah, kuyruğu dik...") tür adayı önerir; fotoğrafta gördüğü özellikleri de Türkçe anlatır.

Nesne Tabanlı Programlama dersi dönem projesidir.

## Kullanılan teknolojiler
- C# / .NET 8, Windows Forms
- DevExpress WinForms bileşenleri (arayüz)
- PostgreSQL 16 (Npgsql ile ADO.NET)
- BCrypt (şifre hash'leme)
- Ollama + qwen2.5:7b (tarif ile tanıma) ve qwen3.5:9b (fotoğraf ile tanıma, görüntü anlayan model); yerel çalışır, internet ve ücret gerektirmez

## Kurulum ve çalıştırma
1. PostgreSQL'de veritabanını kurun (`veritabani` klasöründe, CMD):
   ```
   set PGCLIENTENCODING=UTF8
   psql -U postgres -c "CREATE DATABASE ornis"
   psql -U postgres -d ornis -f ornis_sema.sql
   psql -U postgres -d ornis -f ornis_turler_seed.sql
   psql -U postgres -d ornis -f ornis_noktalar_seed.sql
   ```
   PostgreSQL kurulu değilse Docker ile de çalışır (`veritabani` klasöründe, PowerShell; şifreyi ayar dosyasındakiyle aynı yapın):
   ```
   docker run -d --name ornis-postgres --restart unless-stopped -e POSTGRES_PASSWORD=SIFRENIZ -p 5432:5432 -v ornis-pgdata:/var/lib/postgresql/data postgres:16
   docker exec ornis-postgres psql -U postgres -c "CREATE DATABASE ornis ENCODING 'UTF8' TEMPLATE template0"
   Get-Content ornis_sema.sql -Raw -Encoding utf8 | docker exec -i ornis-postgres psql -U postgres -d ornis
   ```
   (Tohum dosyaları için son satırı `ornis_turler_seed.sql` ve `ornis_noktalar_seed.sql` ile tekrarlayın.)
   Tür fotoğrafları için `ornis_gorseller_seed.sql` dosyasını da çalıştırın. Uygulamaya ilk kullanıcı kayıt olduktan sonra, tanıtım amaçlı 32 örnek gözlem `ornis_ornek_gozlemler.sql` ile eklenebilir (ilk yönetici hesabına yazılır; 3'ü bilerek göç dönemi dışındadır). Bu gözlemlerin fotoğrafları için ardından `ornis_ornek_gozlem_fotograflari.sql` çalıştırılır.
   `ornis_test_verisi.sql` sadece geliştirme sırasında kısıtları denemek içindir.
2. `src/ornis.ayarlar.ornek.json` dosyasını aynı klasöre `ornis.ayarlar.json` adıyla kopyalayıp PostgreSQL şifresini yazın. Bu dosya `.gitignore` ile repoya yüklenmez.
3. Yapay zekâ için Ollama'yı kurup modelleri indirin: `ollama pull qwen2.5:7b` ve fotoğraftan tanıma için `ollama pull qwen3.5:9b` (model adları `ornis.ayarlar.json` içinde `OllamaModeli` / `OllamaGorselModeli` ile değiştirilebilir)
4. `src/Ornis.sln` dosyasını Visual Studio ile açıp çalıştırın. Sisteme ilk kayıt olan kullanıcı yönetici olur.

## Mimari
Katmanlı yapı; üst katman alttakini sadece arayüzler üzerinden bilir.

| Proje | Görevi |
|---|---|
| `Ornis.Core` | Varlıklar (Gozlem, Tur, Kullanici...), arayüzler (IGozlemDeposu, ISifreHashleyici, ITurTaniServisi...), iş kuralları (KimlikDogrulamaServisi, GozlemServisi, TurTaniAsistani). Hiçbir dış pakete bağımlı değil. |
| `Ornis.Altyapi` | Arayüzlerin somut hâlleri: PostgreSQL depoları, BCrypt, Ollama istemcisi. `UygulamaBaglami` bağımlılıkları tek yerde kurar. |
| `Ornis.WinForms` | DevExpress arayüzü. Bütün formlar `OrnisFormTabani`'ndan türer: ortak hata yönetimi, alan bazlı doğrulama işareti ve açılışta veri yükleme (şablon metot) orada. |
| `Ornis.Deneme` | Geliştirme sırasında veri katmanını denemek için konsol aracı. |

## Veritabanı
`veritabani/ornis_sema.sql`: kullanıcılar, familyalar, türler, tür dönemleri, gözlem noktaları, gözlemler ve sözlük tabloları; üç görünüm (gözlem listesi, dönem dışı gözlemler, yıllık ilk/son görülme).
Tür listesi (40 tür) havzada yapılmış saha çalışmalarına dayanır; kaynaklar `turler.aciklama` kolonunda.

## Görseller
Tür fotoğrafları Wikimedia Commons'tan alınmış Creative Commons lisanslı fotoğraflardır (`src/Ornis.WinForms/Gorseller/Turler`). Fotoğrafçı, lisans ve kaynak bağlantıları `KAYNAKLAR.md` dosyasında; uygulamada da her fotoğrafın altında gösterilir.

## Yapay zekâ kullanımı
- Uygulama özelliği olarak: tür tanı asistanı (Ollama). Model sadece veritabanındaki listeden seçebilir; dönen her tür kimliği veritabanına karşı doğrulanır. Fotoğraf modunda resim gönderilmeden önce uzun kenarı 1024 piksele küçültülür; sonuç, tür fotoğrafı, güven çubuğu ve gerekçeyle kart olarak gösterilir ve seçilen tür (fotoğrafıyla birlikte) yeni gözleme aktarılabilir.
- Geliştirme sırasında kod yardımı için yapay zekâ aracı (Claude) kullanıldı; ayrıntısı raporda.
