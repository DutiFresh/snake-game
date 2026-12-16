using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atestat
{
    public partial class MainScreen : Form
    {
        public string username;
        public int highscore;
        public int userId;
        public MainScreen()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainGame game = new MainGame();
            game.username = username;
            if(game.highscore < highscore)
                game.highscore = highscore;
            game.userId = userId;
            game.Show();
            this.Hide();
            game.FormClosed += (s, args) => this.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LeaderBoard form = new LeaderBoard();
            form.Show();
            this.Hide();
            form.FormClosed += (s, args) => this.Show();
        }

        private void MainScreen_Shown(object sender, EventArgs e)
        {
            label2.Text = "User " + username;
        }

    }
}
