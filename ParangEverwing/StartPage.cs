/*
 * Created by SharpDevelop.
 * User: umali
 * Date: 03/06/2023
 * Time: 05:31
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ParangEverwing
{
	/// <summary>
	/// Description of StartPage.
	/// </summary>
	public partial class StartPage : Form
	{
		public StartPage()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void StartPageLoad(object sender, EventArgs e)
		{
	
		}
		void Button1Click(object sender, EventArgs e)
		{
			Home home = new Home();
			home.Show(); 
			this.Hide();
		}
	}
}
