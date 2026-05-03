using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Proje_1
{
    public partial class frmPersonelEkle : Form
    {
        public frmPersonelEkle()
        {
            InitializeComponent();
        }

        private void frmPersonelEkle_Load(object sender, EventArgs e)
        {
            Personeller.ComboyaKayitGetir(comboDepartman); //ekran açıldığında departmanları comboboxa getiriyor

        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

        void Temizle() //temizle diye bir metot oluşturuyoruz
        {
            dateTimePickerGirisTarihi.Value = DateTime.Now;
            {
            comboDepartman.Text = "";
            foreach (Control item in Controls)
                if (item is TextBox)
                {
                    item.Text = "";
                }
            }
        }
        Personeller p = new Personeller();
        Kullanicilar k = new Kullanicilar();
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtAdi.Text == "" || txtSoyadi.Text == "" || txtAdres.Text == "" || txtEmail.Text == "" || txtEmail.Text == "" || txtMaasi.Text == "" || txtAciklama.Text == "") MessageBox.Show("Boş alan bırakmayınız!" , "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            else
            {




                //tanımlıyoruz
                Personeller p = new Personeller(); //yeni bir nesne üretiyoruz
                p.Adi = txtAdi.Text; //tanımlamalar yaptım
                p.Soyadi = txtSoyadi.Text;
                p.Telefon = txtTelefon.Text;
                p.Adres = txtAdres.Text;
                p.EMail = txtEmail.Text;
                p.DepartmanID = (int)comboDepartman.SelectedValue;
                p.Maasi = decimal.Parse(txtMaasi.Text);
                p.GirisTarihi = dateTimePickerGirisTarihi.Value;
                p.Aciklama = txtAciklama.Text; //gelecek olan değerler ,  ondalıklı ve tarihsel işlemler komut parametre gerekiyor
                string sorgu = "insert into Personeller(Adi,Soyadi,Telefon,Adres,Email,DepartmanID,Maasi,GirisTarihi,Aciklama) values('" + p.Adi + "' , " +
                    "'" + p.Soyadi + "' ,  '" + p.Telefon + "' , '" + p.Adres + "' , '" + p.EMail + "' , '" + p.DepartmanID + "' ,@Maasi,@GirisTarihi ,'" + p.Aciklama + "' )";
                SqlCommand komut = new SqlCommand();
                komut.Parameters.Add("@Maasi", SqlDbType.Decimal).Value = p.Maasi;
                komut.Parameters.Add("@GirisTarihi", SqlDbType.Date).Value = p.GirisTarihi;
                Veritabani.ESG(komut, sorgu); //ekle , sil güncelle
                Personeller.PersonelIDSonKayit(p);
                // ekleme işleminden sonra oluşucak olan personel ıd nin değerne ulaşmamız lazım
                p.Islem = p.PESONELID + " nolu yeni personel kaydı oluşturuldu";
                p.Aciklama = "Yeni Personel Ekleme";
                Personeller.PersonelislemEkle(p, k);
                Temizle(); //temizle metodunu çağırıyoruz
                MessageBox.Show("İşleminiz Başarılı.", "Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Information);//bilgi türünde
            }

            
        }
    }
}
