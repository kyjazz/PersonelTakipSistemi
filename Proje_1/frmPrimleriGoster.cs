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
    public partial class frmPrimleriGoster : Form
    {
        public frmPrimleriGoster()
        {
            InitializeComponent();
        }

        private void frmPrimleriGoster_Load(object sender, EventArgs e)
        {
            Veritabani.Listele_Ara(dataGridView1, "select  * from Primler");//metodu çağırıyoruz
            int yil = int.Parse(DateTime.Now.Year.ToString());//değişkenlerimizi tanımlıyoruz
            for (int i = yil; i >= (yil - 5); i--)
            {
                comboYil.Items.Add(i);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow.Cells["OdenmeDurumu"].Value.ToString() == "Ödenmedi")//ödenmeyen primler datagridviewde gözüksün
            {
                kyPrimID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                kyPersonelID.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                kyPrimTutari.Text = dataGridView1.CurrentRow.Cells["PrimTutari"].Value.ToString();
                kyAciklama.Text = dataGridView1.CurrentRow.Cells["Aciklama"].Value.ToString(); 
            }
        }

        private void kyPersonelID_TextChanged(object sender, EventArgs e)
        {
            Primler.PersonelAdSoyadGetir(kyPersonelID,kyPersonelAdSoyad);//metodu çağırıyoruz
        }

        private void btnDonemDegistir_Click(object sender, EventArgs e)
        {
            Kullanicilar k = new Kullanicilar();//kullanıcı tanımlıyoruz
            k.KullaniciID = Kullanicilar.kid;
            //Prim ID ye göre dönem değişicek
            Primler p = new Primler();
            p.Donem = comboAy.Text + "/" + comboYil.Text;
            p.PrimID = int.Parse(kyPrimID.Text);
            p.PersonelID = int.Parse(kyPersonelID.Text);
            p.Islem = "Dönem bilgisi değişti";
            p.Aciklama = "Seçili kaydın dönem bilgisi değişti.";
            p.Tarih = DateTime.Now;
            string sql = "update Primler set donem='" + p.Donem + "'where PrimID='" + p.PrimID + "'";
            SqlCommand komut = new SqlCommand();
            Veritabani.ESG(komut,sql);
            string sql2 = "insert into PrimHareketleri values('" + k.KullaniciID + "','" + p.PersonelID + "','" + p.PrimID + "','" + p.Islem + "','" + p.Aciklama + "',@Tarih)";
            SqlCommand komut2 = new SqlCommand();
            komut2.Parameters.Add("@Tarih", SqlDbType.Date).Value = p.Tarih;
            Veritabani.ESG(komut2, sql2);
            Veritabani.Listele_Ara(dataGridView1, "select  * from Primler");
            MessageBox.Show("Prim için dönem değişimi yapıldı.","Dönem Değişikliği",MessageBoxButtons.OK,MessageBoxIcon.Information);
            btnTemizle.PerformClick();
        }

        private void btnTumPrimleriOde_Click(object sender, EventArgs e)
        {
            Primler p = new Primler();
            p.OdenmeDurumu = "Ödendi";
            string sql = "update Primler set OdenmeDurumu='" + p.OdenmeDurumu + "'where  OdenmeDurumu='Ödenmedi'";
            SqlCommand komut = new SqlCommand();
            Veritabani.ESG(komut, sql);

            for (int i = 0; i <dataGridView1.Rows.Count - 1; i++)//datagridviewde ki satır sayısı kadar dönücek
            {
                if (dataGridView1.Rows[i].Cells["OdenmeDurumu"].Value.ToString() == "Ödenmedi")
                {
                    Kullanicilar k = new Kullanicilar();
                    k.KullaniciID = Kullanicilar.kid;
                    p.PersonelID = int.Parse(dataGridView1.Rows[i].Cells["PersonelID"].Value.ToString());
                    p.PrimID = int.Parse(dataGridView1.Rows[i].Cells["PrimID"].Value.ToString());
                    p.Islem = "Tüm personellerin ödenmeyen primleri ödendi";
                    p.Aciklama = "Tüm personellerin ödenmeyen primleri ödendi";
                    string sql2 = "insert into PrimHareketleri values('" + k.KullaniciID + "','" + p.PersonelID + "','" + p.PrimID + "','" + p.Islem + "','" + p.Aciklama + "',@Tarih)";
                    SqlCommand komut2 = new SqlCommand();
                    komut2.Parameters.Add("@Tarih", SqlDbType.Date).Value = p.Tarih;
                    Veritabani.ESG(komut2, sql2);
                }
            }


            Veritabani.Listele_Ara(dataGridView1, "select  * from Primler");
            MessageBox.Show("Ödenmeyen tüm primler ödendi.", "Prim Ödemeleri", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnTemizle.PerformClick();
        }

        private void btnPrimOde_Click(object sender, EventArgs e)//prim ıd ye göre seçili olan kaydın bilgisini yani ödenme durumunu ödendi olarak değiştiricek
        {
            if (kyPrimID.Text == "" || kyPersonelID.Text == "" || kyPersonelAdSoyad.Text == "" || kyPrimTutari.Text == "" || kyAciklama.Text == "") MessageBox.Show("Boş alan bırakmayınız!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                Kullanicilar k = new Kullanicilar();//kullanıcı tanımlıyoruz
                k.KullaniciID = Kullanicilar.kid;
                Primler p = new Primler();
                p.PersonelID = int.Parse(kyPersonelID.Text);
                p.Aciklama = kyAciklama.Text;
                p.Islem = p.PersonelID + "nolu personel" + kyPersonelAdSoyad.Text + " için ödeme yapıldı";
                p.OdenmeDurumu = "Ödendi";
                p.PrimID = int.Parse(kyPrimID.Text);//kapsülleme işlemini yapıyoruz
                p.Tarih = DateTime.Now;
                string sql = "update Primler set OdenmeDurumu='" + p.OdenmeDurumu + "'where PrimID= '" + p.PrimID + "'";
                SqlCommand komut = new SqlCommand();
                Veritabani.ESG(komut, sql);
                string sql2 = "insert into PrimHareketleri values('" + k.KullaniciID + "','" + p.PersonelID + "','" + p.PrimID + "','" + p.Islem + "','" + p.Aciklama + "',@Tarih)";
                SqlCommand komut2 = new SqlCommand();
                komut2.Parameters.Add("@Tarih", SqlDbType.Date).Value = p.Tarih;
                Veritabani.ESG(komut2, sql2);
                Veritabani.Listele_Ara(dataGridView1, "select  * from Primler");
                MessageBox.Show("Seçili kayda göre prim ödendi.", "Prim Ödemeleri", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnTemizle.PerformClick();
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            foreach (Control item in Controls)
            {
                if (item is TextBox)
                {
                    item.Text = "";
                }
                if (item is ComboBox)
                {
                    item.Text = "";
                }

            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPrimGuncelle_Click(object sender, EventArgs e)
        {
            if (kyPrimID.Text == "" || kyPersonelID.Text == "" || kyPersonelAdSoyad.Text == "" || kyPrimTutari.Text == "" || kyAciklama.Text == "") MessageBox.Show("Boş alan bırakmayınız!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                Kullanicilar k = new Kullanicilar();//kullanıcı tanımlıyoruz
                k.KullaniciID = Kullanicilar.kid;
                Primler p = new Primler();
                p.PrimID = int.Parse(kyPrimID.Text);//kapsülleme işlemini yapıyoruz
                p.PersonelID = int.Parse(kyPersonelID.Text);//tanımlamalar yapıyoruz
                p.PrimTutari = decimal.Parse(kyPrimTutari.Text);
                p.Aciklama = kyAciklama.Text;
                p.Islem = p.PrimID + " bilgileri değiştirildi";
                string sql = "update Primler set PersonelID= '" + p.PersonelID + "',PrimTutari=@PrimTutari,Aciklama='" + p.Aciklama + "' where PrimID= '" + p.PrimID + "'";
                SqlCommand komut = new SqlCommand();
                komut.Parameters.AddWithValue("@PrimTutari", SqlDbType.Decimal).Value = p.PrimTutari;
                Veritabani.ESG(komut, sql);
                ////////////
                string sql2 = "insert into PrimHareketleri values('" + k.KullaniciID + "','" + p.PersonelID + "','" + p.PrimID + "','" + p.Islem + "','" + p.Aciklama + "',@Tarih)";
                SqlCommand komut2 = new SqlCommand();
                komut2.Parameters.Add("@Tarih", SqlDbType.Date).Value = p.Tarih;
                Veritabani.ESG(komut2, sql2);
                ///
                Veritabani.Listele_Ara(dataGridView1, "select  * from Primler");
                MessageBox.Show("Seçili kaydın prim bilgileri güncellendi.", "Güncelleme", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnTemizle.PerformClick();
            }
        }

        private void btnPrimSil_Click(object sender, EventArgs e)//silme işlemini PrimIDye göre yapıyoruz
        {
            

           
            
                if (MessageBox.Show("Kayıt silinsin mi ?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    Kullanicilar k = new Kullanicilar();//kullanıcı tanımlıyoruz
                    k.KullaniciID = Kullanicilar.kid;
                    Primler p = new Primler();

                    p.PersonelID = int.Parse(dataGridView1.CurrentRow.Cells["PersonelID"].Value.ToString());//tanımlamalar yapıyoruz
                    p.PrimID = int.Parse(dataGridView1.CurrentRow.Cells["PrimID"].Value.ToString());//datagridviewde seçili olan kayda göre olsun
                    p.Aciklama = "Kayıt Silindi";
                    p.Islem = p.PrimID + " nolu prim kaydı silindi ";

                    string sql = "delete from Primler where PrimID= '" + p.PrimID + "'";
                    SqlCommand komut = new SqlCommand();
                    Veritabani.ESG(komut, sql);
                    ////////////
                    string sql2 = "insert into PrimHareketleri values('" + k.KullaniciID + "','" + p.PersonelID + "','" + p.PrimID + "','" + p.Islem + "','" + p.Aciklama + "',@Tarih)";
                    SqlCommand komut2 = new SqlCommand();
                    komut2.Parameters.Add("@Tarih", SqlDbType.Date).Value = p.Tarih;
                    Veritabani.ESG(komut2, sql2);
                    ///
                    Veritabani.Listele_Ara(dataGridView1, "select  * from Primler");
                    MessageBox.Show("Prim kaydı silindi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnTemizle.PerformClick();
                }
            
        }
    }
}
