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
    public partial class frmMesaiEkle : Form
    {
        public frmMesaiEkle()
        {
            InitializeComponent();
        }

        private void frmMesaiEkle_Load(object sender, EventArgs e)
        {
           
            int yil = DateTime.Now.Year;
            for (int i = yil; i >= yil-5; i--)
            {
                comboYil.Items.Add(i);
            }
            YapilanZamlar.ComboyaPersonelGetir(comboPersonelAdSoyad);//yapılan zamlar sınıfında ki metodu çağırıyoruz
        }
        Label lbl;
        private void comboPersonelAdSoyad_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbl = new Label();
            YapilanZamlar.ComboSecilirsePersonelIDGetir(comboPersonelAdSoyad,lbl);//yapılan zamlar sınıfında ki metodu çağırıyoruz
            //MessageBox.Show(lbl.Text);
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMesaiEkle_Click(object sender, EventArgs e)
        {
            if (txtMesaiSaatUcreti.Text == "" || txtAciklama.Text == "") MessageBox.Show("Boş alanları doldurunuz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                Kullanicilar k = new Kullanicilar();
                Personeller p = new Personeller();//yeni bir nesne türetiyoruz
                Mesailer m = new Mesailer();
                k.KullaniciID = Kullanicilar.kid;//static olarak tanımlamıştık
                p.PESONELID = int.Parse(lbl.Text);
                m.Baslangic_Saati = dateTimeBaslangic.Text + " " + maskedtxtBaslangic.Text;
                m.Bitis_Saati = dateTimeBitis.Text + " " + maskedtxtBitis.Text;
                m.MesaiSaatUcreti = decimal.Parse(txtMesaiSaatUcreti.Text);
                m.Tutar = decimal.Parse(txtTutar.Text);
                m.Donem = comboAy.Text + "/" + comboYil.Text;
                m.Aciklama = txtAciklama.Text;
                m.Tarih = DateTime.Now;
                string sql = "insert into Mesailer(KullaniciID,PersonelID,BaslangicSaati,BitisSaati,MesaiSaatUcreti,Tutar,Donem,Aciklama,Tarih) " +
                "values('" + k.KullaniciID + "','" + p.PESONELID + "','" + m.Baslangic_Saati + "','" + m.Bitis_Saati + "',@MSaatUcreti,@Tutar,'" + m.Donem + "','" + m.Aciklama + "',@Tarih)";
                SqlCommand komut = new SqlCommand();
                komut.Parameters.Add("@MSaatUcreti", SqlDbType.Decimal).Value = m.MesaiSaatUcreti;//komut parametre kullanıyoruz
                komut.Parameters.Add("@Tutar", SqlDbType.Decimal).Value = m.Tutar;
                komut.Parameters.Add("@Tarih", SqlDbType.Date).Value = m.Tarih;
                Veritabani.ESG(komut, sql);
                MessageBox.Show("Mesai bilgileri eklendi", "Mesailer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtTutar_KeyPress(object sender, KeyPressEventArgs e)//tutar texte değer girilmesin diye
        {
            e.Handled = true;
        }

        private void txtMesaiSaatUcreti_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string baslangic = dateTimeBaslangic.Text + " " + maskedtxtBaslangic.Text;//zamanı hem tarih hem saat olarak tutacağımız için böyle yapıyoruz
                string bitis = dateTimeBitis.Text + " " + maskedtxtBitis.Text;
                TimeSpan saatfarki = DateTime.Parse(bitis) - DateTime.Parse(baslangic); //datetime dönüştürüyoruz
                double MSaatUcreti = double.Parse(txtMesaiSaatUcreti.Text);//bir değişkene aktarıyoruz
                double tutar = saatfarki.TotalHours * MSaatUcreti;
                txtTutar.Text = tutar.ToString("0.00");//saat farkıyla mesai saat ucretini çarptımız zaman toplam miktarı veriyor bunuda tutar text e yazdırıyoruz
            }
            catch 
            {

                
            }
        }
    }
}
