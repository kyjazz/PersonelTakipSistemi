using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Proje_1
{
    class Personeller
    {
        private int _PesonelID; //property alanlarımızı oluşturduk
        private string _Adi;
        private string _Soyadi;
        private string _Telefon;
        private string _Adres;
        private string _EMail;
        private int _DepartmanID;
        private decimal _Maasi;
        private DateTime _GirisTarihi;
        private string _Aciklama;
        private DateTime _Tarih;
        private string _islem;
        private DateTime _CikisTarihi;

        public int PESONELID { get => _PesonelID; set => _PesonelID = value; }  //field alanlarımızı oluşturuyoruz
        public string Adi { get => _Adi; set => _Adi = value; }
        public string Soyadi { get => _Soyadi; set => _Soyadi = value; }
        public string Telefon { get => _Telefon; set => _Telefon = value; }
        public string Adres { get => _Adres; set => _Adres = value; }
        public string EMail { get => _EMail; set => _EMail = value; }
        public int DepartmanID { get => _DepartmanID; set => _DepartmanID = value; }
        public decimal Maasi { get => _Maasi; set => _Maasi = value; }
        public DateTime GirisTarihi { get => _GirisTarihi; set => _GirisTarihi = value; }
        public string Aciklama { get => _Aciklama; set => _Aciklama = value; }
        public DateTime Tarih { get => _Tarih; set => _Tarih = value; }
        public string Islem { get => _islem; set => _islem = value; }
        public DateTime CikisTarihi { get => _CikisTarihi; set => _CikisTarihi = value; }

        public static int PersonelIDSonKayit(Personeller p)
        {
            Veritabani.baglanti.Open();
            SqlCommand komut = new SqlCommand("select ident_current('Personeller')", Veritabani.baglanti);
            p.PESONELID = int.Parse(komut.ExecuteScalar().ToString());
            Veritabani.baglanti.Close();
            
            return p.PESONELID;
        }
        
        
        public static void PersonelislemEkle(Personeller p,Kullanicilar k)
        {
            k.KullaniciID = Kullanicilar.kid;
            p.Tarih = DateTime.Now;
            string sql = "insert into personelislemleri values('"+k.KullaniciID+ "','" + p.PESONELID + "','" + p.Islem + "','" + p.Aciklama + "',@Tarih)";
            SqlCommand komut = new SqlCommand();
            komut.Parameters.Add("@Tarih", SqlDbType.Date).Value = p.Tarih;
            Veritabani.ESG(komut,sql);
        }
        
        public static string sql = "select  * from Departmanlar";   //3 tane değişken tanımlıycaz
        public static string value = "DepartmanID";
        public static string text = "Departman"; //comboda görünecek olan kısmı için bir değişken tanımlıyoruz , izinhareketleri

        //metotumuzu oluşturuyoruz
        public static DataTable ComboyaKayitGetir(ComboBox combo) //parametre ekliyoruz
        {
            DataTable tbl = new DataTable(); //datatable türünde bir nesne tanımlıyoruz
            Veritabani.baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter(sql , Veritabani.baglanti);
            adtr.Fill(tbl);
            combo.DataSource = tbl;
            combo.ValueMember = value; //arkaplanda olan kısım
            combo.DisplayMember = text; //görünücek olan kısım
            Veritabani.baglanti.Close();
            return tbl; //dönüşümüz datatable türünde ki nesneye 
        }

        public static DataTable TariheGoreAra(DateTimePicker dt , DataGridView gridview)
        {
            DataTable tbl = new DataTable(); //datatable türünde bir nesne tanımlıyoruz
            Veritabani.baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select  p.PesonelID,p.Adi,p.Soyadi,p.Telefon,p.Adres,p.Email" + //sorgu
           ",d.Departman,p.Durumu,p.Maasi,p.GirisTarihi,p.Aciklama From Personeller p, Departmanlar d " +
           "where p.DepartmanID = d.DepartmanID and GirisTarihi=@P1 ", Veritabani.baglanti);//parametre 1
            adtr.SelectCommand.Parameters.Add("@p1",SqlDbType.Date).Value=dt.Value.ToShortDateString();
            adtr.Fill(tbl);
            gridview.DataSource = tbl;
            Veritabani.baglanti.Close();
            return tbl; //dönüşümüz datatable türünde ki nesneye 
        }
    }
}
