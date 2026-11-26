using System;
using System.Collections.Generic;
using System.Text;

namespace GravityMan
{
    internal abstract class GameObject
    {
        protected readonly PictureBox _box;
        protected GameObject(PictureBox box)
        {
            _box = box;
        }

        //Full area of the picture box
        public Rectangle Bounds => _box.Bounds;

        //Each subclass decides how much of its pic counts for collisions
        public abstract Rectangle Hitbox { get; }

        //Called every tick to update the object
        public abstract void Update();

        //Works for any two game objects, because each has a Hitbox property
        public bool CollidesWith(GameObject other)
        {
            return this.Hitbox.IntersectsWith(other.Hitbox);
        }
    }
}
