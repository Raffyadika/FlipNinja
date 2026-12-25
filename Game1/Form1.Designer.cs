namespace Game1
{
    partial class FlipNinja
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
            this.ScoreText = new System.Windows.Forms.Label();
            this.groundBawah = new System.Windows.Forms.PictureBox();
            this.groundAtas = new System.Windows.Forms.PictureBox();
            this.player = new System.Windows.Forms.PictureBox();
            this.obstacle = new System.Windows.Forms.PictureBox();
            this.obstacle1 = new System.Windows.Forms.PictureBox();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.groundBawah)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groundAtas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.player)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.obstacle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.obstacle1)).BeginInit();
            this.SuspendLayout();
            // 
            // ScoreText
            // 
            this.ScoreText.AutoSize = true;
            this.ScoreText.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ScoreText.Location = new System.Drawing.Point(2, 9);
            this.ScoreText.Name = "ScoreText";
            this.ScoreText.Size = new System.Drawing.Size(106, 33);
            this.ScoreText.TabIndex = 2;
            this.ScoreText.Text = "Score: 0";
            this.ScoreText.Click += new System.EventHandler(this.label1_Click);
            // 
            // groundBawah
            // 
            this.groundBawah.Image = global::Game1.Properties.Resources.groundFN1;
            this.groundBawah.Location = new System.Drawing.Point(-1, 550);
            this.groundBawah.Name = "groundBawah";
            this.groundBawah.Size = new System.Drawing.Size(1058, 84);
            this.groundBawah.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.groundBawah.TabIndex = 3;
            this.groundBawah.TabStop = false;
            // 
            // groundAtas
            // 
            this.groundAtas.Image = global::Game1.Properties.Resources.ground1FN;
            this.groundAtas.Location = new System.Drawing.Point(-1, -8);
            this.groundAtas.Name = "groundAtas";
            this.groundAtas.Size = new System.Drawing.Size(1058, 58);
            this.groundAtas.TabIndex = 1;
            this.groundAtas.TabStop = false;
            // 
            // player
            // 
            this.player.Image = global::Game1.Properties.Resources.ninjaFN1;
            this.player.Location = new System.Drawing.Point(53, 270);
            this.player.Name = "player";
            this.player.Size = new System.Drawing.Size(73, 72);
            this.player.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.player.TabIndex = 4;
            this.player.TabStop = false;
            // 
            // obstacle
            // 
            this.obstacle.Image = global::Game1.Properties.Resources.obstacleFN1;
            this.obstacle.Location = new System.Drawing.Point(251, 224);
            this.obstacle.Name = "obstacle";
            this.obstacle.Size = new System.Drawing.Size(205, 376);
            this.obstacle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.obstacle.TabIndex = 5;
            this.obstacle.TabStop = false;
            this.obstacle.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // obstacle1
            // 
            this.obstacle1.Image = global::Game1.Properties.Resources.obstacleFN1;
            this.obstacle1.Location = new System.Drawing.Point(518, -18);
            this.obstacle1.Name = "obstacle1";
            this.obstacle1.Size = new System.Drawing.Size(230, 387);
            this.obstacle1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.obstacle1.TabIndex = 6;
            this.obstacle1.TabStop = false;
            this.obstacle1.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 20;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimerEvent);
            // 
            // FlipNinja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Tan;
            this.ClientSize = new System.Drawing.Size(810, 632);
            this.Controls.Add(this.ScoreText);
            this.Controls.Add(this.groundAtas);
            this.Controls.Add(this.obstacle1);
            this.Controls.Add(this.groundBawah);
            this.Controls.Add(this.obstacle);
            this.Controls.Add(this.player);
            this.Name = "FlipNinja";
            this.Text = "FlipNinja";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gamekeyisdown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.gamekeyisup);
            ((System.ComponentModel.ISupportInitialize)(this.groundBawah)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groundAtas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.player)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.obstacle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.obstacle1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox groundAtas;
        private System.Windows.Forms.Label ScoreText;
        private System.Windows.Forms.PictureBox groundBawah;
        private System.Windows.Forms.PictureBox player;
        private System.Windows.Forms.PictureBox obstacle;
        private System.Windows.Forms.PictureBox obstacle1;
        private System.Windows.Forms.Timer gameTimer;
    }
}

