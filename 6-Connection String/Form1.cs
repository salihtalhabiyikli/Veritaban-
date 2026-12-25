using Microsoft.Data.Sql;   
using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ConnectionString
{

    public partial class Form1 : Form
    {
        private string kaynak = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }


        private async Task<DataTable> SunuculariGetirAsync()
        {
            DataTable tablo = new DataTable();
            tablo.Columns.Add("ServerName", typeof(string));
            tablo.Columns.Add("InstanceName", typeof(string));

            string makineAdi = Environment.MachineName;

            // 1. Yerel bilgisayardaki SQL Server örneklerini anında ekle
            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL"))
            {
                if (key != null)
                {
                    foreach (string instance in key.GetValueNames())
                    {
                        string ornekAdi = instance.Equals("MSSQLSERVER", StringComparison.OrdinalIgnoreCase) ? "" : instance;
                        tablo.Rows.Add(makineAdi, ornekAdi);
                    }
                }
            }

            // 2. Ağ taraması (Maksimum 3 saniye bekler, takılmayı önler)
            var agGorevi = Task.Run(() => SqlDataSourceEnumerator.Instance.GetDataSources());
            if (await Task.WhenAny(agGorevi, Task.Delay(3000)) == agGorevi)
            {
                DataTable agTablo = await agGorevi;
                foreach (DataRow satir in agTablo.Rows)
                {
                    tablo.Rows.Add(satir["ServerName"]?.ToString(), satir["InstanceName"]?.ToString());
                }
            }

            return tablo;
        }
        private void button1_Click(object sender, EventArgs e)
        {
                listBox1.Items.Clear();
                listBox1.Items.Add(Environment.MachineName);
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            try
            {
                listBox2.Items.Clear();
                DataTable sunucular = await SunuculariGetirAsync();

                foreach (DataRow satir in sunucular.Rows)
                {
                    string server = satir["ServerName"].ToString();
                    string instance = satir["InstanceName"].ToString();
                    string tamAd = string.IsNullOrEmpty(instance) ? server : $"{server}\\{instance}";

                    if (!listBox2.Items.Contains(tamAd))
                        listBox2.Items.Add(tamAd);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                button2.Enabled = true;
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            button3.Enabled = false;
            try
            {
                dataGridView1.DataSource = await SunuculariGetirAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                button3.Enabled = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(listBox2.Text))
            {
                MessageBox.Show("Lütfen önce bir sunucu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                listBox3.Items.Clear();
                var builder = new SqlConnectionStringBuilder
                {
                    DataSource = listBox2.Text,
                    UserID = textBox3.Text,
                    Password = textBox4.Text,
                    TrustServerCertificate = true
                };

                using (SqlConnection baglanti = new SqlConnection(builder.ToString()))
                using (SqlCommand komut = new SqlCommand("SELECT name FROM sys.databases ORDER BY name", baglanti))
                {
                    baglanti.Open();
                    using (SqlDataReader veri = komut.ExecuteReader())
                    {
                        while (veri.Read())
                        {
                            listBox3.Items.Add(veri["name"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanları alınamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = textBox1.Text,
                InitialCatalog = textBox2.Text,
                UserID = textBox3.Text,
                Password = textBox4.Text,
                TrustServerCertificate = true
            };

            kaynak = builder.ToString();
            textBox5.Text = kaynak;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(kaynak))
            {
                MessageBox.Show("Önce ConnectionString oluşturun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                listBox4.Items.Clear();
                using (SqlConnection baglanti = new SqlConnection(kaynak))
                using (SqlCommand komut = new SqlCommand("SELECT name FROM sys.tables ORDER BY name", baglanti))
                {
                    baglanti.Open();
                    using (SqlDataReader veri = komut.ExecuteReader())
                    {
                        while (veri.Read())
                        {
                            listBox4.Items.Add(veri["name"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tablolar alınamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(kaynak) || string.IsNullOrWhiteSpace(listBox4.Text))
            {
                MessageBox.Show("Lütfen bağlantı kurun ve bir tablo seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Tablo adındaki olası ']' karakterlerini kaçırarak temel güvenlik sağla
                string guvenliTabloAdi = listBox4.Text.Replace("]", "]]");
                string sorgu = $"SELECT * FROM [{guvenliTabloAdi}]";

                DataTable tablo = new DataTable();
                using (SqlConnection baglanti = new SqlConnection(kaynak))
                using (SqlDataAdapter adaptor = new SqlDataAdapter(sorgu, baglanti))
                {
                    adaptor.Fill(tablo);
                }

                // 1. DataGridView doldurma
                dataGridView2.DataSource = tablo;

                // 2. ListView doldurma (Aynı sorguyu ikinci kez çalıştırmadan bellekten)
                listView1.BeginUpdate();
                listView1.Items.Clear();
                listView1.Columns.Clear();

                foreach (DataColumn kolon in tablo.Columns)
                {
                    listView1.Columns.Add(kolon.ColumnName, 100);
                }

                foreach (DataRow satir in tablo.Rows)
                {
                    if (tablo.Columns.Count == 0) continue;

                    ListViewItem kayit = new ListViewItem(satir[0]?.ToString() ?? string.Empty);
                    for (int i = 1; i < tablo.Columns.Count; i++)
                    {
                        kayit.SubItems.Add(satir[i]?.ToString() ?? string.Empty);
                    }
                    listView1.Items.Add(kayit);
                }
                listView1.EndUpdate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıtlar listelenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Text = listBox1.Text;
        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Text = listBox2.Text;
        }

        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox2.Text = listBox3.Text;
        }
    }
}
