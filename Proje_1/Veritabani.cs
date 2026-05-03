using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
namespace Proje_1
{
    class Veritabani
    {
        //veritabanı bağlantısı
      public static SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-VRAKIPJ\\SQLEXPRESS;Initial Catalog=Personel_Takip;Integrated Security=True;Pooling=False");

        //ekle sil güncelle , metot
        // SORGU İÇİN 2 PARAMETRE
        public static void ESG(SqlCommand cmd , string sql)
        {

            baglanti.Open();
            cmd.Connection = baglanti;
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
            baglanti.Close();

        }
        //DataTable türünde geriye değer gönderen bir metot
        //listeleme için bir metot oluşturuyoruz
        public static DataTable Listele_Ara(DataGridView gridView , string sql)
        {
            DataTable tbl = new DataTable();
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter(sql, baglanti);
            adtr.Fill(tbl);
            gridView.DataSource = tbl;
            baglanti.Close();
            return tbl;
        }
    }
}
