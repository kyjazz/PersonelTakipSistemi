using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Proje_1
{
    class izin:Personeller //miras aldığımız classın bütün özelliklerine erişebiliyoruz
    {
        //yani personellerdeki değişkenlere ve metotlara da ulaşabiliyoruz
        public izin()// yapıcı metot belirliycez yani izin classı tanımlandığı yerde çalışacak  personellerdeki değişkenlere ve  metotlara da ulaşabiliyoruz
        {
            izin.sql = "select  * from izinTurleri";
            izin.value = "izinTurID";
            izin.text = "izinTuru";
        }

        private int _izinHareketID;
        private int _izinTurID;
        private int _kullaniciID;
        private string _izinTuru;
        private DateTime _izinBaslangic;
        private DateTime _izinBitis;
        private DateTime _saat;

        public int IzinHareketID { get => _izinHareketID; set => _izinHareketID = value; }
        public int IzinTurID { get => _izinTurID; set => _izinTurID = value; }
        public int KullaniciID { get => _kullaniciID; set => _kullaniciID = value; }
        public string IzinTuru { get => _izinTuru; set => _izinTuru = value; }
        public DateTime IzinBaslangic { get => _izinBaslangic; set => _izinBaslangic = value; }
        public DateTime IzinBitis { get => _izinBitis; set => _izinBitis = value; }
        public DateTime Saat { get => _saat; set => _saat = value; }

        public static SqlDataReader ListviewKayitGetir(ListView lst)//geriye değer döndüren metot 
        {
            lst.Items.Clear(); //kayıtları temizlesin
            Veritabani.baglanti.Open();
            SqlCommand komut = new SqlCommand("select  * from izinTurleri",Veritabani.baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while(dr.Read())
            {
                ListViewItem ekle = new ListViewItem();//classından nesne türetiyoruz
                ekle.Text = dr[0].ToString();
                ekle.SubItems.Add(dr[1].ToString());
                lst.Items.Add(ekle);
            }
            Veritabani.baglanti.Close();
            return dr;
        }
      

        //select i.izinHareketID,i.PersonelID,i.KullaniciID,i.izinTurID,i.izinBaslangic,i.izinBitis,i.islem,i.Aciklama,i.Tarih,i.Saat from
    }
}
