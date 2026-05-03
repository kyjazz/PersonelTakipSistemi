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
    public partial class frmistencikanlar : Form
    {
        public frmistencikanlar()
        {
            InitializeComponent();
        }

        private void Listele()
        {
            Veritabani.Listele_Ara(dataGridView1, "Select  p.PesonelID,p.Adi,p.Soyadi,p.Telefon,p.Adres,p.Email" +
           ",d.Departman,p.Durumu,p.Maasi,p.GirisTarihi,p.CikisTarihi,p.Aciklama From Personeller p, Departmanlar d " +
           "where p.DepartmanID = d.DepartmanID and Durumu='Pasif'");
            lblToplamKayit.Text = "Toplam  " + (dataGridView1.Rows.Count - 1) + "  kayıt listelendi.";
            decimal toplammaas = 0;//decimal türünden bir değişken
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                toplammaas += decimal.Parse(dataGridView1.Rows[i].Cells["Maasi"].Value.ToString());
            }//toplam maaş için
            lblToplamMaas.Text = "Toplam Maaş Tutarı=" + toplammaas.ToString("0.00") + "TL";
        }
        DataTable DataListById()
        {


            DataTable tbl = new DataTable();

            SqlDataAdapter adtr = new SqlDataAdapter("Select  p.PesonelID,p.Adi,p.Soyadi,p.Telefon,p.Adres,p.Email" +
           ",d.Departman,p.Durumu,p.Maasi,p.GirisTarihi,p.CikisTarihi,p.Aciklama From Personeller p, Departmanlar d " +
           "where p.DepartmanID = d.DepartmanID and CikisTarihi  between @p1 and @p2", Veritabani.baglanti);
            adtr.SelectCommand.Parameters.Add("@p1", SqlDbType.Date).Value = dateTimePicker1.Value;
            adtr.SelectCommand.Parameters.Add("@p2", SqlDbType.Date).Value = dateTimePicker2.Value;
            
            adtr.Fill(tbl);
            dataGridView1.DataSource = tbl;
            return tbl;
        }

        private void frmistencikanlar_Load(object sender, EventArgs e)
        {
            Veritabani.Listele_Ara(dataGridView1, "Select  p.PesonelID,p.Adi,p.Soyadi,p.Telefon,p.Adres,p.Email" +
           ",d.Departman,p.Durumu,p.Maasi,p.GirisTarihi,p.CikisTarihi,p.Aciklama From Personeller p, Departmanlar d " +
           "where p.DepartmanID = d.DepartmanID and Durumu='Pasif'");
            Listele();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataListById();
        }
    }
}
