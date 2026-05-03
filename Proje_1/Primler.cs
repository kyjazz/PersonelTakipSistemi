using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Proje_1
{
    class Primler
    {
        #region Kapsulleme
        private int _PrimID; //property alanlarımızı oluşturuyoruz
        private int _KullaniciID;
        private int _PersonelID;
        private string _Donem;
        private string _OdenmeDurumu;
        private decimal _PrimTutari;
        private string _Aciklama;
        private DateTime _Tarih;
        private string _Islem;

        public int PrimID { get => _PrimID; set => _PrimID = value; }//field alanlarımızı oluşturuyoruz
        public int KullaniciID { get => _KullaniciID; set => _KullaniciID = value; }
        public int PersonelID { get => _PersonelID; set => _PersonelID = value; }
        public string Donem { get => _Donem; set => _Donem = value; }
        public string OdenmeDurumu { get => _OdenmeDurumu; set => _OdenmeDurumu = value; }
        public string Aciklama { get => _Aciklama; set => _Aciklama = value; }
        public DateTime Tarih { get => _Tarih; set => _Tarih = value; }
        public decimal PrimTutari { get => _PrimTutari; set => _PrimTutari = value; }
        public string Islem { get => _Islem; set => _Islem = value; }
        #endregion
        public static SqlDataReader PersonelAdSoyadGetir(TextBox kyPersonelID ,TextBox kyAdSoyad )//bir metot oluşturuyoruz
        {
            Veritabani.baglanti.Open();
            SqlCommand komut = new SqlCommand("select  * from Personeller where PesonelID='"+kyPersonelID.Text+"' and Durumu= 'Aktif' ",Veritabani.baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                kyAdSoyad.Text = dr[1] + "" + dr[2];
            }
            Veritabani.baglanti.Close();
            return dr;
        }
    }
}
