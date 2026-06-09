/*
 * Created by SharpDevelop.
 * User: umali
 * Date: 03/06/2023
 * Time: 21:54
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ParangEverwing
{
	/// <summary>
	/// Description of SelectCharS.
	/// </summary>
	public partial class SelectCharS : Form
	{
		public SelectCharS()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void SelectCharSLoad(object sender, EventArgs e)
		{
	
		}
		
			int skin;
			void DefBorder()
		{
		pictureBox1.BorderStyle = BorderStyle.None;
		pictureBox2.BorderStyle = BorderStyle.None;
		pictureBox3.BorderStyle = BorderStyle.None;
		pictureBox4.BorderStyle = BorderStyle.None;
		pictureBox5.BorderStyle = BorderStyle.None;
		}
			
			void PictureBox1Click(object sender, EventArgs e)
			{
		         skin =1;
				
				button1.Enabled=true;
				
				 DefBorder();
				 pictureBox1.BorderStyle = BorderStyle.Fixed3D;
				
			}
			void PictureBox2Click(object sender, EventArgs e)
			{
	 skin =2;
				button1.Enabled=true;
				 DefBorder();
				 pictureBox2.BorderStyle = BorderStyle.Fixed3D;
			}
			void PictureBox3Click(object sender, EventArgs e)
			{
		      skin =3;
				button1.Enabled=true;
				 DefBorder();
				 pictureBox3.BorderStyle = BorderStyle.Fixed3D;
			}
			void PictureBox4Click(object sender, EventArgs e)
			{
		     skin =4;
				button1.Enabled=true;
				 DefBorder();
				 pictureBox4.BorderStyle = BorderStyle.Fixed3D;
			}
			void PictureBox5Click(object sender, EventArgs e)
			{
		       skin =5;
				button1.Enabled=true;
				 DefBorder();
				 pictureBox5.BorderStyle = BorderStyle.Fixed3D;
			}
			void Button2Click(object sender, EventArgs e)
			{
		          
			}
			void Button1Click(object sender, EventArgs e)
			{
				
					
					Plane plane = new Plane(skin);
					plane.Show();
					this.Hide();
				
			}
		void Label2Click(object sender, EventArgs e)
		{
		
		}
		void PictureBox6Click(object sender, EventArgs e)
		{
	          Home home = new Home();
				home.Show();
				this.Hide();
		}
	}
}
