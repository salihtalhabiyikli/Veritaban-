using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SQLDataAdapter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string kaynak = "Server=(local); Database=öğrenci; uid=sa; pwd=123; TrustServerCertificate=True;";

        // Ortak Listeleme Metodu (Kod tekrarını önler)
        private void Listele(string sorgu = "SELECT * FROM Öğrenciler", SqlParameter parametre = null)
        {
            using (SqlConnection baglanti = new SqlConnection(kaynak))
            {
                SqlDataAdapter adaptor = new SqlDataAdapter(sorgu, baglanti);
                if (parametre != null)
                {
                    adaptor.SelectCommand.Parameters.Add(parametre);
                }

                DataTable tablo = new DataTable(); // Tek tablo için DataTable yeterlidir
                adaptor.Fill(tablo);
                dataGridView1.DataSource = tablo;
            }
        }

        // ----------------- KAYDET -----------------------------
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Lütfen numara ve ad soyad alanlarını doldurunuz.");
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(kaynak))
            {
                string sorgu = "INSERT INTO Öğrenciler (Numara, Adsoyad, Bölüm) VALUES (@no, @ad, @blm)";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@no", textBox1.Text.Trim());
                komut.Parameters.AddWithValue("@ad", textBox2.Text.Trim());
                komut.Parameters.AddWithValue("@blm", textBox3.Text.Trim());

                baglanti.Open();
                komut.ExecuteNonQuery();
                MessageBox.Show("Kayıt eklendi.");
                Listele();
            }
        }

        // ----------------- GÜNCELLE ---------------------------
        private void button2_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(kaynak))
            {
                string sorgu = "UPDATE Öğrenciler SET Adsoyad=@ad, Bölüm=@blm WHERE Numara=@no";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@no", textBox1.Text.Trim());
                komut.Parameters.AddWithValue("@ad", textBox2.Text.Trim());
                komut.Parameters.AddWithValue("@blm", textBox3.Text.Trim());

                baglanti.Open();
                int etkilenen = komut.ExecuteNonQuery();
                if (etkilenen > 0)
                {
                    MessageBox.Show("Kayıt güncellendi.");
                    Listele();
                }
                else
                {
                    MessageBox.Show("Güncellenecek numara bulunamadı.");
                }
            }
        }

        // ----------------- SİL --------------------------------
        private void button3_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(kaynak))
            {
                string sorgu = "DELETE FROM Öğrenciler WHERE Numara=@no";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@no", textBox1.Text.Trim());

                baglanti.Open();
                int etkilenen = komut.ExecuteNonQuery();
                if (etkilenen > 0)
                {
                    MessageBox.Show("Kayıt silindi.");
                    Listele();
                }
                else
                {
                    MessageBox.Show("Silinecek kayıt bulunamadı.");
                }
            }
        }

        // ----------------- ARAMA (NUMARAYA GÖRE) --------------
        private void button4_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(kaynak))
            {
                string sorgu = "SELECT * FROM Öğrenciler WHERE Numara=@no";
                SqlDataAdapter adaptor = new SqlDataAdapter(sorgu, baglanti);
                adaptor.SelectCommand.Parameters.AddWithValue("@no", textBox1.Text.Trim());

                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);

                if (tablo.Rows.Count > 0)
                {
                    textBox1.Text = tablo.Rows[0]["Numara"].ToString();
                    textBox2.Text = tablo.Rows[0]["Adsoyad"].ToString();
                    textBox3.Text = tablo.Rows[0]["Bölüm"].ToString();
                    dataGridView1.DataSource = tablo;
                }
                else
                {
                    MessageBox.Show("Bu numaraya sahip öğrenci bulunamadı.");
                }
            }
        }

        // ----------------- BÖLÜM LİSTE ------------------------
        private void button5_Click(object sender, EventArgs e)
        {
            Listele("SELECT * FROM Öğrenciler WHERE Bölüm=@blm", new SqlParameter("@blm", textBox3.Text.Trim()));
        }

        // ----------------- TÜM LİSTE --------------------------
        private void button6_Click(object sender, EventArgs e)
        {
            Listele();
        }
    }
}
