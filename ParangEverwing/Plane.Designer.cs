/*
 * Created by SharpDevelop.
 * User: umali
 * Date: 01/06/2023
 * Time: 14:21
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ParangEverwing
{
	partial class Plane
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.PictureBox alien;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.PictureBox ship;
		private System.Windows.Forms.PictureBox player;
		private System.Windows.Forms.PictureBox pictureBox2;
		private System.Windows.Forms.PictureBox pictureBox3;
		private System.Windows.Forms.Timer timer1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.PictureBox jet;
		private System.Windows.Forms.CheckBox checkBox2;
		private System.Windows.Forms.PictureBox pictureBox6;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.PictureBox four;
		private System.Windows.Forms.PictureBox five;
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
			this.alien = new System.Windows.Forms.PictureBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.ship = new System.Windows.Forms.PictureBox();
			this.player = new System.Windows.Forms.PictureBox();
			this.pictureBox2 = new System.Windows.Forms.PictureBox();
			this.pictureBox3 = new System.Windows.Forms.PictureBox();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.label1 = new System.Windows.Forms.Label();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.panel1 = new System.Windows.Forms.Panel();
			this.pictureBox4 = new System.Windows.Forms.PictureBox();
			this.label9 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.checkBox2 = new System.Windows.Forms.CheckBox();
			this.label7 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.jet = new System.Windows.Forms.PictureBox();
			this.pictureBox6 = new System.Windows.Forms.PictureBox();
			this.four = new System.Windows.Forms.PictureBox();
			this.five = new System.Windows.Forms.PictureBox();
			this.label10 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.alien)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.ship)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.player)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.jet)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.four)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.five)).BeginInit();
			this.SuspendLayout();
			// 
			// alien
			// 
			this.alien.Image = global::ParangEverwing.Resource1.WB__E;
			this.alien.Location = new System.Drawing.Point(830, 154);
			this.alien.Name = "alien";
			this.alien.Size = new System.Drawing.Size(140, 123);
			this.alien.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.alien.TabIndex = 10;
			this.alien.TabStop = false;
			this.alien.Tag = "enemy";
			this.alien.Click += new System.EventHandler(this.AlienClick);
			// 
			// label4
			// 
			this.label4.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(219, 806);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(557, 60);
			this.label4.TabIndex = 15;
			this.label4.Text = "Press Enter to Play";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.Font = new System.Drawing.Font("Impact", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(189, 344);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(600, 98);
			this.label5.TabIndex = 17;
			this.label5.Text = "Parang Everwing";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label5.Click += new System.EventHandler(this.Label5Click);
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Impact", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.Red;
			this.label2.Location = new System.Drawing.Point(346, 439);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(298, 70);
			this.label2.TabIndex = 16;
			this.label2.Text = "Game-Over";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label2.Visible = false;
			// 
			// ship
			// 
			this.ship.Image = global::ParangEverwing.Resource1.R_E;
			this.ship.Location = new System.Drawing.Point(106, 150);
			this.ship.Name = "ship";
			this.ship.Size = new System.Drawing.Size(129, 134);
			this.ship.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.ship.TabIndex = 12;
			this.ship.TabStop = false;
			this.ship.Tag = "enemy";
			this.ship.Click += new System.EventHandler(this.ShipClick);
			// 
			// player
			// 
			this.player.Image = global::ParangEverwing.Resource1._removal_ai__tmp_64794b5df0fdb;
			this.player.Location = new System.Drawing.Point(434, 709);
			this.player.Name = "player";
			this.player.Size = new System.Drawing.Size(138, 94);
			this.player.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.player.TabIndex = 11;
			this.player.TabStop = false;
			// 
			// pictureBox2
			// 
			this.pictureBox2.Image = global::ParangEverwing.Resource1.Clouds_V2;
			this.pictureBox2.Location = new System.Drawing.Point(27, 32);
			this.pictureBox2.Name = "pictureBox2";
			this.pictureBox2.Size = new System.Drawing.Size(928, 423);
			this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox2.TabIndex = 13;
			this.pictureBox2.TabStop = false;
			this.pictureBox2.Tag = "stars";
			this.pictureBox2.Click += new System.EventHandler(this.PictureBox2Click);
			// 
			// pictureBox3
			// 
			this.pictureBox3.Image = global::ParangEverwing.Resource1.Clouds_V2;
			this.pictureBox3.Location = new System.Drawing.Point(27, 491);
			this.pictureBox3.Name = "pictureBox3";
			this.pictureBox3.Size = new System.Drawing.Size(928, 423);
			this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox3.TabIndex = 14;
			this.pictureBox3.TabStop = false;
			this.pictureBox3.Tag = "stars";
			// 
			// timer1
			// 
			this.timer1.Tick += new System.EventHandler(this.Timer1Tick);
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Segoe Fluent Icons", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.Location = new System.Drawing.Point(12, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(188, 46);
			this.label1.TabIndex = 18;
			this.label1.Text = "Score : 0";
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = global::ParangEverwing.Resource1.Pause;
			this.pictureBox1.Location = new System.Drawing.Point(918, 12);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(52, 51);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 19;
			this.pictureBox1.TabStop = false;
			this.pictureBox1.Click += new System.EventHandler(this.PictureBox1Click);
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.Silver;
			this.panel1.Controls.Add(this.pictureBox4);
			this.panel1.Controls.Add(this.label9);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.label8);
			this.panel1.Controls.Add(this.checkBox2);
			this.panel1.Controls.Add(this.label7);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Location = new System.Drawing.Point(0, 279);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(982, 393);
			this.panel1.TabIndex = 20;
			this.panel1.Visible = false;
			this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel1Paint);
			// 
			// pictureBox4
			// 
			this.pictureBox4.BackColor = System.Drawing.Color.Transparent;
			this.pictureBox4.Image = global::ParangEverwing.Resource1.BackButton;
			this.pictureBox4.Location = new System.Drawing.Point(922, 35);
			this.pictureBox4.Name = "pictureBox4";
			this.pictureBox4.Size = new System.Drawing.Size(33, 34);
			this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox4.TabIndex = 26;
			this.pictureBox4.TabStop = false;
			this.pictureBox4.Click += new System.EventHandler(this.PictureBox4Click);
			// 
			// label9
			// 
			this.label9.BackColor = System.Drawing.Color.White;
			this.label9.Location = new System.Drawing.Point(0, 1);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(985, 10);
			this.label9.TabIndex = 15;
			// 
			// label6
			// 
			this.label6.BackColor = System.Drawing.Color.White;
			this.label6.Location = new System.Drawing.Point(0, 383);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(985, 10);
			this.label6.TabIndex = 14;
			// 
			// label8
			// 
			this.label8.Font = new System.Drawing.Font("Microsoft YaHei UI", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label8.ForeColor = System.Drawing.Color.White;
			this.label8.Location = new System.Drawing.Point(346, 26);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(477, 106);
			this.label8.TabIndex = 13;
			this.label8.Text = "PAUSE";
			this.label8.Click += new System.EventHandler(this.Label8Click);
			// 
			// checkBox2
			// 
			this.checkBox2.Checked = true;
			this.checkBox2.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox2.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.checkBox2.ForeColor = System.Drawing.Color.White;
			this.checkBox2.Location = new System.Drawing.Point(399, 117);
			this.checkBox2.Name = "checkBox2";
			this.checkBox2.Size = new System.Drawing.Size(401, 89);
			this.checkBox2.TabIndex = 12;
			this.checkBox2.Text = "Sound";
			this.checkBox2.UseVisualStyleBackColor = true;
			this.checkBox2.CheckedChanged += new System.EventHandler(this.CheckBox2CheckedChanged);
			// 
			// label7
			// 
			this.label7.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label7.ForeColor = System.Drawing.Color.White;
			this.label7.Location = new System.Drawing.Point(444, 274);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(424, 80);
			this.label7.TabIndex = 2;
			this.label7.Text = "Exit";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label7.Click += new System.EventHandler(this.Label7Click);
			// 
			// label3
			// 
			this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(399, 194);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(390, 80);
			this.label3.TabIndex = 0;
			this.label3.Text = "Resume";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label3.Click += new System.EventHandler(this.Label3Click);
			// 
			// jet
			// 
			this.jet.Image = global::ParangEverwing.Resource1.Blue_E;
			this.jet.Location = new System.Drawing.Point(288, 164);
			this.jet.Name = "jet";
			this.jet.Size = new System.Drawing.Size(121, 113);
			this.jet.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.jet.TabIndex = 21;
			this.jet.TabStop = false;
			this.jet.Tag = "enemy";
			this.jet.Click += new System.EventHandler(this.JetClick);
			// 
			// pictureBox6
			// 
			this.pictureBox6.BackColor = System.Drawing.Color.Transparent;
			this.pictureBox6.Image = global::ParangEverwing.Resource1.BackButton;
			this.pictureBox6.Location = new System.Drawing.Point(12, 58);
			this.pictureBox6.Name = "pictureBox6";
			this.pictureBox6.Size = new System.Drawing.Size(33, 34);
			this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox6.TabIndex = 25;
			this.pictureBox6.TabStop = false;
			this.pictureBox6.Click += new System.EventHandler(this.PictureBox6Click);
			// 
			// four
			// 
			this.four.Image = global::ParangEverwing.Resource1.Plane_4;
			this.four.Location = new System.Drawing.Point(268, 58);
			this.four.Name = "four";
			this.four.Size = new System.Drawing.Size(126, 115);
			this.four.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.four.TabIndex = 26;
			this.four.TabStop = false;
			this.four.Tag = "enemy";
			// 
			// five
			// 
			this.five.Image = global::ParangEverwing.Resource1.Plane_5;
			this.five.Location = new System.Drawing.Point(595, 58);
			this.five.Name = "five";
			this.five.Size = new System.Drawing.Size(126, 115);
			this.five.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.five.TabIndex = 27;
			this.five.TabStop = false;
			this.five.Tag = "enemy";
			// 
			// label10
			// 
			this.label10.BackColor = System.Drawing.Color.Black;
			this.label10.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label10.ForeColor = System.Drawing.Color.White;
			this.label10.Location = new System.Drawing.Point(84, 719);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(202, 102);
			this.label10.TabIndex = 28;
			this.label10.Text = "Press Space to Fire";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// Plane
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.ClientSize = new System.Drawing.Size(982, 953);
			this.Controls.Add(this.label10);
			this.Controls.Add(this.five);
			this.Controls.Add(this.four);
			this.Controls.Add(this.pictureBox6);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.jet);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.alien);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.ship);
			this.Controls.Add(this.player);
			this.Controls.Add(this.pictureBox2);
			this.Controls.Add(this.pictureBox3);
			this.ForeColor = System.Drawing.Color.Coral;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "Plane";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Plane";
			this.Load += new System.EventHandler(this.PlaneLoad);
			this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PlaneKeyDown);
			this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.PlaneKeyPress);
			this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.PlaneKeyUp);
			((System.ComponentModel.ISupportInitialize)(this.alien)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.ship)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.player)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.jet)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.four)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.five)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
