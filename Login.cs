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
    public partial class Login : Form
    {
        string con = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\UserInfo.mdf;Integrated Security=True";
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string parola = textBox2.Text;
            string storedHash = null;
            using (var conn = new SqlConnection(con))
            using (var cmd = new SqlCommand("SELECT Password FROM Users WHERE Username = @u", conn))
            {
                cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = username;
                conn.Open();
                storedHash = cmd.ExecuteScalar() as string;
            }

            // Same message whether the user doesn't exist or the password is wrong,
            // so the login form can't be used to discover valid usernames.
            if (storedHash != null && PasswordHasher.Verify(parola, storedHash))
            {
                GoMainScreen(username);
                textBox1.Text = "";
                textBox2.Text = "";
            }
            else
            {
                MessageBox.Show("Username sau parola gresita!");
            }
            textBox2.Text = "";
        }
        private void GoMainScreen(string username)
        {
            MainScreen form = new MainScreen();
            form.username = username;
            int userid = 0;
            int hscore = 0;
            using(var conn = new SqlConnection(con))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id FROM Users WHERE Username = @u", conn);
                cmd.Parameters.AddWithValue("@u", username);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                    userid = reader.GetInt32(0);
                reader.Close();
                cmd.Dispose();
                cmd = new SqlCommand("SELECT TOP 1 Score FROM Scores WHERE UserId = @uid ORDER BY Score DESC", conn);
                cmd.Parameters.AddWithValue("@uid", userid);
                var result = cmd.ExecuteScalar();
                if(result != null)
                {
                    hscore = Convert.ToInt32(result);
                }
                cmd.Dispose();
            }
            form.highscore = hscore;
            form.userId = userid;
            this.Hide();
            form.FormClosed += (s, args) => this.Show();
            form.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox3.Text.Trim();
            string parola = textBox4.Text;
            string confirmparola = textBox5.Text;
            if(parola != confirmparola)
            {
                MessageBox.Show("Parolele nu coincid!");
                textBox4.Text = "";
                textBox5.Text = "";
                return;
            }
            if (username == "" || parola == "")
            {
                MessageBox.Show("Completati toate campurile!");
                return;
            }
            if (username.Length > 50)
            {
                MessageBox.Show("Username-ul poate avea maxim 50 de caractere!");
                return;
            }
            using (var conn = new SqlConnection(con))
            {
                conn.Open();

                //Verificare daca deja exista acelasi username
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @u", conn);
                cmd.Parameters.AddWithValue("@u", username);
                int c = (int)cmd.ExecuteScalar();
                if(c > 0)
                {
                    MessageBox.Show("username deja exista!");
                    textBox3.Text = "";
                    return;
                }

                //adaugare user (parola se salveaza doar ca hash, niciodata in clar)
                cmd.Dispose();
                cmd = new SqlCommand("INSERT INTO Users (Username, Password) VALUES (@u, @p)", conn);
                cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@p", SqlDbType.NVarChar, 256).Value = PasswordHasher.Hash(parola);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                MessageBox.Show("Inregistrare Reusita!");
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
