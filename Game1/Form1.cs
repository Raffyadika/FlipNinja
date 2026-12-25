using System;
using System.Drawing;
using System.Windows.Forms;

namespace Game1
{
    public partial class FlipNinja : Form
    {
        int obstacleSpeed = 7;
        int gravity = 12;
        int score = 0;
        bool sudahMulai = false;
        bool gameOver = false;
        bool spaceDitahan = false;

        Ninja ninja;
        Bambu[] daftarBambu;

        public FlipNinja()
        {
            InitializeComponent();

            DoubleBuffered = true;
            SiapkanTampilan();

            ninja = new Ninja(player, gravity, groundAtas.Bottom, groundBawah.Top);
            daftarBambu = new Bambu[]
            {
                new Bambu(obstacle, false, groundAtas.Bottom, groundBawah.Top),
                new Bambu(obstacle1, true, groundAtas.Bottom, groundBawah.Top)
            };

            resetGame();
        }

        private void SiapkanTampilan()
        {
            groundAtas.SizeMode = PictureBoxSizeMode.StretchImage;

            // Buang pinggiran kosong pada gambar bambu supaya tabrakannya pas
            Bitmap asli = new Bitmap(obstacle.Image);
            Bitmap potongan = asli.Clone(new Rectangle(47, 56, 497, 1626), asli.PixelFormat);
            obstacle.Image = potongan;
            obstacle1.Image = potongan;

            player.Size = new Size(64, 64);
            player.BackColor = Color.Transparent;
            obstacle.BackColor = Color.Transparent;
            obstacle1.BackColor = Color.Transparent;
            ScoreText.BackColor = Color.Moccasin;
            ScoreText.BringToFront();
        }

        private void resetGame()
        {
            score = 0;
            obstacleSpeed = 7;
            sudahMulai = false;
            gameOver = false;

            ninja.Reset();
            daftarBambu[0].Reset(550);
            daftarBambu[1].Reset(1020);

            ScoreText.Text = "Tekan SPACE untuk mulai";
        }

        private void endGame()
        {
            gameTimer.Stop();
            gameOver = true;
            player.BringToFront();
            ScoreText.Text = "Score: " + score + "  Game over!!! Tekan R";
        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            ninja.Gerak(obstacleSpeed);

            foreach (ObjekGame bambu in daftarBambu)
            {
                bambu.Gerak(obstacleSpeed);   // polimorfisme
            }

            for (int i = 0; i < daftarBambu.Length; i++)
            {
                // Bambu yang sudah keluar layar dipakai lagi di belakang bambu satunya
                if (daftarBambu[i].SudahKeluar)
                {
                    daftarBambu[i].Reset(daftarBambu[1 - i].Kiri + 470);
                    score++;

                    // Tiap 1 poin makin cepat, maksimal 50
                    if (score % 1 == 0 && obstacleSpeed < 50) obstacleSpeed++;
                }
            }

            ScoreText.Text = "Score: " + score;

            foreach (ObjekGame bambu in daftarBambu)
            {
                if (ninja.Menabrak(bambu)) endGame();
            }
        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.R && gameOver) resetGame();

            if (e.KeyCode != Keys.Space || spaceDitahan || gameOver) return;
            spaceDitahan = true;

            if (!sudahMulai)
            {
                sudahMulai = true;
                gameTimer.Start();
            }

            ninja.BalikGravitasi();
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) spaceDitahan = false;
        }

        // Masih dipanggil oleh Form1.Designer.cs, jangan dihapus
        private void label1_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void pictureBox3_Click(object sender, EventArgs e) { }
    }
}
