using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Proje_1
{
    class Departmanlar
    {
        private int _DepartmanID; //property alanlarımızı oluşturduk
        private string _Departman;
        private string Aciklama;

        public int DepartmanID { get => _DepartmanID; set => _DepartmanID = value; }  //field alanlarımızı oluşturuyoruz
        public string Departman { get => _Departman; set => _Departman = value; }
        public string Aciklama1 { get => Aciklama; set => Aciklama = value; }

        //metot tanımlıycaz
        public static SqlDataReader DepartmanGetir (ListView lst)
        {
            lst.Items.Clear(); //kayıtlar üst üste binmesin , her seferinde temizleyip baştan yükleme yapsın
            Veritabani.baglanti.Open();
            //departman tablosunda ki tüm kayıtları getir diyoruz veritabanındaki veriyi çağırıyoruz
            SqlCommand komut = new SqlCommand("Select  * from Departmanlar", Veritabani.baglanti);  
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem ekle = new ListViewItem();
                ekle.Text = dr[0].ToString();
                ekle.SubItems.Add(dr[1].ToString());
                ekle.SubItems.Add(dr[2].ToString());
                lst.Items.Add(ekle);

            }
            Veritabani.baglanti.Close();
            return dr; //sqldata türünden
        }
    }
}
