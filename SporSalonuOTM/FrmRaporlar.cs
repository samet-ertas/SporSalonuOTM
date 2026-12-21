using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SporSalonuOTM
{
    public partial class FrmRaporlar : Form
    {
        SqlBaglantisi bgl = new SqlBaglantisi();

        public FrmRaporlar()
        {
            InitializeComponent();
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            cmbOdemeTipi.Items.Clear();
            cmbOdemeTipi.Items.Add("Tümü");
            cmbOdemeTipi.Items.Add("Nakit");
            cmbOdemeTipi.Items.Add("Kredi Kartı");
            cmbOdemeTipi.Items.Add("Havale / EFT");
            cmbOdemeTipi.SelectedIndex = 0;

            dtpBaslangic.Value = DateTime.Today.AddMonths(-6);
            dtpBitis.Value = DateTime.Today;

            RaporuGetir();
        }

        private void RaporuGetir()
        {
            try
            {
                using (SqlConnection conn = bgl.baglanti())
                {
                    string sorgu = @"
                        SELECT 
                            o.OdemeID AS [ID],
                            u.Ad + ' ' + u.Soyad AS [Üye],
                            p.PaketAdi AS [Paket],
                            o.OdenenTutar AS [Tutar],
                            o.OdemeTipi AS [Ödeme Tipi],
                            o.OdemeTarihi AS [Tarih]
                        FROM dbo.Odemeler o
                        INNER JOIN dbo.Uyelikler uy ON o.UyelikID = uy.UyelikID
                        INNER JOIN dbo.Uyeler u ON uy.UyeID = u.UyeID
                        INNER JOIN dbo.Paketler p ON uy.PaketID = p.PaketID
                        WHERE o.OdemeTarihi >= @Baslangic AND o.OdemeTarihi < @Bitis";

                    if (cmbOdemeTipi.SelectedIndex > 0)
                        sorgu += " AND o.OdemeTipi = @Tip";

                    if (!string.IsNullOrWhiteSpace(txtAra.Text))
                        sorgu += " AND (u.Ad LIKE @Ara + '%' OR u.Soyad LIKE @Ara + '%')";

                    sorgu += " ORDER BY o.OdemeTarihi DESC, o.OdemeID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
                    da.SelectCommand.Parameters.AddWithValue("@Baslangic", dtpBaslangic.Value.Date);
                    da.SelectCommand.Parameters.AddWithValue("@Bitis", dtpBitis.Value.Date.AddDays(1));

                    if (cmbOdemeTipi.SelectedIndex > 0)
                        da.SelectCommand.Parameters.AddWithValue("@Tip", cmbOdemeTipi.Text);

                    if (!string.IsNullOrWhiteSpace(txtAra.Text))
                        da.SelectCommand.Parameters.AddWithValue("@Ara", txtAra.Text.Trim());

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRapor.DataSource = dt;

                    // Özet kartları hesapla
                    decimal toplam = 0, nakit = 0, kart = 0, havale = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal tutar = Convert.ToDecimal(row["Tutar"]);
                        string tip = row["Ödeme Tipi"].ToString().ToLower();
                        toplam += tutar;

                        if (tip.Contains("nakit")) nakit += tutar;
                        else if (tip.Contains("kredi")) kart += tutar;
                        else if (tip.Contains("havale") || tip.Contains("eft")) havale += tutar;
                    }

                    lblToplamTutar.Text = $"{toplam:N0} ₺";
                    lblNakitTutar.Text = $"{nakit:N0} ₺";
                    lblKartTutar.Text = $"{kart:N0} ₺";
                    lblHavaleTutar.Text = $"{havale:N0} ₺";
                    lblIslemSayisi.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            RaporuGetir();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            cmbOdemeTipi.SelectedIndex = 0;
            dtpBaslangic.Value = DateTime.Today.AddMonths(-6);
            dtpBitis.Value = DateTime.Today;
            RaporuGetir();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            RaporuGetir();
        }
    }
}