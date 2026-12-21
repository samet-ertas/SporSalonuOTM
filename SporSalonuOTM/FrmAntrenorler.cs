using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SporSalonuOTM
{
    public partial class FrmAntrenorler : Form
    {
        SqlBaglantisi bgl = new SqlBaglantisi();

        public FrmAntrenorler()
        {
            InitializeComponent();
        }

        private void FrmAntrenorler_Load(object sender, EventArgs e)
        {
            AntrenorleriListele("");
        }

        private void AntrenorleriListele(string aramaMetni)
        {
            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    string sorgu;
                    if (string.IsNullOrWhiteSpace(aramaMetni))
                    {
                        sorgu = @"SELECT AntrenorID AS [ID], Ad, Soyad, Telefon, Uzmanlik 
                                  FROM Antrenorler 
                                  ORDER BY Ad, Soyad";
                    }
                    else
                    {
                        sorgu = @"SELECT AntrenorID AS [ID], Ad, Soyad, Telefon, Uzmanlik 
                                  FROM Antrenorler 
                                  WHERE Ad LIKE @basla OR Soyad LIKE @basla 
                                  ORDER BY Ad, Soyad";
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti))
                    {
                        if (!string.IsNullOrWhiteSpace(aramaMetni))
                        {
                            da.SelectCommand.Parameters.AddWithValue("@basla", aramaMetni.Trim() + "%");
                        }

                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvAntrenorler.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Antrenörler listelenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BagliUyeleriListele(int antrenorId)
        {
            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    string sorgu = @"SELECT UyeID AS [ID], Ad, Soyad, Telefon 
                                     FROM Uyeler 
                                     WHERE AntrenorID = @AntrenorID 
                                     ORDER BY Ad, Soyad";

                    using (SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@AntrenorID", antrenorId);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvBagliUyeler.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlı üyeler listelenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Temizle()
        {
            txtId.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            cmbUzmanlik.Text = "";
            dgvBagliUyeler.DataSource = null;
            txtAd.Focus();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            AntrenorleriListele(txtAra.Text);
        }

        private void dgvAntrenorler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvAntrenorler.Rows[e.RowIndex];
                txtId.Text = satir.Cells["ID"].Value?.ToString();
                txtAd.Text = satir.Cells["Ad"].Value?.ToString();
                txtSoyad.Text = satir.Cells["Soyad"].Value?.ToString();
                txtTelefon.Text = satir.Cells["Telefon"].Value?.ToString();
                cmbUzmanlik.Text = satir.Cells["Uzmanlik"].Value?.ToString();

                if (!string.IsNullOrWhiteSpace(txtId.Text))
                {
                    BagliUyeleriListele(Convert.ToInt32(txtId.Text));
                }
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Lütfen Ad ve Soyad alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_AntrenorEkle", baglanti))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@Uzmanlik", cmbUzmanlik.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefon", txtTelefon.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Antrenör başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AntrenorleriListele(txtAra.Text);
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Antrenör eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir antrenör seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_AntrenorGuncelle", baglanti))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AntrenorID", Convert.ToInt32(txtId.Text));
                        cmd.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@Uzmanlik", cmbUzmanlik.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefon", txtTelefon.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Antrenör bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AntrenorleriListele(txtAra.Text);
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Antrenör güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Lütfen silmek için listeden bir antrenör seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili antrenörü silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_AntrenorSil", baglanti))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AntrenorID", Convert.ToInt32(txtId.Text));
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Antrenör silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AntrenorleriListele(txtAra.Text);
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Antrenör silinirken hata oluştu (Üyeler tablosunda bağlı üyesi olabilir): " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}