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
using System.Media;

namespace Atestat
{
    public partial class MainGame : Form
    {
        List<Position> snake = new List<Position>();
        Position food = new Position();
        int maxwidth;
        int maxheight;
        int score = 0;
        Random rand = new Random();
        int cellSize = 40;
        string dir;
        string nextdir = null;
        bool isgameover = false;

        public string username;
        public int highscore = 0;
        public int userId;

        //BG
        Bitmap background;

        //SOUND
        SoundPlayer eatSound = new SoundPlayer(Properties.Resources.video_game_jump_soundeffect);
        SoundPlayer crashSound = new SoundPlayer(Properties.Resources.ouch_116112);

        public MainGame()
        {
            InitializeComponent();
            maxwidth = gamePanel.Width / cellSize;
            maxheight = gamePanel.Height / cellSize;
            background = Properties.Resources.greenbg;
            FillBg();
            this.DoubleBuffered = true;
            typeof(Panel).InvokeMember("DoubleBuffered",
            System.Reflection.BindingFlags.SetProperty |
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic,
            null, gamePanel, new object[] { true });
            this.KeyPreview = true;
            StartGame();
        }
        private void FillBg() //incarca textura backgroundului pe panel
        {
            var backgroundTexture = new Bitmap(gamePanel.Width, gamePanel.Height);
            using(Graphics g = Graphics.FromImage(backgroundTexture))
            {
                g.DrawImage(background, new Rectangle(0, 0, backgroundTexture.Width, backgroundTexture.Height));
            }
            gamePanel.BackgroundImage = backgroundTexture;
        }
        private void StartGame()
        {
            dir = null;
            isgameover = false;
            nextdir = null;
            score = 0;
            scorelbl.Text = "Score: " + score.ToString();
            hscorelbl.Text = "High Score: " + highscore.ToString();
            GameTimer.Interval = 110;
            snake.Clear();
            snake.Add(new Position(5, 5));
            snake.Add(new Position(4, 5));
            GenerateFood();
            GameTimer.Start();
            this.Focus();
        }

        private void TimerTick(object sender, EventArgs e)
        {
            MoveSnake();
            gamePanel.Invalidate();
        }

        private void GameOver() //resetam jocul si deschidem forma de game over
        {
            GameTimer.Stop();
            isgameover = true;
            crashSound.Play();
            snake.RemoveAt(0);
            gamePanel.Invalidate();
            if (score > highscore)
            {
                highscore = score;
                MessageBox.Show("New Highscore!");
            }
            FailForm f = new FailForm();
            DialogResult r = f.ShowDialog();
            if (r == DialogResult.Yes)
                StartGame();
            else if (r == DialogResult.Retry)
            {
                AddToLeaderboard();
                StartGame();
            }
            else
                this.Close();
        }
        string con = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\UserInfo.mdf;Integrated Security=True";

        private void AddToLeaderboard()
        {
            using (var conn = new SqlConnection(con))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Scores (UserId, Score, DateTime) VALUES (@uid, @s, @dt)", conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@s", score);
                cmd.Parameters.AddWithValue("@dt", DateTime.Now);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
        }

        private void MoveSnake()
        {
            switch (nextdir)
            {
                case "right":
                    dir = "right"; break;
                case "left":
                    dir = "left"; break;
                case "up":
                    dir = "up"; break;
                case "down":
                    dir = "down"; break;
                default:
                    break;
            }
            nextdir = null;
            for(int i = snake.Count-1; i >= 0; i--)
            {
                if(i == 0)
                {
                    switch(dir)
                    {
                        case "down":
                            snake[i].Y++; break;
                        case "left":
                            snake[i].X--; break;
                        case "up":
                            snake[i].Y--; break;
                        case "right":
                            snake[i].X++; break;
                    }
                    if (snake[0].X < 0 || snake[0].X >= maxwidth || snake[0].Y < 0 || snake[0].Y >= maxheight)
                    {
                        GameOver();
                    }
                    for(int j = 1; j < snake.Count; j++)
                    {
                        if (snake[j].X == snake[0].X && snake[j].Y == snake[0].Y)
                        {
                            GameOver();
                        }
                    }
                    if(snake[i].X == food.X && snake[i].Y == food.Y)
                    {
                        EatFood();
                    }
                }
                else if(dir != null)
                {
                    snake[i].X = snake[i - 1].X;
                    snake[i].Y = snake[i - 1].Y;
                }
            }
        }

