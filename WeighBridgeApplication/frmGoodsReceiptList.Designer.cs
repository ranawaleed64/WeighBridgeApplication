namespace WeighBridgeApplication
{
    partial class frmGoodsReceiptList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGoodsReceiptList));
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.dgvGoodsReceipt = new System.Windows.Forms.DataGridView();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cmbSearchBy = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearchBy = new System.Windows.Forms.Label();
            this.colSRNO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScale = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrossWeightKG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrossWeightTons = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTareWeightKG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTareWeightTons = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetWeightKG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetWeightTons = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleArrDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleArrTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleDischDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleDischTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarks1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarks2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatusRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhsCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhsName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSAPNO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGoodsReceipt)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.dgvGoodsReceipt);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(0, 56);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(1148, 639);
            this.groupBox5.TabIndex = 1;
            this.groupBox5.TabStop = false;
            // 
            // dgvGoodsReceipt
            // 
            this.dgvGoodsReceipt.AllowUserToAddRows = false;
            this.dgvGoodsReceipt.AllowUserToDeleteRows = false;
            this.dgvGoodsReceipt.AllowUserToOrderColumns = true;
            this.dgvGoodsReceipt.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvGoodsReceipt.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvGoodsReceipt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGoodsReceipt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSRNO,
            this.colDocNo,
            this.colDocDate,
            this.colScale,
            this.colStatus,
            this.colVehicleNo,
            this.colDriverName,
            this.colGrossWeightKG,
            this.colGrossWeightTons,
            this.colTareWeightKG,
            this.colTareWeightTons,
            this.colNetWeightKG,
            this.colNetWeightTons,
            this.colVehicleArrDate,
            this.colVehicleArrTime,
            this.colVehicleDischDate,
            this.colVehicleDischTime,
            this.colRemarks1,
            this.colRemarks2,
            this.colStatusRemarks,
            this.colWhsCode,
            this.colWhsName,
            this.colSAPNO});
            this.dgvGoodsReceipt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGoodsReceipt.EnableHeadersVisualStyles = false;
            this.dgvGoodsReceipt.Location = new System.Drawing.Point(3, 18);
            this.dgvGoodsReceipt.Name = "dgvGoodsReceipt";
            this.dgvGoodsReceipt.ReadOnly = true;
            this.dgvGoodsReceipt.RowHeadersVisible = false;
            this.dgvGoodsReceipt.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGoodsReceipt.Size = new System.Drawing.Size(1142, 618);
            this.dgvGoodsReceipt.TabIndex = 0;
            this.dgvGoodsReceipt.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDelivery_CellDoubleClick);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnRefresh);
            this.groupBox4.Controls.Add(this.cmbSearchBy);
            this.groupBox4.Controls.Add(this.btnSearch);
            this.groupBox4.Controls.Add(this.txtSearch);
            this.groupBox4.Controls.Add(this.lblSearchBy);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox4.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(0, 0);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(1148, 56);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRefresh.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnRefresh.Location = new System.Drawing.Point(627, 23);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(160, 27);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Show All";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // cmbSearchBy
            // 
            this.cmbSearchBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchBy.FormattingEnabled = true;
            this.cmbSearchBy.Items.AddRange(new object[] {
            "Doc No",
            "SO No",
            "Item Name",
            "Customer Name",
            "Vehicle No",
            "Driver Name"});
            this.cmbSearchBy.Location = new System.Drawing.Point(262, 23);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(118, 24);
            this.cmbSearchBy.TabIndex = 2;
            this.cmbSearchBy.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbSearchBy_KeyPress);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSearch.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnSearch.Location = new System.Drawing.Point(498, 23);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(123, 27);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(117, 23);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(139, 22);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearch_KeyPress);
            // 
            // lblSearchBy
            // 
            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchBy.Location = new System.Drawing.Point(16, 27);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.Size = new System.Drawing.Size(78, 16);
            this.lblSearchBy.TabIndex = 0;
            this.lblSearchBy.Text = "Search By";
            // 
            // colSRNO
            // 
            this.colSRNO.HeaderText = "Sr#";
            this.colSRNO.Name = "colSRNO";
            this.colSRNO.ReadOnly = true;
            this.colSRNO.Width = 35;
            // 
            // colDocNo
            // 
            this.colDocNo.HeaderText = "Doc #";
            this.colDocNo.Name = "colDocNo";
            this.colDocNo.ReadOnly = true;
            this.colDocNo.Width = 80;
            // 
            // colDocDate
            // 
            this.colDocDate.HeaderText = "Doc Date";
            this.colDocDate.Name = "colDocDate";
            this.colDocDate.ReadOnly = true;
            // 
            // colScale
            // 
            this.colScale.HeaderText = "Scale";
            this.colScale.Name = "colScale";
            this.colScale.ReadOnly = true;
            this.colScale.Visible = false;
            this.colScale.Width = 60;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Width = 65;
            // 
            // colVehicleNo
            // 
            this.colVehicleNo.HeaderText = "Vehicle No";
            this.colVehicleNo.Name = "colVehicleNo";
            this.colVehicleNo.ReadOnly = true;
            this.colVehicleNo.Width = 150;
            // 
            // colDriverName
            // 
            this.colDriverName.HeaderText = "Driver Name";
            this.colDriverName.Name = "colDriverName";
            this.colDriverName.ReadOnly = true;
            this.colDriverName.Width = 180;
            // 
            // colGrossWeightKG
            // 
            this.colGrossWeightKG.HeaderText = "Gross Weight KG";
            this.colGrossWeightKG.Name = "colGrossWeightKG";
            this.colGrossWeightKG.ReadOnly = true;
            this.colGrossWeightKG.Width = 90;
            // 
            // colGrossWeightTons
            // 
            this.colGrossWeightTons.HeaderText = "Gross Weight Tons";
            this.colGrossWeightTons.Name = "colGrossWeightTons";
            this.colGrossWeightTons.ReadOnly = true;
            this.colGrossWeightTons.Visible = false;
            this.colGrossWeightTons.Width = 65;
            // 
            // colTareWeightKG
            // 
            this.colTareWeightKG.HeaderText = "Tare Weight KG";
            this.colTareWeightKG.Name = "colTareWeightKG";
            this.colTareWeightKG.ReadOnly = true;
            this.colTareWeightKG.Width = 90;
            // 
            // colTareWeightTons
            // 
            this.colTareWeightTons.HeaderText = "Tare Weight Tons";
            this.colTareWeightTons.Name = "colTareWeightTons";
            this.colTareWeightTons.ReadOnly = true;
            this.colTareWeightTons.Visible = false;
            this.colTareWeightTons.Width = 65;
            // 
            // colNetWeightKG
            // 
            this.colNetWeightKG.HeaderText = "Net Weight KG";
            this.colNetWeightKG.Name = "colNetWeightKG";
            this.colNetWeightKG.ReadOnly = true;
            this.colNetWeightKG.Width = 90;
            // 
            // colNetWeightTons
            // 
            this.colNetWeightTons.HeaderText = "Net Weight Tons";
            this.colNetWeightTons.Name = "colNetWeightTons";
            this.colNetWeightTons.ReadOnly = true;
            this.colNetWeightTons.Visible = false;
            this.colNetWeightTons.Width = 65;
            // 
            // colVehicleArrDate
            // 
            this.colVehicleArrDate.HeaderText = "Vehicle Arrival Date";
            this.colVehicleArrDate.Name = "colVehicleArrDate";
            this.colVehicleArrDate.ReadOnly = true;
            this.colVehicleArrDate.Visible = false;
            this.colVehicleArrDate.Width = 65;
            // 
            // colVehicleArrTime
            // 
            this.colVehicleArrTime.HeaderText = "Vehicle Arrival Time";
            this.colVehicleArrTime.Name = "colVehicleArrTime";
            this.colVehicleArrTime.ReadOnly = true;
            this.colVehicleArrTime.Visible = false;
            this.colVehicleArrTime.Width = 65;
            // 
            // colVehicleDischDate
            // 
            this.colVehicleDischDate.HeaderText = "Vehicle Discharge Time";
            this.colVehicleDischDate.Name = "colVehicleDischDate";
            this.colVehicleDischDate.ReadOnly = true;
            this.colVehicleDischDate.Visible = false;
            this.colVehicleDischDate.Width = 65;
            // 
            // colVehicleDischTime
            // 
            this.colVehicleDischTime.HeaderText = "Vehicle Discharge Time";
            this.colVehicleDischTime.Name = "colVehicleDischTime";
            this.colVehicleDischTime.ReadOnly = true;
            this.colVehicleDischTime.Visible = false;
            this.colVehicleDischTime.Width = 65;
            // 
            // colRemarks1
            // 
            this.colRemarks1.HeaderText = "Remarks1";
            this.colRemarks1.Name = "colRemarks1";
            this.colRemarks1.ReadOnly = true;
            this.colRemarks1.Visible = false;
            // 
            // colRemarks2
            // 
            this.colRemarks2.HeaderText = "Remarks 2";
            this.colRemarks2.Name = "colRemarks2";
            this.colRemarks2.ReadOnly = true;
            this.colRemarks2.Visible = false;
            // 
            // colStatusRemarks
            // 
            this.colStatusRemarks.HeaderText = "Status Remarks";
            this.colStatusRemarks.Name = "colStatusRemarks";
            this.colStatusRemarks.ReadOnly = true;
            this.colStatusRemarks.Visible = false;
            // 
            // colWhsCode
            // 
            this.colWhsCode.HeaderText = "Whs Code";
            this.colWhsCode.Name = "colWhsCode";
            this.colWhsCode.ReadOnly = true;
            this.colWhsCode.Visible = false;
            // 
            // colWhsName
            // 
            this.colWhsName.HeaderText = "Whs Name";
            this.colWhsName.Name = "colWhsName";
            this.colWhsName.ReadOnly = true;
            this.colWhsName.Width = 150;
            // 
            // colSAPNO
            // 
            this.colSAPNO.HeaderText = "SAP No";
            this.colSAPNO.Name = "colSAPNO";
            this.colSAPNO.ReadOnly = true;
            // 
            // frmGoodsReceiptList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 695);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmGoodsReceiptList";
            this.Text = "Goods Receipt List";
            this.Load += new System.EventHandler(this.frmGoodsReceiptList_Load);
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGoodsReceipt)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.DataGridView dgvGoodsReceipt;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ComboBox cmbSearchBy;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearchBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSRNO;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScale;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrossWeightKG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrossWeightTons;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTareWeightKG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTareWeightTons;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetWeightKG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetWeightTons;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleArrDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleArrTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleDischDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleDischTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatusRemarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhsCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhsName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSAPNO;
    }
}