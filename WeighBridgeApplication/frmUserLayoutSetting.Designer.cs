namespace WeighBridgeApplication
{
    partial class frmUserLayoutSetting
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
            this.lblDocNo = new System.Windows.Forms.Label();
            this.cmbUsers = new System.Windows.Forms.ComboBox();
            this.dgvSetting = new System.Windows.Forms.DataGridView();
            this.colFormName = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colLayoutName = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemList = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colCardCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardList = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colId_Col = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel8 = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetting)).BeginInit();
            this.panel8.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel7.Controls.Add(this.lblDocNo);
            this.panel7.Controls.Add(this.cmbUsers);
            this.panel7.Location = new System.Drawing.Point(1, 2);
            this.panel7.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(937, 41);
            this.panel7.TabIndex = 3;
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
            // dgvSetting
            // 
            this.dgvSetting.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSetting.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSetting.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSetting.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFormName,
            this.colLayoutName,
            this.colItemCode,
            this.colItemName,
            this.colItemList,
            this.colCardCode,
            this.colCardName,
            this.colCardList,
            this.colId_Col});
            this.dgvSetting.EnableHeadersVisualStyles = false;
            this.dgvSetting.Location = new System.Drawing.Point(-2, 1);
            this.dgvSetting.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvSetting.Name = "dgvSetting";
            this.dgvSetting.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvSetting.Size = new System.Drawing.Size(932, 341);
            this.dgvSetting.TabIndex = 4;
            this.dgvSetting.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetting_CellContentClick);
            this.dgvSetting.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetting_CellEnter);
            this.dgvSetting.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvSetting_RowsAdded);
            // 
            // colFormName
            // 
            this.colFormName.Frozen = true;
            this.colFormName.HeaderText = "Form Name";
            this.colFormName.Name = "colFormName";
            this.colFormName.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colFormName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colFormName.Width = 150;
            // 
            // colLayoutName
            // 
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colLayoutName.DefaultCellStyle = dataGridViewCellStyle2;
            this.colLayoutName.Frozen = true;
            this.colLayoutName.HeaderText = "Layout Name";
            this.colLayoutName.Name = "colLayoutName";
            this.colLayoutName.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colLayoutName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colLayoutName.Width = 200;
            // 
            // colItemCode
            // 
            this.colItemCode.Frozen = true;
            this.colItemCode.HeaderText = "Item Code";
            this.colItemCode.Name = "colItemCode";
            this.colItemCode.ReadOnly = true;
            this.colItemCode.Visible = false;
            // 
            // colItemName
            // 
            this.colItemName.Frozen = true;
            this.colItemName.HeaderText = "Item Name";
            this.colItemName.Name = "colItemName";
            this.colItemName.ReadOnly = true;
            this.colItemName.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colItemName.Width = 200;
            // 
            // colItemList
            // 
            this.colItemList.Frozen = true;
            this.colItemList.HeaderText = "Select Item";
            this.colItemList.Name = "colItemList";
            this.colItemList.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colItemList.Width = 60;
            // 
            // colCardCode
            // 
            this.colCardCode.HeaderText = "Card Code";
            this.colCardCode.Name = "colCardCode";
            this.colCardCode.ReadOnly = true;
            this.colCardCode.Visible = false;
            // 
            // colCardName
            // 
            this.colCardName.HeaderText = "Card Name";
            this.colCardName.Name = "colCardName";
            this.colCardName.ReadOnly = true;
            this.colCardName.Width = 200;
            // 
            // colCardList
            // 
            this.colCardList.HeaderText = "Select Card";
            this.colCardList.Name = "colCardList";
            this.colCardList.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colCardList.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colCardList.Width = 60;
            // 
            // colId_Col
            // 
            this.colId_Col.HeaderText = "Id_Col";
            this.colId_Col.Name = "colId_Col";
            this.colId_Col.ReadOnly = true;
            this.colId_Col.Visible = false;
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel8.Controls.Add(this.btnCancel);
            this.panel8.Controls.Add(this.btnAdd);
            this.panel8.Location = new System.Drawing.Point(2, 392);
            this.panel8.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(936, 49);
            this.panel8.TabIndex = 57;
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
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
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
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.dgvSetting);
            this.panel2.Location = new System.Drawing.Point(1, 45);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(937, 346);
            this.panel2.TabIndex = 58;
            // 
            // frmUserLayoutSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(916, 442);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.panel7);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmUserLayoutSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WBA - User Layout Setting";
            this.Load += new System.EventHandler(this.frmUserLayoutSetting_Load);
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetting)).EndInit();
            this.panel8.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label lblDocNo;
        private System.Windows.Forms.ComboBox cmbUsers;
        private System.Windows.Forms.DataGridView dgvSetting;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridViewComboBoxColumn colFormName;
        private System.Windows.Forms.DataGridViewComboBoxColumn colLayoutName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemName;
        private System.Windows.Forms.DataGridViewButtonColumn colItemList;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardName;
        private System.Windows.Forms.DataGridViewButtonColumn colCardList;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId_Col;
    }
}