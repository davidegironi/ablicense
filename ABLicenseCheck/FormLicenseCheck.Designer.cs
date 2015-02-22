namespace AB.License.Check
{
    partial class FormLicenseCheck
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLicenseCheck));
            this.label1 = new System.Windows.Forms.Label();
            this.button_loadfile = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_license = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button_check = new System.Windows.Forms.Button();
            this.textBox_owner = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dateTimePicker_currentdate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_machinehash = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_product = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button_load = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(568, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Load from file:";
            // 
            // button_loadfile
            // 
            this.button_loadfile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_loadfile.Location = new System.Drawing.Point(647, 9);
            this.button_loadfile.Name = "button_loadfile";
            this.button_loadfile.Size = new System.Drawing.Size(75, 23);
            this.button_loadfile.TabIndex = 1;
            this.button_loadfile.Text = "File";
            this.button_loadfile.UseVisualStyleBackColor = true;
            this.button_loadfile.Click += new System.EventHandler(this.button_loadfile_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.button_loadfile);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(734, 33);
            this.panel1.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "License content:";
            // 
            // textBox_license
            // 
            this.textBox_license.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_license.Location = new System.Drawing.Point(6, 6);
            this.textBox_license.Multiline = true;
            this.textBox_license.Name = "textBox_license";
            this.textBox_license.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBox_license.Size = new System.Drawing.Size(722, 324);
            this.textBox_license.TabIndex = 3;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.button_check);
            this.panel2.Controls.Add(this.textBox_owner);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.dateTimePicker_currentdate);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.textBox_machinehash);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.textBox_product);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.button_load);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 369);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(734, 143);
            this.panel2.TabIndex = 4;
            // 
            // button_check
            // 
            this.button_check.Location = new System.Drawing.Point(93, 6);
            this.button_check.Name = "button_check";
            this.button_check.Size = new System.Drawing.Size(75, 23);
            this.button_check.TabIndex = 12;
            this.button_check.Text = "Check";
            this.button_check.UseVisualStyleBackColor = true;
            this.button_check.Click += new System.EventHandler(this.button_check_Click);
            // 
            // textBox_owner
            // 
            this.textBox_owner.Location = new System.Drawing.Point(93, 90);
            this.textBox_owner.Name = "textBox_owner";
            this.textBox_owner.ReadOnly = true;
            this.textBox_owner.Size = new System.Drawing.Size(150, 20);
            this.textBox_owner.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(5, 93);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Owner:";
            // 
            // dateTimePicker_currentdate
            // 
            this.dateTimePicker_currentdate.CustomFormat = "yyyy/MM/dd";
            this.dateTimePicker_currentdate.Enabled = false;
            this.dateTimePicker_currentdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker_currentdate.Location = new System.Drawing.Point(93, 64);
            this.dateTimePicker_currentdate.Name = "dateTimePicker_currentdate";
            this.dateTimePicker_currentdate.Size = new System.Drawing.Size(100, 20);
            this.dateTimePicker_currentdate.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(5, 67);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Expiration Date:";
            // 
            // textBox_machinehash
            // 
            this.textBox_machinehash.Location = new System.Drawing.Point(93, 116);
            this.textBox_machinehash.Name = "textBox_machinehash";
            this.textBox_machinehash.ReadOnly = true;
            this.textBox_machinehash.Size = new System.Drawing.Size(300, 20);
            this.textBox_machinehash.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(5, 119);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Machine Hash:";
            // 
            // textBox_product
            // 
            this.textBox_product.Location = new System.Drawing.Point(93, 38);
            this.textBox_product.Name = "textBox_product";
            this.textBox_product.ReadOnly = true;
            this.textBox_product.Size = new System.Drawing.Size(150, 20);
            this.textBox_product.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Product:";
            // 
            // button_load
            // 
            this.button_load.Location = new System.Drawing.Point(6, 6);
            this.button_load.Name = "button_load";
            this.button_load.Size = new System.Drawing.Size(75, 23);
            this.button_load.TabIndex = 2;
            this.button_load.Text = "Load";
            this.button_load.UseVisualStyleBackColor = true;
            this.button_load.Click += new System.EventHandler(this.button_load_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 33);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(734, 336);
            this.panel3.TabIndex = 5;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.textBox_license);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Padding = new System.Windows.Forms.Padding(6);
            this.panel4.Size = new System.Drawing.Size(734, 336);
            this.panel4.TabIndex = 4;
            // 
            // FormLicenseCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(734, 512);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(750, 550);
            this.Name = "FormLicenseCheck";
            this.Text = "Check License";
            this.Load += new System.EventHandler(this.FormLicenseCheck_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_loadfile;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_license;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_load;
        private System.Windows.Forms.TextBox textBox_machinehash;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_product;
        private System.Windows.Forms.DateTimePicker dateTimePicker_currentdate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.TextBox textBox_owner;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button_check;
    }
}