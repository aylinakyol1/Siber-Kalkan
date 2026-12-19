namespace WindowsFormsApp2
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea10 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend10 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series10 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.lbllogo = new System.Windows.Forms.Label();
            this.btnAnaSayfa = new System.Windows.Forms.Button();
            this.btnkKullanicilar = new System.Windows.Forms.Button();
            this.btnDolandiricilik = new System.Windows.Forms.Button();
            this.btnSenaryolar = new System.Windows.Forms.Button();
            this.btnTestKayitlari = new System.Windows.Forms.Button();
            this.btnHatirlatmalar = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.pnlAyirici = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlKullaniciKart = new System.Windows.Forms.Panel();
            this.lblKullaniciBaslik = new System.Windows.Forms.Label();
            this.lblToplamKullanici = new System.Windows.Forms.Label();
            this.pnlSenaryoKart = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSenaryoSayisi = new System.Windows.Forms.Label();
            this.pnlTestKart = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblCozulenTest = new System.Windows.Forms.Label();
            this.pnlBasariKart = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.lblBasariOrani = new System.Windows.Forms.Label();
            this.pnlBasariGrafik = new System.Windows.Forms.Panel();
            this.chartKullaniciBasari = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblGrafikBaslik = new System.Windows.Forms.Label();
            this.pnlSonIslemler = new System.Windows.Forms.Panel();
            this.lstSonIslemler = new System.Windows.Forms.ListBox();
            this.lblIslemBaslik = new System.Windows.Forms.Label();
            this.pnlKullanicilar = new System.Windows.Forms.Panel();
            this.txtGuncelEposta = new System.Windows.Forms.TextBox();
            this.txtGuncelKullaniciAdi = new System.Windows.Forms.TextBox();
            this.txtYeniKullaniciEposta = new System.Windows.Forms.TextBox();
            this.txtYeniKullaniciAdi = new System.Windows.Forms.TextBox();
            this.btnKKullaniciAra = new System.Windows.Forms.Button();
            this.btnKullaniciSil = new System.Windows.Forms.Button();
            this.btnKullaniciGuncelle = new System.Windows.Forms.Button();
            this.btnKulllaniciEkle = new System.Windows.Forms.Button();
            this.dgvKullanicilar = new System.Windows.Forms.DataGridView();
            this.txtKullaniciAra = new System.Windows.Forms.TextBox();
            this.lblKullaniciYonetimiBaslik = new System.Windows.Forms.Label();
            this.pnlDolandiricilikTurleri = new System.Windows.Forms.Panel();
            this.dgvDolandiricilikTurleri = new System.Windows.Forms.DataGridView();
            this.lblDolandiricilikBaslik = new System.Windows.Forms.Label();
            this.pnlMenu.SuspendLayout();
            this.pnlKullaniciKart.SuspendLayout();
            this.pnlSenaryoKart.SuspendLayout();
            this.pnlTestKart.SuspendLayout();
            this.pnlBasariKart.SuspendLayout();
            this.pnlBasariGrafik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartKullaniciBasari)).BeginInit();
            this.pnlSonIslemler.SuspendLayout();
            this.pnlKullanicilar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).BeginInit();
            this.pnlDolandiricilikTurleri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDolandiricilikTurleri)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlMenu.Controls.Add(this.lbllogo);
            this.pnlMenu.Controls.Add(this.btnAnaSayfa);
            this.pnlMenu.Controls.Add(this.btnkKullanicilar);
            this.pnlMenu.Controls.Add(this.btnDolandiricilik);
            this.pnlMenu.Controls.Add(this.btnSenaryolar);
            this.pnlMenu.Controls.Add(this.btnTestKayitlari);
            this.pnlMenu.Controls.Add(this.btnHatirlatmalar);
            this.pnlMenu.Controls.Add(this.btnRaporlar);
            this.pnlMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Padding = new System.Windows.Forms.Padding(15);
            this.pnlMenu.Size = new System.Drawing.Size(250, 750);
            this.pnlMenu.TabIndex = 0;
            this.pnlMenu.WrapContents = false;
            this.pnlMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMenu_Paint);
            // 
            // lbllogo
            // 
            this.lbllogo.AutoSize = true;
            this.lbllogo.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbllogo.ForeColor = System.Drawing.Color.White;
            this.lbllogo.Location = new System.Drawing.Point(18, 15);
            this.lbllogo.Name = "lbllogo";
            this.lbllogo.Size = new System.Drawing.Size(205, 38);
            this.lbllogo.TabIndex = 1;
            this.lbllogo.Text = "SİBERKALKAN";
            this.lbllogo.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnAnaSayfa
            // 
            this.btnAnaSayfa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(10)))), ((int)(((byte)(15)))));
            this.btnAnaSayfa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnaSayfa.FlatAppearance.BorderSize = 0;
            this.btnAnaSayfa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaSayfa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            this.btnAnaSayfa.Location = new System.Drawing.Point(18, 65);
            this.btnAnaSayfa.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(220, 65);
            this.btnAnaSayfa.TabIndex = 1;
            this.btnAnaSayfa.Text = "⌂   Genel Bakış";
            this.btnAnaSayfa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAnaSayfa.UseVisualStyleBackColor = false;
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfa_Click);
            // 
            // btnkKullanicilar
            // 
            this.btnkKullanicilar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(10)))), ((int)(((byte)(15)))));
            this.btnkKullanicilar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnkKullanicilar.FlatAppearance.BorderSize = 0;
            this.btnkKullanicilar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnkKullanicilar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            this.btnkKullanicilar.Location = new System.Drawing.Point(18, 145);
            this.btnkKullanicilar.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
            this.btnkKullanicilar.Name = "btnkKullanicilar";
            this.btnkKullanicilar.Size = new System.Drawing.Size(220, 48);
            this.btnkKullanicilar.TabIndex = 2;
            this.btnkKullanicilar.Text = "♙   Kullanıcılar";
            this.btnkKullanicilar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnkKullanicilar.UseVisualStyleBackColor = false;
            this.btnkKullanicilar.Click += new System.EventHandler(this.btnKullanicilar_Click);
            // 
            // btnDolandiricilik
            // 
            this.btnDolandiricilik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(10)))), ((int)(((byte)(15)))));
            this.btnDolandiricilik.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDolandiricilik.FlatAppearance.BorderSize = 0;
            this.btnDolandiricilik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDolandiricilik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            this.btnDolandiricilik.Location = new System.Drawing.Point(18, 208);
            this.btnDolandiricilik.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
            this.btnDolandiricilik.Name = "btnDolandiricilik";
            this.btnDolandiricilik.Size = new System.Drawing.Size(220, 48);
            this.btnDolandiricilik.TabIndex = 3;
            this.btnDolandiricilik.Text = "⚠   Dolandırıcılık Türleri";
            this.btnDolandiricilik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDolandiricilik.UseVisualStyleBackColor = false;
            this.btnDolandiricilik.Click += new System.EventHandler(this.btnDolandiricilik_Click);
            // 
            // btnSenaryolar
            // 
            this.btnSenaryolar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(10)))), ((int)(((byte)(15)))));
            this.btnSenaryolar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSenaryolar.FlatAppearance.BorderSize = 0;
            this.btnSenaryolar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSenaryolar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            this.btnSenaryolar.Location = new System.Drawing.Point(18, 271);
            this.btnSenaryolar.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
            this.btnSenaryolar.Name = "btnSenaryolar";
            this.btnSenaryolar.Size = new System.Drawing.Size(220, 48);
            this.btnSenaryolar.TabIndex = 4;
            this.btnSenaryolar.Text = "▤   Senaryolar";
            this.btnSenaryolar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSenaryolar.UseVisualStyleBackColor = false;
            // 
            // btnTestKayitlari
            // 
            this.btnTestKayitlari.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(10)))), ((int)(((byte)(15)))));
            this.btnTestKayitlari.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTestKayitlari.FlatAppearance.BorderSize = 0;
            this.btnTestKayitlari.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestKayitlari.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            this.btnTestKayitlari.Location = new System.Drawing.Point(18, 334);
            this.btnTestKayitlari.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
            this.btnTestKayitlari.Name = "btnTestKayitlari";
            this.btnTestKayitlari.Size = new System.Drawing.Size(220, 48);
            this.btnTestKayitlari.TabIndex = 5;
            this.btnTestKayitlari.Text = "✓   Test Kayıtları";
            this.btnTestKayitlari.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTestKayitlari.UseVisualStyleBackColor = false;
            // 
            // btnHatirlatmalar
            // 
            this.btnHatirlatmalar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(10)))), ((int)(((byte)(15)))));
            this.btnHatirlatmalar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHatirlatmalar.FlatAppearance.BorderSize = 0;
            this.btnHatirlatmalar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHatirlatmalar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            this.btnHatirlatmalar.Location = new System.Drawing.Point(18, 397);
            this.btnHatirlatmalar.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
            this.btnHatirlatmalar.Name = "btnHatirlatmalar";
            this.btnHatirlatmalar.Size = new System.Drawing.Size(220, 48);
            this.btnHatirlatmalar.TabIndex = 6;
            this.btnHatirlatmalar.Text = "♧   Hatırlatmalar";
            this.btnHatirlatmalar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHatirlatmalar.UseVisualStyleBackColor = false;
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(10)))), ((int)(((byte)(15)))));
            this.btnRaporlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRaporlar.FlatAppearance.BorderSize = 0;
            this.btnRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporlar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            this.btnRaporlar.Location = new System.Drawing.Point(18, 460);
            this.btnRaporlar.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(220, 48);
            this.btnRaporlar.TabIndex = 7;
            this.btnRaporlar.Text = "▥   Raporlar";
            this.btnRaporlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRaporlar.UseVisualStyleBackColor = false;
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.AutoSize = true;
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHosgeldin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(230)))));
            this.lblHosgeldin.Location = new System.Drawing.Point(256, 15);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(253, 50);
            this.lblHosgeldin.TabIndex = 8;
            this.lblHosgeldin.Text = "Hoş Geldiniz!";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(190)))), ((int)(((byte)(170)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(256, 76);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(321, 23);
            this.lblAltBaslik.TabIndex = 9;
            this.lblAltBaslik.Text = "SiberKalkan Yönetim ve Güvenlik Merkezi";
            // 
            // pnlAyirici
            // 
            this.pnlAyirici.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(181)))), ((int)(((byte)(109)))));
            this.pnlAyirici.Location = new System.Drawing.Point(265, 128);
            this.pnlAyirici.Name = "pnlAyirici";
            this.pnlAyirici.Size = new System.Drawing.Size(850, 2);
            this.pnlAyirici.TabIndex = 10;
            // 
            // pnlKullaniciKart
            // 
            this.pnlKullaniciKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.pnlKullaniciKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKullaniciKart.Controls.Add(this.lblKullaniciBaslik);
            this.pnlKullaniciKart.Controls.Add(this.lblToplamKullanici);
            this.pnlKullaniciKart.Location = new System.Drawing.Point(274, 166);
            this.pnlKullaniciKart.Name = "pnlKullaniciKart";
            this.pnlKullaniciKart.Size = new System.Drawing.Size(190, 125);
            this.pnlKullaniciKart.TabIndex = 11;
            // 
            // lblKullaniciBaslik
            // 
            this.lblKullaniciBaslik.AutoSize = true;
            this.lblKullaniciBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKullaniciBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(181)))), ((int)(((byte)(109)))));
            this.lblKullaniciBaslik.Location = new System.Drawing.Point(3, 72);
            this.lblKullaniciBaslik.Name = "lblKullaniciBaslik";
            this.lblKullaniciBaslik.Size = new System.Drawing.Size(153, 20);
            this.lblKullaniciBaslik.TabIndex = 1;
            this.lblKullaniciBaslik.Text = "TOPLAM KULLANICI";
            // 
            // lblToplamKullanici
            // 
            this.lblToplamKullanici.AutoSize = true;
            this.lblToplamKullanici.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamKullanici.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(230)))));
            this.lblToplamKullanici.Location = new System.Drawing.Point(3, 6);
            this.lblToplamKullanici.Name = "lblToplamKullanici";
            this.lblToplamKullanici.Size = new System.Drawing.Size(75, 59);
            this.lblToplamKullanici.TabIndex = 0;
            this.lblToplamKullanici.Text = "06";
            // 
            // pnlSenaryoKart
            // 
            this.pnlSenaryoKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.pnlSenaryoKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSenaryoKart.Controls.Add(this.label1);
            this.pnlSenaryoKart.Controls.Add(this.lblSenaryoSayisi);
            this.pnlSenaryoKart.Location = new System.Drawing.Point(503, 166);
            this.pnlSenaryoKart.Name = "pnlSenaryoKart";
            this.pnlSenaryoKart.Size = new System.Drawing.Size(190, 125);
            this.pnlSenaryoKart.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(181)))), ((int)(((byte)(109)))));
            this.label1.Location = new System.Drawing.Point(3, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "SENARYO SAYISI";
            // 
            // lblSenaryoSayisi
            // 
            this.lblSenaryoSayisi.AutoSize = true;
            this.lblSenaryoSayisi.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSenaryoSayisi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(230)))));
            this.lblSenaryoSayisi.Location = new System.Drawing.Point(3, 6);
            this.lblSenaryoSayisi.Name = "lblSenaryoSayisi";
            this.lblSenaryoSayisi.Size = new System.Drawing.Size(75, 59);
            this.lblSenaryoSayisi.TabIndex = 0;
            this.lblSenaryoSayisi.Text = "01";
            // 
            // pnlTestKart
            // 
            this.pnlTestKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.pnlTestKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTestKart.Controls.Add(this.label3);
            this.pnlTestKart.Controls.Add(this.lblCozulenTest);
            this.pnlTestKart.Location = new System.Drawing.Point(729, 166);
            this.pnlTestKart.Name = "pnlTestKart";
            this.pnlTestKart.Size = new System.Drawing.Size(190, 125);
            this.pnlTestKart.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(181)))), ((int)(((byte)(109)))));
            this.label3.Location = new System.Drawing.Point(3, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "ÇÖZÜLEN TEST";
            // 
            // lblCozulenTest
            // 
            this.lblCozulenTest.AutoSize = true;
            this.lblCozulenTest.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCozulenTest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(230)))));
            this.lblCozulenTest.Location = new System.Drawing.Point(3, 6);
            this.lblCozulenTest.Name = "lblCozulenTest";
            this.lblCozulenTest.Size = new System.Drawing.Size(75, 59);
            this.lblCozulenTest.TabIndex = 0;
            this.lblCozulenTest.Text = "01";
            // 
            // pnlBasariKart
            // 
            this.pnlBasariKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.pnlBasariKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBasariKart.Controls.Add(this.label5);
            this.pnlBasariKart.Controls.Add(this.lblBasariOrani);
            this.pnlBasariKart.Location = new System.Drawing.Point(959, 166);
            this.pnlBasariKart.Name = "pnlBasariKart";
            this.pnlBasariKart.Size = new System.Drawing.Size(190, 125);
            this.pnlBasariKart.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(181)))), ((int)(((byte)(109)))));
            this.label5.Location = new System.Drawing.Point(3, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(117, 20);
            this.label5.TabIndex = 1;
            this.label5.Text = "BAŞARI ORANI";
            // 
            // lblBasariOrani
            // 
            this.lblBasariOrani.AutoSize = true;
            this.lblBasariOrani.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBasariOrani.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(230)))));
            this.lblBasariOrani.Location = new System.Drawing.Point(3, 6);
            this.lblBasariOrani.Name = "lblBasariOrani";
            this.lblBasariOrani.Size = new System.Drawing.Size(137, 59);
            this.lblBasariOrani.TabIndex = 0;
            this.lblBasariOrani.Text = "%100";
            // 
            // pnlBasariGrafik
            // 
            this.pnlBasariGrafik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.pnlBasariGrafik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBasariGrafik.Controls.Add(this.chartKullaniciBasari);
            this.pnlBasariGrafik.Controls.Add(this.lblGrafikBaslik);
            this.pnlBasariGrafik.Location = new System.Drawing.Point(274, 380);
            this.pnlBasariGrafik.Name = "pnlBasariGrafik";
            this.pnlBasariGrafik.Size = new System.Drawing.Size(400, 230);
            this.pnlBasariGrafik.TabIndex = 13;
            // 
            // chartKullaniciBasari
            // 
            this.chartKullaniciBasari.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            chartArea10.AxisX.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            chartArea10.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            chartArea10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            chartArea10.Name = "ChartArea1";
            this.chartKullaniciBasari.ChartAreas.Add(chartArea10);
            legend10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            legend10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            legend10.Name = "Legend1";
            this.chartKullaniciBasari.Legends.Add(legend10);
            this.chartKullaniciBasari.Location = new System.Drawing.Point(13, 48);
            this.chartKullaniciBasari.Name = "chartKullaniciBasari";
            series10.ChartArea = "ChartArea1";
            series10.Color = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(181)))), ((int)(((byte)(109)))));
            series10.Legend = "Legend1";
            series10.Name = "KullaniciBasari";
            this.chartKullaniciBasari.Series.Add(series10);
            this.chartKullaniciBasari.Size = new System.Drawing.Size(350, 160);
            this.chartKullaniciBasari.TabIndex = 1;
            this.chartKullaniciBasari.Text = "chart1";
            // 
            // lblGrafikBaslik
            // 
            this.lblGrafikBaslik.AutoSize = true;
            this.lblGrafikBaslik.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGrafikBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(181)))), ((int)(((byte)(109)))));
            this.lblGrafikBaslik.Location = new System.Drawing.Point(8, 8);
            this.lblGrafikBaslik.Name = "lblGrafikBaslik";
            this.lblGrafikBaslik.Size = new System.Drawing.Size(253, 25);
            this.lblGrafikBaslik.TabIndex = 0;
            this.lblGrafikBaslik.Text = "KULLANICI BAŞARI ANALİZİ";
            // 
            // pnlSonIslemler
            // 
            this.pnlSonIslemler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.pnlSonIslemler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSonIslemler.Controls.Add(this.lstSonIslemler);
            this.pnlSonIslemler.Controls.Add(this.lblIslemBaslik);
            this.pnlSonIslemler.Location = new System.Drawing.Point(729, 380);
            this.pnlSonIslemler.Name = "pnlSonIslemler";
            this.pnlSonIslemler.Size = new System.Drawing.Size(400, 230);
            this.pnlSonIslemler.TabIndex = 14;
            // 
            // lstSonIslemler
            // 
            this.lstSonIslemler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.lstSonIslemler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstSonIslemler.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstSonIslemler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(220)))));
            this.lstSonIslemler.FormattingEnabled = true;
            this.lstSonIslemler.ItemHeight = 20;
            this.lstSonIslemler.Location = new System.Drawing.Point(13, 45);
            this.lstSonIslemler.Name = "lstSonIslemler";
            this.lstSonIslemler.Size = new System.Drawing.Size(350, 140);
            this.lstSonIslemler.TabIndex = 5;
            this.lstSonIslemler.SelectedIndexChanged += new System.EventHandler(this.lstSonIslemler_SelectedIndexChanged);
            // 
            // lblIslemBaslik
            // 
            this.lblIslemBaslik.AutoSize = true;
            this.lblIslemBaslik.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIslemBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(181)))), ((int)(((byte)(109)))));
            this.lblIslemBaslik.Location = new System.Drawing.Point(19, 8);
            this.lblIslemBaslik.Name = "lblIslemBaslik";
            this.lblIslemBaslik.Size = new System.Drawing.Size(138, 25);
            this.lblIslemBaslik.TabIndex = 0;
            this.lblIslemBaslik.Text = "SON İŞLEMLER";
            // 
            // pnlKullanicilar
            // 
            this.pnlKullanicilar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlKullanicilar.Controls.Add(this.txtGuncelEposta);
            this.pnlKullanicilar.Controls.Add(this.txtGuncelKullaniciAdi);
            this.pnlKullanicilar.Controls.Add(this.txtYeniKullaniciEposta);
            this.pnlKullanicilar.Controls.Add(this.txtYeniKullaniciAdi);
            this.pnlKullanicilar.Controls.Add(this.btnKKullaniciAra);
            this.pnlKullanicilar.Controls.Add(this.btnKullaniciSil);
            this.pnlKullanicilar.Controls.Add(this.btnKullaniciGuncelle);
            this.pnlKullanicilar.Controls.Add(this.btnKulllaniciEkle);
            this.pnlKullanicilar.Controls.Add(this.dgvKullanicilar);
            this.pnlKullanicilar.Controls.Add(this.txtKullaniciAra);
            this.pnlKullanicilar.Controls.Add(this.lblKullaniciYonetimiBaslik);
            this.pnlKullanicilar.Location = new System.Drawing.Point(250, 0);
            this.pnlKullanicilar.Name = "pnlKullanicilar";
            this.pnlKullanicilar.Size = new System.Drawing.Size(950, 750);
            this.pnlKullanicilar.TabIndex = 15;
            this.pnlKullanicilar.Visible = false;
            // 
            // txtGuncelEposta
            // 
            this.txtGuncelEposta.Location = new System.Drawing.Point(210, 641);
            this.txtGuncelEposta.Name = "txtGuncelEposta";
            this.txtGuncelEposta.Size = new System.Drawing.Size(100, 22);
            this.txtGuncelEposta.TabIndex = 11;
            // 
            // txtGuncelKullaniciAdi
            // 
            this.txtGuncelKullaniciAdi.Location = new System.Drawing.Point(210, 604);
            this.txtGuncelKullaniciAdi.Name = "txtGuncelKullaniciAdi";
            this.txtGuncelKullaniciAdi.Size = new System.Drawing.Size(101, 22);
            this.txtGuncelKullaniciAdi.TabIndex = 10;
            // 
            // txtYeniKullaniciEposta
            // 
            this.txtYeniKullaniciEposta.Location = new System.Drawing.Point(159, 102);
            this.txtYeniKullaniciEposta.Name = "txtYeniKullaniciEposta";
            this.txtYeniKullaniciEposta.Size = new System.Drawing.Size(100, 22);
            this.txtYeniKullaniciEposta.TabIndex = 8;
            // 
            // txtYeniKullaniciAdi
            // 
            this.txtYeniKullaniciAdi.Location = new System.Drawing.Point(30, 102);
            this.txtYeniKullaniciAdi.Name = "txtYeniKullaniciAdi";
            this.txtYeniKullaniciAdi.Size = new System.Drawing.Size(100, 22);
            this.txtYeniKullaniciAdi.TabIndex = 7;
            // 
            // btnKKullaniciAra
            // 
            this.btnKKullaniciAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.btnKKullaniciAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKKullaniciAra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(230)))));
            this.btnKKullaniciAra.Location = new System.Drawing.Point(372, 62);
            this.btnKKullaniciAra.Name = "btnKKullaniciAra";
            this.btnKKullaniciAra.Size = new System.Drawing.Size(85, 35);
            this.btnKKullaniciAra.TabIndex = 6;
            this.btnKKullaniciAra.Text = "ARA";
            this.btnKKullaniciAra.UseVisualStyleBackColor = false;
            this.btnKKullaniciAra.Click += new System.EventHandler(this.btnKKullaniciAra_Click);
            // 
            // btnKullaniciSil
            // 
            this.btnKullaniciSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.btnKullaniciSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKullaniciSil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(230)))));
            this.btnKullaniciSil.Location = new System.Drawing.Point(380, 566);
            this.btnKullaniciSil.Name = "btnKullaniciSil";
            this.btnKullaniciSil.Size = new System.Drawing.Size(107, 23);
            this.btnKullaniciSil.TabIndex = 5;
            this.btnKullaniciSil.Text = "Sil";
            this.btnKullaniciSil.UseVisualStyleBackColor = false;
            this.btnKullaniciSil.Click += new System.EventHandler(this.btnKullaniciSil_Click);
            // 
            // btnKullaniciGuncelle
            // 
            this.btnKullaniciGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.btnKullaniciGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKullaniciGuncelle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(230)))));
            this.btnKullaniciGuncelle.Location = new System.Drawing.Point(209, 566);
            this.btnKullaniciGuncelle.Name = "btnKullaniciGuncelle";
            this.btnKullaniciGuncelle.Size = new System.Drawing.Size(102, 23);
            this.btnKullaniciGuncelle.TabIndex = 4;
            this.btnKullaniciGuncelle.Text = "Güncelle";
            this.btnKullaniciGuncelle.UseVisualStyleBackColor = false;
            this.btnKullaniciGuncelle.Click += new System.EventHandler(this.btnKullaniciGuncelle_Click);
            // 
            // btnKulllaniciEkle
            // 
            this.btnKulllaniciEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.btnKulllaniciEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKulllaniciEkle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(230)))));
            this.btnKulllaniciEkle.Location = new System.Drawing.Point(38, 566);
            this.btnKulllaniciEkle.Name = "btnKulllaniciEkle";
            this.btnKulllaniciEkle.Size = new System.Drawing.Size(131, 23);
            this.btnKulllaniciEkle.TabIndex = 3;
            this.btnKulllaniciEkle.Text = "Yeni Kullanıcı";
            this.btnKulllaniciEkle.UseVisualStyleBackColor = false;
            this.btnKulllaniciEkle.Click += new System.EventHandler(this.btnKulllaniciEkle_Click);
            // 
            // dgvKullanicilar
            // 
            this.dgvKullanicilar.AllowUserToAddRows = false;
            this.dgvKullanicilar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKullanicilar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKullanicilar.Location = new System.Drawing.Point(30, 130);
            this.dgvKullanicilar.MultiSelect = false;
            this.dgvKullanicilar.Name = "dgvKullanicilar";
            this.dgvKullanicilar.ReadOnly = true;
            this.dgvKullanicilar.RowHeadersWidth = 51;
            this.dgvKullanicilar.RowTemplate.Height = 24;
            this.dgvKullanicilar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKullanicilar.Size = new System.Drawing.Size(850, 400);
            this.dgvKullanicilar.TabIndex = 2;
            this.dgvKullanicilar.SelectionChanged += new System.EventHandler(this.dgvKullanicilar_SelectionChanged);
            // 
            // txtKullaniciAra
            // 
            this.txtKullaniciAra.Location = new System.Drawing.Point(23, 68);
            this.txtKullaniciAra.Name = "txtKullaniciAra";
            this.txtKullaniciAra.Size = new System.Drawing.Size(300, 22);
            this.txtKullaniciAra.TabIndex = 1;
            // 
            // lblKullaniciYonetimiBaslik
            // 
            this.lblKullaniciYonetimiBaslik.AutoSize = true;
            this.lblKullaniciYonetimiBaslik.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKullaniciYonetimiBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(230)))));
            this.lblKullaniciYonetimiBaslik.Location = new System.Drawing.Point(15, 13);
            this.lblKullaniciYonetimiBaslik.Name = "lblKullaniciYonetimiBaslik";
            this.lblKullaniciYonetimiBaslik.Size = new System.Drawing.Size(358, 45);
            this.lblKullaniciYonetimiBaslik.TabIndex = 0;
            this.lblKullaniciYonetimiBaslik.Text = "KULLANICI YÖNETİMİ";
            // 
            // pnlDolandiricilikTurleri
            // 
            this.pnlDolandiricilikTurleri.Controls.Add(this.dgvDolandiricilikTurleri);
            this.pnlDolandiricilikTurleri.Controls.Add(this.lblDolandiricilikBaslik);
            this.pnlDolandiricilikTurleri.Location = new System.Drawing.Point(-9, -24);
            this.pnlDolandiricilikTurleri.Name = "pnlDolandiricilikTurleri";
            this.pnlDolandiricilikTurleri.Size = new System.Drawing.Size(1200, 750);
            this.pnlDolandiricilikTurleri.TabIndex = 16;
            this.pnlDolandiricilikTurleri.Visible = false;
            this.pnlDolandiricilikTurleri.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDolandiricilikTurleri_Paint_1);
            // 
            // dgvDolandiricilikTurleri
            // 
            this.dgvDolandiricilikTurleri.AllowUserToAddRows = false;
            this.dgvDolandiricilikTurleri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDolandiricilikTurleri.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.dgvDolandiricilikTurleri.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDolandiricilikTurleri.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvDolandiricilikTurleri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDolandiricilikTurleri.EnableHeadersVisualStyles = false;
            this.dgvDolandiricilikTurleri.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgvDolandiricilikTurleri.Location = new System.Drawing.Point(34, 169);
            this.dgvDolandiricilikTurleri.MultiSelect = false;
            this.dgvDolandiricilikTurleri.Name = "dgvDolandiricilikTurleri";
            this.dgvDolandiricilikTurleri.ReadOnly = true;
            this.dgvDolandiricilikTurleri.RowHeadersVisible = false;
            this.dgvDolandiricilikTurleri.RowHeadersWidth = 51;
            this.dgvDolandiricilikTurleri.RowTemplate.Height = 24;
            this.dgvDolandiricilikTurleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDolandiricilikTurleri.Size = new System.Drawing.Size(900, 400);
            this.dgvDolandiricilikTurleri.TabIndex = 1;
            this.dgvDolandiricilikTurleri.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDolandiricilikTurleri_CellContentClick);
            // 
            // lblDolandiricilikBaslik
            // 
            this.lblDolandiricilikBaslik.AutoSize = true;
            this.lblDolandiricilikBaslik.Font = new System.Drawing.Font("Segoe UI", 19.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDolandiricilikBaslik.ForeColor = System.Drawing.Color.White;
            this.lblDolandiricilikBaslik.Location = new System.Drawing.Point(250, 15);
            this.lblDolandiricilikBaslik.Name = "lblDolandiricilikBaslik";
            this.lblDolandiricilikBaslik.Size = new System.Drawing.Size(411, 45);
            this.lblDolandiricilikBaslik.TabIndex = 0;
            this.lblDolandiricilikBaslik.Text = "DOLANDIRICILIK TÜRLERİ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(1182, 703);
            this.Controls.Add(this.pnlDolandiricilikTurleri);
            this.Controls.Add(this.pnlKullanicilar);
            this.Controls.Add(this.pnlSonIslemler);
            this.Controls.Add(this.pnlBasariGrafik);
            this.Controls.Add(this.pnlBasariKart);
            this.Controls.Add(this.pnlTestKart);
            this.Controls.Add(this.pnlSenaryoKart);
            this.Controls.Add(this.pnlKullaniciKart);
            this.Controls.Add(this.pnlAyirici);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.lblAltBaslik);
            this.Controls.Add(this.lblHosgeldin);
            this.Name = "Form1";
            this.Text = "SiberKalkan - Siber Güvenlik Farkındalık Otomasyonu";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.pnlKullaniciKart.ResumeLayout(false);
            this.pnlKullaniciKart.PerformLayout();
            this.pnlSenaryoKart.ResumeLayout(false);
            this.pnlSenaryoKart.PerformLayout();
            this.pnlTestKart.ResumeLayout(false);
            this.pnlTestKart.PerformLayout();
            this.pnlBasariKart.ResumeLayout(false);
            this.pnlBasariKart.PerformLayout();
            this.pnlBasariGrafik.ResumeLayout(false);
            this.pnlBasariGrafik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartKullaniciBasari)).EndInit();
            this.pnlSonIslemler.ResumeLayout(false);
            this.pnlSonIslemler.PerformLayout();
            this.pnlKullanicilar.ResumeLayout(false);
            this.pnlKullanicilar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).EndInit();
            this.pnlDolandiricilikTurleri.ResumeLayout(false);
            this.pnlDolandiricilikTurleri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDolandiricilikTurleri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnlMenu;
        private System.Windows.Forms.Label lbllogo;
        private System.Windows.Forms.Button btnAnaSayfa;
        private System.Windows.Forms.Button btnkKullanicilar;
        private System.Windows.Forms.Button btnDolandiricilik;
        private System.Windows.Forms.Button btnSenaryolar;
        private System.Windows.Forms.Button btnTestKayitlari;
        private System.Windows.Forms.Button btnHatirlatmalar;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.FlowLayoutPanel pnlAyirici;
        private System.Windows.Forms.Panel pnlKullaniciKart;
        private System.Windows.Forms.Label lblToplamKullanici;
        private System.Windows.Forms.Label lblKullaniciBaslik;
        private System.Windows.Forms.Panel pnlSenaryoKart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblSenaryoSayisi;
        private System.Windows.Forms.Panel pnlTestKart;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblCozulenTest;
        private System.Windows.Forms.Panel pnlBasariKart;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblBasariOrani;
        private System.Windows.Forms.Panel pnlBasariGrafik;
        private System.Windows.Forms.Panel pnlSonIslemler;
        private System.Windows.Forms.Label lblGrafikBaslik;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartKullaniciBasari;
        private System.Windows.Forms.Label lblIslemBaslik;
        private System.Windows.Forms.ListBox lstSonIslemler;
        private System.Windows.Forms.Panel pnlKullanicilar;
        private System.Windows.Forms.TextBox txtKullaniciAra;
        private System.Windows.Forms.Label lblKullaniciYonetimiBaslik;
        private System.Windows.Forms.DataGridView dgvKullanicilar;
        private System.Windows.Forms.Button btnKullaniciSil;
        private System.Windows.Forms.Button btnKullaniciGuncelle;
        private System.Windows.Forms.Button btnKulllaniciEkle;
        private System.Windows.Forms.Button btnKKullaniciAra;
        private System.Windows.Forms.TextBox txtYeniKullaniciEposta;
        private System.Windows.Forms.TextBox txtYeniKullaniciAdi;
        private System.Windows.Forms.TextBox txtGuncelEposta;
        private System.Windows.Forms.TextBox txtGuncelKullaniciAdi;
        private System.Windows.Forms.Panel pnlDolandiricilikTurleri;
        private System.Windows.Forms.DataGridView dgvDolandiricilikTurleri;
        private System.Windows.Forms.Label lblDolandiricilikBaslik;
    }
}

