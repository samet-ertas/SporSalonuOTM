namespace SporSalonuOTM
{
    partial class FrmAntrenorler
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpBilgiler = new System.Windows.Forms.GroupBox();
            this.cmbUzmanlik = new System.Windows.Forms.ComboBox();
            this.lblUzmanlik = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.grpAntrenorListesi = new System.Windows.Forms.GroupBox();
            this.dgvAntrenorler = new System.Windows.Forms.DataGridView();
            this.grpBagliUyeler = new System.Windows.Forms.GroupBox();
            this.dgvBagliUyeler = new System.Windows.Forms.DataGridView();
            this.pnlUst.SuspendLayout();
            this.grpBilgiler.SuspendLayout();
            this.grpAntrenorListesi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAntrenorler)).BeginInit();
            this.grpBagliUyeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBagliUyeler)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(53)))), ((int)(((byte)(65)))));
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1493, 68);
            this.pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.BackColor = System.Drawing.Color.White;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(1493, 68);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "📋  Antrenör Yönetimi";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpBilgiler
            // 
            this.grpBilgiler.BackColor = System.Drawing.Color.White;
            this.grpBilgiler.Controls.Add(this.cmbUzmanlik);
            this.grpBilgiler.Controls.Add(this.lblUzmanlik);
            this.grpBilgiler.Controls.Add(this.txtTelefon);
            this.grpBilgiler.Controls.Add(this.lblTelefon);
            this.grpBilgiler.Controls.Add(this.txtSoyad);
            this.grpBilgiler.Controls.Add(this.lblSoyad);
            this.grpBilgiler.Controls.Add(this.txtAd);
            this.grpBilgiler.Controls.Add(this.lblAd);
            this.grpBilgiler.Controls.Add(this.txtId);
            this.grpBilgiler.Controls.Add(this.lblId);
            this.grpBilgiler.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpBilgiler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.grpBilgiler.Location = new System.Drawing.Point(20, 84);
            this.grpBilgiler.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBilgiler.Name = "grpBilgiler";
            this.grpBilgiler.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBilgiler.Size = new System.Drawing.Size(1453, 123);
            this.grpBilgiler.TabIndex = 1;
            this.grpBilgiler.TabStop = false;
            this.grpBilgiler.Text = "Antrenör Bilgileri";
            // 
            // cmbUzmanlik
            // 
            this.cmbUzmanlik.FormattingEnabled = true;
            this.cmbUzmanlik.Items.AddRange(new object[] {
            "Vücut Geliştirme",
            "Pilates & Yoga",
            "Fonksiyonel Antrenman",
            "Pilates & Esneklik",
            "Fitness & Kardiyo"});
            this.cmbUzmanlik.Location = new System.Drawing.Point(633, 75);
            this.cmbUzmanlik.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbUzmanlik.Name = "cmbUzmanlik";
            this.cmbUzmanlik.Size = new System.Drawing.Size(565, 29);
            this.cmbUzmanlik.TabIndex = 9;
            // 
            // lblUzmanlik
            // 
            this.lblUzmanlik.AutoSize = true;
            this.lblUzmanlik.Location = new System.Drawing.Point(493, 79);
            this.lblUzmanlik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUzmanlik.Name = "lblUzmanlik";
            this.lblUzmanlik.Size = new System.Drawing.Size(127, 23);
            this.lblUzmanlik.TabIndex = 8;
            this.lblUzmanlik.Text = "Uzmanlık Alanı:";
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(147, 75);
            this.txtTelefon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(292, 29);
            this.txtTelefon.TabIndex = 7;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(27, 79);
            this.lblTelefon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(68, 23);
            this.lblTelefon.TabIndex = 6;
            this.lblTelefon.Text = "Telefon:";
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(853, 33);
            this.txtSoyad.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(345, 29);
            this.txtSoyad.TabIndex = 5;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(773, 37);
            this.lblSoyad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(60, 23);
            this.lblSoyad.TabIndex = 4;
            this.lblSoyad.Text = "Soyad:";
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(373, 33);
            this.txtAd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(345, 29);
            this.txtAd.TabIndex = 3;
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(320, 37);
            this.lblAd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(35, 23);
            this.lblAd.TabIndex = 2;
            this.lblAd.Text = "Ad:";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(147, 33);
            this.txtId.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(119, 29);
            this.txtId.TabIndex = 1;
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(27, 37);
            this.lblId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(104, 23);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "Antrenör ID:";
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(20, 222);
            this.btnEkle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(147, 44);
            this.btnEkle.TabIndex = 2;
            this.btnEkle.Text = "✚ Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(180, 222);
            this.btnGuncelle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(147, 44);
            this.btnGuncelle.TabIndex = 3;
            this.btnGuncelle.Text = "⟳ Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(340, 222);
            this.btnSil.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(147, 44);
            this.btnSil.TabIndex = 4;
            this.btnSil.Text = "🗑 Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.DarkGray;
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(500, 222);
            this.btnTemizle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(147, 44);
            this.btnTemizle.TabIndex = 5;
            this.btnTemizle.Text = "✕ Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblAra.Location = new System.Drawing.Point(842, 234);
            this.lblAra.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(246, 23);
            this.lblAra.TabIndex = 6;
            this.lblAra.Text = "🔍 Antrenör Ara (Ad/Soyad):";
            // 
            // txtAra
            // 
            this.txtAra.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtAra.Location = new System.Drawing.Point(1087, 229);
            this.txtAra.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(385, 29);
            this.txtAra.TabIndex = 7;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            // 
            // grpAntrenorListesi
            // 
            this.grpAntrenorListesi.BackColor = System.Drawing.Color.White;
            this.grpAntrenorListesi.Controls.Add(this.dgvAntrenorler);
            this.grpAntrenorListesi.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpAntrenorListesi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.grpAntrenorListesi.Location = new System.Drawing.Point(20, 281);
            this.grpAntrenorListesi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpAntrenorListesi.Name = "grpAntrenorListesi";
            this.grpAntrenorListesi.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpAntrenorListesi.Size = new System.Drawing.Size(820, 418);
            this.grpAntrenorListesi.TabIndex = 8;
            this.grpAntrenorListesi.TabStop = false;
            this.grpAntrenorListesi.Text = "Antrenör Listesi";
            // 
            // dgvAntrenorler
            // 
            this.dgvAntrenorler.AllowUserToAddRows = false;
            this.dgvAntrenorler.AllowUserToDeleteRows = false;
            this.dgvAntrenorler.AllowUserToResizeColumns = false;
            this.dgvAntrenorler.AllowUserToResizeRows = false;
            this.dgvAntrenorler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAntrenorler.BackgroundColor = System.Drawing.Color.White;
            this.dgvAntrenorler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAntrenorler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAntrenorler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAntrenorler.ColumnHeadersHeight = 29;
            this.dgvAntrenorler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAntrenorler.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAntrenorler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAntrenorler.EnableHeadersVisualStyles = false;
            this.dgvAntrenorler.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.dgvAntrenorler.Location = new System.Drawing.Point(4, 26);
            this.dgvAntrenorler.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvAntrenorler.MultiSelect = false;
            this.dgvAntrenorler.Name = "dgvAntrenorler";
            this.dgvAntrenorler.ReadOnly = true;
            this.dgvAntrenorler.RowHeadersVisible = false;
            this.dgvAntrenorler.RowHeadersWidth = 51;
            this.dgvAntrenorler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAntrenorler.Size = new System.Drawing.Size(812, 388);
            this.dgvAntrenorler.TabIndex = 0;
            this.dgvAntrenorler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAntrenorler_CellClick);
            // 
            // grpBagliUyeler
            // 
            this.grpBagliUyeler.BackColor = System.Drawing.Color.White;
            this.grpBagliUyeler.Controls.Add(this.dgvBagliUyeler);
            this.grpBagliUyeler.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpBagliUyeler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.grpBagliUyeler.Location = new System.Drawing.Point(857, 281);
            this.grpBagliUyeler.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBagliUyeler.Name = "grpBagliUyeler";
            this.grpBagliUyeler.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBagliUyeler.Size = new System.Drawing.Size(616, 418);
            this.grpBagliUyeler.TabIndex = 9;
            this.grpBagliUyeler.TabStop = false;
            this.grpBagliUyeler.Text = "Seçili Antrenöre Bağlı Üyeler";
            // 
            // dgvBagliUyeler
            // 
            this.dgvBagliUyeler.AllowUserToAddRows = false;
            this.dgvBagliUyeler.AllowUserToDeleteRows = false;
            this.dgvBagliUyeler.AllowUserToResizeColumns = false;
            this.dgvBagliUyeler.AllowUserToResizeRows = false;
            this.dgvBagliUyeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBagliUyeler.BackgroundColor = System.Drawing.Color.White;
            this.dgvBagliUyeler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBagliUyeler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBagliUyeler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvBagliUyeler.ColumnHeadersHeight = 29;
            this.dgvBagliUyeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBagliUyeler.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvBagliUyeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBagliUyeler.EnableHeadersVisualStyles = false;
            this.dgvBagliUyeler.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.dgvBagliUyeler.Location = new System.Drawing.Point(4, 26);
            this.dgvBagliUyeler.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvBagliUyeler.MultiSelect = false;
            this.dgvBagliUyeler.Name = "dgvBagliUyeler";
            this.dgvBagliUyeler.ReadOnly = true;
            this.dgvBagliUyeler.RowHeadersVisible = false;
            this.dgvBagliUyeler.RowHeadersWidth = 51;
            this.dgvBagliUyeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBagliUyeler.Size = new System.Drawing.Size(608, 388);
            this.dgvBagliUyeler.TabIndex = 0;
            // 
            // FrmAntrenorler
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1493, 716);
            this.Controls.Add(this.grpBagliUyeler);
            this.Controls.Add(this.grpAntrenorListesi);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.grpBilgiler);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "FrmAntrenorler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Antrenör Yönetimi";
            this.Load += new System.EventHandler(this.FrmAntrenorler_Load);
            this.pnlUst.ResumeLayout(false);
            this.grpBilgiler.ResumeLayout(false);
            this.grpBilgiler.PerformLayout();
            this.grpAntrenorListesi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAntrenorler)).EndInit();
            this.grpBagliUyeler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBagliUyeler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.GroupBox grpBilgiler;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblUzmanlik;
        private System.Windows.Forms.ComboBox cmbUzmanlik;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.GroupBox grpAntrenorListesi;
        private System.Windows.Forms.DataGridView dgvAntrenorler;
        private System.Windows.Forms.GroupBox grpBagliUyeler;
        private System.Windows.Forms.DataGridView dgvBagliUyeler;
    }
}