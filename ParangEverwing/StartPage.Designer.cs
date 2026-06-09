/*
 * Created by SharpDevelop.
 * User: umali
 * Date: 03/06/2023
 * Time: 05:31
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ParangEverwing
{
	partial class StartPage
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button button2;
		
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
			this.label1 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(287, 124);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(246, 39);
			this.label1.TabIndex = 0;
			this.label1.Text = "Parang Everwing";
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(367, 276);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(92, 40);
			this.button1.TabIndex = 1;
			this.button1.Text = "Playzzz";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(367, 341);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(92, 40);
			this.button2.TabIndex = 2;
			this.button2.Text = "Exit";
			this.button2.UseVisualStyleBackColor = true;
			// 
			// StartPage
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(804, 469);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.label1);
			this.Name = "StartPage";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "StartPage";
			this.Load += new System.EventHandler(this.StartPageLoad);
			this.ResumeLayout(false);

		}
	}
}
