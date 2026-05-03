using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Proje_1
{
    class YapilanZamlar
    {
        #region ZamlarKapsulleme
        private int _ZamID;
        private string _Donem;
        private string _Personel;
        private decimal _Yuzde;
        private decimal _Fiyat;
        private string Aciklama;
        private DateTime _Tarih;

        public int ZamID { get => _ZamID; set => _ZamID = value; }
        public string Donem { get => _Donem; set => _Donem = value; }
        public string Personel { get => _Personel; set => _Personel = value; }
        public decimal Yuzde { get => _Yuzde; set => _Yuzde = value; }
        public decimal Fiyat { get => _Fiyat; set => _Fiyat = value; }
        public string Aciklama1 { get => Aciklama; set => Aciklama = value; }
        public DateTime Tarih { get => _Tarih; set => _Tarih = value; }
        #endregion
        public static SqlDataReader ComboyaPersonelGetir(ComboBox cmb)//combobox türünde bir değişken
        {
            Veritabani.baglanti.Open();
            SqlCommand komut = new SqlCommand("Select PesonelID,adi,soyadi from Personeller where Durumu='Aktif' ",Veritabani.baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while(dr.Read())//işlemlerimiz okunduğu sürece comboboxa aktarıcaz ne kadar kayıt varsa
            {
                cmb.Items.Add(dr[0] + "." + dr[1] + "" + dr[2]);
            }
            Veritabani.baglanti.Close();
            return dr;
        }

        public static SqlDataReader ComboSecilirsePersonelIDGetir(ComboBox combo ,Label lbl_PersonelID )//label ve combobox türünde bir değişken tanımlıyoruz
        {//geriye değer döndüren bir metot
            Veritabani.baglanti.Open();//veritabanı bağlantısını açıyoruz
            SqlCommand komut = new SqlCommand("Select PesonelID,adi,soyadi from Personeller where Durumu='Aktif' ", Veritabani.baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while(dr.Read())
            {
                if(combo.SelectedItem.ToString()== dr[0] + "." + dr[1] + "" + dr[2])//combodadan seçtiğimiz değer personel id , personel adına , personel soyadına eşit ise 
                {
                    lbl_PersonelID.Text = dr[0].ToString();//yapilan zamlar tablosunda ki labelin yani lbl_PersonelID değişmesini sağlıyoruz
                }
            }
            Veritabani.baglanti.Close();//veritabanını bağlantısını kapatıyoruz
            return dr;
        }
    }
}
