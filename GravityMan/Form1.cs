namespace GravityMan { 
    public partial class Game : Form
    {
        const int Floor = 543;
        const int Ceiling = 66;

        Player hero;
        List<Obstacle> obstacles = new List<Obstacle>();

        int obstacleSpeed = 10;
        int score = 0;
        int highScore = 0;
        bool gameOver = false;
        Random random = new Random();
        
        public Game()
        {
            InitializeComponent();

            hero = new Player(player, Floor, Ceiling);
            hero.DeathDone += GameOver;

            // Create obstacles from the picture boxes that have the "obstacle" tag
            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (x.Tag as string) == "obstacle")
                {
                    obstacles.Add(new Obstacle((PictureBox)x, random, obstacleSpeed));
                }
            }

            gameTimer.Tick -= GameTimerEvent;   // remove first, in case the designer already wired it
            gameTimer.Tick += GameTimerEvent;
            gameTimer.Interval = 5;            // ~50 updates per second

            this.KeyPreview = true;

            RestartGame();
        }

        private void GameTimerEvent(object? sender, EventArgs e)
        {
            lblScore.Text = "Score: " + score;
            lblHi.Text = "HI: " + highScore;
            lblGameOver.Hide();

            hero.Update();
            if (hero.IsDying) return;  // don't check for collisions while the death animation is playing

            foreach (Obstacle o in obstacles){
                o.Update();
                if (o.IsOffScreen)
                {
                    score++;
                    o.Respawn(NextSpawnX());
                    IncreaseDifficulty();
                }

                if (o.CollidesWith(hero))
                {
                    hero.Die();
                    return;
                }
            }
        }
        private void GameOver(object? sender, EventArgs e)
        {
            gameOver = true;
            gameTimer.Stop();
            lblGameOver.Show();

            if (score > highScore)
                highScore = score;

            lblScore.Text = "Score: " + score;
            lblHi.Text = "HI: " + highScore;
        }

        //Spawn beyond screen, so they appear to come from the right side
        //Two obstacles must never appear on top of each other
        private int NextSpawnX()
        {
            return Math.Max(this.ClientSize.Width, obstacles.Max(o => o.Left));
        }

        //Spawn obstacles faster as the score increases
        private void IncreaseDifficulty()
        {
            if (score % 5 == 0 && obstacleSpeed < 20)
            {
                obstacleSpeed += 1;

                if (gameTimer.Interval > 15)
                    gameTimer.Interval -= 1;

                foreach (Obstacle o in obstacles)
                {
                    o.Speed = obstacleSpeed;
                }
            }
        }

        private void KeyIsClicked(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && !gameOver) 
                hero.SwitchGravity();

            if (e.KeyCode == Keys.Enter && gameOver)
                RestartGame();
        }


        
        private void RestartGame()
        {
            hero.Reset(new Point(290, Floor));
            hero.Speed = 8;

            score = 0;
            obstacleSpeed = 10;
            gameTimer.Interval = 20;
            gameOver = false;
            this.Text = "Gravity Man";

            // Line the obstacles up one after another, off-screen to the right
            int x = this.ClientSize.Width;
            foreach (Obstacle o in obstacles)
            {
                o.Speed = obstacleSpeed;
                o.Respawn(x);
                x = o.Left;
            }

            gameTimer.Start();
        }
    }
}