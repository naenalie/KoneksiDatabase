using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data;
using MySql.Data.MySqlClient;

namespace KoneksiDatabase
{

	public partial class FrmMain : Form
	{
		private MySqlConnection koneksi;
		private MySqlDataAdapter adapter;
		private MySqlCommand perintah;
		private DataSet ds = new DataSet();
		private string alamat, query;

		public FrmMain()
		{
			alamat = "server=localhost; database=db_mahasiswa; username=root; password=;";
			koneksi = new MySqlConnection(alamat);

			InitializeComponent();
		}

        private void FrmMain_Load_1(object sender, EventArgs e)
        {
			
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {

        }

        private void FrmMain_Load(object sender, EventArgs e)
		{
			try
			{
				koneksi.Open();
				query = string.Format("select * from tbl_pengguna");
				perintah = new MySqlCommand(query, koneksi);
				adapter = new MySqlDataAdapter(perintah);
				perintah.ExecuteNonQuery();
				ds.Clear();
				adapter.Fill(ds);
				koneksi.Close();
				dataGridView1.DataSource = ds.Tables[0];
				dataGridView1.Columns[0].Width = 100;
				dataGridView1.Columns[0].HeaderText = "ID Pengguna";
				dataGridView1.Columns[1].Width = 150;
				dataGridView1.Columns[1].HeaderText = "Username";
				dataGridView1.Columns[2].Width = 120;
				dataGridView1.Columns[2].HeaderText = "Password";
				dataGridView1.Columns[3].Width = 120;
				dataGridView1.Columns[3].HeaderText = "Nama Pengguna";
				dataGridView1.Columns[4].Width = 120;
				dataGridView1.Columns[4].HeaderText = "Level";

				textBox1.Clear();
				textBox2.Clear();
				textBox3.Clear();
				textBox4.Clear();
				textBox1.Focus();
				btnCreate.Enabled = false;
				button4.Enabled = false;
				button5.Enabled = false;
				button3.Enabled = true;
				button2.Enabled = true;

			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}


		}
	}
}