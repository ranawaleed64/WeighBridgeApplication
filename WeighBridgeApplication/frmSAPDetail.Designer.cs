namespace WeighBridgeApplication
{
    partial class frmSAPDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSAPDetail));
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbSOTargetDoc = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbQCRequired = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbPostMethod = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtAttPath = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtLicServer = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSLDServer = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbAppMode = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSAPPassword = new System.Windows.Forms.TextBox();
            this.lblSAPUserPassword = new System.Windows.Forms.Label();
            this.txtSAPUserCode = new System.Windows.Forms.TextBox();
            this.lblSAPUserCode = new System.Windows.Forms.Label();
            this.txtCompany = new System.Windows.Forms.TextBox();
            this.lblCompany = new System.Windows.Forms.Label();
            this.txtDBPassword = new System.Windows.Forms.TextBox();
            this.lblDBPassword = new System.Windows.Forms.Label();
            this.txtDBUserCode = new System.Windows.Forms.TextBox();
            this.lblDBUserCode = new System.Windows.Forms.Label();
            this.panel8 = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbChangeQC = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            this.panel8.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.cmbChangeQC);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.cmbSOTargetDoc);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.cmbQCRequired);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.cmbPostMethod);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.txtAttPath);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtIP);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtServer);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtLicServer);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtSLDServer);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.cmbAppMode);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtSAPPassword);
            this.panel1.Controls.Add(this.lblSAPUserPassword);
            this.panel1.Controls.Add(this.txtSAPUserCode);
            this.panel1.Controls.Add(this.lblSAPUserCode);
            this.panel1.Controls.Add(this.txtCompany);
            this.panel1.Controls.Add(this.lblCompany);
            this.panel1.Controls.Add(this.txtDBPassword);
            this.panel1.Controls.Add(this.lblDBPassword);
            this.panel1.Controls.Add(this.txtDBUserCode);
            this.panel1.Controls.Add(this.lblDBUserCode);
            this.panel1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(5, 5);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(888, 276);
            this.panel1.TabIndex = 0;
            // 
            // cmbSOTargetDoc
            // 
            this.cmbSOTargetDoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSOTargetDoc.Font = new System.Drawing.Font("Arial", 9F);
            this.cmbSOTargetDoc.FormattingEnabled = true;
            this.cmbSOTargetDoc.Items.AddRange(new object[] {
            "Sales Order Updation",
            "Delivery",
            "Invoice"});
            this.cmbSOTargetDoc.Location = new System.Drawing.Point(549, 212);
            this.cmbSOTargetDoc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbSOTargetDoc.Name = "cmbSOTargetDoc";
            this.cmbSOTargetDoc.Size = new System.Drawing.Size(221, 25);
            this.cmbSOTargetDoc.TabIndex = 27;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(384, 219);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(146, 17);
            this.label9.TabIndex = 26;
            this.label9.Text = "SO Target Document";
            // 
            // cmbQCRequired
            // 
            this.cmbQCRequired.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQCRequired.Font = new System.Drawing.Font("Arial", 9F);
            this.cmbQCRequired.FormattingEnabled = true;
            this.cmbQCRequired.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.cmbQCRequired.Location = new System.Drawing.Point(181, 212);
            this.cmbQCRequired.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbQCRequired.Name = "cmbQCRequired";
            this.cmbQCRequired.Size = new System.Drawing.Size(159, 25);
            this.cmbQCRequired.TabIndex = 13;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 219);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(94, 17);
            this.label8.TabIndex = 12;
            this.label8.Text = "QC Required";
            // 
            // cmbPostMethod
            // 
            this.cmbPostMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPostMethod.Font = new System.Drawing.Font("Arial", 9F);
            this.cmbPostMethod.FormattingEnabled = true;
            this.cmbPostMethod.Items.AddRange(new object[] {
            "ServiceLayer",
            "DIAPI"});
            this.cmbPostMethod.Location = new System.Drawing.Point(549, 181);
            this.cmbPostMethod.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbPostMethod.Name = "cmbPostMethod";
            this.cmbPostMethod.Size = new System.Drawing.Size(159, 25);
            this.cmbPostMethod.TabIndex = 25;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(425, 188);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(108, 17);
            this.label7.TabIndex = 24;
            this.label7.Text = "Posting Method";
            // 
            // txtAttPath
            // 
            this.txtAttPath.Location = new System.Drawing.Point(549, 148);
            this.txtAttPath.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAttPath.Name = "txtAttPath";
            this.txtAttPath.Size = new System.Drawing.Size(325, 25);
            this.txtAttPath.TabIndex = 23;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(425, 153);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 17);
            this.label2.TabIndex = 22;
            this.label2.Text = "Report Path";
            // 
            // txtIP
            // 
            this.txtIP.Location = new System.Drawing.Point(549, 114);
            this.txtIP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(325, 25);
            this.txtIP.TabIndex = 21;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(425, 118);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(21, 17);
            this.label3.TabIndex = 20;
            this.label3.Text = "IP";
            // 
            // txtServer
            // 
            this.txtServer.Location = new System.Drawing.Point(549, 7);
            this.txtServer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(325, 25);
            this.txtServer.TabIndex = 15;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(425, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 17);
            this.label4.TabIndex = 14;
            this.label4.Text = "Server";
            // 
            // txtLicServer
            // 
            this.txtLicServer.Location = new System.Drawing.Point(549, 78);
            this.txtLicServer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtLicServer.Name = "txtLicServer";
            this.txtLicServer.Size = new System.Drawing.Size(325, 25);
            this.txtLicServer.TabIndex = 19;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(425, 82);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(106, 17);
            this.label5.TabIndex = 18;
            this.label5.Text = "License Server";
            // 
            // txtSLDServer
            // 
            this.txtSLDServer.Location = new System.Drawing.Point(549, 42);
            this.txtSLDServer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSLDServer.Name = "txtSLDServer";
            this.txtSLDServer.Size = new System.Drawing.Size(325, 25);
            this.txtSLDServer.TabIndex = 17;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(425, 46);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 17);
            this.label6.TabIndex = 16;
            this.label6.Text = "SLD Server";
            // 
            // cmbAppMode
            // 
            this.cmbAppMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAppMode.Font = new System.Drawing.Font("Arial", 9F);
            this.cmbAppMode.FormattingEnabled = true;
            this.cmbAppMode.Items.AddRange(new object[] {
            "Single Item",
            "Multi Item"});
            this.cmbAppMode.Location = new System.Drawing.Point(181, 181);
            this.cmbAppMode.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbAppMode.Name = "cmbAppMode";
            this.cmbAppMode.Size = new System.Drawing.Size(159, 25);
            this.cmbAppMode.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 188);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 17);
            this.label1.TabIndex = 10;
            this.label1.Text = "Application Mode";
            // 
            // txtSAPPassword
            // 
            this.txtSAPPassword.Location = new System.Drawing.Point(181, 148);
            this.txtSAPPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSAPPassword.Name = "txtSAPPassword";
            this.txtSAPPassword.PasswordChar = '*';
            this.txtSAPPassword.Size = new System.Drawing.Size(223, 25);
            this.txtSAPPassword.TabIndex = 9;
            // 
            // lblSAPUserPassword
            // 
            this.lblSAPUserPassword.AutoSize = true;
            this.lblSAPUserPassword.Location = new System.Drawing.Point(13, 153);
            this.lblSAPUserPassword.Name = "lblSAPUserPassword";
            this.lblSAPUserPassword.Size = new System.Drawing.Size(107, 17);
            this.lblSAPUserPassword.TabIndex = 8;
            this.lblSAPUserPassword.Text = "SAP Password";
            // 
            // txtSAPUserCode
            // 
            this.txtSAPUserCode.Location = new System.Drawing.Point(181, 114);
            this.txtSAPUserCode.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSAPUserCode.Name = "txtSAPUserCode";
            this.txtSAPUserCode.Size = new System.Drawing.Size(223, 25);
            this.txtSAPUserCode.TabIndex = 7;
            // 
            // lblSAPUserCode
            // 
            this.lblSAPUserCode.AutoSize = true;
            this.lblSAPUserCode.Location = new System.Drawing.Point(13, 118);
            this.lblSAPUserCode.Name = "lblSAPUserCode";
            this.lblSAPUserCode.Size = new System.Drawing.Size(111, 17);
            this.lblSAPUserCode.TabIndex = 6;
            this.lblSAPUserCode.Text = "SAP User Code";
            // 
            // txtCompany
            // 
            this.txtCompany.Location = new System.Drawing.Point(181, 7);
            this.txtCompany.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCompany.Name = "txtCompany";
            this.txtCompany.Size = new System.Drawing.Size(223, 25);
            this.txtCompany.TabIndex = 1;
            // 
            // lblCompany
            // 
            this.lblCompany.AutoSize = true;
            this.lblCompany.Location = new System.Drawing.Point(13, 11);
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.Size = new System.Drawing.Size(138, 17);
            this.lblCompany.TabIndex = 0;
            this.lblCompany.Text = "Company Database";
            // 
            // txtDBPassword
            // 
            this.txtDBPassword.Location = new System.Drawing.Point(181, 78);
            this.txtDBPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDBPassword.Name = "txtDBPassword";
            this.txtDBPassword.PasswordChar = '*';
            this.txtDBPassword.Size = new System.Drawing.Size(223, 25);
            this.txtDBPassword.TabIndex = 5;
            // 
            // lblDBPassword
            // 
            this.lblDBPassword.AutoSize = true;
            this.lblDBPassword.Location = new System.Drawing.Point(13, 82);
            this.lblDBPassword.Name = "lblDBPassword";
            this.lblDBPassword.Size = new System.Drawing.Size(141, 17);
            this.lblDBPassword.TabIndex = 4;
            this.lblDBPassword.Text = "Database Password";
            // 
            // txtDBUserCode
            // 
            this.txtDBUserCode.Location = new System.Drawing.Point(181, 42);
            this.txtDBUserCode.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDBUserCode.Name = "txtDBUserCode";
            this.txtDBUserCode.Size = new System.Drawing.Size(223, 25);
            this.txtDBUserCode.TabIndex = 3;
            // 
            // lblDBUserCode
            // 
            this.lblDBUserCode.AutoSize = true;
            this.lblDBUserCode.Location = new System.Drawing.Point(13, 46);
            this.lblDBUserCode.Name = "lblDBUserCode";
            this.lblDBUserCode.Size = new System.Drawing.Size(145, 17);
            this.lblDBUserCode.TabIndex = 2;
            this.lblDBUserCode.Text = "Database User Code";
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel8.Controls.Add(this.btnCancel);
            this.panel8.Controls.Add(this.btnAdd);
            this.panel8.Location = new System.Drawing.Point(5, 285);
            this.panel8.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(888, 70);
            this.panel8.TabIndex = 1;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(436, 7);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(101, 41);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAdd.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(327, 7);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(101, 41);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(13, 248);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(145, 17);
            this.label10.TabIndex = 28;
            this.label10.Text = "Change QC A GRPO";
            // 
            // cmbChangeQC
            // 
            this.cmbChangeQC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChangeQC.Font = new System.Drawing.Font("Arial", 9F);
            this.cmbChangeQC.FormattingEnabled = true;
            this.cmbChangeQC.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.cmbChangeQC.Location = new System.Drawing.Point(181, 241);
            this.cmbChangeQC.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbChangeQC.Name = "cmbChangeQC";
            this.cmbChangeQC.Size = new System.Drawing.Size(159, 25);
            this.cmbChangeQC.TabIndex = 29;
            // 
            // frmSAPDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(899, 355);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "frmSAPDetail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SAP Detail";
            this.Load += new System.EventHandler(this.frmSAPDetail_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtDBUserCode;
        private System.Windows.Forms.Label lblDBUserCode;
        private System.Windows.Forms.TextBox txtDBPassword;
        private System.Windows.Forms.Label lblDBPassword;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtSAPPassword;
        private System.Windows.Forms.Label lblSAPUserPassword;
        private System.Windows.Forms.TextBox txtSAPUserCode;
        private System.Windows.Forms.Label lblSAPUserCode;
        private System.Windows.Forms.TextBox txtCompany;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbAppMode;
        private System.Windows.Forms.TextBox txtAttPath;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtLicServer;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSLDServer;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbPostMethod;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbQCRequired;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbSOTargetDoc;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbChangeQC;
        private System.Windows.Forms.Label label10;
    }
}