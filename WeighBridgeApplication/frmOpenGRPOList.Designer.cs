namespace WeighBridgeApplication
{
    partial class frmOpenGRPOList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOpenGRPOList));
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.dgvOpenGRPOS = new System.Windows.Forms.DataGridView();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.cmbOperator = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cmbSearchBy = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearchBy = new System.Windows.Forms.Label();
            this.colSRNO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGRPONo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGRPODate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGRPODocEntry = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGRPOQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGRPOBalQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhsCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhsName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUomCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDENSITYCALCULATION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurchasePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverCNIC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverTel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverAdd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenGRPOS)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.dgvOpenGRPOS);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(0, 38);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox5.Size = new System.Drawing.Size(1061, 408);
            this.groupBox5.TabIndex = 1;
            this.groupBox5.TabStop = false;
            // 
            // dgvOpenGRPOS
            // 
            this.dgvOpenGRPOS.AllowUserToAddRows = false;
            this.dgvOpenGRPOS.AllowUserToDeleteRows = false;
            this.dgvOpenGRPOS.AllowUserToOrderColumns = true;
            this.dgvOpenGRPOS.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOpenGRPOS.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOpenGRPOS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOpenGRPOS.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSRNO,
            this.colGRPONo,
            this.colGRPODate,
            this.colGRPODocEntry,
            this.colCardCode,
            this.colCardName,
            this.colLineNum,
            this.colItemCode,
            this.colItemName,
            this.colGRPOQty,
            this.colGRPOBalQty,
            this.colWhsCode,
            this.colWhsName,
            this.colUomCode,
            this.colDENSITYCALCULATION,
            this.colPurchasePrice,
            this.colDriverName,
            this.colVehicleNo,
            this.colDriverCNIC,
            this.colDriverTel,
            this.colDriverAdd});
            this.dgvOpenGRPOS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOpenGRPOS.EnableHeadersVisualStyles = false;
            this.dgvOpenGRPOS.Location = new System.Drawing.Point(2, 14);
            this.dgvOpenGRPOS.Margin = new System.Windows.Forms.Padding(2);
            this.dgvOpenGRPOS.Name = "dgvOpenGRPOS";
            this.dgvOpenGRPOS.ReadOnly = true;
            this.dgvOpenGRPOS.RowHeadersVisible = false;
            this.dgvOpenGRPOS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOpenGRPOS.Size = new System.Drawing.Size(1057, 392);
            this.dgvOpenGRPOS.TabIndex = 0;
            this.dgvOpenGRPOS.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOpenGRPOS_CellDoubleClick);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.cmbOperator);
            this.groupBox4.Controls.Add(this.btnRefresh);
            this.groupBox4.Controls.Add(this.cmbSearchBy);
            this.groupBox4.Controls.Add(this.btnSearch);
            this.groupBox4.Controls.Add(this.txtSearch);
            this.groupBox4.Controls.Add(this.lblSearchBy);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox4.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(0, 0);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox4.Size = new System.Drawing.Size(1061, 38);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            // 
            // cmbOperator
            // 
            this.cmbOperator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOperator.FormattingEnabled = true;
            this.cmbOperator.Items.AddRange(new object[] {
            "SO No",
            "Item Name",
            "Customer Name",
            "Customer Ref."});
            this.cmbOperator.Location = new System.Drawing.Point(392, 11);
            this.cmbOperator.Name = "cmbOperator";
            this.cmbOperator.Size = new System.Drawing.Size(101, 21);
            this.cmbOperator.TabIndex = 3;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRefresh.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnRefresh.Location = new System.Drawing.Point(627, 6);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(124, 29);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Show All";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnReferesh_Click);
            // 
            // cmbSearchBy
            // 
            this.cmbSearchBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchBy.FormattingEnabled = true;
            this.cmbSearchBy.Items.AddRange(new object[] {
            "GRPO No",
            "Item Name",
            "Vendor Name"});
            this.cmbSearchBy.Location = new System.Drawing.Point(224, 11);
            this.cmbSearchBy.Margin = new System.Windows.Forms.Padding(2);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(164, 21);
            this.cmbSearchBy.TabIndex = 2;
            this.cmbSearchBy.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbSearchBy_KeyPress);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSearch.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnSearch.Location = new System.Drawing.Point(532, 6);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(92, 29);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(112, 11);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(107, 19);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearch_KeyPress);
            // 
            // lblSearchBy
            // 
            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchBy.Location = new System.Drawing.Point(26, 14);
            this.lblSearchBy.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.Size = new System.Drawing.Size(61, 14);
            this.lblSearchBy.TabIndex = 0;
            this.lblSearchBy.Text = "Search By";
            // 
            // colSRNO
            // 
            this.colSRNO.HeaderText = "Sr#";
            this.colSRNO.Name = "colSRNO";
            this.colSRNO.ReadOnly = true;
            this.colSRNO.Width = 50;
            // 
            // colGRPONo
            // 
            this.colGRPONo.HeaderText = "GRPO #";
            this.colGRPONo.Name = "colGRPONo";
            this.colGRPONo.ReadOnly = true;
            this.colGRPONo.Width = 92;
            // 
            // colGRPODate
            // 
            this.colGRPODate.HeaderText = "GRPO Date";
            this.colGRPODate.Name = "colGRPODate";
            this.colGRPODate.ReadOnly = true;
            this.colGRPODate.Width = 60;
            // 
            // colGRPODocEntry
            // 
            this.colGRPODocEntry.HeaderText = "GRPO DocEntry";
            this.colGRPODocEntry.Name = "colGRPODocEntry";
            this.colGRPODocEntry.ReadOnly = true;
            this.colGRPODocEntry.Visible = false;
            this.colGRPODocEntry.Width = 65;
            // 
            // colCardCode
            // 
            this.colCardCode.HeaderText = "Vendor Code";
            this.colCardCode.Name = "colCardCode";
            this.colCardCode.ReadOnly = true;
            this.colCardCode.Visible = false;
            this.colCardCode.Width = 92;
            // 
            // colCardName
            // 
            this.colCardName.HeaderText = "Vendor Name";
            this.colCardName.Name = "colCardName";
            this.colCardName.ReadOnly = true;
            this.colCardName.Width = 150;
            // 
            // colLineNum
            // 
            this.colLineNum.HeaderText = "Line #";
            this.colLineNum.Name = "colLineNum";
            this.colLineNum.ReadOnly = true;
            this.colLineNum.Visible = false;
            this.colLineNum.Width = 50;
            // 
            // colItemCode
            // 
            this.colItemCode.HeaderText = "Item Code";
            this.colItemCode.Name = "colItemCode";
            this.colItemCode.ReadOnly = true;
            this.colItemCode.Visible = false;
            this.colItemCode.Width = 92;
            // 
            // colItemName
            // 
            this.colItemName.HeaderText = "Item Name";
            this.colItemName.Name = "colItemName";
            this.colItemName.ReadOnly = true;
            this.colItemName.Width = 150;
            // 
            // colGRPOQty
            // 
            this.colGRPOQty.HeaderText = "GRPO Qty";
            this.colGRPOQty.Name = "colGRPOQty";
            this.colGRPOQty.ReadOnly = true;
            this.colGRPOQty.Width = 93;
            // 
            // colGRPOBalQty
            // 
            this.colGRPOBalQty.HeaderText = "GRPO Remaining Qty";
            this.colGRPOBalQty.Name = "colGRPOBalQty";
            this.colGRPOBalQty.ReadOnly = true;
            this.colGRPOBalQty.Width = 92;
            // 
            // colWhsCode
            // 
            this.colWhsCode.HeaderText = "Whs Code";
            this.colWhsCode.Name = "colWhsCode";
            this.colWhsCode.ReadOnly = true;
            this.colWhsCode.Visible = false;
            this.colWhsCode.Width = 93;
            // 
            // colWhsName
            // 
            this.colWhsName.HeaderText = "Whs Name";
            this.colWhsName.Name = "colWhsName";
            this.colWhsName.ReadOnly = true;
            // 
            // colUomCode
            // 
            this.colUomCode.HeaderText = "Uom Code";
            this.colUomCode.Name = "colUomCode";
            this.colUomCode.ReadOnly = true;
            this.colUomCode.Visible = false;
            // 
            // colDENSITYCALCULATION
            // 
            this.colDENSITYCALCULATION.HeaderText = "Density Calculation";
            this.colDENSITYCALCULATION.Name = "colDENSITYCALCULATION";
            this.colDENSITYCALCULATION.ReadOnly = true;
            this.colDENSITYCALCULATION.Visible = false;
            // 
            // colPurchasePrice
            // 
            this.colPurchasePrice.HeaderText = "Purchase Price";
            this.colPurchasePrice.Name = "colPurchasePrice";
            this.colPurchasePrice.ReadOnly = true;
            this.colPurchasePrice.Visible = false;
            // 
            // colDriverName
            // 
            this.colDriverName.HeaderText = "Driver Name";
            this.colDriverName.Name = "colDriverName";
            this.colDriverName.ReadOnly = true;
            // 
            // colVehicleNo
            // 
            this.colVehicleNo.HeaderText = "Vehicle No";
            this.colVehicleNo.Name = "colVehicleNo";
            this.colVehicleNo.ReadOnly = true;
            // 
            // colDriverCNIC
            // 
            this.colDriverCNIC.HeaderText = "DriverCNIC";
            this.colDriverCNIC.Name = "colDriverCNIC";
            this.colDriverCNIC.ReadOnly = true;
            this.colDriverCNIC.Visible = false;
            // 
            // colDriverTel
            // 
            this.colDriverTel.HeaderText = "DriverTel";
            this.colDriverTel.Name = "colDriverTel";
            this.colDriverTel.ReadOnly = true;
            this.colDriverTel.Visible = false;
            // 
            // colDriverAdd
            // 
            this.colDriverAdd.HeaderText = "DriverAdd";
            this.colDriverAdd.Name = "colDriverAdd";
            this.colDriverAdd.ReadOnly = true;
            this.colDriverAdd.Visible = false;
            // 
            // frmOpenGRPOList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1061, 446);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmOpenGRPOList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Open GRPO List";
            this.Load += new System.EventHandler(this.frmOpenGRPOList_Load);
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenGRPOS)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.DataGridView dgvOpenGRPOS;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ComboBox cmbSearchBy;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearchBy;
        private System.Windows.Forms.ComboBox cmbOperator;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSRNO;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGRPONo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGRPODate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGRPODocEntry;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGRPOQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGRPOBalQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhsCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhsName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUomCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDENSITYCALCULATION;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchasePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverCNIC;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverTel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverAdd;
    }
}