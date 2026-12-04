# Plan vs Actual (çalışma adı: timeplanner)

[English](README.md) | **Türkçe**

Her gün planladığın işlerle gerçekte yaptıklarını karşılaştıran ve plana ne kadar sadık kaldığını gösteren bir masaüstü uygulaması.

> **Durum: tasarım ve mimari aşaması.** Henüz kod yok. Ürün, arayüz ve mimari kararları ADR olarak yazıldı (ADR-001 ile ADR-027 arası); sırada geliştirme var. ADR'ler İngilizce yazılmıştır.

## Neden

Günlerimi planlıyorum ama planın gerçekte ne kadarının gerçekleştiğini ölçmüyorum. Takvimler ve yapılacaklar listeleri gerçek süreyi takip etmez. Zaman takip araçları saatlerin nereye gittiğini gösterir ama bir planla karşılaştırmaz. Bu proje ikisini birleştiriyor.

Aynı zamanda bu tarz ilk projem: herkese açık geliştiriyorum, her tasarım kararını kayda geçiriyorum ve uygulamayı kendi çalışmamı takip etmek için kullanıyorum.

## Temel fikir

- Her gün için görev planlarsın, her görevin bir hedef süresi vardır.
- Kronometre (veya elle giriş) görevlere bağlı çalışma blokları kaydeder.
- Gün, hafta ve ay skoru plan ile gerçekleşeni gösterir. Fazla çalışma skoru artırmaz.
- Skor kuralı [ADR-006](docs/adr/0006-score-calculation.md) içinde tanımlıdır.

## Planlanan özellikler (MVP)

- Ana ekran olarak aylık takvim; her günde skor ve renk
- Görev ve çalışma blokları için hafta ve gün panelleri
- Renkli görev kategorileri
- Çökmeye dayanıklı zaman takibiyle kronometre
- Seçili kapsamı (gün, hafta, ay) izleyen izleme / analiz paneli
- Yalnızca yerel veri (SQLite)

## Planlanan teknoloji yığını

C# / .NET 10, Avalonia UI 12, CommunityToolkit.Mvvm, EF Core + SQLite.

## Mimari

Dört proje: `Core` (domain, iş kuralları, servisler, repository arayüzleri; arayüz ve veritabanına bağımlılığı yok), `Infrastructure` (EF Core ve SQLite), `Desktop` (Avalonia arayüzü ve ViewModel'ler) ve `Core.Tests`. Bağımlılık yönü: Desktop -> Core <- Infrastructure. Ortak çekirdek sayesinde ileride başka istemciler de kullanabilir. [ADR-019](docs/adr/0019-solution-layout-and-dependency-direction.md) ve sonrasına bakın.

## Tasarım kararları

Tüm ürün, arayüz ve mimari kararları [`docs/adr`](docs/adr/README.md) klasöründedir.

## Lisans

[MIT](LICENSE)
