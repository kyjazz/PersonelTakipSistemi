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
    public partial class frmizinHareketleri : Form
    {
        public frmizinHareketleri()
        {
            InitializeComponent();
        }

        private void btnizinTurleri_Click(object sender, EventArgs e)
        {
            frmizinturleri frm = new frmizinturleri();
            frm.ShowDialog();
        }

        izin Izın = new izin();

        private void frmizinHareketleri_Load(object sender, EventArgs e)
        {
            Veritabani.Listele_Ara(dataGridView1,"select izinHareketID,PersonelID,KullaniciID,tur.izinTuru,izinBaslangic,izinBitis," +
                "islem,Aciklama,Tarih,Saat from izinHareketleri i,izinTurleri tur where i.izinTurID=tur.izinTurID ");
            Personeller.ComboyaKayitGetir(comboizinTuru);//metodu çağırıyoruz
        }

        private void txtPersonelID_TextChanged(object sender, EventArgs e)
        {
            Primler.PersonelAdSoyadGetir(txtPersonelID, txtAdiSoyadi);

            if (txtPersonelID.Text == "")//eğer boş olursa
            {
                txtAdiSoyadi.Text = "";
            }
        }

        private void Temizle()
        {
            dateTimeBaslangic.Value = DateTime.Now;//işlemlerden sonra günün tarihine ayarlanmış olucak datetamepickerler , aynı zamanda combodaki bilgiler yenilenecek 
            dateTimeBitis.Value = DateTime.Now;
            Personeller.ComboyaKayitGetir(comboizinTuru);
            foreach (Control item in Controls)//ve textboxlar temizlenmiş olucak
            {
                if (item is TextBox)
                {
                    item.Text = "";
                }
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtPersonelID.Text == "" || txtAdiSoyadi.Text == "" || txtAciklama.Text == "") MessageBox.Show("Boş alan bırakmayınız!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            { 
            izin i = new izin();//izin classından yeni nesne türetiyoruz
            i.PESONELID = int.Parse(txtPersonelID.Text);//dk22 v22
            i.KullaniciID = Kullanicilar.kid;
            i.IzinTurID = (int)comboizinTuru.SelectedValue;// seçili olan değerin id sini alıcaz
            i.IzinBaslangic = dateTimeBaslangic.Value;
            i.IzinBitis = dateTimeBitis.Value;
            i.Islem = i.PESONELID + "_" + txtAdiSoyadi.Text + " için " + comboizinTuru.Text + " oluşturuldu";
            i.Aciklama = txtAciklama.Text;
            i.Tarih = DateTime.Now;
            i.Saat = DateTime.Now;
            string sql = "insert into izinHareketleri values('"+i.PESONELID+ "','" + i.KullaniciID + "','" + i.IzinTurID + "',@izinBaslangic,@izinBitis," +
                "'" + i.Islem + "','" + i.Aciklama + "',@Tarih,@Saat)";
            SqlCommand komut = new SqlCommand();
            komut.Parameters.Add("@izinBaslangic",SqlDbType.Date).Value=i.IzinBaslangic;
            komut.Parameters.Add("@izinBitis", SqlDbType.Date).Value = i.IzinBitis;
            komut.Parameters.Add("@Tarih", SqlDbType.Date).Value = i.Tarih;
            komut.Parameters.Add("@Saat", SqlDbType.DateTime).Value = i.Saat;
            

            
            


                try
                {
                    Veritabani.ESG(komut, sql);
                    Temizle();
                    MessageBox.Show("İzin Kaydı Oluşturuldu", "İzin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Veritabani.Listele_Ara(dataGridView1, "select izinHareketID,PersonelID,KullaniciID,tur.izinTuru,izinBaslangic,izinBitis," +
                   "islem,Aciklama,Tarih,Saat from izinHareketleri i,izinTurleri tur where i.izinTurID=tur.izinTurID ");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Uyarı");

                }
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtizinHareketID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtPersonelID.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            comboizinTuru.Text =  dataGridView1.CurrentRow.Cells["izinTuru"].Value.ToString();
            dateTimeBaslangic.Text = dataGridView1.CurrentRow.Cells["izinBaslangic"].Value.ToString();
            dateTimeBitis.Text = dataGridView1.CurrentRow.Cells["izinBitis"].Value.ToString();
            txtAciklama.Text  = dataGridView1.CurrentRow.Cells["Aciklama"].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (txtPersonelID.Text == "" || txtAdiSoyadi.Text == "" || txtAciklama.Text == "") MessageBox.Show("İzin bilgisi seçiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                izin i = new izin();
                i.IzinHareketID = int.Parse(txtizinHareketID.Text);//int parse metoduyla tam sayıya çeviriyoruz
                i.PESONELID = int.Parse(txtPersonelID.Text);
                i.KullaniciID = Kullanicilar.kid;
                i.IzinTurID = (int)comboizinTuru.SelectedValue;
                i.IzinBaslangic = dateTimeBaslangic.Value;
                i.IzinBitis = dateTimeBitis.Value;

                i.Aciklama = txtAciklama.Text;
                i.Tarih = DateTime.Now;
                i.Saat = DateTime.Now;
                i.Islem = i.IzinHareketID + " nolu izin bilgileri değiştrildi";
                string sql = "update izinHareketleri set PersonelID= '" + i.PESONELID + "',izinTurID='" + i.IzinTurID + "',izinBaslangic=@izinBaslangic," +
                    "izinBitis=@izinBitis,islem = '" + i.Islem + "',Aciklama = '" + i.Aciklama + "',Tarih = @Tarih,Saat = @Saat where izinHareketID='" + i.IzinHareketID + "'";


                SqlCommand komut = new SqlCommand();
                komut.Parameters.Add("@izinBaslangic", SqlDbType.Date).Value = i.IzinBaslangic;//v23dk4
                komut.Parameters.Add("@izinBitis", SqlDbType.Date).Value = i.IzinBitis;
                komut.Parameters.Add("@Tarih", SqlDbType.Date).Value = i.Tarih;
                komut.Parameters.Add("@Saat", SqlDbType.DateTime).Value = i.Saat;
                try
                {
                    Veritabani.ESG(komut, sql);
                    Temizle();
                    MessageBox.Show("İzin bilgileri güncellendi", "İzin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Veritabani.Listele_Ara(dataGridView1, "select izinHareketID,PersonelID,KullaniciID,tur.izinTuru,izinBaslangic,izinBitis," +
                   "islem,Aciklama,Tarih,Saat from izinHareketleri i,izinTurleri tur where i.izinTurID=tur.izinTurID ");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Uyarı");

                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            izin i = new izin();
            i.IzinHareketID = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString()); //seçili olan kaydın izin hareket id sine göre işlem yapıcaz 
            string sql = "delete from izinHareketleri where izinHareketID='" + i.IzinHareketID + "'";
            SqlCommand komut = new SqlCommand();
            try
            {
                Veritabani.ESG(komut, sql);
                
                Temizle();
                MessageBox.Show("İzin bilgileri silindi", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Veritabani.Listele_Ara(dataGridView1, "select izinHareketID,PersonelID,KullaniciID,tur.izinTuru,izinBaslangic,izinBitis," +
               "islem,Aciklama,Tarih,Saat from izinHareketleri i,izinTurleri tur where i.izinTurID=tur.izinTurID ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı");

            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExceleAktar_Click(object sender, EventArgs e)
        {
            Microsoft.Office.Interop.Excel.Application uyg = new Microsoft.Office.Interop.Excel.Application();//excel uygulması için bir tanımlama yapıyoruz
            uyg.Visible = true;//uygulamayı görünür yapıyorum
            Microsoft.Office.Interop.Excel.Workbook ktp = uyg.Workbooks.Add(System.Reflection.Missing.Value); //bir kitap tanımlıyoruz
            Microsoft.Office.Interop.Excel.Worksheet syf = (Microsoft.Office.Interop.Excel.Worksheet)ktp.Sheets[1];//bir sayfa tanımlıyoruz
            for (int i = 0; i < dataGridView1.Columns.Count; i++)//datagriddeki kolon sayısı kadar dönücek
            {
                Microsoft.Office.Interop.Excel.Range range = (Microsoft.Office.Interop.Excel.Range)syf.Cells[1, i + 1];//ilk satırı başlık olarak ayarlıyoruz
                range.Value2 = dataGridView1.Columns[i].HeaderText;
            }
            
            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                for (int j = 0; j < dataGridView1.Rows.Count; j++)//datagrid de satır sayısı kadar döndürücez , iç içe for döngüsü kullanıyoruz ki bütün kayıtları olduğu gibi excele aktarabilelim
                {
                    Microsoft.Office.Interop.Excel.Range range =(Microsoft.Office.Interop.Excel.Range)syf.Cells[j+2,i+1];//başlıktan sonra ki kısmı aktarıyoruz excele dk9
                    range.Value2 = dataGridView1[i, j].Value; //komple olduğu gibi aktarıcaz
                    syf.Columns["B:B"].NumberFormat = "0,00"; //formatımızı belirliyoruz
                    syf.Columns["E:E"].NumberFormat = "gg.aa.yyyy";
                    syf.Columns["F:F"].NumberFormat = "gg.aa.yyyy";
                    syf.Columns["I:I"].NumberFormat = "gg.aa.yyyy";
                    syf.Columns["J:J"].NumberFormat = "gg.aa.yyyy ss:dd:nn";


                }

               
            }




        }

        private void btnizinHareketRaporu_Click(object sender, EventArgs e)
        {
            
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            frmizinFiltreleme frm = new frmizinFiltreleme();
            frm.ShowDialog();
        }
    }
}