        private void GenerateFood()
        {
            if(snake.Count >= maxheight*maxwidth)
            {
                GameOver();
                return;
            }
            bool validPosition = false;
            Position newFood = new Position();
            while (!validPosition)
            {
                newFood= new Position(rand.Next(1, maxwidth), rand.Next(1, maxheight));
                validPosition = true;
                foreach (var s in snake)
                {
                    if (s.X == newFood.X && s.Y == newFood.Y)
                    {
                        validPosition = false;
                        break;
                    }
                }
            }
            food = newFood;
        }
        private void EatFood()
        {
            score++;
            scorelbl.Text = "Score: " + score.ToString();
            Position body = new Position(snake[snake.Count - 1].X, snake[snake.Count - 1].Y);
            snake.Add(body);
            eatSound.Play();
            GenerateFood();
        }

        private void UpdatePanelGraphics(object sender, PaintEventArgs e) //desenarea graficelor(sarpele si mancarea)
        {
            Graphics g = e.Graphics;
            for(int i = 0; i < snake.Count; i++)
            {
                if(i == 0)
                {
                    if(isgameover)
                    {
                        if(dir == "right")
                            g.DrawImage(Properties.Resources.head_rightouch, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                        else if(dir == "left")
                            g.DrawImage(Properties.Resources.head_leftouch, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                        else if(dir == "up")
                            g.DrawImage(Properties.Resources.head_upouch, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                        else
                            g.DrawImage(Properties.Resources.head_downouch, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                    }
                    else
                    {
                        if (dir == "down")
                            g.DrawImage(Properties.Resources.head_down, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                        else if (dir == "left")
                            g.DrawImage(Properties.Resources.head_left, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                        else if (dir == "up")
                            g.DrawImage(Properties.Resources.head_up, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                        else
                            g.DrawImage(Properties.Resources.head_right, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                    }
                    
                }
                else if(i == snake.Count-1)
                {
                    Position p = snake[i - 1];
                    if(p.X == snake[i].X)
                    {
                        if(p.Y > snake[i].Y)
                            g.DrawImage(Properties.Resources.tail_up, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                        else
                            g.DrawImage(Properties.Resources.tail_down, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                    }
                    else
                    {
                        if(p.X > snake[i].X)
                            g.DrawImage(Properties.Resources.tail_left, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                        else
                            g.DrawImage(Properties.Resources.tail_right, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                    }
                }
                else
                {
                    Position prev = snake[i - 1], curr = snake[i], next = snake[i + 1];
                    if(prev.X == next.X)
                        g.DrawImage(Properties.Resources.body_vertical, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                    else if(prev.Y == next.Y)
                        g.DrawImage(Properties.Resources.body_horizontal, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                    else
                    {
                        if((prev.X < curr.X && next.Y < curr.Y) || (next.X < curr.X && prev.Y < curr.Y))
    {
                            g.DrawImage(Properties.Resources.body_topleft, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                        }
                        else if ((prev.X > curr.X && next.Y < curr.Y) || (next.X > curr.X && prev.Y < curr.Y))
                        {
                            g.DrawImage(Properties.Resources.body_topright, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                        }
                        else if ((prev.X < curr.X && next.Y > curr.Y) || (next.X < curr.X && prev.Y > curr.Y))
                        {
                            g.DrawImage(Properties.Resources.body_bottomleft, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                        }
                        else if ((prev.X > curr.X && next.Y > curr.Y) || (next.X > curr.X && prev.Y > curr.Y))
                        {
                            g.DrawImage(Properties.Resources.body_bottomright, snake[i].X * cellSize, snake[i].Y * cellSize, cellSize, cellSize);
                        }
                    }
                }
            }
            g.DrawImage(Properties.Resources.apple, food.X * cellSize, food.Y * cellSize, cellSize, cellSize);
        }

        private void MainGame_KeyDown(object sender, KeyEventArgs e) //Input pentru miscare
        {
            if ((e.KeyCode == Keys.Right || e.KeyCode == Keys.D) && dir != "left")
            {
                nextdir = "right";
            }
            if ((e.KeyCode == Keys.Left || e.KeyCode == Keys.A) && dir != "right")
            {
                nextdir = "left";
            }
            if ((e.KeyCode == Keys.Up || e.KeyCode == Keys.W) && dir != "down")
            {
                nextdir = "up";
            }
            if ((e.KeyCode == Keys.Down || e.KeyCode == Keys.S) && dir != "up")
            {
                nextdir = "down";
            }
        }

        private void MainGame_Shown(object sender, EventArgs e)
        {
            hscorelbl.Text = "High Score: " + highscore.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
