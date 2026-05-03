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
    public partial class frmYeniKullanici : Form
    {
        public frmYeniKullanici()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //temizleme için bir metot oluşturuyoruz
        void Temizle() 
        {
            foreach (Control item in Controls) //yapıcağımız işleme göre değişkenlik gösterir
            {
                comboSoru.Text = "";
                if (item is TextBox)
                {
                    item.Text = "";
                }
            }
        
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            //eşitlemelerini yapıyorum
            Kullanicilar k = new Kullanicilar();
            k.KullaniciAdi = txtKullaniciAdi.Text;
            k.Sifre = txtSifre.Text;
            k.AdiSoyadi = txtAdiSoyadi.Text;
            k.Soru = comboSoru.Text;
            k.Cevap = txtCevap.Text;
            k.Aciklama = txtAciklama.Text;
            k.Tarih = DateTime.Now;
            //2 paremetremiz var
            if (txtSifre.Text == txtSifreTekrar.Text)
            {
                string sql = "insert into Kullanicilar values ('" + k.KullaniciAdi + "' , '" + k.Sifre + "', '" + k.AdiSoyadi + "','" + k.Soru + "' , '" + k.Cevap + "' ," +
                        "@Tarih , '" + k.Aciklama + "' )";

                SqlCommand komut = new SqlCommand();
                komut.Parameters.Add("@Tarih", SqlDbType.Date).Value = k.Tarih;//komut parametre kullanıyoruz
                Veritabani.ESG(komut, sql);
                MessageBox.Show("Yeni Kullanıcı Eklendi.", "Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle(); 
            }

            else
            {
                MessageBox.Show("Şifreler Uyuşmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
