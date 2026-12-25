using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ogrenci_EF;

// SQL Server'daki dbo.Ogrenciler tablosunu temsil eden varlık (Entity) sınıfı
[Table("Ogrenciler")]
public class Ogrenci
{
    [Key] // Birincil Anahtar (Primary Key)
    [DatabaseGenerated(DatabaseGeneratedOption.None)] // Otomatik artmaz, öğrenci numarası elle girilir
    public int Numara { get; set; }

    [Required] // Boş bırakılamaz (NOT NULL)
    [MaxLength(100)] // SQL Server'da nvarchar(100) karşılığı
    public string AdSoyad { get; set; }

    [Required] // Boş bırakılamaz (NOT NULL)
    [MaxLength(100)] // SQL Server'da nvarchar(100) karşılığı
    public string Bolum { get; set; }
}
