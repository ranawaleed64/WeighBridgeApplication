namespace WeighBridgeApplication
{
    partial class frmGoodsReturnList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGoodsReturnList));
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.dgvGrpo = new System.Windows.Forms.DataGridView();
            this.colSRNO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScale = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGRPONo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGRPODate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGRPOQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGRPOBalQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.colVehicleDisDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleDisTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarks1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarks2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatusRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhsCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhsName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVendorDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVendorQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cmbSearchBy = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearchBy = new System.Windows.Forms.Label();
            this.cmbOperator = new System.Windows.Forms.ComboBox();
            this.lblDateTo = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.lblDateFrom = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrpo)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.dgvGrpo);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(0, 61);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox5.Size = new System.Drawing.Size(926, 507);
            this.groupBox5.TabIndex = 1;
            this.groupBox5.TabStop = false;
            // 
            // dgvGrpo
            // 
            this.dgvGrpo.AllowUserToAddRows = false;
            this.dgvGrpo.AllowUserToDeleteRows = false;
            this.dgvGrpo.AllowUserToOrderColumns = true;
            this.dgvGrpo.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvGrpo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvGrpo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGrpo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSRNO,
            this.colDocNo,
            this.colDocDate,
            this.colScale,
            this.colStatus,
            this.colGRPONo,
            this.colGRPODate,
            this.colCardCode,
            this.colCardName,
            this.colItemCode,
            this.colItemName,
            this.colGRPOQty,
            this.colGRPOBalQty,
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
            this.colVehicleDisDate,
            this.colVehicleDisTime,
            this.colRemarks1,
            this.colRemarks2,
            this.colStatusRemarks,
            this.colWhsCode,
            this.colWhsName,
            this.colVendorDate,
            this.colVendorQty});
            this.dgvGrpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGrpo.EnableHeadersVisualStyles = false;
            this.dgvGrpo.Location = new System.Drawing.Point(2, 14);
            this.dgvGrpo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvGrpo.Name = "dgvGrpo";
            this.dgvGrpo.ReadOnly = true;
            this.dgvGrpo.RowHeadersVisible = false;
            this.dgvGrpo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGrpo.Size = new System.Drawing.Size(922, 491);
            this.dgvGrpo.TabIndex = 0;
            this.dgvGrpo.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrpo_CellDoubleClick);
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
            this.colDocDate.Width = 65;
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
            // colGRPONo
            // 
            this.colGRPONo.HeaderText = "GRPO #";
            this.colGRPONo.Name = "colGRPONo";
            this.colGRPONo.ReadOnly = true;
            this.colGRPONo.Width = 65;
            // 
            // colGRPODate
            // 
            this.colGRPODate.HeaderText = "GRPO Date";
            this.colGRPODate.Name = "colGRPODate";
            this.colGRPODate.ReadOnly = true;
            this.colGRPODate.Width = 65;
            // 
            // colCardCode
            // 
            this.colCardCode.HeaderText = "Vendor Code";
            this.colCardCode.Name = "colCardCode";
            this.colCardCode.ReadOnly = true;
            this.colCardCode.Visible = false;
            this.colCardCode.Width = 65;
            // 
            // colCardName
            // 
            this.colCardName.HeaderText = "Vendor Name";
            this.colCardName.Name = "colCardName";
            this.colCardName.ReadOnly = true;
            // 
            // colItemCode
            // 
            this.colItemCode.HeaderText = "Item Code";
            this.colItemCode.Name = "colItemCode";
            this.colItemCode.ReadOnly = true;
            this.colItemCode.Visible = false;
            // 
            // colItemName
            // 
            this.colItemName.HeaderText = "Item Name";
            this.colItemName.Name = "colItemName";
            this.colItemName.ReadOnly = true;
            // 
            // colGRPOQty
            // 
            this.colGRPOQty.HeaderText = "GRPO Qty";
            this.colGRPOQty.Name = "colGRPOQty";
            this.colGRPOQty.ReadOnly = true;
            this.colGRPOQty.Width = 70;
            // 
            // colGRPOBalQty
            // 
            this.colGRPOBalQty.HeaderText = "GRPO Bal Qty";
            this.colGRPOBalQty.Name = "colGRPOBalQty";
            this.colGRPOBalQty.ReadOnly = true;
            this.colGRPOBalQty.Visible = false;
            this.colGRPOBalQty.Width = 65;
            // 
            // colVehicleNo
            // 
            this.colVehicleNo.HeaderText = "Vehicle No";
            this.colVehicleNo.Name = "colVehicleNo";
            this.colVehicleNo.ReadOnly = true;
            this.colVehicleNo.Width = 75;
            // 
            // colDriverName
            // 
            this.colDriverName.HeaderText = "Driver Name";
            this.colDriverName.Name = "colDriverName";
            this.colDriverName.ReadOnly = true;
            this.colDriverName.Width = 150;
            // 
            // colGrossWeightKG
            // 
            this.colGrossWeightKG.HeaderText = "Gross Weight KG";
            this.colGrossWeightKG.Name = "colGrossWeightKG";
            this.colGrossWeightKG.ReadOnly = true;
            this.colGrossWeightKG.Width = 70;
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
            this.colTareWeightKG.Width = 70;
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
            this.colNetWeightKG.Width = 70;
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
            // colVehicleDisDate
            // 
            this.colVehicleDisDate.HeaderText = "Vehicle Discharge Date";
            this.colVehicleDisDate.Name = "colVehicleDisDate";
            this.colVehicleDisDate.ReadOnly = true;
            this.colVehicleDisDate.Visible = false;
            this.colVehicleDisDate.Width = 65;
            // 
            // colVehicleDisTime
            // 
            this.colVehicleDisTime.HeaderText = "Vehicle Discharge Time";
            this.colVehicleDisTime.Name = "colVehicleDisTime";
            this.colVehicleDisTime.ReadOnly = true;
            this.colVehicleDisTime.Visible = false;
            this.colVehicleDisTime.Width = 65;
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
            this.colWhsName.Visible = false;
            this.colWhsName.Width = 200;
            // 
            // colVendorDate
            // 
            this.colVendorDate.HeaderText = "Vendor Date";
            this.colVendorDate.Name = "colVendorDate";
            this.colVendorDate.ReadOnly = true;
            this.colVendorDate.Visible = false;
            this.colVendorDate.Width = 65;
            // 
            // colVendorQty
            // 
            this.colVendorQty.HeaderText = "Vendor Qty";
            this.colVendorQty.Name = "colVendorQty";
            this.colVendorQty.ReadOnly = true;
            this.colVendorQty.Visible = false;
            this.colVendorQty.Width = 65;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.cmbOperator);
            this.groupBox4.Controls.Add(this.lblDateTo);
            this.groupBox4.Controls.Add(this.dtpDateTo);
            this.groupBox4.Controls.Add(this.lblDateFrom);
            this.groupBox4.Controls.Add(this.dtpDateFrom);
            this.groupBox4.Controls.Add(this.btnRefresh);
            this.groupBox4.Controls.Add(this.cmbSearchBy);
            this.groupBox4.Controls.Add(this.btnSearch);
            this.groupBox4.Controls.Add(this.txtSearch);
            this.groupBox4.Controls.Add(this.lblSearchBy);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox4.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(0, 0);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox4.Size = new System.Drawing.Size(926, 61);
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
            this.btnRefresh.Location = new System.Drawing.Point(603, 35);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 20);
            this.btnRefresh.TabIndex = 9;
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
            "PO No",
            "Item Name",
            "Vendor Name"});
            this.cmbSearchBy.Location = new System.Drawing.Point(220, 35);
            this.cmbSearchBy.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(174, 21);
            this.cmbSearchBy.TabIndex = 6;
            this.cmbSearchBy.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbSearchBy_KeyPress);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSearch.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnSearch.Location = new System.Drawing.Point(507, 35);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(92, 20);
            this.btnSearch.TabIndex = 8;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(112, 35);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(105, 21);
            this.txtSearch.TabIndex = 5;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearch_KeyPress);
            // 
            // lblSearchBy
            // 
            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchBy.Location = new System.Drawing.Point(12, 37);
            this.lblSearchBy.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.Size = new System.Drawing.Size(61, 14);
            this.lblSearchBy.TabIndex = 4;
            this.lblSearchBy.Text = "Search By";
            // 
            // cmbOperator
            // 
            this.cmbOperator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOperator.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOperator.FormattingEnabled = true;
            this.cmbOperator.Items.AddRange(new object[] {
            "SO No",
            "Item Name",
            "Customer Name",
            "Customer Ref."});
            this.cmbOperator.Location = new System.Drawing.Point(399, 35);
            this.cmbOperator.Name = "cmbOperator";
            this.cmbOperator.Size = new System.Drawing.Size(101, 22);
            this.cmbOperator.TabIndex = 7;
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblDateTo.ForeColor = System.Drawing.Color.Black;
            this.lblDateTo.Location = new System.Drawing.Point(251, 10);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(47, 14);
            this.lblDateTo.TabIndex = 2;
            this.lblDateTo.Text = "Date To";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "dd/MM/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Arial", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(323, 6);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(105, 21);
            this.dtpDateTo.TabIndex = 3;
            this.dtpDateTo.ValueChanged += new System.EventHandler(this.dtpDateTo_ValueChanged);
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblDateFrom.ForeColor = System.Drawing.Color.Black;
            this.lblDateFrom.Location = new System.Drawing.Point(14, 10);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(63, 14);
            this.lblDateFrom.TabIndex = 0;
            this.lblDateFrom.Text = "Date From";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Arial", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(113, 6);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(105, 21);
            this.dtpDateFrom.TabIndex = 1;
            this.dtpDateFrom.ValueChanged += new System.EventHandler(this.dtpDateFrom_ValueChanged);
            // 
            // frmGoodsReturnList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(926, 568);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmGoodsReturnList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Goods Return List";
            this.Load += new System.EventHandler(this.frmGoodsReturnList_Load);
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrpo)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.DataGridView dgvGrpo;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colGRPONo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGRPODate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGRPOQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGRPOBalQty;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleDisDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleDisTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatusRemarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhsCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhsName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVendorDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVendorQty;
        private System.Windows.Forms.ComboBox cmbOperator;
        private System.Windows.Forms.Label lblDateTo;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label lblDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
    }
}