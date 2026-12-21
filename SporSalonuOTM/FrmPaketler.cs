using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SporSalonuOTM
{
    public partial class FrmPaketler : Form
    {
        SqlBaglantisi bgl = new SqlBaglantisi();

        public FrmPaketler()
        {
            InitializeComponent();
        }

        private void FrmPaketler_Load(object sender, EventArgs e)
        {
            PaketleriListele();
        }

        private void PaketleriListele()
        {
            using (SqlConnection conn = bgl.baglanti())
            {
                string sorgu = @"
                    SELECT 
                        PaketID AS [ID],
                        PaketAdi AS [Paket Adı],
                        SureGun AS [Süre (Gün)],
                        Fiyat AS [Fiyat (₺)]
                    FROM dbo.Paketler
                    ORDER BY SureGun ASC, Fiyat ASC";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPaketler.DataSource = dt;
            }
        }

        private void Temizle()
        {
            txtId.Clear();
            txtPaketAdi.Clear();
            txtSure.Clear();
            txtFiyat.Clear();
            txtPaketAdi.Focus();
        }

        private void dgvPaketler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvPaketler.Rows[e.RowIndex];
            txtId.Text = satir.Cells["ID"].Value?.ToString();
            txtPaketAdi.Text = satir.Cells["Paket Adı"].Value?.ToString();
            txtSure.Text = satir.Cells["Süre (Gün)"].Value?.ToString();
            txtFiyat.Text = satir.Cells["Fiyat (₺)"].Value?.ToString();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPaketAdi.Text) ||
                !int.TryParse(txtSure.Text, out int sureGun) ||
                !decimal.TryParse(txtFiyat.Text, out decimal fiyat))
            {
                MessageBox.Show("Lütfen paket adı, geçerli gün sayısı ve fiyat girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = bgl.baglanti())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_PaketEkle", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@PaketAdi", txtPaketAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@SureGun", sureGun);
                        cmd.Parameters.AddWithValue("@Fiyat", fiyat);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Yeni paket başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PaketleriListele();
                Temizle();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Ekleme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Lütfen güncellenecek paketi listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPaketAdi.Text) ||
                !int.TryParse(txtSure.Text, out int sureGun) ||
                !decimal.TryParse(txtFiyat.Text, out decimal fiyat))
            {
                MessageBox.Show("Lütfen geçerli bilgiler girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = bgl.baglanti())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_PaketGuncelle", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@PaketID", Convert.ToInt32(txtId.Text));
                        cmd.Parameters.AddWithValue("@PaketAdi", txtPaketAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@SureGun", sureGun);
                        cmd.Parameters.AddWithValue("@Fiyat", fiyat);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Paket başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PaketleriListele();
                Temizle();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Güncelleme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Lütfen silinecek paketi listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int paketId = Convert.ToInt32(txtId.Text);

            try
            {
                using (SqlConnection conn = bgl.baglanti())
                {
                    // Korumalı silme: Bu pakete bağlı üyelik var mı?
                    using (SqlCommand kontrolCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Uyelikler WHERE PaketID = @Id", conn))
                    {
                        kontrolCmd.Parameters.AddWithValue("@Id", paketId);
                        int kullanimSayisi = Convert.ToInt32(kontrolCmd.ExecuteScalar());

                        if (kullanimSayisi > 0)
                        {
                            MessageBox.Show($"Bu paket SİLİNEMEZ!\n{kullanimSayisi} adet üyelik bu paketi kullanıyor.",
                                "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    DialogResult onay = MessageBox.Show("Seçili paketi silmek istediğinize emin misiniz?",
                        "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (onay != DialogResult.Yes)
                        return;

                    using (SqlCommand silCmd = new SqlCommand("sp_PaketSil", conn))
                    {
                        silCmd.CommandType = CommandType.StoredProcedure;
                        silCmd.Parameters.AddWithValue("@PaketID", paketId);
                        silCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Paket başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PaketleriListele();
                Temizle();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Silme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }
    }
}