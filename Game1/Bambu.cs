using System;
using System.Drawing;
using System.Windows.Forms;

namespace Game1
{
    public class Bambu : ObjekGame
    {
        private static readonly Random acak = new Random();
        private readonly bool diAtas;
        private readonly int batasAtas, batasBawah;

        public Bambu(PictureBox kotak, bool diAtas, int batasAtas, int batasBawah) : base(kotak)
        {
            this.diAtas = diAtas;
            this.batasAtas = batasAtas;
            this.batasBawah = batasBawah;
        }

        public int Kiri { get { return kotak.Left; } }
        public bool SudahKeluar { get { return kotak.Right < 0; } }

        public void Reset(int kiri)
        {
            int tinggi = acak.Next(220, 301);
            kotak.Size = new Size(tinggi * 497 / 1626, tinggi);
            kotak.Left = kiri;
            kotak.Top = diAtas ? batasAtas : batasBawah - tinggi;
        }

        public override Rectangle AreaTabrak
        {
            get { return Rectangle.Inflate(kotak.Bounds, -kotak.Width / 5, -8); }
        }

        public override void Gerak(int kecepatan)
        {
            kotak.Left -= kecepatan;
        }
    }
}
