using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ogrenci_EF;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    // 1. VERİTABANI OLUŞTURMA (Sadece boş ef_ogrenci veritabanını oluşturur)
    private void btnVeritabaniOlustur_Click(object sender, EventArgs e)
    {
        try
        {
            using (OgrenciContext db = new OgrenciContext())
            {
                var olusturucu = db.Database.GetService<IRelationalDatabaseCreator>();

                if (!olusturucu.Exists())
                {
                    olusturucu.Create();
                    MessageBox.Show("ef_ogrenci veritabanı başarıyla oluşturuldu.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("ef_ogrenci veritabanı zaten mevcut.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı oluşturulurken hata oluştu:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // 2. TABLO OLUŞTURMA (Modeldeki Ogrenciler tablosunu oluşturur)
    private void btnTabloOlustur_Click(object sender, EventArgs e)
    {
        try
        {
            using (OgrenciContext db = new OgrenciContext())
            {
                var olusturucu = db.Database.GetService<IRelationalDatabaseCreator>();

                if (!olusturucu.Exists())
                {
                    MessageBox.Show("Önce 'Veritabanı Oluştur' butonuna tıklayınız.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!olusturucu.HasTables())
                {
                    olusturucu.CreateTables();
                    MessageBox.Show("Ogrenciler tablosu başarıyla oluşturuldu.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Ogrenciler tablosu zaten mevcut.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Tablo oluşturulurken hata oluştu:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // 3. KAYIT EKLEME
    private void btnEkle_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtNumara.Text.Trim(), out int numara))
        {
            MessageBox.Show("Lütfen geçerli bir öğrenci numarası giriniz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtBolum.Text))
        {
            MessageBox.Show("Ad Soyad ve Bölüm alanları boş bırakılamaz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using (OgrenciContext db = new OgrenciContext())
            {
                // Aynı numaralı öğrenci olup olmadığını kontrol et
                Ogrenci mevcutOgrenci = db.Ogrenciler.Find(numara);
                if (mevcutOgrenci != null)
                {
                    MessageBox.Show("Bu numaraya sahip bir öğrenci zaten kayıtlı!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Ogrenci yeniOgrenci = new Ogrenci();
                yeniOgrenci.Numara = numara;
                yeniOgrenci.AdSoyad = txtAdSoyad.Text.Trim();
                yeniOgrenci.Bolum = txtBolum.Text.Trim();

                db.Ogrenciler.Add(yeniOgrenci);
                db.SaveChanges();
            }

            MessageBox.Show("Öğrenci kaydı eklendi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            AlanlariTemizle();
            TumKayitlariListele();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kayıt eklenirken hata oluştu:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // 4. KAYIT DÜZELTME (GÜNCELLEME)
    private void btnDuzelt_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtNumara.Text.Trim(), out int numara))
        {
            MessageBox.Show("Lütfen düzeltilecek öğrencinin numarasını giriniz veya listeden seçiniz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtBolum.Text))
        {
            MessageBox.Show("Ad Soyad ve Bölüm alanları boş bırakılamaz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using (OgrenciContext db = new OgrenciContext())
            {
                Ogrenci ogrenci = db.Ogrenciler.Find(numara);
                if (ogrenci == null)
                {
                    MessageBox.Show("Bu numaraya ait öğrenci bulunamadı.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ogrenci.AdSoyad = txtAdSoyad.Text.Trim();
                ogrenci.Bolum = txtBolum.Text.Trim();

                db.SaveChanges();
            }

            MessageBox.Show("Öğrenci bilgileri güncellendi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            AlanlariTemizle();
            TumKayitlariListele();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kayıt güncellenirken hata oluştu:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // 5. KAYIT SİLME
    private void btnSil_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtNumara.Text.Trim(), out int numara))
        {
            MessageBox.Show("Lütfen silinecek öğrencinin numarasını giriniz veya listeden seçiniz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult onay = MessageBox.Show(
            numara + " numaralı öğrenciyi silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
            return;

        try
        {
            using (OgrenciContext db = new OgrenciContext())
            {
                Ogrenci ogrenci = db.Ogrenciler.Find(numara);
                if (ogrenci == null)
                {
                    MessageBox.Show("Bu numaraya ait öğrenci bulunamadı.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                db.Ogrenciler.Remove(ogrenci);
                db.SaveChanges();
            }

            MessageBox.Show("Öğrenci kaydı silindi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            AlanlariTemizle();
            TumKayitlariListele();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kayıt silinirken hata oluştu:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // 6. TÜM KAYITLARI LİSTELEME
    private void btnListele_Click(object sender, EventArgs e)
    {
        try
        {
            TumKayitlariListele();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kayıtlar listelenirken hata oluştu:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // 7. NUMARAYA GÖRE ARAMA
    private void btnAra_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtArananNumara.Text.Trim(), out int arananNumara))
        {
            MessageBox.Show("Lütfen aranacak öğrenci numarasını giriniz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using (OgrenciContext db = new OgrenciContext())
            {
                List<Ogrenci> sonuc = db.Ogrenciler
                    .Where(o => o.Numara == arananNumara)
                    .ToList();

                dgvOgrenciler.DataSource = sonuc;

                if (sonuc.Count > 0)
                {
                    txtNumara.Text = sonuc[0].Numara.ToString();
                    txtAdSoyad.Text = sonuc[0].AdSoyad;
                    txtBolum.Text = sonuc[0].Bolum;
                }
                else
                {
                    MessageBox.Show("Aranan numaraya ait öğrenci bulunamadı.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Arama sırasında hata oluştu:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // YARDIMCI METOT: Tüm kayıtları veritabanından çekip tabloya bağlar
    private void TumKayitlariListele()
    {
        using (OgrenciContext db = new OgrenciContext())
        {
            dgvOgrenciler.DataSource = db.Ogrenciler.OrderBy(o => o.Numara).ToList();
        }
    }

    // YARDIMCI METOT: Metin kutularını temizler
    private void AlanlariTemizle()
    {
        txtNumara.Clear();
        txtAdSoyad.Clear();
        txtBolum.Clear();
        txtArananNumara.Clear();
        txtNumara.Focus();
    }

    private void btnTemizle_Click(object sender, EventArgs e)
    {
        AlanlariTemizle();
    }

    // DataGridView'de bir satıra tıklandığında bilgileri metin kutularına aktarır
    private void dgvOgrenciler_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            DataGridViewRow satir = dgvOgrenciler.Rows[e.RowIndex];
            txtNumara.Text = satir.Cells["Numara"].Value?.ToString();
            txtAdSoyad.Text = satir.Cells["AdSoyad"].Value?.ToString();
            txtBolum.Text = satir.Cells["Bolum"].Value?.ToString();
        }
    }
}
