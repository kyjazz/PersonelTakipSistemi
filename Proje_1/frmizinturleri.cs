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
    public partial class frmizinturleri : Form
    {
        public frmizinturleri()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmizinturleri_Load(object sender, EventArgs e)
        {
            izin.ListviewKayitGetir(listView1);
        }
        private void Temizle()
        {
            txtizinTurID.Text = "";
            txtizinTuru.Text = "";
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtizinTuru.Text == "") MessageBox.Show("Boş alan bırakmayınız!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            else
            {
                try
                {
                    izin i = new izin();//izin classından yeni bir nesne türetiyoruz
                    i.IzinTuru = txtizinTuru.Text;
                    string sql = "insert into izinTurleri values('" + i.IzinTuru + "')";
                    SqlCommand komut = new SqlCommand(); //string ve sqlcommand türünde iki tane parametre var
                    Veritabani.ESG(komut, sql);
                    MessageBox.Show("Kayıt eklendi", "Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    izin.ListviewKayitGetir(listView1);
                    Temizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hata Türü");

                }
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                izin i = new izin();//izin classından yeni bir nesne türetiyoruz
                i.IzinTurID = int.Parse(txtizinTurID.Text);
                i.IzinTuru = txtizinTuru.Text;
                string sql = "update izinTurleri set izinTuru='"+i.IzinTuru+"' where izinTurID='"+i.IzinTurID+"'";
                SqlCommand komut = new SqlCommand(); //string ve sqlcommand türünde iki tane parametre var
                Veritabani.ESG(komut, sql);
                MessageBox.Show("Kayıt güncellendi", "Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                izin.ListviewKayitGetir(listView1);
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata Türü");

            }
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            txtizinTurID.Text = listView1.SelectedItems[0].SubItems[0].Text;
            txtizinTuru.Text = listView1.SelectedItems[0].SubItems[1].Text;
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count>0)//eğer seçili kayıt varsa işlem yapsın
            {
                izin i = new izin();//izin classından yeni bir nesne türetiyoruz
                i.IzinTurID = int.Parse(listView1.SelectedItems[0].SubItems[0].Text);
                
                string sql = "delete from izinTurleri where izinTurID='"+ i.IzinTurID +"'";
                SqlCommand komut = new SqlCommand(); //string ve sqlcommand türünde iki tane parametre var
                Veritabani.ESG(komut, sql);
                MessageBox.Show("Kayıt silindi", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                izin.ListviewKayitGetir(listView1);
                Temizle();
            }
            else
            {
                MessageBox.Show("Önce kayıt seçilmelidir.","Uyarı",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }
    }
}
