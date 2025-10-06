namespace WeighBridgeApplication
{
    partial class frmOpenDeliveryList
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
            this.dgvOpenDeliveries = new System.Windows.Forms.DataGridView();
            this.colSRNO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDelNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDelDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDelDocEntry = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDelQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDelBalQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhsCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhsName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUomCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDENSITYCALCULATION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalesPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lblSearchBy = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.cmbSearchBy = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cmbOperator = new System.Windows.Forms.ComboBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnMoveToReturn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenDeliveries)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvOpenDeliveries
            // 
            this.dgvOpenDeliveries.AllowUserToAddRows = false;
            this.dgvOpenDeliveries.AllowUserToDeleteRows = false;
            this.dgvOpenDeliveries.AllowUserToOrderColumns = true;
            this.dgvOpenDeliveries.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOpenDeliveries.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOpenDeliveries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOpenDeliveries.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSRNO,
            this.colDelNo,
            this.colDelDate,
            this.colDelDocEntry,
            this.colCardCode,
            this.colCardName,
            this.colLineNum,
            this.colItemName,
            this.colDelQty,
            this.colDelBalQty,
            this.colItemCode,
            this.colWhsCode,
            this.colWhsName,
            this.colUomCode,
            this.colDENSITYCALCULATION,
            this.colSalesPrice,
            this.colDriverName,
            this.colVehicleNo});
            this.dgvOpenDeliveries.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOpenDeliveries.EnableHeadersVisualStyles = false;
            this.dgvOpenDeliveries.Location = new System.Drawing.Point(2, 15);
            this.dgvOpenDeliveries.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dgvOpenDeliveries.Name = "dgvOpenDeliveries";
            this.dgvOpenDeliveries.ReadOnly = true;
            this.dgvOpenDeliveries.RowHeadersVisible = false;
            this.dgvOpenDeliveries.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOpenDeliveries.Size = new System.Drawing.Size(1013, 635);
            this.dgvOpenDeliveries.TabIndex = 0;
            this.dgvOpenDeliveries.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOpenDeliveries_CellContentDoubleClick);
            // 
            // colSRNO
            // 
            this.colSRNO.HeaderText = "Sr#";
            this.colSRNO.Name = "colSRNO";
            this.colSRNO.ReadOnly = true;
            this.colSRNO.Width = 35;
            // 
            // colDelNo
            // 
            this.colDelNo.HeaderText = "Delivery #";
            this.colDelNo.Name = "colDelNo";
            this.colDelNo.ReadOnly = true;
            this.colDelNo.Width = 60;
            // 
            // colDelDate
            // 
            this.colDelDate.HeaderText = "Delivery Date";
            this.colDelDate.Name = "colDelDate";
            this.colDelDate.ReadOnly = true;
            this.colDelDate.Width = 65;
            // 
            // colDelDocEntry
            // 
            this.colDelDocEntry.HeaderText = "Delivery DocEntry";
            this.colDelDocEntry.Name = "colDelDocEntry";
            this.colDelDocEntry.ReadOnly = true;
            this.colDelDocEntry.Visible = false;
            this.colDelDocEntry.Width = 65;
            // 
            // colCardCode
            // 
            this.colCardCode.HeaderText = "Customer Code";
            this.colCardCode.Name = "colCardCode";
            this.colCardCode.ReadOnly = true;
            this.colCardCode.Width = 80;
            // 
            // colCardName
            // 
            this.colCardName.HeaderText = "Customer Name";
            this.colCardName.Name = "colCardName";
            this.colCardName.ReadOnly = true;
            // 
            // colLineNum
            // 
            this.colLineNum.HeaderText = "Line #";
            this.colLineNum.Name = "colLineNum";
            this.colLineNum.ReadOnly = true;
            this.colLineNum.Visible = false;
            this.colLineNum.Width = 50;
            // 
            // colItemName
            // 
            this.colItemName.HeaderText = "Item Name";
            this.colItemName.Name = "colItemName";
            this.colItemName.ReadOnly = true;
            // 
            // colDelQty
            // 
            this.colDelQty.HeaderText = "Delivery Qty";
            this.colDelQty.Name = "colDelQty";
            this.colDelQty.ReadOnly = true;
            this.colDelQty.Width = 70;
            // 
            // colDelBalQty
            // 
            this.colDelBalQty.HeaderText = "Delivery Remaining Qty";
            this.colDelBalQty.Name = "colDelBalQty";
            this.colDelBalQty.ReadOnly = true;
            this.colDelBalQty.Width = 75;
            // 
            // colItemCode
            // 
            this.colItemCode.HeaderText = "Item Code";
            this.colItemCode.Name = "colItemCode";
            this.colItemCode.ReadOnly = true;
            this.colItemCode.Width = 80;
            // 
            // colWhsCode
            // 
            this.colWhsCode.HeaderText = "Whs Code";
            this.colWhsCode.Name = "colWhsCode";
            this.colWhsCode.ReadOnly = true;
            this.colWhsCode.Visible = false;
            this.colWhsCode.Width = 65;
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
            // colSalesPrice
            // 
            this.colSalesPrice.HeaderText = "Sales Price";
            this.colSalesPrice.Name = "colSalesPrice";
            this.colSalesPrice.ReadOnly = true;
            this.colSalesPrice.Visible = false;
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
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.dgvOpenDeliveries);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(0, 46);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupBox5.Size = new System.Drawing.Size(1017, 653);
            this.groupBox5.TabIndex = 1;
            this.groupBox5.TabStop = false;
            // 
            // lblSearchBy
            // 
            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchBy.Location = new System.Drawing.Point(26, 17);
            this.lblSearchBy.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.Size = new System.Drawing.Size(61, 14);
            this.lblSearchBy.TabIndex = 0;
            this.lblSearchBy.Text = "Search By";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(112, 14);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(107, 19);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearch_KeyPress);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSearch.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnSearch.Location = new System.Drawing.Point(515, 8);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(92, 36);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // cmbSearchBy
            // 
            this.cmbSearchBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchBy.FormattingEnabled = true;
            this.cmbSearchBy.Items.AddRange(new object[] {
            "Delivery No",
            "Item Name",
            "Vendor Name"});
            this.cmbSearchBy.Location = new System.Drawing.Point(224, 14);
            this.cmbSearchBy.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(151, 21);
            this.cmbSearchBy.TabIndex = 2;
            this.cmbSearchBy.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbSearchBy_KeyPress);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRefresh.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnRefresh.Location = new System.Drawing.Point(610, 8);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(124, 36);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Show All";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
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
            this.cmbOperator.Location = new System.Drawing.Point(381, 14);
            this.cmbOperator.Name = "cmbOperator";
            this.cmbOperator.Size = new System.Drawing.Size(101, 21);
            this.cmbOperator.TabIndex = 3;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnMoveToReturn);
            this.groupBox4.Controls.Add(this.cmbOperator);
            this.groupBox4.Controls.Add(this.btnRefresh);
            this.groupBox4.Controls.Add(this.cmbSearchBy);
            this.groupBox4.Controls.Add(this.btnSearch);
            this.groupBox4.Controls.Add(this.txtSearch);
            this.groupBox4.Controls.Add(this.lblSearchBy);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox4.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(0, 0);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupBox4.Size = new System.Drawing.Size(1017, 46);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            // 
            // btnMoveToReturn
            // 
            this.btnMoveToReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnMoveToReturn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMoveToReturn.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMoveToReturn.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnMoveToReturn.Location = new System.Drawing.Point(748, 8);
            this.btnMoveToReturn.Name = "btnMoveToReturn";
            this.btnMoveToReturn.Size = new System.Drawing.Size(148, 36);
            this.btnMoveToReturn.TabIndex = 7;
            this.btnMoveToReturn.Text = "Move To Return";
            this.btnMoveToReturn.UseVisualStyleBackColor = false;
            this.btnMoveToReturn.Click += new System.EventHandler(this.btnMoveToReturn_Click);
            // 
            // frmOpenDeliveryList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(5F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1017, 699);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Font = new System.Drawing.Font("Arial Narrow", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "frmOpenDeliveryList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Open Delivery List";
            this.Load += new System.EventHandler(this.frmOpenDeliveryList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenDeliveries)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvOpenDeliveries;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSRNO;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDelNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDelDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDelDocEntry;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDelQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDelBalQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhsCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhsName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUomCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDENSITYCALCULATION;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleNo;
        private System.Windows.Forms.Label lblSearchBy;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ComboBox cmbSearchBy;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ComboBox cmbOperator;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnMoveToReturn;
    }
}