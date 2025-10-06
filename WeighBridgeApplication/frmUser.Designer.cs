namespace WeighBridgeApplication
{
    partial class frmUser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUser));
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbxWBSetting = new System.Windows.Forms.ComboBox();
            this.lblWBSet = new System.Windows.Forms.Label();
            this.cbxBranch = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.cbxAuthRole = new System.Windows.Forms.ComboBox();
            this.lblAuthRole = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.ckbSuperUser = new System.Windows.Forms.CheckBox();
            this.ckbActive = new System.Windows.Forms.CheckBox();
            this.ckbWeight = new System.Windows.Forms.CheckBox();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.lblUserName = new System.Windows.Forms.Label();
            this.txtUserCode = new System.Windows.Forms.TextBox();
            this.lblUserCode = new System.Windows.Forms.Label();
            this.panel8 = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel8.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.cbxWBSetting);
            this.panel1.Controls.Add(this.lblWBSet);
            this.panel1.Controls.Add(this.cbxBranch);
            this.panel1.Controls.Add(this.lblBranch);
            this.panel1.Controls.Add(this.cbxAuthRole);
            this.panel1.Controls.Add(this.lblAuthRole);
            this.panel1.Controls.Add(this.txtPassword);
            this.panel1.Controls.Add(this.lblPassword);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.txtUserName);
            this.panel1.Controls.Add(this.lblUserName);
            this.panel1.Controls.Add(this.txtUserCode);
            this.panel1.Controls.Add(this.lblUserCode);
            this.panel1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(5, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(708, 236);
            this.panel1.TabIndex = 0;
            // 
            // cbxWBSetting
            // 
            this.cbxWBSetting.FormattingEnabled = true;
            this.cbxWBSetting.Location = new System.Drawing.Point(160, 199);
            this.cbxWBSetting.Name = "cbxWBSetting";
            this.cbxWBSetting.Size = new System.Drawing.Size(219, 25);
            this.cbxWBSetting.TabIndex = 15;
            // 
            // lblWBSet
            // 
            this.lblWBSet.AutoSize = true;
            this.lblWBSet.Location = new System.Drawing.Point(13, 199);
            this.lblWBSet.Name = "lblWBSet";
            this.lblWBSet.Size = new System.Drawing.Size(82, 17);
            this.lblWBSet.TabIndex = 14;
            this.lblWBSet.Text = "WB Setting";
            // 
            // cbxBranch
            // 
            this.cbxBranch.FormattingEnabled = true;
            this.cbxBranch.Location = new System.Drawing.Point(160, 169);
            this.cbxBranch.Name = "cbxBranch";
            this.cbxBranch.Size = new System.Drawing.Size(219, 25);
            this.cbxBranch.TabIndex = 13;
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Location = new System.Drawing.Point(13, 171);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(55, 17);
            this.lblBranch.TabIndex = 12;
            this.lblBranch.Text = "Branch";
            // 
            // cbxAuthRole
            // 
            this.cbxAuthRole.FormattingEnabled = true;
            this.cbxAuthRole.Items.AddRange(new object[] {
            "Full Access",
            "Readonly Access",
            "No Access"});
            this.cbxAuthRole.Location = new System.Drawing.Point(160, 140);
            this.cbxAuthRole.Name = "cbxAuthRole";
            this.cbxAuthRole.Size = new System.Drawing.Size(219, 25);
            this.cbxAuthRole.TabIndex = 11;
            // 
            // lblAuthRole
            // 
            this.lblAuthRole.AutoSize = true;
            this.lblAuthRole.Location = new System.Drawing.Point(13, 143);
            this.lblAuthRole.Name = "lblAuthRole";
            this.lblAuthRole.Size = new System.Drawing.Size(126, 17);
            this.lblAuthRole.TabIndex = 10;
            this.lblAuthRole.Text = "Authorization Role";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(160, 110);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(100, 25);
            this.txtPassword.TabIndex = 9;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(13, 115);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(74, 17);
            this.lblPassword.TabIndex = 8;
            this.lblPassword.Text = "Password";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.ckbSuperUser);
            this.panel2.Controls.Add(this.ckbActive);
            this.panel2.Controls.Add(this.ckbWeight);
            this.panel2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.ForeColor = System.Drawing.Color.White;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(708, 44);
            this.panel2.TabIndex = 7;
            // 
            // ckbSuperUser
            // 
            this.ckbSuperUser.AutoSize = true;
            this.ckbSuperUser.Location = new System.Drawing.Point(20, 10);
            this.ckbSuperUser.Name = "ckbSuperUser";
            this.ckbSuperUser.Size = new System.Drawing.Size(105, 22);
            this.ckbSuperUser.TabIndex = 1;
            this.ckbSuperUser.Text = "Superuser";
            this.ckbSuperUser.UseVisualStyleBackColor = true;
            // 
            // ckbActive
            // 
            this.ckbActive.AutoSize = true;
            this.ckbActive.Location = new System.Drawing.Point(190, 10);
            this.ckbActive.Name = "ckbActive";
            this.ckbActive.Size = new System.Drawing.Size(74, 22);
            this.ckbActive.TabIndex = 2;
            this.ckbActive.Text = "Active";
            this.ckbActive.UseVisualStyleBackColor = true;
            // 
            // ckbWeight
            // 
            this.ckbWeight.AutoSize = true;
            this.ckbWeight.Location = new System.Drawing.Point(362, 10);
            this.ckbWeight.Name = "ckbWeight";
            this.ckbWeight.Size = new System.Drawing.Size(169, 22);
            this.ckbWeight.TabIndex = 3;
            this.ckbWeight.Text = "Manual Weightment";
            this.ckbWeight.UseVisualStyleBackColor = true;
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(160, 81);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(537, 25);
            this.txtUserName.TabIndex = 6;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(13, 85);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(82, 17);
            this.lblUserName.TabIndex = 5;
            this.lblUserName.Text = "User Name";
            // 
            // txtUserCode
            // 
            this.txtUserCode.Location = new System.Drawing.Point(160, 52);
            this.txtUserCode.Name = "txtUserCode";
            this.txtUserCode.Size = new System.Drawing.Size(100, 25);
            this.txtUserCode.TabIndex = 4;
            // 
            // lblUserCode
            // 
            this.lblUserCode.AutoSize = true;
            this.lblUserCode.Location = new System.Drawing.Point(13, 55);
            this.lblUserCode.Name = "lblUserCode";
            this.lblUserCode.Size = new System.Drawing.Size(78, 17);
            this.lblUserCode.TabIndex = 0;
            this.lblUserCode.Text = "User Code";
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel8.Controls.Add(this.btnCancel);
            this.panel8.Controls.Add(this.btnAdd);
            this.panel8.Location = new System.Drawing.Point(5, 245);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(708, 59);
            this.panel8.TabIndex = 7;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(218, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(102, 41);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAdd.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(110, 3);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(102, 41);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // frmUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(714, 307);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Users - Setup";
            this.Load += new System.EventHandler(this.frmUser_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.CheckBox ckbSuperUser;
        private System.Windows.Forms.CheckBox ckbActive;
        private System.Windows.Forms.CheckBox ckbWeight;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.TextBox txtUserCode;
        private System.Windows.Forms.Label lblUserCode;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.ComboBox cbxWBSetting;
        private System.Windows.Forms.Label lblWBSet;
        private System.Windows.Forms.ComboBox cbxBranch;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.ComboBox cbxAuthRole;
        private System.Windows.Forms.Label lblAuthRole;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnAdd;
    }
}