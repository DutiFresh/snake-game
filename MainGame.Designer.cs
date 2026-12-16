namespace Atestat
{
    partial class MainGame
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gamePanel = new System.Windows.Forms.Panel();
            this.GameTimer = new System.Windows.Forms.Timer(this.components);
            this.scorelbl = new System.Windows.Forms.Label();
            this.hscorelbl = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // gamePanel
            // 
            this.gamePanel.BackColor = System.Drawing.Color.DarkGreen;
            this.gamePanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.gamePanel.Location = new System.Drawing.Point(20, 20);
            this.gamePanel.Name = "gamePanel";
            this.gamePanel.Size = new System.Drawing.Size(600, 600);
            this.gamePanel.TabIndex = 0;
            this.gamePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.UpdatePanelGraphics);
            // 
            // GameTimer
            // 
            this.GameTimer.Tick += new System.EventHandler(this.TimerTick);
            // 
            // scorelbl
            // 
            this.scorelbl.AutoSize = true;
            this.scorelbl.BackColor = System.Drawing.Color.Lime;
            this.scorelbl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.scorelbl.Location = new System.Drawing.Point(17, 631);
            this.scorelbl.Name = "scorelbl";
            this.scorelbl.Size = new System.Drawing.Size(45, 17);
            this.scorelbl.TabIndex = 0;
            this.scorelbl.Text = "Score:";
            // 
            // hscorelbl
            // 
            this.hscorelbl.AutoSize = true;
            this.hscorelbl.BackColor = System.Drawing.Color.Turquoise;
            this.hscorelbl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.hscorelbl.Location = new System.Drawing.Point(532, 631);
            this.hscorelbl.Name = "hscorelbl";
            this.hscorelbl.Size = new System.Drawing.Size(79, 17);
            this.hscorelbl.TabIndex = 1;
            this.hscorelbl.Text = "High Score:";
            // 
            // MainGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(641, 657);
            this.Controls.Add(this.hscorelbl);
            this.Controls.Add(this.scorelbl);
            this.Controls.Add(this.gamePanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.Name = "MainGame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SNAKE";
            this.Shown += new System.EventHandler(this.MainGame_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainGame_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel gamePanel;
        private System.Windows.Forms.Timer GameTimer;
        private System.Windows.Forms.Label scorelbl;
        private System.Windows.Forms.Label hscorelbl;
    }
}