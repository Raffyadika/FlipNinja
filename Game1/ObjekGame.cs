using System;
using System.Drawing;
using System.Windows.Forms;

namespace Game1
{
    // Abstraction
    public abstract class ObjekGame
    {
        // Encapsulation
        protected PictureBox kotak;

        protected ObjekGame(PictureBox kotak)
        {
            this.kotak = kotak;
        }

        public virtual Rectangle AreaTabrak
        {
            get { return kotak.Bounds; }
        }

        public abstract void Gerak(int kecepatan);

        public bool Menabrak(ObjekGame lain)
        {
            return AreaTabrak.IntersectsWith(lain.AreaTabrak);
        }
    }
}
