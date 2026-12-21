namespace SporSalonuOTM
{
    partial class FrmRaporlar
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpFiltre = new System.Windows.Forms.GroupBox();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBitis = new System.Windows.Forms.Label();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.lblTip = new System.Windows.Forms.Label();
            this.cmbOdemeTipi = new System.Windows.Forms.ComboBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnFiltrele = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.pnlToplam = new System.Windows.Forms.Panel();
            this.lblToplamTutar = new System.Windows.Forms.Label();
            this.lblToplamBaslik = new System.Windows.Forms.Label();
            this.pnlNakit = new System.Windows.Forms.Panel();
            this.lblNakitTutar = new System.Windows.Forms.Label();
            this.lblNakitBaslik = new System.Windows.Forms.Label();
            this.pnlKart = new System.Windows.Forms.Panel();
            this.lblKartTutar = new System.Windows.Forms.Label();
            this.lblKartBaslik = new System.Windows.Forms.Label();
            this.pnlHavale = new System.Windows.Forms.Panel();
            this.lblHavaleTutar = new System.Windows.Forms.Label();
            this.lblHavaleBaslik = new System.Windows.Forms.Label();
            this.pnlIslem = new System.Windows.Forms.Panel();
            this.lblIslemSayisi = new System.Windows.Forms.Label();
            this.lblIslemBaslik = new System.Windows.Forms.Label();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.grpFiltre.SuspendLayout();
            this.pnlToplam.SuspendLayout();
            this.pnlNakit.SuspendLayout();
            this.pnlKart.SuspendLayout();
            this.pnlHavale.SuspendLayout();
            this.pnlIslem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(960, 56);
            this.pnlHeader.TabIndex = 7;
            // 
            // lblBaslik
            // 
            this.lblBaslik.BackColor = System.Drawing.Color.White;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(960, 56);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "📊  Kasa ve Ödeme Raporları";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpFiltre
            // 
            this.grpFiltre.BackColor = System.Drawing.Color.White;
            this.grpFiltre.Controls.Add(this.lblBaslangic);
            this.grpFiltre.Controls.Add(this.dtpBaslangic);
            this.grpFiltre.Controls.Add(this.lblBitis);
            this.grpFiltre.Controls.Add(this.dtpBitis);
            this.grpFiltre.Controls.Add(this.lblTip);
            this.grpFiltre.Controls.Add(this.cmbOdemeTipi);
            this.grpFiltre.Controls.Add(this.lblAra);
            this.grpFiltre.Controls.Add(this.txtAra);
            this.grpFiltre.Controls.Add(this.btnFiltrele);
            this.grpFiltre.Controls.Add(this.btnTemizle);
            this.grpFiltre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpFiltre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.grpFiltre.Location = new System.Drawing.Point(16, 68);
            this.grpFiltre.Name = "grpFiltre";
            this.grpFiltre.Size = new System.Drawing.Size(932, 72);
            this.grpFiltre.TabIndex = 6;
            this.grpFiltre.TabStop = false;
            this.grpFiltre.Text = "Filtreleme";
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Location = new System.Drawing.Point(2, 30);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(78, 21);
            this.lblBaslangic.TabIndex = 0;
            this.lblBaslangic.Text = "Başlangıç:";
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(82, 26);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(110, 29);
            this.dtpBaslangic.TabIndex = 1;
            // 
            // lblBitis
            // 
            this.lblBitis.AutoSize = true;
            this.lblBitis.Location = new System.Drawing.Point(198, 29);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(42, 21);
            this.lblBitis.TabIndex = 2;
            this.lblBitis.Text = "Bitiş:";
            // 
            // dtpBitis
            // 
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(242, 26);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(110, 29);
            this.dtpBitis.TabIndex = 3;
            // 
            // lblTip
            // 
            this.lblTip.AutoSize = true;
            this.lblTip.Location = new System.Drawing.Point(358, 30);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(34, 21);
            this.lblTip.TabIndex = 4;
            this.lblTip.Text = "Tip:";
            // 
            // cmbOdemeTipi
            // 
            this.cmbOdemeTipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeTipi.Location = new System.Drawing.Point(398, 26);
            this.cmbOdemeTipi.Name = "cmbOdemeTipi";
            this.cmbOdemeTipi.Size = new System.Drawing.Size(125, 29);
            this.cmbOdemeTipi.TabIndex = 5;
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(529, 30);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(68, 21);
            this.lblAra.TabIndex = 6;
            this.lblAra.Text = "Üye Ara:";
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(590, 26);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(145, 29);
            this.txtAra.TabIndex = 7;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            // 
            // btnFiltrele
            // 
            this.btnFiltrele.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnFiltrele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltrele.FlatAppearance.BorderSize = 0;
            this.btnFiltrele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltrele.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFiltrele.ForeColor = System.Drawing.Color.White;
            this.btnFiltrele.Location = new System.Drawing.Point(741, 23);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new System.Drawing.Size(91, 32);
            this.btnFiltrele.TabIndex = 8;
            this.btnFiltrele.Text = "🔍 Filtre";
            this.btnFiltrele.UseVisualStyleBackColor = false;
            this.btnFiltrele.Click += new System.EventHandler(this.btnFiltrele_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.DarkGray;
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(838, 23);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(84, 32);
            this.btnTemizle.TabIndex = 9;
            this.btnTemizle.Text = "✕ Sıfırla";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // pnlToplam
            // 
            this.pnlToplam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.pnlToplam.Controls.Add(this.lblToplamTutar);
            this.pnlToplam.Controls.Add(this.lblToplamBaslik);
            this.pnlToplam.Location = new System.Drawing.Point(16, 152);
            this.pnlToplam.Name = "pnlToplam";
            this.pnlToplam.Size = new System.Drawing.Size(176, 70);
            this.pnlToplam.TabIndex = 5;
            // 
            // lblToplamTutar
            // 
            this.lblToplamTutar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblToplamTutar.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblToplamTutar.ForeColor = System.Drawing.Color.White;
            this.lblToplamTutar.Location = new System.Drawing.Point(0, 32);
            this.lblToplamTutar.Name = "lblToplamTutar";
            this.lblToplamTutar.Size = new System.Drawing.Size(176, 38);
            this.lblToplamTutar.TabIndex = 0;
            this.lblToplamTutar.Text = "0 ₺";
            this.lblToplamTutar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblToplamBaslik
            // 
            this.lblToplamBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblToplamBaslik.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamBaslik.ForeColor = System.Drawing.Color.White;
            this.lblToplamBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblToplamBaslik.Name = "lblToplamBaslik";
            this.lblToplamBaslik.Size = new System.Drawing.Size(176, 32);
            this.lblToplamBaslik.TabIndex = 1;
            this.lblToplamBaslik.Text = "Toplam Tahsilat";
            this.lblToplamBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlNakit
            // 
            this.pnlNakit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.pnlNakit.Controls.Add(this.lblNakitTutar);
            this.pnlNakit.Controls.Add(this.lblNakitBaslik);
            this.pnlNakit.Location = new System.Drawing.Point(204, 152);
            this.pnlNakit.Name = "pnlNakit";
            this.pnlNakit.Size = new System.Drawing.Size(176, 70);
            this.pnlNakit.TabIndex = 4;
            // 
            // lblNakitTutar
            // 
            this.lblNakitTutar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNakitTutar.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblNakitTutar.ForeColor = System.Drawing.Color.White;
            this.lblNakitTutar.Location = new System.Drawing.Point(0, 26);
            this.lblNakitTutar.Name = "lblNakitTutar";
            this.lblNakitTutar.Size = new System.Drawing.Size(176, 44);
            this.lblNakitTutar.TabIndex = 0;
            this.lblNakitTutar.Text = "0 ₺";
            this.lblNakitTutar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNakitBaslik
            // 
            this.lblNakitBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNakitBaslik.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNakitBaslik.ForeColor = System.Drawing.Color.White;
            this.lblNakitBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblNakitBaslik.Name = "lblNakitBaslik";
            this.lblNakitBaslik.Size = new System.Drawing.Size(176, 26);
            this.lblNakitBaslik.TabIndex = 1;
            this.lblNakitBaslik.Text = "Nakit";
            this.lblNakitBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlKart
            // 
            this.pnlKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.pnlKart.Controls.Add(this.lblKartTutar);
            this.pnlKart.Controls.Add(this.lblKartBaslik);
            this.pnlKart.Location = new System.Drawing.Point(392, 152);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new System.Drawing.Size(176, 70);
            this.pnlKart.TabIndex = 3;
            // 
            // lblKartTutar
            // 
            this.lblKartTutar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKartTutar.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblKartTutar.ForeColor = System.Drawing.Color.White;
            this.lblKartTutar.Location = new System.Drawing.Point(0, 26);
            this.lblKartTutar.Name = "lblKartTutar";
            this.lblKartTutar.Size = new System.Drawing.Size(176, 44);
            this.lblKartTutar.TabIndex = 0;
            this.lblKartTutar.Text = "0 ₺";
            this.lblKartTutar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKartBaslik
            // 
            this.lblKartBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKartBaslik.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKartBaslik.ForeColor = System.Drawing.Color.White;
            this.lblKartBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblKartBaslik.Name = "lblKartBaslik";
            this.lblKartBaslik.Size = new System.Drawing.Size(176, 26);
            this.lblKartBaslik.TabIndex = 1;
            this.lblKartBaslik.Text = "Kredi Kartı";
            this.lblKartBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlHavale
            // 
            this.pnlHavale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.pnlHavale.Controls.Add(this.lblHavaleTutar);
            this.pnlHavale.Controls.Add(this.lblHavaleBaslik);
            this.pnlHavale.Location = new System.Drawing.Point(580, 152);
            this.pnlHavale.Name = "pnlHavale";
            this.pnlHavale.Size = new System.Drawing.Size(176, 70);
            this.pnlHavale.TabIndex = 2;
            // 
            // lblHavaleTutar
            // 
            this.lblHavaleTutar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHavaleTutar.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHavaleTutar.ForeColor = System.Drawing.Color.White;
            this.lblHavaleTutar.Location = new System.Drawing.Point(0, 26);
            this.lblHavaleTutar.Name = "lblHavaleTutar";
            this.lblHavaleTutar.Size = new System.Drawing.Size(176, 44);
            this.lblHavaleTutar.TabIndex = 0;
            this.lblHavaleTutar.Text = "0 ₺";
            this.lblHavaleTutar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHavaleBaslik
            // 
            this.lblHavaleBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHavaleBaslik.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHavaleBaslik.ForeColor = System.Drawing.Color.White;
            this.lblHavaleBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblHavaleBaslik.Name = "lblHavaleBaslik";
            this.lblHavaleBaslik.Size = new System.Drawing.Size(176, 26);
            this.lblHavaleBaslik.TabIndex = 1;
            this.lblHavaleBaslik.Text = "Havale / EFT";
            this.lblHavaleBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlIslem
            // 
            this.pnlIslem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.pnlIslem.Controls.Add(this.lblIslemSayisi);
            this.pnlIslem.Controls.Add(this.lblIslemBaslik);
            this.pnlIslem.Location = new System.Drawing.Point(768, 152);
            this.pnlIslem.Name = "pnlIslem";
            this.pnlIslem.Size = new System.Drawing.Size(176, 70);
            this.pnlIslem.TabIndex = 1;
            // 
            // lblIslemSayisi
            // 
            this.lblIslemSayisi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIslemSayisi.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblIslemSayisi.ForeColor = System.Drawing.Color.White;
            this.lblIslemSayisi.Location = new System.Drawing.Point(0, 26);
            this.lblIslemSayisi.Name = "lblIslemSayisi";
            this.lblIslemSayisi.Size = new System.Drawing.Size(176, 44);
            this.lblIslemSayisi.TabIndex = 0;
            this.lblIslemSayisi.Text = "0";
            this.lblIslemSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIslemBaslik
            // 
            this.lblIslemBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblIslemBaslik.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIslemBaslik.ForeColor = System.Drawing.Color.White;
            this.lblIslemBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblIslemBaslik.Name = "lblIslemBaslik";
            this.lblIslemBaslik.Size = new System.Drawing.Size(176, 26);
            this.lblIslemBaslik.TabIndex = 1;
            this.lblIslemBaslik.Text = "İşlem Sayısı";
            this.lblIslemBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvRapor
            // 
            this.dgvRapor.AllowUserToAddRows = false;
            this.dgvRapor.AllowUserToDeleteRows = false;
            this.dgvRapor.AllowUserToResizeColumns = false;
            this.dgvRapor.AllowUserToResizeRows = false;
            this.dgvRapor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRapor.BackgroundColor = System.Drawing.Color.White;
            this.dgvRapor.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRapor.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRapor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRapor.ColumnHeadersHeight = 29;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRapor.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRapor.EnableHeadersVisualStyles = false;
            this.dgvRapor.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.dgvRapor.Location = new System.Drawing.Point(16, 234);
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.ReadOnly = true;
            this.dgvRapor.RowHeadersVisible = false;
            this.dgvRapor.RowHeadersWidth = 51;
            this.dgvRapor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRapor.Size = new System.Drawing.Size(928, 330);
            this.dgvRapor.TabIndex = 0;
            // 
            // FrmRaporlar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(960, 580);
            this.Controls.Add(this.dgvRapor);
            this.Controls.Add(this.pnlIslem);
            this.Controls.Add(this.pnlHavale);
            this.Controls.Add(this.pnlKart);
            this.Controls.Add(this.pnlNakit);
            this.Controls.Add(this.pnlToplam);
            this.Controls.Add(this.grpFiltre);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmRaporlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kasa ve Ödeme Raporları";
            this.Load += new System.EventHandler(this.FrmRaporlar_Load);
            this.pnlHeader.ResumeLayout(false);
            this.grpFiltre.ResumeLayout(false);
            this.grpFiltre.PerformLayout();
            this.pnlToplam.ResumeLayout(false);
            this.pnlNakit.ResumeLayout(false);
            this.pnlKart.ResumeLayout(false);
            this.pnlHavale.ResumeLayout(false);
            this.pnlIslem.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.GroupBox grpFiltre;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.ComboBox cmbOdemeTipi;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnFiltrele;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Panel pnlToplam;
        private System.Windows.Forms.Label lblToplamBaslik;
        private System.Windows.Forms.Label lblToplamTutar;
        private System.Windows.Forms.Panel pnlNakit;
        private System.Windows.Forms.Label lblNakitBaslik;
        private System.Windows.Forms.Label lblNakitTutar;
        private System.Windows.Forms.Panel pnlKart;
        private System.Windows.Forms.Label lblKartBaslik;
        private System.Windows.Forms.Label lblKartTutar;
        private System.Windows.Forms.Panel pnlHavale;
        private System.Windows.Forms.Label lblHavaleBaslik;
        private System.Windows.Forms.Label lblHavaleTutar;
        private System.Windows.Forms.Panel pnlIslem;
        private System.Windows.Forms.Label lblIslemBaslik;
        private System.Windows.Forms.Label lblIslemSayisi;
        private System.Windows.Forms.DataGridView dgvRapor;
    }
}