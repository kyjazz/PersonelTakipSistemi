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
    public partial class frmDepartmanlar : Form
    {

        
        public frmDepartmanlar()
        {
            InitializeComponent();
        }

        private void frmDepartmanlar_Load(object sender, EventArgs e)
        {
            Departmanlar.DepartmanGetir(listView1); //listeleme yapabilmek için
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtDepartman.Text == "" || txtAciklama.Text == "") MessageBox.Show("Boş alan bırakmayınız!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            else
            {
                //nesne türetiyoruz
                Departmanlar d = new Departmanlar(); //yeni bir nesne oluşturuyoruz
                d.Departman = txtDepartman.Text; //tanımlamalar yapıyoruz
                d.Aciklama1 = txtAciklama.Text;

                string sorgu = "insert into Departmanlar values ('" + d.Departman + "' , '" + d.Aciklama1 + "')"; //tabloya veri eklemek için kullanılan sorgu
                SqlCommand komut = new SqlCommand();
                Veritabani.ESG(komut, sorgu);
                MessageBox.Show("İşlem Başarılı"); //mesaj kutusu için 
                Departmanlar.DepartmanGetir(listView1);



            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (txtDepartmanID.Text == "" ||txtDepartman.Text == "" || txtAciklama.Text == "") MessageBox.Show("Boş alan bırakmayınız!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                Departmanlar d = new Departmanlar();
                d.DepartmanID = int.Parse(txtDepartmanID.Text);
                d.Departman = txtDepartman.Text;
                d.Aciklama1 = txtAciklama.Text;
                //tablo daki bilgileri güncellemek için bu sorguyu yazdım
                string sorgu = "update departmanlar set departman='" + d.Departman + "' , aciklama='" + d.Aciklama1 + "' where departmanID= '" + d.DepartmanID + "'";
                SqlCommand komut = new SqlCommand();
                Veritabani.ESG(komut, sorgu);
                MessageBox.Show("İşlem Başarılı");
                Departmanlar.DepartmanGetir(listView1);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count>0) {
                Departmanlar d = new Departmanlar();
                d.DepartmanID = int.Parse(listView1.SelectedItems[0].SubItems[0].Text); //departman id 0


                string sorgu = "delete from departmanlar where departmanId= '" + d.DepartmanID + "'"; // burada  silme sorgusunu yazıyoruz
                SqlCommand komut = new SqlCommand();
                Veritabani.ESG(komut, sorgu);
                MessageBox.Show("İşlem Başarılı");
                Departmanlar.DepartmanGetir(listView1);
            }
            else //kayıt seçili değil ise
            {
                MessageBox.Show("Önce kayıdı seçiniz" , "Uyarı" ,MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close(); //programı kapatıyor
        }

        private void listView1_DoubleClick(object sender, EventArgs e) //textboxların listviewe listelenmesi için
        {
            txtDepartmanID.Text = listView1.SelectedItems[0].SubItems[0].Text;
            txtDepartman.Text = listView1.SelectedItems[0].SubItems[1].Text;
            txtAciklama.Text = listView1.SelectedItems[0].SubItems[2].Text;
        }
    }
}
