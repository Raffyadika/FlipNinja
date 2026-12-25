using System;
using System.Drawing;
using System.Windows.Forms;

namespace Game1
{
    // Encapsulation
    public class Ninja : ObjekGame
    {
        private int gravity;
        private readonly int kecepatanJatuh, batasAtas, batasBawah;
        private readonly Image gambarBawah, gambarAtas;

        public Ninja(PictureBox kotak, int gravity, int batasAtas, int batasBawah) : base(kotak)
        {
            kecepatanJatuh = gravity;
            this.batasAtas = batasAtas;
            this.batasBawah = batasBawah;
            gambarBawah = kotak.Image;
            gambarAtas = (Image)kotak.Image.Clone();
            gambarAtas.RotateFlip(RotateFlipType.RotateNoneFlipY);
        }

        public void Reset()
        {
            gravity = kecepatanJatuh;
            kotak.Image = gambarBawah;
            kotak.Top = batasBawah - kotak.Height;
            BentukKotak();
        }

        public void BalikGravitasi()
        {
            gravity = -gravity;
            kotak.Image = gravity > 0 ? gambarBawah : gambarAtas;
            BentukKotak();
        }

        public override Rectangle AreaTabrak
        {
            get { return Rectangle.Inflate(kotak.Bounds, -12, -6); }
        }

        public override void Gerak(int kecepatan)
        {
            kotak.Top = Math.Max(batasAtas, Math.Min(batasBawah - kotak.Height, kotak.Top + gravity));
        }

        private void BentukKotak()
        {
            using (Bitmap gambar = new Bitmap(kotak.Image, kotak.Size))
            {
                var bentuk = new System.Drawing.Drawing2D.GraphicsPath();

                for (int y = 0; y < gambar.Height; y++)
                    for (int x = 0; x < gambar.Width; x++)
                        if (gambar.GetPixel(x, y).A > 128)   // hanya piksel yang tidak transparan
                            bentuk.AddRectangle(new Rectangle(x, y, 1, 1));

                kotak.Region = new Region(bentuk);
            }
        }
    }
}
