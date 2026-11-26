using System;
using System.Collections.Generic;
using System.Security.Cryptography.Xml;
using System.Text;

namespace GravityMan
{
    internal class Obstacle : GameObject
    {
        private readonly Random _random;

        public int Speed { get; set; }
        public int Left => _box.Left;

        //box has left the screen thru the right side
        public bool IsOffScreen => _box.Right < 0;
        // Smaller box for fair collisions because the image has empty margins
        public override Rectangle Hitbox{
            get
            {
                //percentage of size instead of fixed no. for different size obstacles 
                int dx = _box.Width / 6;
                int dy = _box.Height / 16;
                return Rectangle.Inflate(_box.Bounds, -dx, -dy);
            }
        }
        public Obstacle(PictureBox box, Random random, int speed) : base(box)
        {
            _random = random;
            Speed = speed;
        }

        //Called every tick
        public override void Update()
        {
            _box.Left -= Speed;
        }

        // Place the obstacle a random distance to the right of startX
        public void Respawn(int startX, int minGap = 350, int maxGap = 800)
        {
            _box.Left = startX + _random.Next(minGap, maxGap);
        }
    }
}
