using System;

namespace PowerCache_WinForm {
	partial class frmMain {
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing) {
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
			this.btnFetchCrmData = new System.Windows.Forms.Button();
			this.btnFetchSqlData = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// btnFetchCrmData
			// 
			this.btnFetchCrmData.Location = new System.Drawing.Point(149, 51);
			this.btnFetchCrmData.Name = "btnFetchCrmData";
			this.btnFetchCrmData.Size = new System.Drawing.Size(104, 37);
			this.btnFetchCrmData.TabIndex = 0;
			this.btnFetchCrmData.Text = "Fetch CRM Data";
			this.btnFetchCrmData.UseVisualStyleBackColor = true;
			this.btnFetchCrmData.Click += new System.EventHandler(this.btnFetchCrmData_Click);
			// 
			// button1
			// 
			this.btnFetchSqlData.Location = new System.Drawing.Point(149, 103);
			this.btnFetchSqlData.Name = "btnFetchSqlData";
			this.btnFetchSqlData.Size = new System.Drawing.Size(104, 37);
			this.btnFetchSqlData.TabIndex = 1;
			this.btnFetchSqlData.Text = "Fetch SQL Data";
			this.btnFetchSqlData.UseVisualStyleBackColor = true;
			this.btnFetchSqlData.Click += new System.EventHandler(this.btnFetchSQLData_Click);
			// 
			// frmMain
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(485, 251);
			this.Controls.Add(this.btnFetchSqlData);
			this.Controls.Add(this.btnFetchCrmData);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;
			this.Name = "frmMain";
			this.Text = "PowerCache Tester";
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button btnFetchCrmData;
		private System.Windows.Forms.Button btnFetchSqlData;
	}
}

