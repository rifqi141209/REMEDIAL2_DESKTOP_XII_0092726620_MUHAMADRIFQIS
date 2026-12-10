using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Crypto.Engines;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        string koneksi = "server=localhost;port=3306;user=root;password=;database=db_laundry_remedial2;";



        public Form1()
        {
            InitializeComponent();

        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);

                if (string.IsNullOrEmpty(txtKodeOrder.Text) ||string.IsNullOrEmpty(txtNamaPelanggan.Text) || string.IsNullOrEmpty(txtJenisLayanan.Text) || string.IsNullOrEmpty(txtBerat.Text) || string.IsNullOrEmpty(txtTotalBiaya.Text) || string.IsNullOrEmpty (cmbstatus.Text))
            {
                MessageBox.Show("Semua field wajib diisi");
            }
            try
            {
                con.Open();
                
                

                string query = "INSERT INTO  tb_order_laundry (kode_order,nama_pelanggan,jenis_layanan,berat_kg,total_biaya,status_cucian ) values (@kode_order,@nama_pelanggan,@jenis_layanan,@berat_kg,@total_biaya,@status_cucian ) ";
                MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@kode_order", txtKodeOrder.Text);
                    cmd.Parameters.AddWithValue("@nama_pelanggan", txtNamaPelanggan.Text);
                    cmd.Parameters.AddWithValue("@jenis_layanan", txtJenisLayanan.Text);
                    cmd.Parameters.AddWithValue("@berat_kg", txtBerat.Text);
                    cmd.Parameters.AddWithValue("@total_biaya", txtTotalBiaya.Text);
                    cmd.Parameters.AddWithValue("@status_cucian", cmbstatus.Text);
                    cmd.ExecuteNonQuery();
                    tampildata();
                

               
                txtKodeOrder.Clear();
                txtNamaPelanggan.Clear();
                txtJenisLayanan.Clear();
                txtTotalBiaya.Clear();
                txtBerat.Clear();


            }
            catch
            {
                MessageBox.Show("data gagal ditambahkan");
            }
        }
            
           

        private void Form1_Load(object sender, EventArgs e)
        {
            tampildata();
            
        }

        public void tampildata()
        {
            MySqlConnection con = new MySqlConnection(koneksi);

            
            {

            } 

            try
            {
                con.Open();
                string query = "Select kode_order,nama_pelanggan,jenis_layanan,berat_kg,total_biaya,status_cucian from tb_order_laundry";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataAdapter ad = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                ad.Fill(dt);
                dataGridView1.DataSource = dt;
                


            }
            catch (Exception ex)
            {
                MessageBox.Show("data gagal ditampilkan");
                con.Close();
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtKodeOrder.Text = row.Cells["kode_order"].Value.ToString();
                txtNamaPelanggan.Text = row.Cells["nama_pelanggan"].Value.ToString();
                txtJenisLayanan.Text = row.Cells["jenis_layanan"].Value.ToString();
                txtBerat.Text = row.Cells["berat_kg"].Value.ToString();
                txtTotalBiaya.Text = row.Cells["total_biaya"].Value.ToString();
                cmbstatus.Text = row.Cells["status_cucian"].Value.ToString();

            }

            
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            try
            {
                con.Open();
                string query = "DELETE FROM tb_order_laundry where kode_order = @kode_order";
                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@kode_order", txtKodeOrder.Text);
                cmd.Parameters.AddWithValue("@nama_pelanggan", txtNamaPelanggan.Text);
                cmd.Parameters.AddWithValue("@jenis_layanan", txtJenisLayanan.Text);
                cmd.Parameters.AddWithValue("@berat_kg", txtBerat.Text);
                cmd.Parameters.AddWithValue("@total_biaya", txtTotalBiaya.Text);
                cmd.Parameters.AddWithValue("@status_cucian", cmbstatus.Text);
                cmd.ExecuteNonQuery();
                tampildata();

               
                
                txtKodeOrder.Clear();
                txtNamaPelanggan.Clear();
                txtJenisLayanan.Clear();
                txtTotalBiaya.Clear();
                txtBerat.Clear();
            }
            catch
            {
                MessageBox.Show("data gagal di hapus");
                con.Close();
            }
            
        }

        private void btnBersihkan_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            try
            {
                con.Open();
                string query = "DELETE FROM tb_order_laundry";
                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@kode_order", txtKodeOrder.Text);
                cmd.Parameters.AddWithValue("@nama_pelanggan", txtNamaPelanggan.Text);
                cmd.Parameters.AddWithValue("@jenis_layanan", txtJenisLayanan.Text);
                cmd.Parameters.AddWithValue("@berat_kg", txtBerat.Text);
                cmd.Parameters.AddWithValue("@total_biaya", txtTotalBiaya.Text);
                cmd.Parameters.AddWithValue("@status_cucian", cmbstatus.Text);
                cmd.ExecuteNonQuery();
                tampildata();

            }
            catch
            {
                MessageBox.Show("data gagal di hapus");
                con.Close();
            }
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(koneksi);
            con.Open();
            string query = "Select kode_order,nama_pelanggan,jenis_layanan,berat_kg,total_biaya,status_cucian from tb_order_laundry where nama_pelanggan LIKE @keyword or kode_order LIKE @keyword ORDER BY id_order DESC";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@keyword", "%" + txtCari.Text + "%" );
           
            DataTable dt = new DataTable();
            
            
        }

        private void cmbstatus_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
       
        private void lblTotalOrder_Click(object sender, EventArgs e)
        {
                MySqlConnection con = new MySqlConnection(koneksi);
                con.Open();
                string query = "SELECT COUNT(id_order) as total_order FROM tb_order_laundry;";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
            reader.Read();
            
        }
    }
    
}
