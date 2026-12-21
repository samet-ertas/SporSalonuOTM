using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SporSalonuOTM
{
    public partial class Form1 : Form
    {
        SqlBaglantisi bgl = new SqlBaglantisi();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            IstatistikleriGetir();
        }

        private void IstatistikleriGetir()
        {
            try
            {
                using (SqlConnection baglan = bgl.baglanti())
                {
                    string sorgu = "SELECT TOP 1 AktifUyeSayisi, PasifUyeSayisi, ToplamAlacak, ToplamTahsilat FROM vw_GenelIstatistikler";
                    SqlCommand komut = new SqlCommand(sorgu, baglan);
                    SqlDataReader dr = komut.ExecuteReader();

                    if (dr.Read())
                    {
                        int aktifUye = Convert.ToInt32(dr["AktifUyeSayisi"]);
                        int pasifUye = Convert.ToInt32(dr["PasifUyeSayisi"]);
                        decimal kasa = Convert.ToDecimal(dr["ToplamTahsilat"]);
                        decimal borc = Convert.ToDecimal(dr["ToplamAlacak"]);

                        lblToplamUye.Text = (aktifUye + pasifUye).ToString();
                        lblAktifUyelik.Text = aktifUye.ToString();
                        lblToplamKasa.Text = string.Format("{0:N0} ₺", kasa);
                        lblKalanBorc.Text = string.Format("{0:N0} ₺", borc);
                    }
                    dr.Close();
                }
                lblDurum.Text = "Veritabanı: Bağlı (localhost | SporSalonuOTM)";
                lblDurum.ForeColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Veritabanı Bağlantı Hatası!";
                lblDurum.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUyeler_Click(object sender, EventArgs e)
        {
            FrmUyeler frm = new FrmUyeler();
            frm.ShowDialog();
            IstatistikleriGetir();
        }

        private void btnAntrenorler_Click(object sender, EventArgs e)
        {
            FrmAntrenorler frm = new FrmAntrenorler();
            frm.ShowDialog();
            IstatistikleriGetir();
        }

        private void btnUyelikOdeme_Click(object sender, EventArgs e)
        {
            FrmUyelikler frm = new FrmUyelikler();
            frm.ShowDialog();
            IstatistikleriGetir();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmRaporlar frm = new FrmRaporlar();
            frm.ShowDialog();
            IstatistikleriGetir();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmPaketler frm = new FrmPaketler();
            frm.ShowDialog();
            IstatistikleriGetir();
        }
    }
}