/*
 * Created by SharpDevelop.
 * User: umali
 * Date: 30/05/2023
 * Time: 23:16
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ParangEverwing
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.PictureBox player;
		private System.Windows.Forms.Timer timer1;
		private System.Windows.Forms.PictureBox alien;
		private System.Windows.Forms.PictureBox ship;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.PictureBox pictureBox2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.PictureBox pictureBox3;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.PictureBox Bjet;
		private System.Windows.Forms.CheckBox checkBox2;
		private System.Windows.Forms.CheckBox checkBox1;
		private System.Windows.Forms.PictureBox pictureBox6;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.PictureBox thor;
		private System.Windows.Forms.PictureBox blue;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.PictureBox pictureBox4;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.player = new System.Windows.Forms.PictureBox();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.alien = new System.Windows.Forms.PictureBox();
			this.ship = new System.Windows.Forms.PictureBox();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.pictureBox2 = new System.Windows.Forms.PictureBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.pictureBox3 = new System.Windows.Forms.PictureBox();
			this.panel1 = new System.Windows.Forms.Panel();
			this.pictureBox4 = new System.Windows.Forms.PictureBox();
			this.label6 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.checkBox2 = new System.Windows.Forms.CheckBox();
			this.checkBox1 = new System.Windows.Forms.CheckBox();
			this.label7 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.Bjet = new System.Windows.Forms.PictureBox();
			this.pictureBox6 = new System.Windows.Forms.PictureBox();
			this.thor = new System.Windows.Forms.PictureBox();
			this.blue = new System.Windows.Forms.PictureBox();
			this.label10 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.player)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.alien)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.ship)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.Bjet)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.thor)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.blue)).BeginInit();
			this.SuspendLayout();
			// 
			// player
			// 
			this.player.Image = ((System.Drawing.Image)(resources.GetObject("player.Image")));
			this.player.Location = new System.Drawing.Point(432, 739);
			this.player.Name = "player";
			this.player.Size = new System.Drawing.Size(138, 94);
			this.player.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.player.TabIndex = 0;
			this.player.TabStop = false;
			this.player.Click += new System.EventHandler(this.PlayerClick);
			// 
			// timer1
			// 
			this.timer1.Tick += new System.EventHandler(this.Timer1Tick);
			// 
			// alien
			// 
			this.alien.Image = global::ParangEverwing.Resource1.alien_gif;
			this.alien.Location = new System.Drawing.Point(135, 142);
			this.alien.Name = "alien";
			this.alien.Size = new System.Drawing.Size(131, 116);
			this.alien.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.alien.TabIndex = 1;
			this.alien.TabStop = false;
			this.alien.Tag = "enemy";
			// 
			// ship
			// 
			this.ship.Image = global::ParangEverwing.Resource1.ship_gif;
			this.ship.Location = new System.Drawing.Point(705, 171);
			this.ship.Name = "ship";
			this.ship.Size = new System.Drawing.Size(111, 49);
			this.ship.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.ship.TabIndex = 2;
			this.ship.TabStop = false;
			this.ship.Tag = "enemy";
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(26, 49);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(928, 423);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 3;
			this.pictureBox1.TabStop = false;
			this.pictureBox1.Tag = "stars";
			// 
			// pictureBox2
			// 
			this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
			this.pictureBox2.Location = new System.Drawing.Point(26, 501);
			this.pictureBox2.Name = "pictureBox2";
			this.pictureBox2.Size = new System.Drawing.Size(928, 423);
			this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox2.TabIndex = 4;
			this.pictureBox2.TabStop = false;
			this.pictureBox2.Tag = "stars";
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Segoe Fluent Icons", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Aqua;
			this.label1.Location = new System.Drawing.Point(12, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(198, 40);
			this.label1.TabIndex = 5;
			this.label1.Text = "Score : 0";
			// 
			// label4
			// 
			this.label4.Font = new System.Drawing.Font("Impact", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(228, 617);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(557, 60);
			this.label4.TabIndex = 6;
			this.label4.Text = "Press Enter to Play";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Impact", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.Red;
			this.label2.Location = new System.Drawing.Point(345, 449);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(298, 70);
			this.label2.TabIndex = 7;
			this.label2.Text = "Game-Over";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label2.Visible = false;
			// 
			// label5
			// 
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.Font = new System.Drawing.Font("Impact", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(184, 25);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(632, 90);
			this.label5.TabIndex = 8;
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label5.Click += new System.EventHandler(this.Label5Click);
			// 
			// pictureBox3
			// 
			this.pictureBox3.Image = global::ParangEverwing.Resource1.Pause;
			this.pictureBox3.Location = new System.Drawing.Point(918, 12);
			this.pictureBox3.Name = "pictureBox3";
			this.pictureBox3.Size = new System.Drawing.Size(52, 51);
			this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox3.TabIndex = 9;
			this.pictureBox3.TabStop = false;
			this.pictureBox3.Click += new System.EventHandler(this.PictureBox3Click);
			this.pictureBox3.DoubleClick += new System.EventHandler(this.PictureBox3DoubleClick);
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
			this.panel1.Controls.Add(this.pictureBox4);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.label9);
			this.panel1.Controls.Add(this.label8);
			this.panel1.Controls.Add(this.checkBox2);
			this.panel1.Controls.Add(this.checkBox1);
			this.panel1.Controls.Add(this.label7);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Location = new System.Drawing.Point(0, 296);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(982, 393);
			this.panel1.TabIndex = 21;
			this.panel1.Visible = false;
			this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel1Paint);
			// 
			// pictureBox4
			// 
			this.pictureBox4.BackColor = System.Drawing.Color.Transparent;
			this.pictureBox4.Image = global::ParangEverwing.Resource1.BackButton;
			this.pictureBox4.Location = new System.Drawing.Point(937, 25);
			this.pictureBox4.Name = "pictureBox4";
			this.pictureBox4.Size = new System.Drawing.Size(33, 34);
			this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox4.TabIndex = 26;
			this.pictureBox4.TabStop = false;
			this.pictureBox4.Click += new System.EventHandler(this.PictureBox4Click);
			// 
			// label6
			// 
			this.label6.BackColor = System.Drawing.Color.White;
			this.label6.Location = new System.Drawing.Point(0, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(985, 10);
			this.label6.TabIndex = 19;
			// 
			// label9
			// 
			this.label9.BackColor = System.Drawing.Color.White;
			this.label9.Location = new System.Drawing.Point(0, 381);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(985, 10);
			this.label9.TabIndex = 18;
			// 
			// label8
			// 
			this.label8.Font = new System.Drawing.Font("Microsoft YaHei UI", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label8.ForeColor = System.Drawing.Color.White;
			this.label8.Location = new System.Drawing.Point(329, 25);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(468, 106);
			this.label8.TabIndex = 17;
			this.label8.Text = "PAUSE";
			// 
			// checkBox2
			// 
			this.checkBox2.Checked = true;
			this.checkBox2.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox2.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.checkBox2.ForeColor = System.Drawing.Color.White;
			this.checkBox2.Location = new System.Drawing.Point(392, 133);
			this.checkBox2.Name = "checkBox2";
			this.checkBox2.Size = new System.Drawing.Size(366, 82);
			this.checkBox2.TabIndex = 10;
			this.checkBox2.Text = "Sound";
			this.checkBox2.UseVisualStyleBackColor = true;
			this.checkBox2.CheckedChanged += new System.EventHandler(this.CheckBox2CheckedChanged);
			// 
			// checkBox1
			// 
			this.checkBox1.Checked = true;
			this.checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox1.Location = new System.Drawing.Point(12, 18);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new System.Drawing.Size(104, 24);
			this.checkBox1.TabIndex = 9;
			this.checkBox1.Text = "Music";
			this.checkBox1.UseVisualStyleBackColor = true;
			// 
			// label7
			// 
			this.label7.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label7.ForeColor = System.Drawing.Color.White;
			this.label7.Location = new System.Drawing.Point(389, 285);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(193, 80);
			this.label7.TabIndex = 2;
			this.label7.Text = "Exit";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label7.Click += new System.EventHandler(this.Label7Click);
			// 
			// label3
			// 
			this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(315, 205);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(337, 80);
			this.label3.TabIndex = 0;
			this.label3.Text = "Resume";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label3.Click += new System.EventHandler(this.Label3Click);
			// 
			// Bjet
			// 
			this.Bjet.Image = global::ParangEverwing.Resource1.blackjet;
			this.Bjet.Location = new System.Drawing.Point(442, 133);
			this.Bjet.Name = "Bjet";
			this.Bjet.Size = new System.Drawing.Size(140, 125);
			this.Bjet.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.Bjet.TabIndex = 22;
			this.Bjet.TabStop = false;
			this.Bjet.Tag = "enemy";
			// 
			// pictureBox6
			// 
			this.pictureBox6.BackColor = System.Drawing.Color.Transparent;
			this.pictureBox6.Image = global::ParangEverwing.Resource1.Back_removebg_preview;
			this.pictureBox6.Location = new System.Drawing.Point(12, 52);
			this.pictureBox6.Name = "pictureBox6";
			this.pictureBox6.Size = new System.Drawing.Size(35, 38);
			this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox6.TabIndex = 26;
			this.pictureBox6.TabStop = false;
			this.pictureBox6.Click += new System.EventHandler(this.PictureBox6Click);
			// 
			// thor
			// 
			this.thor.Image = global::ParangEverwing.Resource1.SPACE_4;
			this.thor.Location = new System.Drawing.Point(607, 25);
			this.thor.Name = "thor";
			this.thor.Size = new System.Drawing.Size(109, 99);
			this.thor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.thor.TabIndex = 27;
			this.thor.TabStop = false;
			this.thor.Tag = "enemy";
			this.thor.Click += new System.EventHandler(this.PictureBox4Click);
			// 
			// blue
			// 
			this.blue.Image = global::ParangEverwing.Resource1.SPACE_5;
			this.blue.Location = new System.Drawing.Point(295, 34);
			this.blue.Name = "blue";
			this.blue.Size = new System.Drawing.Size(109, 99);
			this.blue.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.blue.TabIndex = 28;
			this.blue.TabStop = false;
			this.blue.Tag = "enemy";
			// 
			// label10
			// 
			this.label10.BackColor = System.Drawing.Color.White;
			this.label10.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label10.ForeColor = System.Drawing.Color.Black;
			this.label10.Location = new System.Drawing.Point(55, 731);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(202, 102);
			this.label10.TabIndex = 29;
			this.label10.Text = "Press Space to Fire";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Black;
			this.ClientSize = new System.Drawing.Size(982, 953);
			this.Controls.Add(this.label10);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.blue);
			this.Controls.Add(this.thor);
			this.Controls.Add(this.pictureBox6);
			this.Controls.Add(this.Bjet);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.pictureBox3);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.ship);
			this.Controls.Add(this.alien);
			this.Controls.Add(this.player);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.pictureBox2);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "ParangEverwing";
			this.Load += new System.EventHandler(this.MainFormLoad);
			this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainFormKeyDown);
			this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.MainFormKeyPress);
			this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.MainFormKeyUp);
			((System.ComponentModel.ISupportInitialize)(this.player)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.alien)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.ship)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
			this.panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.Bjet)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.thor)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.blue)).EndInit();
			this.ResumeLayout(false);

		}
	}
}
