/*
 * Created by SharpDevelop.
 * User: umali
 * Date: 30/05/2023
 * Time: 23:16
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
using System.IO;
using System.Diagnostics;


namespace ParangEverwing
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		
		private int skin;
		
		public MainForm(int selectedSkin)
		{
			InitializeComponent();
			
			skin = selectedSkin;ChangeSkin();
			
            alien.BackColor = Color.Transparent;
            ship.BackColor = Color.Transparent;
            label2.Hide();

            KeyPreview = true;


        }
		
		
		public int Skin
    {
        get { return skin; }
    }
		
		private void ChangeSkin()
		{
			switch(skin)
			{
				case 1:
					
					player.Image=Resource1.Spaceship_1;
					break;
				case 2:
					
					player.Image=Resource1.Spaceship_2;
					break;
				case 3:
					
					player.Image=Resource1.player_img;
					break;
				case 4:
					
					player.Image=Resource1.Spaceship_3;
					break;
				case 5:
					
					player.Image=Resource1.Spaceship_4;
					break;
					
			}
		}
		
		



        private void Form1_Load(object sender, EventArgs e)
        {

        }




        bool right, left, space;
        int score;


        
        
        
        
        
        private void PlayExplode()
		{ 
			
			byte[] soundData = Resource1.Small_Bomb_Explosion_Sound_Effect_MP3_160K_;
    using (MemoryStream stream = new MemoryStream(soundData))
    {
        System.Media.SoundPlayer player = new System.Media.SoundPlayer(stream);
        player.Play();
    }
				
	
		}
			
			
			private void PlayBang()
		{ 
			
				byte[] soundData = Resource1.bang;
    using (MemoryStream stream = new MemoryStream(soundData))
    {
        System.Media.SoundPlayer player = new System.Media.SoundPlayer(stream);
        player.Play();
    }
				
	
		}
		
        
        
        
        
        
        void Bullet_Movement()
        {
            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && x.Tag == "bullet")
                {
                    x.Top -= 20;
                    if (x.Top < 100)
                    {
                        this.Controls.Remove(x);
                    }
                }
                else if (x is PictureBox && x.Tag == "explosion")
        {
            int movementThreshold = 100; // Adjust this value as needed
            x.Top -= 20;
            if (x.Top < movementThreshold)
            {
                this.Controls.Remove(x);
            }
               
            }
        }
        }
        

        void Star_Movement()
        {
            foreach (Control j in this.Controls)
            {
                if (j is PictureBox && j.Tag == "stars")
                {
                    j.Top += 20;
                    if (j.Top > 800)
                    {
                        j.Top = 0;
                    }
                }
            }
        }

        void Game_Result()
        {
            foreach (Control j in this.Controls)
            {
                foreach (Control i in this.Controls)
                {
                    if (j is PictureBox && j.Tag == "bullet")
                    {
                        if (i is PictureBox && i.Tag == "enemy")
                        {

                            if (j.Bounds.IntersectsWith(i.Bounds))
                            {

                               
                                i.Top = -100; 
                                ((PictureBox)j).Image =Resource1.explosion;
                                j.Tag = "explosion";
                                if(SE==true)
                                {
                                PlayExplode();
                                }
                                score++;
                                label1.Text = "Score : " + score; 
                   
                            }

                        }
                    }

                }
            }
            if (player.Bounds.IntersectsWith(ship.Bounds) || player.Bounds.IntersectsWith(alien.Bounds)||player.Bounds.IntersectsWith(Bjet.Bounds)||
               player.Bounds.IntersectsWith(blue.Bounds) || player.Bounds.IntersectsWith(thor.Bounds))
            {
                score = 0;
                label4.Text = "Press Enter to Play Again";
                timer1.Stop();
                label5.Visible = true;
                label5.Text=label1.Text;
                label4.Visible = true;
                label4.BringToFront();
                label2.Show();
                label2.BringToFront(); ResetEnemyPositions();
            }

        }


        void Restart()
        {
            score = 0;
         //   player.Location = new Point(317, 705);
            alien.Location = new Point(163, 8);
            ship.Location = new Point(630, 4); label1.Text = "Scoresrr : 0";
            Bjet.Location=new Point(330, 4);
            blue.Location=new Point(295, 34);
            thor.Location=new Point(607, 25);
        }

        void Add_Bullet()
        {
            PictureBox bullet = new PictureBox();
            bullet.SizeMode = PictureBoxSizeMode.AutoSize;
            bullet.Image = new Bitmap(Resource1.bullet_img, new Size(26, 42));
            bullet.BackColor = System.Drawing.Color.Transparent;
            bullet.Tag = "bullet";
            bullet.Left = player.Left + 40;
            bullet.Top = player.Top - 60;
            this.Controls.Add(bullet);
            bullet.BringToFront();

        }

        void Enemy_Movement()
        {
            Random rnd = new Random();
            int x, y,z,a,b;
            if (alien.Top >= 1000)
            {
                x = rnd.Next(0, 600);
                alien.Location = new Point(x, 0);
            }
            if (ship.Top >= 1000)
            {
                y = rnd.Next(0, 600);
                ship.Location = new Point(y, 0);
            }
            if (Bjet.Top >= 1000)
            {
                z = rnd.Next(0, 600);
                Bjet.Location = new Point(z, 0);
            }
             if (blue.Top >= 1000)
            {
                a = rnd.Next(0, 600);
                blue.Location = new Point(a, 0);
            }
            if (thor.Top >= 1000)
            {
                b = rnd.Next(0, 600);
                thor.Location = new Point(b, 0);
            }
            
            else
            {
                alien.Top += 30;
                ship.Top += 20;
                Bjet.Top +=30;
                blue.Top +=20;
                thor.Top +=30;
            }
        }





        void Arrow_Key_Movement()
        {
            if (right == true)
            {
                if (player.Left < 950)
                {

                    player.Left += 40;
                }
            }

            if (left == true)
            {
                if (player.Left > 20)
                {

                    player.Left -= 40;
                }
            }

        }
      
        void PlayerClick(object sender, EventArgs e)
        {

        }
        void ResetEnemyPositions()
        {
            Random rnd = new Random();
            int x, y,z,a,b;
            x = rnd.Next(0, 600);
            alien.Location = new Point(x, 0);
            y = rnd.Next(0, 600);
            ship.Location = new Point(y, 0);
            z = rnd.Next(0, 600);
            Bjet.Location = new Point(z, 0);
            a = rnd.Next(0, 600);
            blue.Location = new Point(a, 0);
            b = rnd.Next(0, 600);
            thor.Location = new Point(b, 0);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }
		void MainFormKeyDown(object sender, KeyEventArgs e)
		{
	              if (e.KeyCode == Keys.Right)
            {
                right = true;
            }
            if (e.KeyCode == Keys.Left)
            {
                left = true;
            }
            if (e.KeyCode == Keys.Space)
            {
                space = true;
                Add_Bullet();
                
                if(SE==true)
                {
                PlayBang();
                }
            }
		}
		void MainFormKeyPress(object sender, KeyPressEventArgs e)
		{
	           if (e.KeyChar == (char)Keys.Enter && timer1.Enabled == false)
            {
	           	label10.Visible=false;
                score = 0;
                label5.Visible = false;
                label4.Visible = false;
                label2.Visible = false;
                Restart();
                timer1.Enabled = true;
            }
		}
		void MainFormKeyUp(object sender, KeyEventArgs e)
		{
	           if (e.KeyCode == Keys.Right)
            {
                right = false;
            }
            if (e.KeyCode == Keys.Left)
            {
                left = false;
            }
            if (e.KeyCode == Keys.Space)
            {
                space = false;
            }
		}
		void Timer1Tick(object sender, EventArgs e)
		{
	          Arrow_Key_Movement();
            Enemy_Movement();
            Bullet_Movement();
            Star_Movement();
            Game_Result();
		}
		void MainFormLoad(object sender, EventArgs e)
		{
	
		}
		void PictureBox3Click(object sender, EventArgs e)
		{
			if(!timer1.Enabled)
			{
				label3.Visible=false;
			pictureBox1.Visible=false;
			timer1.Stop();
			panel1.Visible=true;
			panel1.BringToFront();
			}
			
			else if(timer1.Enabled)
			{
				label3.Visible=true;
			pictureBox1.Visible=false;
			timer1.Stop();
			panel1.Visible=true;
			panel1.BringToFront();
			}
		}
		void Label3Click(object sender, EventArgs e)
		{
			pictureBox3.Visible=true;
			timer1.Start();
			panel1.Visible=false;
		}
		void Label6Click(object sender, EventArgs e)
		{
	      Home h= new Home();
			h.Show();
			this.Hide();
		}
		void Label7Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
		void PictureBox3DoubleClick(object sender, EventArgs e)
		{
			 
		}
		bool SE=true;
		
		void CheckBox2CheckedChanged(object sender, EventArgs e)
		{
			if(checkBox2.Checked)
			{
				SE=true;
			}
			else if (!checkBox2.Checked)
			{
				SE=false;
			}
		
		}
		void Button1Click(object sender, EventArgs e)
		{
			SelectChar sky=new SelectChar();
			sky.Show();
			this.Hide();
			
		}
		void Label8Click(object sender, EventArgs e)
		{
	         
		}
		void PictureBox6Click(object sender, EventArgs e)
		{
	           SelectChar sky=new SelectChar();
			sky.Show();
			this.Hide();
		}
		void Panel1Paint(object sender, PaintEventArgs e)
		{
	
		}
		void Label5Click(object sender, EventArgs e)
		{
	
		}
		void CheckBox3CheckedChanged(object sender, EventArgs e)
		{
	
		}
		void PictureBox4Click(object sender, EventArgs e)
		{
			panel1.Visible=false;
		}
    }
}

