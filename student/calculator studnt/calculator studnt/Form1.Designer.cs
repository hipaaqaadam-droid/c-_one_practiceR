namespace calculator_studnt
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtstudentname = new TextBox();
            txtprograming = new TextBox();
            txtdatabase = new TextBox();
            txtnetworking = new TextBox();
            button1 = new Button();
            lbltotal = new Label();
            lblaverage = new Label();
            lblgrade = new Label();
            lblreseltstatus = new Label();
            lbltotalm = new Label();
            lblaveraggs = new Label();
            lblgrads = new Label();
            lblreselts = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic);
            label1.Location = new Point(29, 31);
            label1.Name = "label1";
            label1.Size = new Size(148, 30);
            label1.TabIndex = 0;
            label1.Text = "student name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(29, 86);
            label2.Name = "label2";
            label2.Size = new Size(212, 30);
            label2.TabIndex = 1;
            label2.Text = "programming marks";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic);
            label3.Location = new Point(29, 148);
            label3.Name = "label3";
            label3.Size = new Size(167, 30);
            label3.TabIndex = 2;
            label3.Text = "database marks";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic);
            label4.Location = new Point(29, 208);
            label4.Name = "label4";
            label4.Size = new Size(191, 30);
            label4.TabIndex = 3;
            label4.Text = "networking marks";
            // 
            // txtstudentname
            // 
            txtstudentname.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic);
            txtstudentname.Location = new Point(247, 40);
            txtstudentname.Name = "txtstudentname";
            txtstudentname.Size = new Size(271, 37);
            txtstudentname.TabIndex = 4;
            // 
            // txtprograming
            // 
            txtprograming.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic);
            txtprograming.Location = new Point(247, 83);
            txtprograming.Name = "txtprograming";
            txtprograming.Size = new Size(271, 37);
            txtprograming.TabIndex = 5;
            // 
            // txtdatabase
            // 
            txtdatabase.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic);
            txtdatabase.Location = new Point(247, 145);
            txtdatabase.Name = "txtdatabase";
            txtdatabase.Size = new Size(271, 37);
            txtdatabase.TabIndex = 6;
            // 
            // txtnetworking
            // 
            txtnetworking.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic);
            txtnetworking.Location = new Point(247, 201);
            txtnetworking.Name = "txtnetworking";
            txtnetworking.Size = new Size(271, 37);
            txtnetworking.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(185, 286);
            button1.Name = "button1";
            button1.Size = new Size(407, 62);
            button1.TabIndex = 8;
            button1.Text = "calculate result";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lbltotal
            // 
            lbltotal.AutoSize = true;
            lbltotal.Location = new Point(39, 431);
            lbltotal.Name = "lbltotal";
            lbltotal.Size = new Size(93, 25);
            lbltotal.TabIndex = 9;
            lbltotal.Text = "total mark";
            // 
            // lblaverage
            // 
            lblaverage.AutoSize = true;
            lblaverage.Location = new Point(39, 479);
            lblaverage.Name = "lblaverage";
            lblaverage.Size = new Size(77, 25);
            lblaverage.TabIndex = 10;
            lblaverage.Text = "Average";
            // 
            // lblgrade
            // 
            lblgrade.AutoSize = true;
            lblgrade.Location = new Point(39, 528);
            lblgrade.Name = "lblgrade";
            lblgrade.Size = new Size(58, 25);
            lblgrade.TabIndex = 11;
            lblgrade.Text = "grade";
            // 
            // lblreseltstatus
            // 
            lblreseltstatus.AutoSize = true;
            lblreseltstatus.Location = new Point(29, 566);
            lblreseltstatus.Name = "lblreseltstatus";
            lblreseltstatus.Size = new Size(106, 25);
            lblreseltstatus.TabIndex = 12;
            lblreseltstatus.Text = "reselt status";
            // 
            // lbltotalm
            // 
            lbltotalm.BackColor = SystemColors.ActiveCaption;
            lbltotalm.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltotalm.Location = new Point(223, 431);
            lbltotalm.Name = "lbltotalm";
            lbltotalm.Size = new Size(274, 36);
            lbltotalm.TabIndex = 13;
            lbltotalm.Tag = "                         ";
            lbltotalm.Text = "                                                                       ";
            lbltotalm.Click += label9_Click;
            // 
            // lblaveraggs
            // 
            lblaveraggs.BackColor = SystemColors.ActiveCaption;
            lblaveraggs.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblaveraggs.Location = new Point(223, 479);
            lblaveraggs.Name = "lblaveraggs";
            lblaveraggs.Size = new Size(274, 37);
            lblaveraggs.TabIndex = 13;
            lblaveraggs.Tag = "                         ";
            lblaveraggs.Text = "                                                                       ";
            lblaveraggs.Click += label9_Click;
            // 
            // lblgrads
            // 
            lblgrads.BackColor = SystemColors.ActiveCaption;
            lblgrads.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblgrads.Location = new Point(223, 528);
            lblgrads.Name = "lblgrads";
            lblgrads.Size = new Size(274, 37);
            lblgrads.TabIndex = 13;
            lblgrads.Tag = "                         ";
            lblgrads.Click += label9_Click;
            // 
            // lblreselts
            // 
            lblreselts.BackColor = SystemColors.ActiveCaption;
            lblreselts.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblreselts.Location = new Point(223, 582);
            lblreselts.Name = "lblreselts";
            lblreselts.Size = new Size(274, 37);
            lblreselts.TabIndex = 13;
            lblreselts.Tag = "                         ";
            lblreselts.Text = "                                                                       ";
            lblreselts.Click += label9_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 697);
            Controls.Add(lblreselts);
            Controls.Add(lblgrads);
            Controls.Add(lblaveraggs);
            Controls.Add(lbltotalm);
            Controls.Add(lblreseltstatus);
            Controls.Add(lblgrade);
            Controls.Add(lblaverage);
            Controls.Add(lbltotal);
            Controls.Add(button1);
            Controls.Add(txtnetworking);
            Controls.Add(txtdatabase);
            Controls.Add(txtprograming);
            Controls.Add(txtstudentname);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtstudentname;
        private TextBox txtprograming;
        private TextBox txtdatabase;
        private TextBox txtnetworking;
        private Button button1;
        private Label lbltotal;
        private Label lblaverage;
        private Label lblgrade;
        private Label lblreseltstatus;
        private Label lbltotalm;
        private Label lblaveraggs;
        private Label lblgrads;
        private Label lblreselts;
    }
}
