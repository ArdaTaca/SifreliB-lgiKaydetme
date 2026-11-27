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
namespace SifreliBİlgiKaydetme
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection bgl = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=SifreliBilgiSQL;Integrated Security=True;TrustServerCertificate=True");
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtAD.Text;
            byte[] adbyte = ASCIIEncoding.UTF8.GetBytes(ad);
            string sifreliad = Convert.ToBase64String(adbyte);

            string soyad = txtSoyad.Text;
            byte[] soyadbyte = ASCIIEncoding.UTF8.GetBytes(soyad);
            string sifrelisoyad = Convert.ToBase64String(soyadbyte);

            string sifre = txtSifre.Text;
            byte[] sifrebyte = ASCIIEncoding.UTF8.GetBytes(sifre);
            string sifrelisifre = Convert.ToBase64String(sifrebyte);

            string hesapno = txtHesapNo.Text;
            byte[] hesapnosifre = ASCIIEncoding.UTF8.GetBytes(hesapno);
            string sifrelihesapno = Convert.ToBase64String(hesapnosifre);

            string mail = txtMail.Text;
            byte[] mailbyte = ASCIIEncoding.UTF8.GetBytes(mail);
            string sifrelimail = Convert.ToBase64String(mailbyte);

            bgl.Open();
            SqlCommand komut = new SqlCommand("insert into TBLSİFRELEME (AD,SOYAD,MAIL ,SIFRE,HESAPNO) values (@p1,@p2,@p3,@p4,@p5)", bgl);
            komut.Parameters.AddWithValue("@p1", sifreliad);
            komut.Parameters.AddWithValue("@p2", sifrelisoyad);
            komut.Parameters.AddWithValue("@p3", sifrelimail);
            komut.Parameters.AddWithValue("@p4", sifrelisifre);
            komut.Parameters.AddWithValue("@p5", sifrelihesapno);
            komut.ExecuteNonQuery();
            bgl.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bgl.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBLSİFRELEME", bgl);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;
            bgl.Close();
        }
    }
} 
