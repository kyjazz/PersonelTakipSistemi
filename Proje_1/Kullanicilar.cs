using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Proje_1
{
    class Kullanicilar
    {
        private int _KullaniciID;//property alanlarımızı oluşturduk
        private string _KullaniciAdi;
        private string _Sifre;
        private string _AdiSoyadi;
        private string _Soru;
        private string _Cevap;
        private string _Aciklama;
        private DateTime _Tarih;

        public int KullaniciID { get => _KullaniciID; set => _KullaniciID = value; }//field alanlarımızı oluşturuyoruz
        public string KullaniciAdi { get => _KullaniciAdi; set => _KullaniciAdi = value; }
        public string Sifre { get => _Sifre; set => _Sifre = value; }
        public string AdiSoyadi { get => _AdiSoyadi; set => _AdiSoyadi = value; }
        public string Soru { get => _Soru; set => _Soru = value; }
        public string Cevap { get => _Cevap; set => _Cevap = value; }
        public string Aciklama { get => _Aciklama; set => _Aciklama = value; }
        public DateTime Tarih { get => _Tarih; set => _Tarih = value; }

        public static bool durum = false;//bir değişken tanımlıyoruz
        public static int kid = 0;
        public static SqlDataReader KullaniciGirisi(string kullaniciadi, string sifre)//string türünde parametre tanımlıyoruz
        {

            Kullanicilar k = new Kullanicilar();
            k._KullaniciAdi = kullaniciadi;
            k._Sifre = sifre;
            Veritabani.baglanti.Open();
            SqlCommand komut = new SqlCommand("select  * from kullanicilar where kullaniciadi='"+k._KullaniciAdi+"' and sifre='"+k._Sifre+"'",Veritabani.baglanti);//sorgu
            SqlDataReader dr = komut.ExecuteReader();
            if(dr.Read())//kayıtlar doğru bir şekilde okunuyorsa
            {
                durum = true;
                kid = int.Parse(dr[0].ToString());
            }
            else
            {
                durum = false;
            }
            dr.Close();
            Veritabani.baglanti.Close();//veritabanı bağlantısını kapatıyoruz
            return dr;
        }//geriye değer döndüren bir metot oluşturuyoruz 
    }
}
