namespace WeighBridgeApplication
{
    partial class frmUserRights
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel7 = new System.Windows.Forms.Panel();
            this.txtFormName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbModuleName = new System.Windows.Forms.ComboBox();
            this.lblDocNo = new System.Windows.Forms.Label();
            this.cmbUsers = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvRights = new System.Windows.Forms.DataGridView();
            this.colModuleName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFormName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAuthType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.panel8 = new System.Windows.Forms.Panel();
            this.btnNoAuthorization = new System.Windows.Forms.Button();
            this.btnFullAuthorization = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.panel7.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRights)).BeginInit();
            this.panel8.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel7.Controls.Add(this.txtFormName);
            this.panel7.Controls.Add(this.label3);
            this.panel7.Controls.Add(this.label2);
            this.panel7.Controls.Add(this.cmbCategory);
            this.panel7.Controls.Add(this.label1);
            this.panel7.Controls.Add(this.cmbModuleName);
            this.panel7.Controls.Add(this.lblDocNo);
            this.panel7.Controls.Add(this.cmbUsers);
            this.panel7.Location = new System.Drawing.Point(3, 2);
            this.panel7.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(840, 41);
            this.panel7.TabIndex = 2;
            // 
            // txtFormName
            // 
            this.txtFormName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtFormName.Font = new System.Drawing.Font("Arial", 9F);
            this.txtFormName.Location = new System.Drawing.Point(690, 6);
            this.txtFormName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtFormName.Name = "txtFormName";
            this.txtFormName.Size = new System.Drawing.Size(140, 21);
            this.txtFormName.TabIndex = 14;
            this.txtFormName.TextChanged += new System.EventHandler(this.txtFormName_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(617, 9);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 15);
            this.label3.TabIndex = 13;
            this.label3.Text = "Form Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(427, 9);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 15);
            this.label2.TabIndex = 11;
            this.label2.Text = "Category";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Arial", 9F);
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Items.AddRange(new object[] {
            "All",
            "Form",
            "Report"});
            this.cmbCategory.Location = new System.Drawing.Point(487, 6);
            this.cmbCategory.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(108, 23);
            this.cmbCategory.TabIndex = 12;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(202, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 15);
            this.label1.TabIndex = 9;
            this.label1.Text = "Module Name";
            // 
            // cmbModuleName
            // 
            this.cmbModuleName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModuleName.Font = new System.Drawing.Font("Arial", 9F);
            this.cmbModuleName.FormattingEnabled = true;
            this.cmbModuleName.Items.AddRange(new object[] {
            "All",
            "Purchase-AP",
            "Sale-AR",
            "Inventory"});
            this.cmbModuleName.Location = new System.Drawing.Point(293, 6);
            this.cmbModuleName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbModuleName.Name = "cmbModuleName";
            this.cmbModuleName.Size = new System.Drawing.Size(118, 23);
            this.cmbModuleName.TabIndex = 10;
            this.cmbModuleName.SelectedIndexChanged += new System.EventHandler(this.cmbModuleName_SelectedIndexChanged);
            // 
            // lblDocNo
            // 
            this.lblDocNo.AutoSize = true;
            this.lblDocNo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDocNo.Location = new System.Drawing.Point(4, 9);
            this.lblDocNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDocNo.Name = "lblDocNo";
            this.lblDocNo.Size = new System.Drawing.Size(34, 15);
            this.lblDocNo.TabIndex = 0;
            this.lblDocNo.Text = "User";
            // 
            // cmbUsers
            // 
            this.cmbUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsers.Font = new System.Drawing.Font("Arial", 9F);
            this.cmbUsers.FormattingEnabled = true;
            this.cmbUsers.Location = new System.Drawing.Point(38, 6);
            this.cmbUsers.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbUsers.Name = "cmbUsers";
            this.cmbUsers.Size = new System.Drawing.Size(143, 23);
            this.cmbUsers.TabIndex = 8;
            this.cmbUsers.SelectedIndexChanged += new System.EventHandler(this.cmbUsers_SelectedIndexChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.dgvRights);
            this.panel2.Location = new System.Drawing.Point(2, 47);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(842, 348);
            this.panel2.TabIndex = 3;
            // 
            // dgvRights
            // 
            this.dgvRights.AllowUserToAddRows = false;
            this.dgvRights.AllowUserToDeleteRows = false;
            this.dgvRights.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRights.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRights.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRights.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colModuleName,
            this.colCategory,
            this.colFormName,
            this.colAuthType});
            this.dgvRights.EnableHeadersVisualStyles = false;
            this.dgvRights.Location = new System.Drawing.Point(2, 0);
            this.dgvRights.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvRights.Name = "dgvRights";
            this.dgvRights.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvRights.Size = new System.Drawing.Size(834, 341);
            this.dgvRights.TabIndex = 0;
            // 
            // colModuleName
            // 
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colModuleName.DefaultCellStyle = dataGridViewCellStyle2;
            this.colModuleName.Frozen = true;
            this.colModuleName.HeaderText = "Module Name";
            this.colModuleName.Name = "colModuleName";
            this.colModuleName.ReadOnly = true;
            this.colModuleName.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colModuleName.Width = 250;
            // 
            // colCategory
            // 
            this.colCategory.Frozen = true;
            this.colCategory.HeaderText = "Category";
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            this.colCategory.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colCategory.Width = 120;
            // 
            // colFormName
            // 
            this.colFormName.Frozen = true;
            this.colFormName.HeaderText = "Form Name";
            this.colFormName.Name = "colFormName";
            this.colFormName.ReadOnly = true;
            this.colFormName.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colFormName.Width = 250;
            // 
            // colAuthType
            // 
            this.colAuthType.Frozen = true;
            this.colAuthType.HeaderText = "Auth Type";
            this.colAuthType.Name = "colAuthType";
            this.colAuthType.Width = 150;
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel8.Controls.Add(this.btnNoAuthorization);
            this.panel8.Controls.Add(this.btnFullAuthorization);
            this.panel8.Controls.Add(this.btnCancel);
            this.panel8.Controls.Add(this.btnAdd);
            this.panel8.Location = new System.Drawing.Point(2, 399);
            this.panel8.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(842, 49);
            this.panel8.TabIndex = 56;
            // 
            // btnNoAuthorization
            // 
            this.btnNoAuthorization.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnNoAuthorization.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnNoAuthorization.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnNoAuthorization.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnNoAuthorization.ForeColor = System.Drawing.Color.White;
            this.btnNoAuthorization.Location = new System.Drawing.Point(609, 6);
            this.btnNoAuthorization.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnNoAuthorization.Name = "btnNoAuthorization";
            this.btnNoAuthorization.Size = new System.Drawing.Size(111, 33);
            this.btnNoAuthorization.TabIndex = 4;
            this.btnNoAuthorization.Text = "No Authorization";
            this.btnNoAuthorization.UseVisualStyleBackColor = false;
            this.btnNoAuthorization.Click += new System.EventHandler(this.btnNoAuthorization_Click);
            // 
            // btnFullAuthorization
            // 
            this.btnFullAuthorization.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnFullAuthorization.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFullAuthorization.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnFullAuthorization.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnFullAuthorization.ForeColor = System.Drawing.Color.White;
            this.btnFullAuthorization.Location = new System.Drawing.Point(496, 6);
            this.btnFullAuthorization.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnFullAuthorization.Name = "btnFullAuthorization";
            this.btnFullAuthorization.Size = new System.Drawing.Size(111, 33);
            this.btnFullAuthorization.TabIndex = 3;
            this.btnFullAuthorization.Text = "Full Authorization";
            this.btnFullAuthorization.UseVisualStyleBackColor = false;
            this.btnFullAuthorization.Click += new System.EventHandler(this.btnFullAuthorization_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(141, 6);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(67, 33);
            this.btnCancel.TabIndex = 2;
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
            this.btnAdd.Location = new System.Drawing.Point(72, 6);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(67, 33);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Save";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // frmUserRights
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(849, 450);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel7);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmUserRights";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WBA - User Rights";
            this.Load += new System.EventHandler(this.frmUserRights_Load);
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRights)).EndInit();
            this.panel8.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label lblDocNo;
        private System.Windows.Forms.ComboBox cmbUsers;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvRights;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModuleName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFormName;
        private System.Windows.Forms.DataGridViewComboBoxColumn colAuthType;
        private System.Windows.Forms.Button btnNoAuthorization;
        private System.Windows.Forms.Button btnFullAuthorization;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbModuleName;
        private System.Windows.Forms.TextBox txtFormName;
    }
}