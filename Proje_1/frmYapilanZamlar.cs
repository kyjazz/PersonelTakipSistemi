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
    public partial class frmYapilanZamlar : Form
    {
        public frmYapilanZamlar()
        {
            InitializeComponent();
            comboPersoneller.SelectedIndex = 0;//tüm personeller seçili olarak gelsin , varsayılan olarak
            radioYuzde.Checked = true;
        }

        private void frmYapilanZamlar_Load(object sender, EventArgs e)
        {
            int yil = int.Parse(DateTime.Now.Year.ToString());//değişkenlerimizi tanımlıyoruz
            for (int i = yil; i >= (yil-5); i--)
            {
                comboYil.Items.Add(i);
            }
            YapilanZamlar.ComboyaPersonelGetir(comboPersoneller);
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void radioYuzde_CheckedChanged(object sender, EventArgs e)
        {
            txtFiyat.Enabled = false;
            txtYuzde.Enabled = true;
        }

        private void radioFiyat_CheckedChanged(object sender, EventArgs e)
        {
            txtYuzde.Enabled = false;
            txtFiyat.Enabled = true;
        }

        private void comboPersoneller_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboPersoneller.SelectedIndex==0)
            {
                lblPersonelID.Text = "0";
                return;
            }
            YapilanZamlar.ComboSecilirsePersonelIDGetir(comboPersoneller,lblPersonelID);//metodu çağırıyoruz
        
        }

        private void btnOnay_Click(object sender, EventArgs e)
        {
            Kullanicilar k = new Kullanicilar();
            YapilanZamlar y = new YapilanZamlar();
            y.Donem = comboAy.Text + "/" + comboYil.Text; //tanımlamalar yapıyoruz
            y.Personel = comboPersoneller.Text;
            y.Aciklama1 = txtAciklama.Text;
            k.KullaniciID = Kullanicilar.kid;//kullanici ıd ulaşabilmek için
            y.Tarih = DateTime.Now;

            if (txtAciklama.Text == "") MessageBox.Show("Boş alan bırakmayınız!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            else
            { 
            if (radioYuzde.Checked)//radio yuzde seçili ise 
            {
                y.Yuzde = decimal.Parse(txtYuzde.Text);
                if (comboPersoneller.SelectedIndex == 0)//eğer 0 seçildiyse , 0 tüm personeller , bu şekilde yüzde işlemi tüm personellerin maaşlarına zam yapıcak
                {
                    string sql = "update Personeller set maasi=maasi+(maasi*'" + y.Yuzde + "')/100";
                    SqlCommand komut = new SqlCommand();
                    Veritabani.ESG(komut, sql);//sqlcommand türünde ve string türünde bir parametre
                    MessageBox.Show("Tüm personellerin maaşına yüzde "+y.Yuzde+" zam yapıldı." , "'Maaş Zammı",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }

                else//eğer değilse seçilen personelin  maaşına zam gelicek
                {
                    string sql = "update Personeller set maasi=maasi+(maasi*'" + y.Yuzde + "')/100 where PesonelID='"+ lblPersonelID.Text +"'";//personel ID ye göre işlem yapıcaz
                    SqlCommand komut = new SqlCommand();
                    Veritabani.ESG(komut, sql);//sqlcommand türünde ve string türünde bir parametre   
                    MessageBox.Show(""+comboPersoneller.Text+" personelin maaşına yüzde" + y.Yuzde + "zam yapıldı.","'Maaş Zammı",MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                string sql2 = "insert into YapilanZamlar(KullaniciID,Donem,Personeller,Yuzde,Aciklama,Tarih)" +//yapılan zamlar tablosuna yaptığımız işlem ekleniyor
                    "values('"+k.KullaniciID+ "','" + y.Donem + "','" + y.Personel + "',@Yuzde,'" + y.Aciklama1 + "',@Tarih) ";//yüzde seçili ise fiyatla işimiz yok 
                SqlCommand komut2 = new SqlCommand();
                komut2.Parameters.Add("@Yuzde",SqlDbType.Decimal).Value=y.Yuzde;//yüzde ve tarih için işlem yapıyoruz
                komut2.Parameters.Add("@Tarih", SqlDbType.Date).Value = y.Tarih;//decimal türünde olduğu komut parametre kullanıyoruz
                Veritabani.ESG(komut2,sql2);
            }
                if (radioFiyat.Checked)
                {
                    y.Fiyat = decimal.Parse(txtFiyat.Text);
                    if (comboPersoneller.SelectedIndex == 0)//eğer 0 seçildiyse , 0 tüm personeller , bu şekilde tüm personelleri etkiliycek
                    {
                        string sql = "update Personeller set maasi=maasi+'" + y.Fiyat + "'";
                        SqlCommand komut = new SqlCommand();
                        Veritabani.ESG(komut, sql);//sqlcommand türünde ve string türünde bir parametre 
                        MessageBox.Show("Tüm personellerin maaşına " + y.Fiyat + " TL zam yapıldı.", "'Maaş Zammı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    else
                    {
                        string sql = "update Personeller set maasi=maasi+ '" + y.Fiyat + "' where PesonelID='" + lblPersonelID.Text + "'";//personel ID ye göre işlem yapıcaz
                        SqlCommand komut = new SqlCommand();
                        Veritabani.ESG(komut, sql);//sqlcommand türünde ve string türünde bir parametre   
                        MessageBox.Show("'" + comboPersoneller.Text + " personelinin maaşına " + y.Fiyat + "' TL zam yapıldı.", "'Maaş Zammı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    string sql2 = "insert into YapilanZamlar(KullaniciID,Donem,Personeller,Fiyat,Aciklama,Tarih)" +
                        "values('" + k.KullaniciID + "','" + y.Donem + "','" + y.Personel + "',@Fiyat,'" + y.Aciklama1 + "',@Tarih) ";//yüzde sçili ise fiyatla işimiz yok
                    SqlCommand komut2 = new SqlCommand();
                    komut2.Parameters.Add("@Fiyat", SqlDbType.Decimal).Value = y.Fiyat;//fiyat ve tarih için işlem yapıyoruz
                    komut2.Parameters.Add("@Tarih", SqlDbType.Date).Value = y.Tarih;//decimal türünde olduğu komut parametre kullanıyoruz
                    Veritabani.ESG(komut2, sql2);
                }
            }
        }
    }
}
