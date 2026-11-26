using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace GravityMan
{
    internal class Player : GameObject
    {
        private const int FlipFrames = 12;
        //Death GIF is 2.3 seconds and last frame is blank
        private const int DeathDurationMs = 1900;

        private readonly int _floor;
        private readonly int _ceiling;
        private readonly Image[] _flipUp = new Image[FlipFrames];
        private readonly Image[] _flipDown = new Image[FlipFrames];
        private readonly Image _runFloor;
        private readonly Image _runCeiling;

        private int _velocity;
        private bool _onSurface = true;
        private bool _goingUp;
        private int _startTop;

        private bool _dying;
        private bool _deathDone;
        private Image? _deathImage;
        private Stopwatch? _deathClock;

        // How fast he moves between platforms (form class can raise this for difficulty)
        public int Speed { get; set; } = 8;
        public bool OnSurface => _onSurface;
        public bool IsDying => _dying;
        public event EventHandler? DeathDone;


        // Smaller box for fair collisions because the image has empty margins
        public override Rectangle Hitbox => Rectangle.Inflate(_box.Bounds, -30, -15);



        public Player(PictureBox box, int floor, int ceiling) : base(box)
        {
            _floor = floor;
            _ceiling = ceiling;

            _runFloor = Properties.Resources.gravityman_run1;
            _runCeiling = Properties.Resources.gravityman_ceiling_run1;

            for (int i = 0; i < FlipFrames; i++)
            {
                _flipUp[i] = (Image)Properties.Resources.ResourceManager.GetObject("gravityman_flipup" + (i + 1))!;
                _flipDown[i] = (Image)Properties.Resources.ResourceManager.GetObject("gravityman_flipdown" + (i + 1))!;
            }
        }

        // Put him back on the floor, ready to run
        public void Reset(Point start)
        {
            _deathClock?.Stop();
            _deathClock = null;

            _box.Location = start;
            _box.Image = _runFloor;

            _deathImage = null;

            _velocity = 0;
            _onSurface = true;
            _goingUp = false;
            _startTop = start.Y;

            _dying = false;
            _deathDone = false;
        }

        // Called when the player presses Space
        public void SwitchGravity()
        {
            if (_onSurface)
            {
                bool floorSide = _box.Top >= (_floor + _ceiling) / 2;

                // Floor -> up, ceiling -> down
                _velocity = floorSide ? -Speed : Speed;

                //Start new flip animation
                _startTop = _box.Top;
            }
            else
            {
                // Reverse direction mid-air
                _velocity = -_velocity;
            }

            _goingUp = _velocity < 0;
            _onSurface = false;
        }

        //Start death animation on the current platform
        public void Die()
        {
            if (_dying) return;
            _dying = true;
            _velocity = 0;
            
            bool floorSide = _box.Top >= (_floor + _ceiling) / 2;
            _box.Top = floorSide ? _floor : _ceiling; // snap to the platform

            // Get the death GIF for the current platform
            _deathImage = floorSide ? Properties.Resources.gravityman_death : Properties.Resources.gravityman_ceiling_death;
            _box.Image = _deathImage;

            _deathClock = Stopwatch.StartNew();
        }

        // Called every timer tick
        public override void Update()
        {
            if (_dying)
            {
                UpdateDeath();
                return;
            }

            _box.Top += _velocity;
            if (_onSurface) return;

            if (_box.Top >= _floor)
                Land(_floor, _runFloor);
            else if (_box.Top <= _ceiling)
                Land(_ceiling, _runCeiling);
            else
                ShowFlipFrame();
        }

        //GIFs don't loop, so we need to know when the death animation is done
        private void UpdateDeath()
        {
            if (_deathDone || _deathClock == null) return;

            if (_deathClock.ElapsedMilliseconds >= DeathDurationMs)
            {
                _deathDone = true;
                _deathClock.Stop();     // remove GIF before it loops back to the first frame

                _box.Image = null;
                _deathImage = null;

                DeathDone?.Invoke(this, EventArgs.Empty);
            }
        }

        private void ShowFlipFrame()
        {
            double progress = Math.Abs(_box.Top - _startTop) / (double)(_floor - _ceiling);
            int frame = Math.Min(FlipFrames - 1, (int)(progress * (FlipFrames - 1) + 0.5));

            if (!_onSurface)
            {
                _box.Image = _goingUp ? _flipUp[frame] : _flipDown[frame];
            }
        }

        private void Land(int y, Image img)
        {
            _box.Top = y;
            _velocity = 0;
            _box.Image = img;
            _onSurface = true;
        }
    }
}
