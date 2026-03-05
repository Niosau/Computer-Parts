namespace Computer_Parts
{
    partial class Form1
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
            this.CPUButton = new System.Windows.Forms.Button();
            this.SSDButton = new System.Windows.Forms.Button();
            this.RAMButton = new System.Windows.Forms.Button();
            this.PSUButton = new System.Windows.Forms.Button();
            this.IPButton = new System.Windows.Forms.Button();
            this.OPButton = new System.Windows.Forms.Button();
            this.Description = new System.Windows.Forms.Label();
            this.ComputerPartsImg = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ComputerPartsImg)).BeginInit();
            this.SuspendLayout();
            // 
            // CPUButton
            // 
            this.CPUButton.Location = new System.Drawing.Point(3, 33);
            this.CPUButton.Name = "CPUButton";
            this.CPUButton.Size = new System.Drawing.Size(75, 36);
            this.CPUButton.TabIndex = 2;
            this.CPUButton.Text = "CPU";
            this.CPUButton.UseVisualStyleBackColor = true;
            this.CPUButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // SSDButton
            // 
            this.SSDButton.Location = new System.Drawing.Point(3, 75);
            this.SSDButton.Name = "SSDButton";
            this.SSDButton.Size = new System.Drawing.Size(75, 33);
            this.SSDButton.TabIndex = 3;
            this.SSDButton.Text = "SSD";
            this.SSDButton.UseVisualStyleBackColor = true;
            this.SSDButton.Click += new System.EventHandler(this.SSDButton_Click);
            // 
            // RAMButton
            // 
            this.RAMButton.Location = new System.Drawing.Point(3, 114);
            this.RAMButton.Name = "RAMButton";
            this.RAMButton.Size = new System.Drawing.Size(75, 32);
            this.RAMButton.TabIndex = 4;
            this.RAMButton.Text = "RAM";
            this.RAMButton.UseVisualStyleBackColor = true;
            this.RAMButton.Click += new System.EventHandler(this.button3_Click);
            // 
            // PSUButton
            // 
            this.PSUButton.Location = new System.Drawing.Point(3, 152);
            this.PSUButton.Name = "PSUButton";
            this.PSUButton.Size = new System.Drawing.Size(75, 32);
            this.PSUButton.TabIndex = 5;
            this.PSUButton.Text = "PSU";
            this.PSUButton.UseVisualStyleBackColor = true;
            this.PSUButton.Click += new System.EventHandler(this.PSUButton_Click);
            // 
            // IPButton
            // 
            this.IPButton.Location = new System.Drawing.Point(3, 190);
            this.IPButton.Name = "IPButton";
            this.IPButton.Size = new System.Drawing.Size(75, 36);
            this.IPButton.TabIndex = 6;
            this.IPButton.Text = "Input Peripherals";
            this.IPButton.UseVisualStyleBackColor = true;
            this.IPButton.Click += new System.EventHandler(this.button5_Click);
            // 
            // OPButton
            // 
            this.OPButton.Location = new System.Drawing.Point(3, 232);
            this.OPButton.Name = "OPButton";
            this.OPButton.Size = new System.Drawing.Size(75, 36);
            this.OPButton.TabIndex = 7;
            this.OPButton.Text = "Output Peripherals";
            this.OPButton.UseVisualStyleBackColor = true;
            this.OPButton.Click += new System.EventHandler(this.OPButton_Click);
            // 
            // Description
            // 
            this.Description.BackColor = System.Drawing.Color.Transparent;
            this.Description.Location = new System.Drawing.Point(187, 337);
            this.Description.Name = "Description";
            this.Description.Size = new System.Drawing.Size(370, 104);
            this.Description.TabIndex = 8;
            this.Description.Click += new System.EventHandler(this.label1_Click);
            // 
            // ComputerPartsImg
            // 
            this.ComputerPartsImg.Location = new System.Drawing.Point(190, 55);
            this.ComputerPartsImg.Name = "ComputerPartsImg";
            this.ComputerPartsImg.Size = new System.Drawing.Size(367, 265);
            this.ComputerPartsImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ComputerPartsImg.TabIndex = 1;
            this.ComputerPartsImg.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Description);
            this.Controls.Add(this.OPButton);
            this.Controls.Add(this.IPButton);
            this.Controls.Add(this.PSUButton);
            this.Controls.Add(this.RAMButton);
            this.Controls.Add(this.SSDButton);
            this.Controls.Add(this.CPUButton);
            this.Controls.Add(this.ComputerPartsImg);
            this.Name = "Form1";
            this.Text = "Computer Parts";
            ((System.ComponentModel.ISupportInitialize)(this.ComputerPartsImg)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox ComputerPartsImg;
        private System.Windows.Forms.Button CPUButton;
        private System.Windows.Forms.Button SSDButton;
        private System.Windows.Forms.Button RAMButton;
        private System.Windows.Forms.Button PSUButton;
        private System.Windows.Forms.Button IPButton;
        private System.Windows.Forms.Button OPButton;
        private System.Windows.Forms.Label Description;
    }
}

