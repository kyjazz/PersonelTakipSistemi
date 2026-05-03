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
    public partial class frmSifremiUnuttum : Form
    {
        public frmSifremiUnuttum()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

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


        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (txtKullaniciID.Text == "" || txtKullaniciAdi.Text == "" || txtSifre.Text == "" || txtSifreTekrar.Text == "" || txtCevap.Text == "" || txtAciklama.Text == "") MessageBox.Show("Bütün yerleri doldurunuz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                //eşitlemelerini yapıyorum
                Kullanicilar k = new Kullanicilar();
                k.KullaniciID = int.Parse(txtKullaniciID.Text);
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
                    string sql = "update  Kullanicilar set kullaniciAdi = '" + k.KullaniciAdi + "' , Sifre = '" + k.Sifre + "', AdiSoyadi ='" + k.AdiSoyadi + "'," +
                            "Soru = '" + k.Soru + "' , Cevap ='" + k.Cevap + "' , Tarih=@Tarih ,Aciklama= '" + k.Aciklama + "' where kullaniciID='" + k.KullaniciID + "'";


                    SqlCommand komut = new SqlCommand();
                    komut.Parameters.Add("@Tarih", SqlDbType.Date).Value = k.Tarih;//komut parametre kullanıyoruz
                    Veritabani.ESG(komut, sql);
                    MessageBox.Show("Kullanıcı Bilgileri Güncellendi.", "Güncelleme", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Temizle();
                }
                else
                {
                    MessageBox.Show("Şifreler Uyuşmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
