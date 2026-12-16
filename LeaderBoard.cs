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

namespace Atestat
{
    public partial class LeaderBoard : Form
    {
        string con = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\UserInfo.mdf;Integrated Security=True";
        public LeaderBoard()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LeaderBoard_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'userInfoDataSet.Scores' table. You can move, or remove it, as needed.
            this.scoresTableAdapter.Fill(this.userInfoDataSet.Scores);
            LoadLeaderBoard(@"SELECT u.Username, s.Score, s.DateTime FROM Scores s
                    INNER JOIN Users u ON s.UserId = u.Id");
        }
        private void LoadLeaderBoard(string query)
        {
            DataTable lbData = new DataTable();
            using(var conn = new SqlConnection(con))
            {
                conn.Open();
                using(var adapter = new SqlDataAdapter(@query, conn))
                {
                    adapter.Fill(lbData);
                }
            }
            dataGridView1.DataSource = lbData;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadLeaderBoard(@"SELECT u.Username, s.Score, s.DateTime FROM Scores s
                    INNER JOIN Users u ON s.UserId = u.Id ORDER BY s.Score DESC");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadLeaderBoard(@"SELECT u.Username, s.Score, s.DateTime FROM Scores s
                    INNER JOIN Users u ON s.UserId = u.Id ORDER BY s.DateTime");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string username = textBox2.Text.Trim();
            DataTable lbData = new DataTable();
            using (var conn = new SqlConnection(con))
            {
                conn.Open();
                using (var adapter = new SqlDataAdapter(@"SELECT u.Username, s.Score, s.DateTime FROM Scores s
                    INNER JOIN Users u ON s.UserId = u.Id
                    WHERE u.username = @u ORDER BY s.Score DESC", conn))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@u", username);
                    adapter.Fill(lbData);
                }
            }
            dataGridView1.DataSource = lbData;
        }
    }
}
