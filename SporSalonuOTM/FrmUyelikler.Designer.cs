namespace SporSalonuOTM
{
    partial class FrmUyelikler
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpYeniUyelik = new System.Windows.Forms.GroupBox();
            this.btnUyelikOlustur = new System.Windows.Forms.Button();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.cmbPaket = new System.Windows.Forms.ComboBox();
            this.lblPaket = new System.Windows.Forms.Label();
            this.cmbUye = new System.Windows.Forms.ComboBox();
            this.lblUye = new System.Windows.Forms.Label();
            this.grpOdemeAl = new System.Windows.Forms.GroupBox();
            this.lblKalanBorcBilgi = new System.Windows.Forms.Label();
            this.btnOdemeAl = new System.Windows.Forms.Button();
            this.cmbOdemeTipi = new System.Windows.Forms.ComboBox();
            this.lblOdemeTipi = new System.Windows.Forms.Label();
            this.txtOdemeTutar = new System.Windows.Forms.TextBox();
            this.lblOdemeTutar = new System.Windows.Forms.Label();
            this.txtSeciliUyelikId = new System.Windows.Forms.TextBox();
            this.lblSeciliUyelikId = new System.Windows.Forms.Label();
            this.grpUyelikler = new System.Windows.Forms.GroupBox();
            this.txtUyeAra = new System.Windows.Forms.TextBox();
            this.lblUyeAra = new System.Windows.Forms.Label();
            this.dgvUyelikler = new System.Windows.Forms.DataGridView();
            this.grpOdemeler = new System.Windows.Forms.GroupBox();
            this.dgvOdemeler = new System.Windows.Forms.DataGridView();
            this.pnlUst.SuspendLayout();
            this.grpYeniUyelik.SuspendLayout();
            this.grpOdemeAl.SuspendLayout();
            this.grpUyelikler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUyelikler)).BeginInit();
            this.grpOdemeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdemeler)).BeginInit();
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
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(1493, 68);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "💳 ÜYELİK VE ÖDEME YÖNETİMİ";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpYeniUyelik
            // 
            this.grpYeniUyelik.BackColor = System.Drawing.Color.White;
            this.grpYeniUyelik.Controls.Add(this.btnUyelikOlustur);
            this.grpYeniUyelik.Controls.Add(this.dtpBaslangic);
            this.grpYeniUyelik.Controls.Add(this.lblBaslangic);
            this.grpYeniUyelik.Controls.Add(this.cmbPaket);
            this.grpYeniUyelik.Controls.Add(this.lblPaket);
            this.grpYeniUyelik.Controls.Add(this.cmbUye);
            this.grpYeniUyelik.Controls.Add(this.lblUye);
            this.grpYeniUyelik.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpYeniUyelik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.grpYeniUyelik.Location = new System.Drawing.Point(20, 84);
            this.grpYeniUyelik.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpYeniUyelik.Name = "grpYeniUyelik";
            this.grpYeniUyelik.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpYeniUyelik.Size = new System.Drawing.Size(713, 203);
            this.grpYeniUyelik.TabIndex = 1;
            this.grpYeniUyelik.TabStop = false;
            this.grpYeniUyelik.Text = "Yeni Üyelik Oluştur";
            // 
            // btnUyelikOlustur
            // 
            this.btnUyelikOlustur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnUyelikOlustur.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUyelikOlustur.FlatAppearance.BorderSize = 0;
            this.btnUyelikOlustur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUyelikOlustur.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnUyelikOlustur.ForeColor = System.Drawing.Color.White;
            this.btnUyelikOlustur.Location = new System.Drawing.Point(433, 124);
            this.btnUyelikOlustur.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUyelikOlustur.Name = "btnUyelikOlustur";
            this.btnUyelikOlustur.Size = new System.Drawing.Size(247, 49);
            this.btnUyelikOlustur.TabIndex = 6;
            this.btnUyelikOlustur.Text = "✚ Üyelik Oluştur";
            this.btnUyelikOlustur.UseVisualStyleBackColor = false;
            this.btnUyelikOlustur.Click += new System.EventHandler(this.btnUyelikOlustur_Click);
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(167, 124);
            this.dtpBaslangic.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(239, 29);
            this.dtpBaslangic.TabIndex = 5;
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Location = new System.Drawing.Point(27, 128);
            this.lblBaslangic.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(130, 23);
            this.lblBaslangic.TabIndex = 4;
            this.lblBaslangic.Text = "Başlangıç Tarihi:";
            // 
            // cmbPaket
            // 
            this.cmbPaket.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaket.FormattingEnabled = true;
            this.cmbPaket.Location = new System.Drawing.Point(167, 80);
            this.cmbPaket.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbPaket.Name = "cmbPaket";
            this.cmbPaket.Size = new System.Drawing.Size(512, 29);
            this.cmbPaket.TabIndex = 3;
            // 
            // lblPaket
            // 
            this.lblPaket.AutoSize = true;
            this.lblPaket.Location = new System.Drawing.Point(27, 84);
            this.lblPaket.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPaket.Name = "lblPaket";
            this.lblPaket.Size = new System.Drawing.Size(55, 23);
            this.lblPaket.TabIndex = 2;
            this.lblPaket.Text = "Paket:";
            // 
            // cmbUye
            // 
            this.cmbUye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUye.FormattingEnabled = true;
            this.cmbUye.Location = new System.Drawing.Point(167, 36);
            this.cmbUye.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbUye.Name = "cmbUye";
            this.cmbUye.Size = new System.Drawing.Size(512, 29);
            this.cmbUye.TabIndex = 1;
            // 
            // lblUye
            // 
            this.lblUye.AutoSize = true;
            this.lblUye.Location = new System.Drawing.Point(27, 39);
            this.lblUye.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUye.Name = "lblUye";
            this.lblUye.Size = new System.Drawing.Size(43, 23);
            this.lblUye.TabIndex = 0;
            this.lblUye.Text = "Üye:";
            // 
            // grpOdemeAl
            // 
            this.grpOdemeAl.BackColor = System.Drawing.Color.White;
            this.grpOdemeAl.Controls.Add(this.lblKalanBorcBilgi);
            this.grpOdemeAl.Controls.Add(this.btnOdemeAl);
            this.grpOdemeAl.Controls.Add(this.cmbOdemeTipi);
            this.grpOdemeAl.Controls.Add(this.lblOdemeTipi);
            this.grpOdemeAl.Controls.Add(this.txtOdemeTutar);
            this.grpOdemeAl.Controls.Add(this.lblOdemeTutar);
            this.grpOdemeAl.Controls.Add(this.txtSeciliUyelikId);
            this.grpOdemeAl.Controls.Add(this.lblSeciliUyelikId);
            this.grpOdemeAl.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpOdemeAl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.grpOdemeAl.Location = new System.Drawing.Point(757, 84);
            this.grpOdemeAl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpOdemeAl.Name = "grpOdemeAl";
            this.grpOdemeAl.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpOdemeAl.Size = new System.Drawing.Size(716, 203);
            this.grpOdemeAl.TabIndex = 2;
            this.grpOdemeAl.TabStop = false;
            this.grpOdemeAl.Text = "Ödeme Al";
            // 
            // lblKalanBorcBilgi
            // 
            this.lblKalanBorcBilgi.AutoSize = true;
            this.lblKalanBorcBilgi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblKalanBorcBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblKalanBorcBilgi.Location = new System.Drawing.Point(340, 39);
            this.lblKalanBorcBilgi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKalanBorcBilgi.Name = "lblKalanBorcBilgi";
            this.lblKalanBorcBilgi.Size = new System.Drawing.Size(139, 23);
            this.lblKalanBorcBilgi.TabIndex = 7;
            this.lblKalanBorcBilgi.Text = "Kalan Borç: 0 TL";
            // 
            // btnOdemeAl
            // 
            this.btnOdemeAl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnOdemeAl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdemeAl.FlatAppearance.BorderSize = 0;
            this.btnOdemeAl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdemeAl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnOdemeAl.ForeColor = System.Drawing.Color.White;
            this.btnOdemeAl.Location = new System.Drawing.Point(433, 124);
            this.btnOdemeAl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnOdemeAl.Name = "btnOdemeAl";
            this.btnOdemeAl.Size = new System.Drawing.Size(247, 49);
            this.btnOdemeAl.TabIndex = 6;
            this.btnOdemeAl.Text = "💳 Ödeme Al";
            this.btnOdemeAl.UseVisualStyleBackColor = false;
            this.btnOdemeAl.Click += new System.EventHandler(this.btnOdemeAl_Click);
            // 
            // cmbOdemeTipi
            // 
            this.cmbOdemeTipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeTipi.FormattingEnabled = true;
            this.cmbOdemeTipi.Items.AddRange(new object[] {
            "Nakit",
            "Kredi Kartı",
            "Havale / EFT"});
            this.cmbOdemeTipi.Location = new System.Drawing.Point(180, 124);
            this.cmbOdemeTipi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbOdemeTipi.Name = "cmbOdemeTipi";
            this.cmbOdemeTipi.Size = new System.Drawing.Size(225, 29);
            this.cmbOdemeTipi.TabIndex = 5;
            // 
            // lblOdemeTipi
            // 
            this.lblOdemeTipi.AutoSize = true;
            this.lblOdemeTipi.Location = new System.Drawing.Point(27, 128);
            this.lblOdemeTipi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOdemeTipi.Name = "lblOdemeTipi";
            this.lblOdemeTipi.Size = new System.Drawing.Size(102, 23);
            this.lblOdemeTipi.TabIndex = 4;
            this.lblOdemeTipi.Text = "Ödeme Tipi:";
            // 
            // txtOdemeTutar
            // 
            this.txtOdemeTutar.Location = new System.Drawing.Point(180, 80);
            this.txtOdemeTutar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtOdemeTutar.Name = "txtOdemeTutar";
            this.txtOdemeTutar.Size = new System.Drawing.Size(225, 29);
            this.txtOdemeTutar.TabIndex = 3;
            // 
            // lblOdemeTutar
            // 
            this.lblOdemeTutar.AutoSize = true;
            this.lblOdemeTutar.Location = new System.Drawing.Point(27, 84);
            this.lblOdemeTutar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOdemeTutar.Name = "lblOdemeTutar";
            this.lblOdemeTutar.Size = new System.Drawing.Size(135, 23);
            this.lblOdemeTutar.TabIndex = 2;
            this.lblOdemeTutar.Text = "Ödenecek Tutar:";
            // 
            // txtSeciliUyelikId
            // 
            this.txtSeciliUyelikId.Location = new System.Drawing.Point(180, 36);
            this.txtSeciliUyelikId.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSeciliUyelikId.Name = "txtSeciliUyelikId";
            this.txtSeciliUyelikId.ReadOnly = true;
            this.txtSeciliUyelikId.Size = new System.Drawing.Size(132, 29);
            this.txtSeciliUyelikId.TabIndex = 1;
            // 
            // lblSeciliUyelikId
            // 
            this.lblSeciliUyelikId.AutoSize = true;
            this.lblSeciliUyelikId.Location = new System.Drawing.Point(27, 39);
            this.lblSeciliUyelikId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSeciliUyelikId.Name = "lblSeciliUyelikId";
            this.lblSeciliUyelikId.Size = new System.Drawing.Size(124, 23);
            this.lblSeciliUyelikId.TabIndex = 0;
            this.lblSeciliUyelikId.Text = "Seçili Üyelik ID:";
            // 
            // grpUyelikler
            // 
            this.grpUyelikler.BackColor = System.Drawing.Color.White;
            this.grpUyelikler.Controls.Add(this.txtUyeAra);
            this.grpUyelikler.Controls.Add(this.lblUyeAra);
            this.grpUyelikler.Controls.Add(this.dgvUyelikler);
            this.grpUyelikler.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpUyelikler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.grpUyelikler.Location = new System.Drawing.Point(20, 305);
            this.grpUyelikler.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpUyelikler.Name = "grpUyelikler";
            this.grpUyelikler.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpUyelikler.Size = new System.Drawing.Size(900, 394);
            this.grpUyelikler.TabIndex = 3;
            this.grpUyelikler.TabStop = false;
            this.grpUyelikler.Text = "Mevcut Üyelikler";
            // 
            // txtUyeAra
            // 
            this.txtUyeAra.Location = new System.Drawing.Point(123, 29);
            this.txtUyeAra.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtUyeAra.Name = "txtUyeAra";
            this.txtUyeAra.Size = new System.Drawing.Size(345, 29);
            this.txtUyeAra.TabIndex = 2;
            this.txtUyeAra.TextChanged += new System.EventHandler(this.txtUyeAra_TextChanged);
            // 
            // lblUyeAra
            // 
            this.lblUyeAra.AutoSize = true;
            this.lblUyeAra.Location = new System.Drawing.Point(13, 32);
            this.lblUyeAra.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUyeAra.Name = "lblUyeAra";
            this.lblUyeAra.Size = new System.Drawing.Size(102, 23);
            this.lblUyeAra.TabIndex = 1;
            this.lblUyeAra.Text = "🔍 Üye Ara:";
            // 
            // dgvUyelikler
            // 
            this.dgvUyelikler.AllowUserToAddRows = false;
            this.dgvUyelikler.AllowUserToDeleteRows = false;
            this.dgvUyelikler.AllowUserToResizeColumns = false;
            this.dgvUyelikler.AllowUserToResizeRows = false;
            this.dgvUyelikler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUyelikler.BackgroundColor = System.Drawing.Color.White;
            this.dgvUyelikler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUyelikler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUyelikler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvUyelikler.ColumnHeadersHeight = 29;
            this.dgvUyelikler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUyelikler.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvUyelikler.EnableHeadersVisualStyles = false;
            this.dgvUyelikler.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.dgvUyelikler.Location = new System.Drawing.Point(4, 68);
            this.dgvUyelikler.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvUyelikler.MultiSelect = false;
            this.dgvUyelikler.Name = "dgvUyelikler";
            this.dgvUyelikler.ReadOnly = true;
            this.dgvUyelikler.RowHeadersVisible = false;
            this.dgvUyelikler.RowHeadersWidth = 51;
            this.dgvUyelikler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUyelikler.Size = new System.Drawing.Size(892, 322);
            this.dgvUyelikler.TabIndex = 0;
            this.dgvUyelikler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUyelikler_CellClick);
            // 
            // grpOdemeler
            // 
            this.grpOdemeler.BackColor = System.Drawing.Color.White;
            this.grpOdemeler.Controls.Add(this.dgvOdemeler);
            this.grpOdemeler.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.grpOdemeler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.grpOdemeler.Location = new System.Drawing.Point(937, 305);
            this.grpOdemeler.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpOdemeler.Name = "grpOdemeler";
            this.grpOdemeler.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpOdemeler.Size = new System.Drawing.Size(536, 394);
            this.grpOdemeler.TabIndex = 4;
            this.grpOdemeler.TabStop = false;
            this.grpOdemeler.Text = "Seçili Üyeliğin Ödeme Geçmişi";
            // 
            // dgvOdemeler
            // 
            this.dgvOdemeler.AllowUserToAddRows = false;
            this.dgvOdemeler.AllowUserToDeleteRows = false;
            this.dgvOdemeler.AllowUserToResizeColumns = false;
            this.dgvOdemeler.AllowUserToResizeRows = false;
            this.dgvOdemeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOdemeler.BackgroundColor = System.Drawing.Color.White;
            this.dgvOdemeler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOdemeler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOdemeler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvOdemeler.ColumnHeadersHeight = 29;
            this.dgvOdemeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOdemeler.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvOdemeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOdemeler.EnableHeadersVisualStyles = false;
            this.dgvOdemeler.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.dgvOdemeler.Location = new System.Drawing.Point(4, 26);
            this.dgvOdemeler.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvOdemeler.MultiSelect = false;
            this.dgvOdemeler.Name = "dgvOdemeler";
            this.dgvOdemeler.ReadOnly = true;
            this.dgvOdemeler.RowHeadersVisible = false;
            this.dgvOdemeler.RowHeadersWidth = 51;
            this.dgvOdemeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOdemeler.Size = new System.Drawing.Size(528, 364);
            this.dgvOdemeler.TabIndex = 0;
            // 
            // FrmUyelikler
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1493, 716);
            this.Controls.Add(this.grpOdemeler);
            this.Controls.Add(this.grpUyelikler);
            this.Controls.Add(this.grpOdemeAl);
            this.Controls.Add(this.grpYeniUyelik);
            this.Controls.Add(this.pnlUst);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "FrmUyelikler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "💳  Üyelik ve Ödeme Yönetimi";
            this.Load += new System.EventHandler(this.FrmUyelikler_Load);
            this.pnlUst.ResumeLayout(false);
            this.grpYeniUyelik.ResumeLayout(false);
            this.grpYeniUyelik.PerformLayout();
            this.grpOdemeAl.ResumeLayout(false);
            this.grpOdemeAl.PerformLayout();
            this.grpUyelikler.ResumeLayout(false);
            this.grpUyelikler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUyelikler)).EndInit();
            this.grpOdemeler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdemeler)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.GroupBox grpYeniUyelik;
        private System.Windows.Forms.Label lblUye;
        private System.Windows.Forms.ComboBox cmbUye;
        private System.Windows.Forms.Label lblPaket;
        private System.Windows.Forms.ComboBox cmbPaket;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Button btnUyelikOlustur;
        private System.Windows.Forms.GroupBox grpOdemeAl;
        private System.Windows.Forms.Label lblSeciliUyelikId;
        private System.Windows.Forms.TextBox txtSeciliUyelikId;
        private System.Windows.Forms.Label lblKalanBorcBilgi;
        private System.Windows.Forms.Label lblOdemeTutar;
        private System.Windows.Forms.TextBox txtOdemeTutar;
        private System.Windows.Forms.Label lblOdemeTipi;
        private System.Windows.Forms.ComboBox cmbOdemeTipi;
        private System.Windows.Forms.Button btnOdemeAl;
        private System.Windows.Forms.GroupBox grpUyelikler;
        private System.Windows.Forms.Label lblUyeAra;
        private System.Windows.Forms.TextBox txtUyeAra;
        private System.Windows.Forms.DataGridView dgvUyelikler;
        private System.Windows.Forms.GroupBox grpOdemeler;
        private System.Windows.Forms.DataGridView dgvOdemeler;
    }
}