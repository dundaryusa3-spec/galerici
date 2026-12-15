# ServisJaya.Shared

Bu klasör Android 0.1.12 arşivinden kurtarılan ortak kütüphaneyi .NET 10 SDK ile derler. Derleme için önceden hazırlanmış oyun DLL'leri veya harici NuGet paketleri gerekmez. Ana oyun ve Godot sahneleri bu kütüphanenin kapsamı dışındadır.

## Derleme ve doğrulama

Klasörün içinde şu komutları çalıştırın.

```sh
dotnet build ServisJaya.Shared.csproj -c Release
dotnet run --project verify/Verify.csproj -c Release
```

Çıktı `bin/Release/net10.0/ServisJaya.Shared.dll` konumundadır. Android paketindeki sürümle genel API karşılaştırması için doğrulama aracına orijinal DLL'nin yolunu verin.

```sh
dotnet run --project verify/Verify.csproj -c Release -- /path/to/game-project/.godot/mono/publish/arm64/ServisJaya.Shared.dll
```

## Dosyaların kaynağı

- `src/` altında `shared-dll-decompilation/ServisJaya/Shared` dizininden alınan 45 C# dosyası bulunur. 41 dosya değişmeden alındı. `ErrorCodes`, `RankRules` ve `Base64Url` sınıflarında tersine derleyicinin eklediği boş ve koşulsuz atlanan bloklar temizlendi.
- `src/Wire/WireJson.cs` içinde JSON öznitelikleri korundu. Sınıf, PDB'den gelen kodla birlikte derlenebilmesi için kısmi sınıf olarak bildirildi.
- `embedded/` altında Shared PDB'den çıkan 45 dosya bayt düzeyinde korundu. Bunların 42'si JSON kaynak üreticisinin oluşturduğu C# kodu, 3'ü derleme bilgileri ve ortak using bildirimleri. Gizli `.NETCoreApp,Version=v10.0.AssemblyAttributes.cs` dosyası da gereklidir.
- Proje dosyası ve doğrulama aracı bu kurtarma çalışmasında yazıldı. Proje, aynı JSON ve derleme kodlarının SDK tarafından iki kez üretilmesini önler. WireJson'a yeni bir mesaj eklenirse PDB'deki sabit kaynakları da güncellemek gerekir.

## Sonuç

.NET SDK 10.0.405 ile Release derlemesi sıfır hata ve sıfır uyarıyla tamamlandı. Orijinal DLL ile 45 genel tür ve üyelerle birlikte toplam 602 API kaydı eşleşti. Varsayılan değerlerle 27 mesaj türü için JSON yazma ve okuma denemeleri geçti. Ayrıca dolu bir SlotContent mesajı, sürüm çözümleme ve iş puanı sınandı. İki DLL'nin baytları farklıdır. Kontroller tüm davranışların eşdeğerliğini veya sunucu bağlantılarını doğrulamaz.
