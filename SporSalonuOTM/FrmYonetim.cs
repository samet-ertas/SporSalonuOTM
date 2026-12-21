using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SporSalonuOTM
{
    public partial class FrmYonetim : Form
    {
        SqlBaglantisi bgl = new SqlBaglantisi();
        private readonly Color borderCol = Color.FromArgb(229, 231, 235);

        public FrmYonetim()
        {
            InitializeComponent();
        }

        private void FrmMenuTest_Load(object sender, EventArgs e)
        {
            lblTarih.Text = DateTime.Now.ToString("dd MMMM yyyy");
            IstatistikleriGetir();
        }

        private void FormAc(Form frm)
        {
            frm.ShowDialog();
            IstatistikleriGetir();
        }

        private void btnDashboard_Click(object sender, EventArgs e) => IstatistikleriGetir();
        private void btnYenile_Click(object sender, EventArgs e) => IstatistikleriGetir();
        private void btnUyeler_Click(object sender, EventArgs e) => FormAc(new FrmUyeler());
        private void btnUyelikler_Click(object sender, EventArgs e) => FormAc(new FrmUyelikler());
        private void btnAntrenorler_Click(object sender, EventArgs e) => FormAc(new FrmAntrenorler());
        private void btnRaporlar_Click(object sender, EventArgs e) => FormAc(new FrmRaporlar());
        private void btnPaketler_Click(object sender, EventArgs e) => FormAc(new FrmPaketler());

        private void sidebar_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawLine(new Pen(borderCol, 1), sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
        }

        private void adminBox_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawLine(new Pen(borderCol, 1), 0, 0, adminBox.Width, 0);
        }

        private void statusBar_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawLine(new Pen(borderCol, 1), 0, 0, statusBar.Width, 0);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p != null)
            {
                e.Graphics.DrawRectangle(new Pen(borderCol, 1), 0, 0, p.Width - 1, p.Height - 1);
            }
        }

        private void logoBadge_Paint(object sender, PaintEventArgs e)
        {
            YuvarlakKose(logoBadge, 8);
        }

        private void YuvarlakKose(Control ctrl, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(ctrl.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(ctrl.Width - radius, ctrl.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, ctrl.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            ctrl.Region = new Region(path);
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
                lblDurum.Text = "● Veritabanı: Bağlı (localhost | SporSalonuOTM)";
                lblDurum.ForeColor = Color.FromArgb(16, 185, 129);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "● Veritabanı Bağlantı Hatası!";
                lblDurum.ForeColor = Color.FromArgb(239, 68, 68);
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmMenuTest_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}