using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SporSalonuOTM
{
    public partial class FrmUyelikler : Form
    {
        SqlBaglantisi bgl = new SqlBaglantisi();

        public FrmUyelikler()
        {
            InitializeComponent();
        }

        private void FrmUyelikler_Load(object sender, EventArgs e)
        {
            UyeleriDoldur();
            PaketleriDoldur();
            cmbOdemeTipi.SelectedIndex = 0;
            UyelikleriListele();
        }

        private void UyeleriDoldur()
        {
            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    string sorgu = @"SELECT UyeID, (Ad + ' ' + Soyad) AS AdSoyad 
                                     FROM Uyeler 
                                     ORDER BY Ad, Soyad";

                    using (SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cmbUye.DataSource = dt;
                        cmbUye.DisplayMember = "AdSoyad";
                        cmbUye.ValueMember = "UyeID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üyeler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PaketleriDoldur()
        {
            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    string sorgu = @"SELECT PaketID, 
                                            PaketAdi + ' (' + CAST(SureGun AS NVARCHAR) + ' Gün - ' + CAST(Fiyat AS NVARCHAR) + ' TL)' AS PaketBilgi,
                                            Fiyat, SureGun
                                     FROM Paketler 
                                     ORDER BY SureGun";

                    using (SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cmbPaket.DataSource = dt;
                        cmbPaket.DisplayMember = "PaketBilgi";
                        cmbPaket.ValueMember = "PaketID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Paketler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UyelikleriListele(string aranan = "")
        {
            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    string sorgu = @"SELECT ul.UyelikID AS [ID],
                                            (u.Ad + ' ' + u.Soyad) AS [Üye],
                                            p.PaketAdi AS [Paket],
                                            ul.BaslangicTarihi AS [Başlangıç],
                                            ul.BitisTarihi AS [Bitiş],
                                            ul.KalanBorc AS [Kalan Borç]
                                     FROM Uyelikler ul
                                     INNER JOIN Uyeler u ON ul.UyeID = u.UyeID
                                     INNER JOIN Paketler p ON ul.PaketID = p.PaketID
                                     WHERE (@Ara = '' OR u.Ad LIKE @Ara + '%' OR u.Soyad LIKE @Ara + '%')
                                     ORDER BY u.Ad, u.Soyad";

                    using (SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@Ara", aranan.Trim());
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvUyelikler.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üyelikler listelenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OdemeleriListele(int uyelikId)
        {
            try
            {
                using (SqlConnection baglanti = bgl.baglanti())
                {
                    string sorgu = @"SELECT OdemeID AS [ID],
                                            OdenenTutar AS [Tutar],
                                            OdemeTipi AS [Tip],
                                            OdemeTarihi AS [Tarih]
                                     FROM Odemeler
                                     WHERE UyelikID = @UyelikID
                                     ORDER BY OdemeTarihi DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@UyelikID", uyelikId);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvOdemeler.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödemeler listelenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUyelikler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvUyelikler.Rows[e.RowIndex];
                string idStr = satir.Cells["ID"].Value?.ToString();
                string kalanBorcStr = satir.Cells["Kalan Borç"].Value?.ToString();

                txtSeciliUyelikId.Text = idStr;
                lblKalanBorcBilgi.Text = "Kalan Borç: " + kalanBorcStr + " TL";
                txtOdemeTutar.Text = kalanBorcStr;

                if (!string.IsNullOrWhiteSpace(idStr))
                {
                    OdemeleriListele(Convert.ToInt32(idStr));
                }
            }
        }

        private void btnUyelikOlustur_Click(object sender, EventArgs e)
        {
            if (cmbUye.SelectedValue == null || cmbPaket.SelectedValue == null)
            {
                MessageBox.Show("Lütfen üye ve paket seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int uyeId = Convert.ToInt32(cmbUye.SelectedValue);
                int paketId = Convert.ToInt32(cmbPaket.SelectedValue);
                DateTime baslangic = dtpBaslangic.Value.Date;

                using (SqlConnection baglanti = bgl.baglanti())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_YeniUyelikOlustur", baglanti))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UyeID", uyeId);
                        cmd.Parameters.AddWithValue("@PaketID", paketId);
                        cmd.Parameters.AddWithValue("@BaslangicTarihi", baslangic);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Yeni üyelik başarıyla oluşturuldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UyelikleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üyelik oluşturulurken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOdemeAl_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSeciliUyelikId.Text))
            {
                MessageBox.Show("Lütfen listeden ödeme alınacak üyeliği seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal odenenTutar;
            if (!decimal.TryParse(txtOdemeTutar.Text.Trim(), out odenenTutar) || odenenTutar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir ödeme tutarı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int uyelikId = Convert.ToInt32(txtSeciliUyelikId.Text);
                string odemeTipi = cmbOdemeTipi.Text;

                using (SqlConnection baglanti = bgl.baglanti())
                {
                    // KalanBorc değerini trg_OdemeSonrasiBorcDus trigger'ı otomatik düşürür!
                    using (SqlCommand cmd = new SqlCommand("sp_OdemeAl", baglanti))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UyelikID", uyelikId);
                        cmd.Parameters.AddWithValue("@OdenenTutar", odenenTutar);
                        cmd.Parameters.AddWithValue("@OdemeTipi", odemeTipi);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Ödeme kaydedildi, kalan borç trigger tarafından güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UyelikleriListele();
                OdemeleriListele(uyelikId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödeme alınırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtUyeAra_TextChanged(object sender, EventArgs e)
        {
            UyelikleriListele(txtUyeAra.Text);
        }
    }
}