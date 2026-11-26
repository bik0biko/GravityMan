namespace GravityMan
{
    partial class Game
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Game));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            player = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            lblScore = new Label();
            lblHi = new Label();
            gameTimer = new System.Windows.Forms.Timer(components);
            lblGameOver = new Label();
            pictureBox6 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox11 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox7 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)player).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.platform;
            pictureBox1.Location = new Point(-35, 656);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1366, 76);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.platform;
            pictureBox2.Location = new Point(-35, -2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(1366, 76);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // player
            // 
            player.BackColor = Color.Transparent;
            player.Image = Properties.Resources.gravityman_ceiling_run1;
            player.Location = new Point(310, 322);
            player.Name = "player";
            player.Size = new Size(135, 135);
            player.SizeMode = PictureBoxSizeMode.StretchImage;
            player.TabIndex = 2;
            player.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.Image = Properties.Resources.obstacle_floor;
            pictureBox4.Location = new Point(280, 481);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(134, 184);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            pictureBox4.Tag = "obstacle";
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = Properties.Resources.obstacle_ceiling;
            pictureBox3.Location = new Point(1197, 51);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(134, 184);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            pictureBox3.Tag = "obstacle";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.Transparent;
            lblScore.Font = new Font("OCR A Extended", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScore.ForeColor = SystemColors.ButtonHighlight;
            lblScore.Location = new Point(12, 90);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(175, 35);
            lblScore.TabIndex = 5;
            lblScore.Text = "Score: 0";
            // 
            // lblHi
            // 
            lblHi.AutoSize = true;
            lblHi.BackColor = Color.Transparent;
            lblHi.Font = new Font("OCR A Extended", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHi.ForeColor = SystemColors.ButtonHighlight;
            lblHi.Location = new Point(12, 141);
            lblHi.Name = "lblHi";
            lblHi.Size = new Size(115, 35);
            lblHi.TabIndex = 6;
            lblHi.Text = "HI: 0";
            // 
            // lblGameOver
            // 
            lblGameOver.AutoSize = true;
            lblGameOver.BackColor = Color.Transparent;
            lblGameOver.Font = new Font("OCR A Extended", 25F, FontStyle.Bold);
            lblGameOver.ForeColor = SystemColors.ControlLightLight;
            lblGameOver.Location = new Point(118, 322);
            lblGameOver.Name = "lblGameOver";
            lblGameOver.Size = new Size(1045, 52);
            lblGameOver.TabIndex = 7;
            lblGameOver.Text = "Game Over - Press 'Enter' to play";
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.Transparent;
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(779, 359);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(204, 306);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 9;
            pictureBox6.TabStop = false;
            pictureBox6.Tag = "obstacle";
            // 
            // pictureBox8
            // 
            pictureBox8.BackColor = Color.Transparent;
            pictureBox8.Image = Properties.Resources.obstacle_floor;
            pictureBox8.Location = new Point(455, 481);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(134, 184);
            pictureBox8.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox8.TabIndex = 11;
            pictureBox8.TabStop = false;
            pictureBox8.Tag = "obstacle";
            // 
            // pictureBox9
            // 
            pictureBox9.BackColor = Color.Transparent;
            pictureBox9.Image = Properties.Resources.obstacle_floor;
            pictureBox9.Location = new Point(1029, 481);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(134, 184);
            pictureBox9.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox9.TabIndex = 12;
            pictureBox9.TabStop = false;
            pictureBox9.Tag = "obstacle";
            // 
            // pictureBox11
            // 
            pictureBox11.BackColor = Color.Transparent;
            pictureBox11.Image = (Image)resources.GetObject("pictureBox11.Image");
            pictureBox11.Location = new Point(12, 63);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(207, 338);
            pictureBox11.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox11.TabIndex = 14;
            pictureBox11.TabStop = false;
            pictureBox11.Tag = "obstacle";
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.Transparent;
            pictureBox5.Image = Properties.Resources.obstacle_ceiling;
            pictureBox5.Location = new Point(969, 51);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(140, 184);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 15;
            pictureBox5.TabStop = false;
            pictureBox5.Tag = "obstacle";
            // 
            // pictureBox7
            // 
            pictureBox7.BackColor = Color.Transparent;
            pictureBox7.Image = Properties.Resources.obstacle_ceiling;
            pictureBox7.Location = new Point(382, 51);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(134, 184);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 16;
            pictureBox7.TabStop = false;
            pictureBox7.Tag = "obstacle";
            // 
            // Game
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.backdrop;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1287, 720);
            Controls.Add(lblGameOver);
            Controls.Add(lblHi);
            Controls.Add(lblScore);
            Controls.Add(pictureBox7);
            Controls.Add(pictureBox9);
            Controls.Add(pictureBox8);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox1);
            Controls.Add(player);
            Controls.Add(pictureBox11);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox2);
            DoubleBuffered = true;
            KeyPreview = true;
            Name = "Game";
            Text = "Gravity Man";
            Load += GameTimerEvent;
            KeyDown += KeyIsClicked;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)player).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox player;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private Label lblScore;
        private Label lblHi;
        private System.Windows.Forms.Timer gameTimer;
        private Label lblGameOver;
        private PictureBox pictureBox6;
        private PictureBox pictureBox8;
        private PictureBox pictureBox9;
        private PictureBox pictureBox11;
        private PictureBox pictureBox5;
        private PictureBox pictureBox7;
    }
}
