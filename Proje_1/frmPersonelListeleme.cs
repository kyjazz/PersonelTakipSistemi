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
    public partial class frmPersonelListeleme : Form
    {
        
        public frmPersonelListeleme()
        {
            InitializeComponent();
        }

        private void frmPersonelListeleme_Load(object sender, EventArgs e)
        {
            Personeller.ComboyaKayitGetir(comboDepartman);//departmanları getirmek için
            YenileListele();


        }

        private void YenileListele()
        {
            Veritabani.Listele_Ara(dataGridView1, "Select  p.PesonelID,p.Adi,p.Soyadi,p.Telefon,p.Adres,p.Email" +
            ",d.Departman,p.Durumu,p.Maasi,p.GirisTarihi,p.Aciklama From Personeller p, Departmanlar d " +
            "where p.DepartmanID = d.DepartmanID and Durumu='Aktif'");
            lblToplamKayit.Text = "Toplam  " + (dataGridView1.Rows.Count - 1) + "  kayıt listelendi.";
            decimal toplammaas = 0;//decimal türünden bir değişken
            for (int i = 0; i < dataGridView1.Rows.Count-1; i++)
            {
                toplammaas += decimal.Parse(dataGridView1.Rows[i].Cells["Maasi"].Value.ToString());
            }//toplam maaş için
            lblToplamMaas.Text = "Toplam Maaş Tutarı=" + toplammaas.ToString("0.00") + "TL";
        }

        void Temizle() //temizle diye bir metot oluşturuyoruz
        {
            dateTimePickerGirisTarihi.Value = DateTime.Now;
            comboDepartman.Text = "";
            foreach (Control item in Controls)
            {
                if (item is TextBox)
                {
                    item.Text = "";
                }
            }
            
        }
        Personeller p = new Personeller(); 
        Kullanicilar k = new Kullanicilar();
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (txtPersonelID.Text == "" || txtAdi.Text == "" || txtSoyadi.Text == "" || txtTelefon.Text == "" || txtAdres.Text == "" || txtEmail.Text == "" || txtMaasi.Text == "" || txtAciklama.Text == "") MessageBox.Show("Personel seçiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            
            else
            {
                p.PESONELID = int.Parse(txtPersonelID.Text); //buradan gelecek olan değerin sayısala tam sayıya dönüştürülmüş hali olucak
                p.Adi = txtAdi.Text; //tanımlamalar yaptım
                p.Soyadi = txtSoyadi.Text;
                p.Telefon = txtTelefon.Text;
                p.Adres = txtAdres.Text;
                p.EMail = txtEmail.Text;
                p.DepartmanID = (int)comboDepartman.SelectedValue;
                p.Maasi = decimal.Parse(txtMaasi.Text);
                p.GirisTarihi = dateTimePickerGirisTarihi.Value;
                p.Aciklama = txtAciklama.Text; //decimal olduğu için komut parametre metodunu kullanıcaz
                String sorgu = "update personeller set adi='" + p.Adi + "',soyadi='" + p.Soyadi + "',telefon='" + p.Telefon + "'," +
                    "adres='" + p.Adres + "',email='" + p.EMail + "',departmanID='" + p.DepartmanID + "',maasi=@Maasi,giristarihi=@GirisTarihi,aciklama='" + p.Aciklama + "'  " +
                    "where pesonelID='" + p.PESONELID + "'";
                SqlCommand komut = new SqlCommand(); //sqlcommand türünde bir parametre ve string türünde bir parametre
                komut.Parameters.Add("@Maasi", SqlDbType.Decimal).Value = p.Maasi;
                komut.Parameters.Add("@GirisTarihi", SqlDbType.Date).Value = p.GirisTarihi;
                Veritabani.ESG(komut, sorgu);
                p.Islem = p.PESONELID + " nolu personelin bilgileri güncellendi";
                p.Aciklama = "Personel Güncelleme";
                Personeller.PersonelislemEkle(p, k);
                Temizle();
                MessageBox.Show("İşleminiz Başarılı.", "Güncelleme", MessageBoxButtons.OK, MessageBoxIcon.Information);//bilgi türünde
                YenileListele(); //metodu çağırıyoruz
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
           
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)//datagridviewe çift tıklayabilmek için
        {
            txtPersonelID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtAdi.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtSoyadi.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtTelefon.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txtAdres.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txtEmail.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            comboDepartman.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            txtMaasi.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();
            dateTimePickerGirisTarihi.Value = DateTime.Parse(dataGridView1.CurrentRow.Cells[9].Value.ToString());
            txtAciklama.Text = dataGridView1.CurrentRow.Cells[10].Value.ToString();
        }

        private void txtPersonelIDAra_TextChanged(object sender, EventArgs e)
        {
            Veritabani.Listele_Ara(dataGridView1, "Select  p.PesonelID,p.Adi,p.Soyadi,p.Telefon,p.Adres,p.Email" +
           ",d.Departman,p.Durumu,p.Maasi,p.GirisTarihi,p.Aciklama From Personeller p, Departmanlar d " +
           "where p.DepartmanID = d.DepartmanID and PesonelID like '%"+txtPersonelIDAra.Text+"%'");
              //aradığımız kelime veya kelimler veya harfler  personelID olduğu sütünda herhangi bir yerde geçtiği zaman o kayıt ve kayıtları bize getirecek
            
        }

        private void txtPersonelAdAra_TextChanged(object sender, EventArgs e)
        {
            Veritabani.Listele_Ara(dataGridView1, "Select  p.PesonelID,p.Adi,p.Soyadi,p.Telefon,p.Adres,p.Email" +
            ",d.Departman,p.Durumu,p.Maasi,p.GirisTarihi,p.Aciklama From Personeller p, Departmanlar d " +
            "where p.DepartmanID = d.DepartmanID and Adi like '%" + txtPersonelAdAra.Text + "%'");
        }

        private void txtPersonelSoyadAra_TextChanged(object sender, EventArgs e)
        {
            Veritabani.Listele_Ara(dataGridView1, "Select  p.PesonelID,p.Adi,p.Soyadi,p.Telefon,p.Adres,p.Email" +
           ",d.Departman,p.Durumu,p.Maasi,p.GirisTarihi,p.Aciklama From Personeller p, Departmanlar d " +
           "where p.DepartmanID = d.DepartmanID and Soyadi like '%" + txtPersonelSoyadAra.Text + "%'");
        }

        private void txtPersonelTelefonAra_TextChanged(object sender, EventArgs e)
        {
            Veritabani.Listele_Ara(dataGridView1, "Select  p.PesonelID,p.Adi,p.Soyadi,p.Telefon,p.Adres,p.Email" +
           ",d.Departman,p.Durumu,p.Maasi,p.GirisTarihi,p.Aciklama From Personeller p, Departmanlar d " +
           "where p.DepartmanID = d.DepartmanID and Telefon like '%" + txtPersonelTelefonAra.Text + "%'");
        }

        private void dateTimePickerG_Tarihi_ValueChanged(object sender, EventArgs e)
        {
            Personeller.TariheGoreAra(dateTimePickerG_Tarihi,dataGridView1);//değer döndürüyoruz , personeller sınıfındaki metodu çağırıyoruz
        }

        private void btnSilme_Click(object sender, EventArgs e)
        {
            if (txtPersonelID.Text == "" || txtAdi.Text == "" || txtSoyadi.Text == "" || txtTelefon.Text == "" || txtAdres.Text == "" || txtEmail.Text == "" || txtMaasi.Text == "" || txtAciklama.Text == "") MessageBox.Show("Personel seçiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                p.PESONELID = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString()); //seçili olan kayda göre işlem yapma
                                                                                             //string sorgu = "delete from Personeller where PesonelID='" + p.PESONELID + "'";
                                                                                             //SqlCommand komut = new SqlCommand();
                                                                                             //Veritabani.ESG(komut,sorgu);//string türünde bir parametre
                p.CikisTarihi = DateTime.Now;
                string sorgu2 = "update personeller set durumu='Pasif', CikisTarihi=@CikisTarihi where pesonelID='" + p.PESONELID + "'";
                SqlCommand komut2 = new SqlCommand();
                komut2.Parameters.Add("@CikisTarihi", SqlDbType.Date).Value = p.CikisTarihi;
                Veritabani.ESG(komut2, sorgu2);
                p.Islem = p.PESONELID + " nolu personel işten çıkarıldı.";
                p.Aciklama = "İşten Çıkarma";
                Personeller.PersonelislemEkle(p, k);
                Temizle();
                MessageBox.Show("Personel işten çıkarıldı.", "Sil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                YenileListele();
            }

            }

        private void button1_Click(object sender, EventArgs e)
        {
            frmistencikanlar frm = new frmistencikanlar();
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmDepartmanaGorePersonel frm = new frmDepartmanaGorePersonel();
            frm.ShowDialog();
        }
    }
    
}

