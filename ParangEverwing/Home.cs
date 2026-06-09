/*
 * Created by SharpDevelop.
 * User: umali
 * Date: 02/06/2023
 * Time: 03:25
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;


namespace ParangEverwing
{
	/// <summary>
	/// Description of Home.
	/// </summary>
	public partial class Home : Form
	{
		public Home()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void PictureBox2Click(object sender, EventArgs e)
		{
			SelectChar s =new SelectChar();
			s.Show();
			this.Hide();
		}
		void PictureBox1Click(object sender, EventArgs e)
		{
			SelectCharS s = new SelectCharS();
			s.Show();
			this.Hide();
		}
		void Button1Click(object sender, EventArgs e)
		{
			label1.Visible=true;
			panel1.Visible=true;
			panel1.BringToFront();
		}
		void PictureBox1DoubleClick(object sender, EventArgs e)
		{
			
		}
		void PictureBox2DoubleClick(object sender, EventArgs e)
		{
	
		}
		void HomeLoad(object sender, EventArgs e)
		{
	
		}
		void Button2Click(object sender, EventArgs e)
		{
			
			StartPage s=new StartPage();
			s.Show();
			this.Hide();
			
		}
		void Panel1Paint(object sender, PaintEventArgs e)
		{
	
		}
		void Label3Click(object sender, EventArgs e)
		{
	
		}
		void PictureBox3Click(object sender, EventArgs e)
		{
		this.BackColor=Color.Black;
		label2.ForeColor=Color.White;
			pictureBox3.Visible=false;
			pictureBox4.Visible=true;
		}
		void PictureBox4Click(object sender, EventArgs e)
		{
			label2.ForeColor=Color.Black;
			this.BackColor=Color.White;
	             pictureBox4.Visible=false;
			pictureBox3.Visible=true;
		}
		void Button3Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
		void PictureBox5Click(object sender, EventArgs e)
		{
			panel1.SendToBack();
		}
		void Label2Click(object sender, EventArgs e)
		{
	
		}
	}
}
