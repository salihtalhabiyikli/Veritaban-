using Microsoft.EntityFrameworkCore;

namespace Ogrenci_EF;

// Veritabanı bağlantısını ve tabloları yöneten DbContext sınıfı
public class OgrenciContext : DbContext
{
    // Veritabanındaki Ogrenciler tablosuna karşılık gelen koleksiyon
    public DbSet<Ogrenci> Ogrenciler { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // SQL Server bağlantı cümlesi (Windows Kimlik Doğrulaması ile localhost üzerindeki ef_ogrenci veritabanı)
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=ef_ogrenci;uid=sa;password=123;TrustServerCertificate=True;");
    }
}
