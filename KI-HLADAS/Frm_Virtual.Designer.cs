namespace KI_HLADAS
{
	partial class Frm_Virtual
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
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
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.BTN_WHEELBASE_OK = new KI_HLADAS.ToggleButton();
			this.BTN_HOME_POSITION = new KI_HLADAS.ToggleButton();
			this.SuspendLayout();
			// 
			// BTN_WHEELBASE_OK
			// 
			this.BTN_WHEELBASE_OK.BackColor = System.Drawing.Color.LightGray;
			this.BTN_WHEELBASE_OK.BorderColor = System.Drawing.Color.Black;
			this.BTN_WHEELBASE_OK.BorderSize = ((uint)(1u));
			this.BTN_WHEELBASE_OK.FlatAppearance.BorderColor = System.Drawing.Color.Black;
			this.BTN_WHEELBASE_OK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.BTN_WHEELBASE_OK.ForeColor = System.Drawing.Color.Black;
			this.BTN_WHEELBASE_OK.IsToggled = false;
			this.BTN_WHEELBASE_OK.Location = new System.Drawing.Point(213, 36);
			this.BTN_WHEELBASE_OK.Name = "BTN_WHEELBASE_OK";
			this.BTN_WHEELBASE_OK.NormalBackColor = System.Drawing.Color.LightGray;
			this.BTN_WHEELBASE_OK.NormalForeColor = System.Drawing.Color.Black;
			this.BTN_WHEELBASE_OK.Size = new System.Drawing.Size(137, 43);
			this.BTN_WHEELBASE_OK.TabIndex = 1;
			this.BTN_WHEELBASE_OK.Text = "Wheel Base OK";
			this.BTN_WHEELBASE_OK.ToggleBackColor = System.Drawing.Color.LightGreen;
			this.BTN_WHEELBASE_OK.ToggleForeColor = System.Drawing.Color.Black;
			this.BTN_WHEELBASE_OK.UseVisualStyleBackColor = false;
			this.BTN_WHEELBASE_OK.Click += new System.EventHandler(this.BTN_WHEELBASE_OK_Click);
			// 
			// BTN_HOME_POSITION
			// 
			this.BTN_HOME_POSITION.BackColor = System.Drawing.Color.LightGray;
			this.BTN_HOME_POSITION.BorderColor = System.Drawing.Color.Black;
			this.BTN_HOME_POSITION.BorderSize = ((uint)(1u));
			this.BTN_HOME_POSITION.FlatAppearance.BorderColor = System.Drawing.Color.Black;
			this.BTN_HOME_POSITION.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.BTN_HOME_POSITION.ForeColor = System.Drawing.Color.Black;
			this.BTN_HOME_POSITION.IsToggled = false;
			this.BTN_HOME_POSITION.Location = new System.Drawing.Point(33, 36);
			this.BTN_HOME_POSITION.Name = "BTN_HOME_POSITION";
			this.BTN_HOME_POSITION.NormalBackColor = System.Drawing.Color.LightGray;
			this.BTN_HOME_POSITION.NormalForeColor = System.Drawing.Color.Black;
			this.BTN_HOME_POSITION.Size = new System.Drawing.Size(135, 43);
			this.BTN_HOME_POSITION.TabIndex = 0;
			this.BTN_HOME_POSITION.Text = "Home Position";
			this.BTN_HOME_POSITION.ToggleBackColor = System.Drawing.Color.LightGreen;
			this.BTN_HOME_POSITION.ToggleForeColor = System.Drawing.Color.Black;
			this.BTN_HOME_POSITION.UseVisualStyleBackColor = false;
			this.BTN_HOME_POSITION.Click += new System.EventHandler(this.BTN_HOME_POSITION_Click);
			// 
			// Frm_Virtual
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(970, 642);
			this.Controls.Add(this.BTN_WHEELBASE_OK);
			this.Controls.Add(this.BTN_HOME_POSITION);
			this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.Name = "Frm_Virtual";
			this.Text = "Frm_Virtual";
			this.Load += new System.EventHandler(this.Frm_Virtual_Load);
			this.ResumeLayout(false);

		}

		#endregion

		private ToggleButton BTN_HOME_POSITION;
		private ToggleButton BTN_WHEELBASE_OK;
	}
}