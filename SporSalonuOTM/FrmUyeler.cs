using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuOTM
{
    public partial class FrmUyeler : Form
    {
        SqlBaglantisi bgl = new SqlBaglantisi();

        public FrmUyeler()
        {
            InitializeComponent();
            OlaylariBagla();
        }

        private void OlaylariBagla()
        {
            this.Load += FrmUyeler_Load;
            this.btnEkle.Click += btnEkle_Click;
            this.btnGuncelle.Click += btnGuncelle_Click;
            this.btnSil.Click += btnSil_Click;
            this.btnTemizle.Click += btnTemizle_Click;
            this.txtAra.TextChanged += txtAra_TextChanged;
            this.dgvUyeler.CellClick += dgvUyeler_CellClick;
        }

        private void FrmUyeler_Load(object sender, EventArgs e)
        {
            AntrenorleriYukle();
            UyeleriListele();
        }

        private void AntrenorleriYukle()
        {
            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT AntrenorID, Ad + ' ' + Soyad AS AdSoyad FROM Antrenorler ORDER BY Ad", baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbAntrenor.DisplayMember = "AdSoyad";
                    cmbAntrenor.ValueMember = "AntrenorID";
                    cmbAntrenor.DataSource = dt;
                    cmbAntrenor.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Antrenörler yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UyeleriListele(string arama = "")
        {
            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    string sorgu;
                    if (string.IsNullOrWhiteSpace(arama))
                    {
                        sorgu = @"
                            SELECT 
                                u.UyeID AS [ID],
                                u.Ad AS [Ad],
                                u.Soyad AS [Soyad],
                                u.Telefon AS [Telefon],
                                u.DogumTarihi AS [Doğum Tarihi],
                                u.Cinsiyet AS [Cinsiyet],
                                ISNULL(a.Ad + ' ' + a.Soyad, '-') AS [Antrenör],
                                u.AntrenorID
                            FROM Uyeler u
                            LEFT JOIN Antrenorler a ON u.AntrenorID = a.AntrenorID
                            ORDER BY u.Ad, u.Soyad";
                    }
                    else
                    {
                        sorgu = @"
                            SELECT 
                                u.UyeID AS [ID],
                                u.Ad AS [Ad],
                                u.Soyad AS [Soyad],
                                u.Telefon AS [Telefon],
                                u.DogumTarihi AS [Doğum Tarihi],
                                u.Cinsiyet AS [Cinsiyet],
                                ISNULL(a.Ad + ' ' + a.Soyad, '-') AS [Antrenör],
                                u.AntrenorID
                            FROM Uyeler u
                            LEFT JOIN Antrenorler a ON u.AntrenorID = a.AntrenorID
                            WHERE u.Ad LIKE @basla OR u.Soyad LIKE @basla OR u.Telefon LIKE @basla
                            ORDER BY u.Ad, u.Soyad";
                    }

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    if (!string.IsNullOrWhiteSpace(arama))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@basla", arama.Trim() + "%");
                    }

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvUyeler.DataSource = dt;

                    if (dgvUyeler.Columns.Contains("AntrenorID"))
                        dgvUyeler.Columns["AntrenorID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üyeler listelenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Temizle()
        {
            txtId.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            dtpDogumTarihi.Value = DateTime.Today;
            cmbCinsiyet.SelectedIndex = -1;
            cmbAntrenor.SelectedIndex = -1;
            txtAd.Focus();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            UyeleriListele(txtAra.Text);
        }

        private void dgvUyeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvUyeler.Rows[e.RowIndex];
            txtId.Text = satir.Cells["ID"].Value?.ToString();
            txtAd.Text = satir.Cells["Ad"].Value?.ToString();
            txtSoyad.Text = satir.Cells["Soyad"].Value?.ToString();
            txtTelefon.Text = satir.Cells["Telefon"].Value?.ToString();

            if (satir.Cells["Doğum Tarihi"].Value != DBNull.Value)
                dtpDogumTarihi.Value = Convert.ToDateTime(satir.Cells["Doğum Tarihi"].Value);

            cmbCinsiyet.Text = satir.Cells["Cinsiyet"].Value?.ToString();

            if (satir.Cells["AntrenorID"].Value != DBNull.Value)
                cmbAntrenor.SelectedValue = Convert.ToInt32(satir.Cells["AntrenorID"].Value);
            else
                cmbAntrenor.SelectedIndex = -1;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve Soyad alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_UyeEkle", baglanti))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefon", txtTelefon.Text.Trim());
                        cmd.Parameters.AddWithValue("@Cinsiyet", string.IsNullOrEmpty(cmbCinsiyet.Text) ? (object)DBNull.Value : cmbCinsiyet.Text);
                        cmd.Parameters.AddWithValue("@DogumTarihi", dtpDogumTarihi.Value.Date);
                        cmd.Parameters.AddWithValue("@AntrenorID", cmbAntrenor.SelectedValue ?? (object)DBNull.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                UyeleriListele(txtAra.Text);
                Temizle();

                DialogResult cevap = MessageBox.Show(
                    "Üye başarıyla eklendi!\n\nBu üye için hemen bir üyelik/paket oluşturmak ister misiniz?",
                    "Başarılı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (cevap == DialogResult.Yes)
                {
                    FrmUyelikler frm = new FrmUyelikler();
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üye eklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Lütfen listeden güncellenecek üyeyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_UyeGuncelle", baglanti))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UyeID", Convert.ToInt32(txtId.Text));
                        cmd.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefon", txtTelefon.Text.Trim());
                        cmd.Parameters.AddWithValue("@Cinsiyet", string.IsNullOrEmpty(cmbCinsiyet.Text) ? (object)DBNull.Value : cmbCinsiyet.Text);
                        cmd.Parameters.AddWithValue("@DogumTarihi", dtpDogumTarihi.Value.Date);
                        cmd.Parameters.AddWithValue("@Durum", "Aktif");
                        cmd.Parameters.AddWithValue("@AntrenorID", cmbAntrenor.SelectedValue ?? (object)DBNull.Value);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Üye bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UyeleriListele(txtAra.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üye güncellenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Lütfen silmek istediğiniz üyeyi listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int uyeId = Convert.ToInt32(txtId.Text);

            try
            {
                using (SqlConnection conn = bgl.baglanti())
                {
                    // 1. ÖNCE BORÇ KONTROLÜ YAP
                    using (SqlCommand borcCmd = new SqlCommand(
                        "SELECT ISNULL(SUM(KalanBorc), 0) FROM Uyelikler WHERE UyeID = @p1", conn))
                    {
                        borcCmd.Parameters.AddWithValue("@p1", uyeId);
                        decimal toplamBorc = Convert.ToDecimal(borcCmd.ExecuteScalar());

                        if (toplamBorc > 0)
                        {
                            MessageBox.Show($"Bu üye SİLİNEMEZ!\nÖdenmemiş toplam borcu var: {toplamBorc:N2} TL",
                                "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // 2. BORÇ YOKSA ONAY İSTE
                    DialogResult onay = MessageBox.Show("Seçili üyeyi silmek istediğinize emin misiniz?",
                        "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (onay != DialogResult.Yes)
                        return;

                    // 3. SİLME İŞLEMİ (Stored Procedure)
                    using (SqlCommand silCmd = new SqlCommand("sp_UyeSil", conn))
                    {
                        silCmd.CommandType = CommandType.StoredProcedure;
                        silCmd.Parameters.AddWithValue("@UyeID", uyeId);
                        silCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Üye başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UyeleriListele();
                    Temizle();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Silme işlemi engellendi:\n" + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FrmUyeler_Load_1(object sender, EventArgs e)
        {
        }
    }
}