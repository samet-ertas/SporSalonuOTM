using System.Data.SqlClient;

namespace SporSalonuOTM
{
    class SqlBaglantisi
    {
        public SqlConnection baglanti()
        {
            SqlConnection baglan = new SqlConnection(@"Data Source=.;Initial Catalog=SporSalonuOTM;Integrated Security=True");
            baglan.Open();
            return baglan;
        }
    }
}