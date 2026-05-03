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
    public partial class frmizinFiltreleme : Form
    {
       
        public frmizinFiltreleme()
        {
            InitializeComponent();
        }

        DataTable list()
        {
            
            DataTable tbl = new DataTable();
            
            SqlDataAdapter adtr = new SqlDataAdapter("select  * from izinHareketleri", Veritabani.baglanti);
            adtr.Fill(tbl);
            dataGridView1.DataSource = tbl;
            return tbl;
        }
        DataTable DataListById()
        {

            
            DataTable tbl = new DataTable();
            
            SqlDataAdapter adtr = new SqlDataAdapter("select  * from izinHareketleri where  izinBaslangic between @p1 and @p2",Veritabani.baglanti);
            adtr.SelectCommand.Parameters.Add("@p1", SqlDbType.Date).Value = dateTimePicker1.Value;
            adtr.SelectCommand.Parameters.Add("@p2", SqlDbType.Date).Value = dateTimePicker2.Value;
            adtr.Fill(tbl);
            dataGridView1.DataSource = tbl;
            return tbl;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            DataListById();
        }

        private void frmizinFiltreleme_Load(object sender, EventArgs e)
        {
            list();
        }

        
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
