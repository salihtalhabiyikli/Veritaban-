namespace Ogrenci_EF;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        grpVeritabani = new GroupBox();
        btnVeritabaniOlustur = new Button();
        btnTabloOlustur = new Button();
        lblBilgi = new Label();
        grpKayitIslemleri = new GroupBox();
        lblNumara = new Label();
        txtNumara = new TextBox();
        lblAdSoyad = new Label();
        txtAdSoyad = new TextBox();
        lblBolum = new Label();
        txtBolum = new TextBox();
        btnEkle = new Button();
        btnDuzelt = new Button();
        btnSil = new Button();
        btnTemizle = new Button();
        grpListeVeArama = new GroupBox();
        lblArananNumara = new Label();
        txtArananNumara = new TextBox();
        btnAra = new Button();
        btnListele = new Button();
        dgvOgrenciler = new DataGridView();
        grpVeritabani.SuspendLayout();
        grpKayitIslemleri.SuspendLayout();
        grpListeVeArama.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOgrenciler).BeginInit();
        SuspendLayout();
        // 
        // grpVeritabani
        // 
        grpVeritabani.Controls.Add(btnVeritabaniOlustur);
        grpVeritabani.Controls.Add(btnTabloOlustur);
        grpVeritabani.Controls.Add(lblBilgi);
        grpVeritabani.Location = new Point(16, 12);
        grpVeritabani.Name = "grpVeritabani";
        grpVeritabani.Size = new Size(728, 68);
        grpVeritabani.TabIndex = 0;
        grpVeritabani.TabStop = false;
        grpVeritabani.Text = "1. Veritabanı ve Tablo İşlemleri";
        // 
        // btnVeritabaniOlustur
        // 
        btnVeritabaniOlustur.Location = new Point(16, 24);
        btnVeritabaniOlustur.Name = "btnVeritabaniOlustur";
        btnVeritabaniOlustur.Size = new Size(180, 32);
        btnVeritabaniOlustur.TabIndex = 0;
        btnVeritabaniOlustur.Text = "Veritabanı Oluştur";
        btnVeritabaniOlustur.UseVisualStyleBackColor = true;
        btnVeritabaniOlustur.Click += btnVeritabaniOlustur_Click;
        // 
        // btnTabloOlustur
        // 
        btnTabloOlustur.Location = new Point(210, 24);
        btnTabloOlustur.Name = "btnTabloOlustur";
        btnTabloOlustur.Size = new Size(180, 32);
        btnTabloOlustur.TabIndex = 1;
        btnTabloOlustur.Text = "Tablo Oluştur";
        btnTabloOlustur.UseVisualStyleBackColor = true;
        btnTabloOlustur.Click += btnTabloOlustur_Click;
        // 
        // lblBilgi
        // 
        lblBilgi.AutoSize = true;
        lblBilgi.ForeColor = SystemColors.ControlDarkDark;
        lblBilgi.Location = new Point(410, 33);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(277, 15);
        lblBilgi.TabIndex = 2;
        lblBilgi.Text = "Veritabanı: ef_ogrenci   |   Tablo: dbo.Ogrenciler";
        // 
        // grpKayitIslemleri
        // 
        grpKayitIslemleri.Controls.Add(lblNumara);
        grpKayitIslemleri.Controls.Add(txtNumara);
        grpKayitIslemleri.Controls.Add(lblAdSoyad);
        grpKayitIslemleri.Controls.Add(txtAdSoyad);
        grpKayitIslemleri.Controls.Add(lblBolum);
        grpKayitIslemleri.Controls.Add(txtBolum);
        grpKayitIslemleri.Controls.Add(btnEkle);
        grpKayitIslemleri.Controls.Add(btnDuzelt);
        grpKayitIslemleri.Controls.Add(btnSil);
        grpKayitIslemleri.Controls.Add(btnTemizle);
        grpKayitIslemleri.Location = new Point(16, 90);
        grpKayitIslemleri.Name = "grpKayitIslemleri";
        grpKayitIslemleri.Size = new Size(728, 152);
        grpKayitIslemleri.TabIndex = 1;
        grpKayitIslemleri.TabStop = false;
        grpKayitIslemleri.Text = "2. Öğrenci Kayıt İşlemleri";
        // 
        // lblNumara
        // 
        lblNumara.AutoSize = true;
        lblNumara.Location = new Point(16, 31);
        lblNumara.Name = "lblNumara";
        lblNumara.Size = new Size(52, 15);
        lblNumara.TabIndex = 0;
        lblNumara.Text = "Numara:";
        // 
        // txtNumara
        // 
        txtNumara.Location = new Point(100, 28);
        txtNumara.Name = "txtNumara";
        txtNumara.Size = new Size(260, 23);
        txtNumara.TabIndex = 1;
        // 
        // lblAdSoyad
        // 
        lblAdSoyad.AutoSize = true;
        lblAdSoyad.Location = new Point(16, 67);
        lblAdSoyad.Name = "lblAdSoyad";
        lblAdSoyad.Size = new Size(59, 15);
        lblAdSoyad.TabIndex = 2;
        lblAdSoyad.Text = "Ad Soyad:";
        // 
        // txtAdSoyad
        // 
        txtAdSoyad.Location = new Point(100, 64);
        txtAdSoyad.MaxLength = 100;
        txtAdSoyad.Name = "txtAdSoyad";
        txtAdSoyad.Size = new Size(260, 23);
        txtAdSoyad.TabIndex = 3;
        // 
        // lblBolum
        // 
        lblBolum.AutoSize = true;
        lblBolum.Location = new Point(16, 103);
        lblBolum.Name = "lblBolum";
        lblBolum.Size = new Size(45, 15);
        lblBolum.TabIndex = 4;
        lblBolum.Text = "Bölüm:";
        // 
        // txtBolum
        // 
        txtBolum.Location = new Point(100, 100);
        txtBolum.MaxLength = 100;
        txtBolum.Name = "txtBolum";
        txtBolum.Size = new Size(260, 23);
        txtBolum.TabIndex = 5;
        // 
        // btnEkle
        // 
        btnEkle.Location = new Point(390, 26);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new Size(155, 38);
        btnEkle.TabIndex = 6;
        btnEkle.Text = "Kayıt Ekle";
        btnEkle.UseVisualStyleBackColor = true;
        btnEkle.Click += btnEkle_Click;
        // 
        // btnDuzelt
        // 
        btnDuzelt.Location = new Point(557, 26);
        btnDuzelt.Name = "btnDuzelt";
        btnDuzelt.Size = new Size(155, 38);
        btnDuzelt.TabIndex = 7;
        btnDuzelt.Text = "Kayıt Düzelt";
        btnDuzelt.UseVisualStyleBackColor = true;
        btnDuzelt.Click += btnDuzelt_Click;
        // 
        // btnSil
        // 
        btnSil.Location = new Point(390, 86);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(155, 38);
        btnSil.TabIndex = 8;
        btnSil.Text = "Kayıt Sil";
        btnSil.UseVisualStyleBackColor = true;
        btnSil.Click += btnSil_Click;
        // 
        // btnTemizle
        // 
        btnTemizle.Location = new Point(557, 86);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(155, 38);
        btnTemizle.TabIndex = 9;
        btnTemizle.Text = "Alanları Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;
        // 
        // grpListeVeArama
        // 
        grpListeVeArama.Controls.Add(lblArananNumara);
        grpListeVeArama.Controls.Add(txtArananNumara);
        grpListeVeArama.Controls.Add(btnAra);
        grpListeVeArama.Controls.Add(btnListele);
        grpListeVeArama.Controls.Add(dgvOgrenciler);
        grpListeVeArama.Location = new Point(16, 252);
        grpListeVeArama.Name = "grpListeVeArama";
        grpListeVeArama.Size = new Size(728, 252);
        grpListeVeArama.TabIndex = 2;
        grpListeVeArama.TabStop = false;
        grpListeVeArama.Text = "3. Arama ve Listeleme";
        // 
        // lblArananNumara
        // 
        lblArananNumara.AutoSize = true;
        lblArananNumara.Location = new Point(16, 31);
        lblArananNumara.Name = "lblArananNumara";
        lblArananNumara.Size = new Size(70, 15);
        lblArananNumara.TabIndex = 0;
        lblArananNumara.Text = "Öğrenci No:";
        // 
        // txtArananNumara
        // 
        txtArananNumara.Location = new Point(100, 28);
        txtArananNumara.Name = "txtArananNumara";
        txtArananNumara.Size = new Size(140, 23);
        txtArananNumara.TabIndex = 1;
        // 
        // btnAra
        // 
        btnAra.Location = new Point(252, 24);
        btnAra.Name = "btnAra";
        btnAra.Size = new Size(165, 31);
        btnAra.TabIndex = 2;
        btnAra.Text = "Numaraya Göre Ara";
        btnAra.UseVisualStyleBackColor = true;
        btnAra.Click += btnAra_Click;
        // 
        // btnListele
        // 
        btnListele.Location = new Point(527, 24);
        btnListele.Name = "btnListele";
        btnListele.Size = new Size(185, 31);
        btnListele.TabIndex = 3;
        btnListele.Text = "Tüm Kayıtları Listele";
        btnListele.UseVisualStyleBackColor = true;
        btnListele.Click += btnListele_Click;
        // 
        // dgvOgrenciler
        // 
        dgvOgrenciler.AllowUserToAddRows = false;
        dgvOgrenciler.AllowUserToDeleteRows = false;
        dgvOgrenciler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvOgrenciler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvOgrenciler.Location = new Point(16, 64);
        dgvOgrenciler.MultiSelect = false;
        dgvOgrenciler.Name = "dgvOgrenciler";
        dgvOgrenciler.ReadOnly = true;
        dgvOgrenciler.RowHeadersVisible = false;
        dgvOgrenciler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOgrenciler.Size = new Size(696, 174);
        dgvOgrenciler.TabIndex = 4;
        dgvOgrenciler.CellClick += dgvOgrenciler_CellClick;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 520);
        Controls.Add(grpVeritabani);
        Controls.Add(grpKayitIslemleri);
        Controls.Add(grpListeVeArama);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Öğrenci Yönetim Uygulaması (Entity Framework Core)";
        grpVeritabani.ResumeLayout(false);
        grpVeritabani.PerformLayout();
        grpKayitIslemleri.ResumeLayout(false);
        grpKayitIslemleri.PerformLayout();
        grpListeVeArama.ResumeLayout(false);
        grpListeVeArama.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOgrenciler).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox grpVeritabani;
    private Button btnVeritabaniOlustur;
    private Button btnTabloOlustur;
    private Label lblBilgi;
    private GroupBox grpKayitIslemleri;
    private Label lblNumara;
    private TextBox txtNumara;
    private Label lblAdSoyad;
    private TextBox txtAdSoyad;
    private Label lblBolum;
    private TextBox txtBolum;
    private Button btnEkle;
    private Button btnDuzelt;
    private Button btnSil;
    private Button btnTemizle;
    private GroupBox grpListeVeArama;
    private Label lblArananNumara;
    private TextBox txtArananNumara;
    private Button btnAra;
    private Button btnListele;
    private DataGridView dgvOgrenciler;
}
