namespace WeighBridgeApplication
{
    partial class frmReceiptPost2SAP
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReceiptPost2SAP));
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.dgvGrpo = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblSelected = new System.Windows.Forms.Label();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.btnPost2SAP = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnSNo = new System.Windows.Forms.Button();
            this.txtBarge = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtVendorName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPONO = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtItemCode = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.rdbConsolidated = new System.Windows.Forms.RadioButton();
            this.rdbSingle = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cmbSearchBy = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearchBy = new System.Windows.Forms.Label();
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSNO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleDisDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScale = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPONo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPODate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPoDocEntry = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPOQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPOBalQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBargeDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverCNIC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverTel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverAdd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceivedQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrossWeightKG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrossWeightTons = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTareWeightKG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTareWeightTons = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetWeightKG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetWeightTons = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleArrDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleArrTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleDisTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarks1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarks2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatusRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhsCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhsName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVendorQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTransCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTransName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colYardTypeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colYardTypeDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBargeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrpo)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.dgvGrpo);
            this.groupBox5.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(0, 54);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox5.Size = new System.Drawing.Size(1346, 482);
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
            this.colSelect,
            this.colReason,
            this.colSNO,
            this.colDocNo,
            this.colDocDate,
            this.colVehicleDisDate,
            this.colScale,
            this.colStatus,
            this.colPONo,
            this.colPODate,
            this.colPoDocEntry,
            this.colLineNum,
            this.colCardCode,
            this.colCardName,
            this.colItemCode,
            this.colItemName,
            this.colPOQty,
            this.colPOBalQty,
            this.colBargeDesc,
            this.colVehicleNo,
            this.colDriverName,
            this.colDriverCNIC,
            this.colDriverTel,
            this.colDriverAdd,
            this.colReceivedQty,
            this.colGrossWeightKG,
            this.colGrossWeightTons,
            this.colTareWeightKG,
            this.colTareWeightTons,
            this.colNetWeightKG,
            this.colNetWeightTons,
            this.colVehicleArrDate,
            this.colVehicleArrTime,
            this.colVehicleDisTime,
            this.colRemarks1,
            this.colRemarks2,
            this.colStatusRemarks,
            this.colWhsCode,
            this.colWhsName,
            this.colVendorQty,
            this.colTransCode,
            this.colTransName,
            this.colYardTypeId,
            this.colYardTypeDesc,
            this.colBargeId,
            this.colItemGroup});
            this.dgvGrpo.EnableHeadersVisualStyles = false;
            this.dgvGrpo.Location = new System.Drawing.Point(3, 6);
            this.dgvGrpo.Margin = new System.Windows.Forms.Padding(2);
            this.dgvGrpo.Name = "dgvGrpo";
            this.dgvGrpo.RowHeadersVisible = false;
            this.dgvGrpo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvGrpo.Size = new System.Drawing.Size(1338, 470);
            this.dgvGrpo.TabIndex = 0;
            this.dgvGrpo.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrpo_CellContentClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblSelected);
            this.groupBox1.Controls.Add(this.btnClearAll);
            this.groupBox1.Controls.Add(this.btnSelectAll);
            this.groupBox1.Controls.Add(this.btnPost2SAP);
            this.groupBox1.Location = new System.Drawing.Point(0, 535);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(1346, 37);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // lblSelected
            // 
            this.lblSelected.AutoSize = true;
            this.lblSelected.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelected.ForeColor = System.Drawing.Color.Black;
            this.lblSelected.Location = new System.Drawing.Point(519, 14);
            this.lblSelected.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.Size = new System.Drawing.Size(11, 15);
            this.lblSelected.TabIndex = 17;
            this.lblSelected.Text = "-";
            // 
            // btnClearAll
            // 
            this.btnClearAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnClearAll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClearAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClearAll.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearAll.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnClearAll.Location = new System.Drawing.Point(108, 12);
            this.btnClearAll.Margin = new System.Windows.Forms.Padding(2);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(96, 20);
            this.btnClearAll.TabIndex = 9;
            this.btnClearAll.Text = "Clear All";
            this.btnClearAll.UseVisualStyleBackColor = false;
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnSelectAll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSelectAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSelectAll.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectAll.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnSelectAll.Location = new System.Drawing.Point(10, 12);
            this.btnSelectAll.Margin = new System.Windows.Forms.Padding(2);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(94, 20);
            this.btnSelectAll.TabIndex = 8;
            this.btnSelectAll.Text = "Select All";
            this.btnSelectAll.UseVisualStyleBackColor = false;
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            // 
            // btnPost2SAP
            // 
            this.btnPost2SAP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnPost2SAP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPost2SAP.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPost2SAP.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPost2SAP.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnPost2SAP.Location = new System.Drawing.Point(345, 12);
            this.btnPost2SAP.Margin = new System.Windows.Forms.Padding(2);
            this.btnPost2SAP.Name = "btnPost2SAP";
            this.btnPost2SAP.Size = new System.Drawing.Size(120, 20);
            this.btnPost2SAP.TabIndex = 5;
            this.btnPost2SAP.Text = "Post 2 SAP";
            this.btnPost2SAP.UseVisualStyleBackColor = false;
            this.btnPost2SAP.Click += new System.EventHandler(this.btnPost2SAP_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnSNo);
            this.groupBox4.Controls.Add(this.txtBarge);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.txtVendorName);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.txtPONO);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.txtItemCode);
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.dtpDateTo);
            this.groupBox4.Controls.Add(this.dtpDateFrom);
            this.groupBox4.Controls.Add(this.rdbConsolidated);
            this.groupBox4.Controls.Add(this.rdbSingle);
            this.groupBox4.Controls.Add(this.label1);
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
            this.groupBox4.Size = new System.Drawing.Size(923, 56);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            // 
            // btnSNo
            // 
            this.btnSNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnSNo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSNo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSNo.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSNo.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnSNo.Location = new System.Drawing.Point(832, 8);
            this.btnSNo.Margin = new System.Windows.Forms.Padding(2);
            this.btnSNo.Name = "btnSNo";
            this.btnSNo.Size = new System.Drawing.Size(85, 20);
            this.btnSNo.TabIndex = 19;
            this.btnSNo.Text = "Copy SNO";
            this.btnSNo.UseVisualStyleBackColor = false;
            this.btnSNo.Click += new System.EventHandler(this.btnSNo_Click);
            // 
            // txtBarge
            // 
            this.txtBarge.Location = new System.Drawing.Point(607, 35);
            this.txtBarge.Margin = new System.Windows.Forms.Padding(2);
            this.txtBarge.Name = "txtBarge";
            this.txtBarge.Size = new System.Drawing.Size(105, 19);
            this.txtBarge.TabIndex = 13;
            this.txtBarge.TextChanged += new System.EventHandler(this.txtBarge_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(559, 37);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 14);
            this.label6.TabIndex = 12;
            this.label6.Text = "Barge";
            // 
            // txtVendorName
            // 
            this.txtVendorName.Location = new System.Drawing.Point(437, 35);
            this.txtVendorName.Margin = new System.Windows.Forms.Padding(2);
            this.txtVendorName.Name = "txtVendorName";
            this.txtVendorName.Size = new System.Drawing.Size(105, 19);
            this.txtVendorName.TabIndex = 11;
            this.txtVendorName.TextChanged += new System.EventHandler(this.txtVendorName_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(389, 37);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 14);
            this.label5.TabIndex = 10;
            this.label5.Text = "Vendor";
            // 
            // txtPONO
            // 
            this.txtPONO.Location = new System.Drawing.Point(307, 35);
            this.txtPONO.Margin = new System.Windows.Forms.Padding(2);
            this.txtPONO.Name = "txtPONO";
            this.txtPONO.Size = new System.Drawing.Size(79, 19);
            this.txtPONO.TabIndex = 9;
            this.txtPONO.TextChanged += new System.EventHandler(this.txtPONO_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(272, 37);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 14);
            this.label4.TabIndex = 8;
            this.label4.Text = "PO #";
            // 
            // txtItemCode
            // 
            this.txtItemCode.Location = new System.Drawing.Point(723, 9);
            this.txtItemCode.Margin = new System.Windows.Forms.Padding(2);
            this.txtItemCode.Name = "txtItemCode";
            this.txtItemCode.Size = new System.Drawing.Size(105, 19);
            this.txtItemCode.TabIndex = 7;
            this.txtItemCode.TextChanged += new System.EventHandler(this.txtItemCode_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(657, 11);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 14);
            this.label3.TabIndex = 6;
            this.label3.Text = "Item Code";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(399, 14);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 14);
            this.label2.TabIndex = 3;
            this.label2.Text = "Date";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "dd/MM/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Arial", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(548, 10);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(105, 21);
            this.dtpDateTo.TabIndex = 5;
            this.dtpDateTo.ValueChanged += new System.EventHandler(this.dtpDateTo_ValueChanged);
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Arial", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(439, 10);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(105, 21);
            this.dtpDateFrom.TabIndex = 4;
            this.dtpDateFrom.ValueChanged += new System.EventHandler(this.dtpDateFrom_ValueChanged);
            // 
            // rdbConsolidated
            // 
            this.rdbConsolidated.AutoSize = true;
            this.rdbConsolidated.Location = new System.Drawing.Point(176, 34);
            this.rdbConsolidated.Name = "rdbConsolidated";
            this.rdbConsolidated.Size = new System.Drawing.Size(87, 18);
            this.rdbConsolidated.TabIndex = 18;
            this.rdbConsolidated.TabStop = true;
            this.rdbConsolidated.Text = "Consolidated";
            this.rdbConsolidated.UseVisualStyleBackColor = true;
            // 
            // rdbSingle
            // 
            this.rdbSingle.AutoSize = true;
            this.rdbSingle.Location = new System.Drawing.Point(110, 34);
            this.rdbSingle.Name = "rdbSingle";
            this.rdbSingle.Size = new System.Drawing.Size(54, 18);
            this.rdbSingle.TabIndex = 17;
            this.rdbSingle.TabStop = true;
            this.rdbSingle.Text = "Signle";
            this.rdbSingle.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 34);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 14);
            this.label1.TabIndex = 16;
            this.label1.Text = "Post Method";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRefresh.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnRefresh.Location = new System.Drawing.Point(820, 35);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(87, 20);
            this.btnRefresh.TabIndex = 15;
            this.btnRefresh.Text = "Show All";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // cmbSearchBy
            // 
            this.cmbSearchBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchBy.FormattingEnabled = true;
            this.cmbSearchBy.Items.AddRange(new object[] {
            "2ndWeight Date",
            "SNO",
            "PO No",
            "Vendor Name",
            "Barge",
            "Doc No",
            "Item Name"});
            this.cmbSearchBy.Location = new System.Drawing.Point(215, 10);
            this.cmbSearchBy.Margin = new System.Windows.Forms.Padding(2);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(174, 21);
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
            this.btnSearch.Location = new System.Drawing.Point(732, 35);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(85, 20);
            this.btnSearch.TabIndex = 14;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(107, 10);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(105, 19);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearch_KeyPress);
            // 
            // lblSearchBy
            // 
            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchBy.Location = new System.Drawing.Point(12, 13);
            this.lblSearchBy.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.Size = new System.Drawing.Size(61, 14);
            this.lblSearchBy.TabIndex = 0;
            this.lblSearchBy.Text = "Search By";
            // 
            // colSelect
            // 
            this.colSelect.HeaderText = "Select";
            this.colSelect.Name = "colSelect";
            this.colSelect.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colSelect.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colSelect.Width = 76;
            // 
            // colReason
            // 
            this.colReason.HeaderText = "Reason";
            this.colReason.Name = "colReason";
            this.colReason.ReadOnly = true;
            this.colReason.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colReason.Width = 86;
            // 
            // colSNO
            // 
            this.colSNO.HeaderText = "SNO";
            this.colSNO.MaxInputLength = 10;
            this.colSNO.Name = "colSNO";
            this.colSNO.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colSNO.Width = 66;
            // 
            // colDocNo
            // 
            this.colDocNo.HeaderText = "Doc #";
            this.colDocNo.Name = "colDocNo";
            this.colDocNo.ReadOnly = true;
            this.colDocNo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colDocNo.Width = 62;
            // 
            // colDocDate
            // 
            this.colDocDate.HeaderText = "Doc Date";
            this.colDocDate.Name = "colDocDate";
            this.colDocDate.ReadOnly = true;
            this.colDocDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colDocDate.Width = 70;
            // 
            // colVehicleDisDate
            // 
            this.colVehicleDisDate.HeaderText = "Posting Date";
            this.colVehicleDisDate.Name = "colVehicleDisDate";
            this.colVehicleDisDate.ReadOnly = true;
            this.colVehicleDisDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colVehicleDisDate.Width = 80;
            // 
            // colScale
            // 
            this.colScale.HeaderText = "Scale";
            this.colScale.Name = "colScale";
            this.colScale.ReadOnly = true;
            this.colScale.Visible = false;
            this.colScale.Width = 72;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Visible = false;
            this.colStatus.Width = 77;
            // 
            // colPONo
            // 
            this.colPONo.HeaderText = "PO #";
            this.colPONo.Name = "colPONo";
            this.colPONo.ReadOnly = true;
            this.colPONo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colPONo.Width = 57;
            // 
            // colPODate
            // 
            this.colPODate.HeaderText = "PO Date";
            this.colPODate.Name = "colPODate";
            this.colPODate.ReadOnly = true;
            this.colPODate.Visible = false;
            this.colPODate.Width = 91;
            // 
            // colPoDocEntry
            // 
            this.colPoDocEntry.HeaderText = "PO DocEntry";
            this.colPoDocEntry.Name = "colPoDocEntry";
            this.colPoDocEntry.ReadOnly = true;
            this.colPoDocEntry.Visible = false;
            this.colPoDocEntry.Width = 119;
            // 
            // colLineNum
            // 
            this.colLineNum.HeaderText = "LineNum";
            this.colLineNum.Name = "colLineNum";
            this.colLineNum.ReadOnly = true;
            this.colLineNum.Visible = false;
            this.colLineNum.Width = 92;
            // 
            // colCardCode
            // 
            this.colCardCode.HeaderText = "Vendor Code";
            this.colCardCode.Name = "colCardCode";
            this.colCardCode.ReadOnly = true;
            this.colCardCode.Visible = false;
            this.colCardCode.Width = 120;
            // 
            // colCardName
            // 
            this.colCardName.HeaderText = "Vendor Name";
            this.colCardName.Name = "colCardName";
            this.colCardName.ReadOnly = true;
            this.colCardName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colCardName.Width = 112;
            // 
            // colItemCode
            // 
            this.colItemCode.HeaderText = "Item Code";
            this.colItemCode.Name = "colItemCode";
            this.colItemCode.ReadOnly = true;
            this.colItemCode.Visible = false;
            this.colItemCode.Width = 101;
            // 
            // colItemName
            // 
            this.colItemName.HeaderText = "Item Name";
            this.colItemName.Name = "colItemName";
            this.colItemName.ReadOnly = true;
            this.colItemName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colItemName.Width = 95;
            // 
            // colPOQty
            // 
            this.colPOQty.HeaderText = "PO Qty";
            this.colPOQty.Name = "colPOQty";
            this.colPOQty.ReadOnly = true;
            this.colPOQty.Visible = false;
            this.colPOQty.Width = 83;
            // 
            // colPOBalQty
            // 
            this.colPOBalQty.HeaderText = "PO Bal Qty";
            this.colPOBalQty.Name = "colPOBalQty";
            this.colPOBalQty.ReadOnly = true;
            this.colPOBalQty.Visible = false;
            this.colPOBalQty.Width = 107;
            // 
            // colBargeDesc
            // 
            this.colBargeDesc.HeaderText = "BargeDesc";
            this.colBargeDesc.Name = "colBargeDesc";
            this.colBargeDesc.ReadOnly = true;
            this.colBargeDesc.Width = 90;
            // 
            // colVehicleNo
            // 
            this.colVehicleNo.HeaderText = "Vehicle No";
            this.colVehicleNo.Name = "colVehicleNo";
            this.colVehicleNo.ReadOnly = true;
            this.colVehicleNo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colVehicleNo.Width = 95;
            // 
            // colDriverName
            // 
            this.colDriverName.HeaderText = "Driver Name";
            this.colDriverName.Name = "colDriverName";
            this.colDriverName.ReadOnly = true;
            this.colDriverName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colDriverName.Width = 106;
            // 
            // colDriverCNIC
            // 
            this.colDriverCNIC.HeaderText = "DriverCNIC";
            this.colDriverCNIC.Name = "colDriverCNIC";
            this.colDriverCNIC.ReadOnly = true;
            this.colDriverCNIC.Visible = false;
            this.colDriverCNIC.Width = 107;
            // 
            // colDriverTel
            // 
            this.colDriverTel.HeaderText = "DriverTel";
            this.colDriverTel.Name = "colDriverTel";
            this.colDriverTel.ReadOnly = true;
            this.colDriverTel.Visible = false;
            this.colDriverTel.Width = 93;
            // 
            // colDriverAdd
            // 
            this.colDriverAdd.HeaderText = "DriverAdd";
            this.colDriverAdd.Name = "colDriverAdd";
            this.colDriverAdd.ReadOnly = true;
            this.colDriverAdd.Visible = false;
            // 
            // colReceivedQty
            // 
            this.colReceivedQty.HeaderText = "Received Qty";
            this.colReceivedQty.Name = "colReceivedQty";
            this.colReceivedQty.ReadOnly = true;
            this.colReceivedQty.Width = 90;
            // 
            // colGrossWeightKG
            // 
            this.colGrossWeightKG.HeaderText = "Gross Weight KG";
            this.colGrossWeightKG.Name = "colGrossWeightKG";
            this.colGrossWeightKG.ReadOnly = true;
            this.colGrossWeightKG.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colGrossWeightKG.Width = 90;
            // 
            // colGrossWeightTons
            // 
            this.colGrossWeightTons.HeaderText = "Gross Weight Tons";
            this.colGrossWeightTons.Name = "colGrossWeightTons";
            this.colGrossWeightTons.ReadOnly = true;
            this.colGrossWeightTons.Visible = false;
            this.colGrossWeightTons.Width = 117;
            // 
            // colTareWeightKG
            // 
            this.colTareWeightKG.HeaderText = "Tare Weight KG";
            this.colTareWeightKG.Name = "colTareWeightKG";
            this.colTareWeightKG.ReadOnly = true;
            this.colTareWeightKG.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colTareWeightKG.Width = 90;
            // 
            // colTareWeightTons
            // 
            this.colTareWeightTons.HeaderText = "Tare Weight Tons";
            this.colTareWeightTons.Name = "colTareWeightTons";
            this.colTareWeightTons.ReadOnly = true;
            this.colTareWeightTons.Visible = false;
            this.colTareWeightTons.Width = 135;
            // 
            // colNetWeightKG
            // 
            this.colNetWeightKG.HeaderText = "Net Weight KG";
            this.colNetWeightKG.Name = "colNetWeightKG";
            this.colNetWeightKG.ReadOnly = true;
            this.colNetWeightKG.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colNetWeightKG.Width = 119;
            // 
            // colNetWeightTons
            // 
            this.colNetWeightTons.HeaderText = "Net Weight Tons";
            this.colNetWeightTons.Name = "colNetWeightTons";
            this.colNetWeightTons.ReadOnly = true;
            this.colNetWeightTons.Visible = false;
            this.colNetWeightTons.Width = 90;
            // 
            // colVehicleArrDate
            // 
            this.colVehicleArrDate.HeaderText = "Vehicle Arrival Date";
            this.colVehicleArrDate.Name = "colVehicleArrDate";
            this.colVehicleArrDate.ReadOnly = true;
            this.colVehicleArrDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colVehicleArrDate.Width = 80;
            // 
            // colVehicleArrTime
            // 
            this.colVehicleArrTime.HeaderText = "Vehicle Arrival Time";
            this.colVehicleArrTime.Name = "colVehicleArrTime";
            this.colVehicleArrTime.ReadOnly = true;
            this.colVehicleArrTime.Visible = false;
            this.colVehicleArrTime.Width = 118;
            // 
            // colVehicleDisTime
            // 
            this.colVehicleDisTime.HeaderText = "Vehicle Discharge Time";
            this.colVehicleDisTime.Name = "colVehicleDisTime";
            this.colVehicleDisTime.ReadOnly = true;
            this.colVehicleDisTime.Visible = false;
            this.colVehicleDisTime.Width = 141;
            // 
            // colRemarks1
            // 
            this.colRemarks1.HeaderText = "Remarks1";
            this.colRemarks1.Name = "colRemarks1";
            this.colRemarks1.ReadOnly = true;
            this.colRemarks1.Visible = false;
            this.colRemarks1.Width = 101;
            // 
            // colRemarks2
            // 
            this.colRemarks2.HeaderText = "Remarks 2";
            this.colRemarks2.Name = "colRemarks2";
            this.colRemarks2.ReadOnly = true;
            this.colRemarks2.Visible = false;
            this.colRemarks2.Width = 97;
            // 
            // colStatusRemarks
            // 
            this.colStatusRemarks.HeaderText = "Status Remarks";
            this.colStatusRemarks.Name = "colStatusRemarks";
            this.colStatusRemarks.ReadOnly = true;
            this.colStatusRemarks.Visible = false;
            this.colStatusRemarks.Width = 126;
            // 
            // colWhsCode
            // 
            this.colWhsCode.HeaderText = "Whs Code";
            this.colWhsCode.Name = "colWhsCode";
            this.colWhsCode.ReadOnly = true;
            this.colWhsCode.Visible = false;
            this.colWhsCode.Width = 95;
            // 
            // colWhsName
            // 
            this.colWhsName.HeaderText = "Whs Name";
            this.colWhsName.Name = "colWhsName";
            this.colWhsName.ReadOnly = true;
            this.colWhsName.Visible = false;
            this.colWhsName.Width = 97;
            // 
            // colVendorQty
            // 
            this.colVendorQty.HeaderText = "Vendor Qty";
            this.colVendorQty.Name = "colVendorQty";
            this.colVendorQty.ReadOnly = true;
            this.colVendorQty.Visible = false;
            // 
            // colTransCode
            // 
            this.colTransCode.HeaderText = "TransCode";
            this.colTransCode.Name = "colTransCode";
            this.colTransCode.ReadOnly = true;
            this.colTransCode.Visible = false;
            this.colTransCode.Width = 107;
            // 
            // colTransName
            // 
            this.colTransName.HeaderText = "Trans Name";
            this.colTransName.Name = "colTransName";
            this.colTransName.ReadOnly = true;
            this.colTransName.Visible = false;
            this.colTransName.Width = 104;
            // 
            // colYardTypeId
            // 
            this.colYardTypeId.HeaderText = "Yard Type Id";
            this.colYardTypeId.Name = "colYardTypeId";
            this.colYardTypeId.ReadOnly = true;
            this.colYardTypeId.Visible = false;
            this.colYardTypeId.Width = 97;
            // 
            // colYardTypeDesc
            // 
            this.colYardTypeDesc.HeaderText = "YardTypeDesc";
            this.colYardTypeDesc.Name = "colYardTypeDesc";
            this.colYardTypeDesc.ReadOnly = true;
            this.colYardTypeDesc.Visible = false;
            this.colYardTypeDesc.Width = 129;
            // 
            // colBargeId
            // 
            this.colBargeId.HeaderText = "Barge Id";
            this.colBargeId.Name = "colBargeId";
            this.colBargeId.ReadOnly = true;
            this.colBargeId.Visible = false;
            this.colBargeId.Width = 83;
            // 
            // colItemGroup
            // 
            this.colItemGroup.HeaderText = "Item Group";
            this.colItemGroup.Name = "colItemGroup";
            this.colItemGroup.ReadOnly = true;
            this.colItemGroup.Visible = false;
            this.colItemGroup.Width = 99;
            // 
            // frmReceiptPost2SAP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(923, 575);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox5);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmReceiptPost2SAP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Goods Receipt PO List";
            this.Load += new System.EventHandler(this.frmReceiptPost2SAP_Load);
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrpo)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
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
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnPost2SAP;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.RadioButton rdbConsolidated;
        private System.Windows.Forms.RadioButton rdbSingle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBarge;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtVendorName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPONO;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Button btnSNo;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReason;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSNO;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleDisDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScale;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPONo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPODate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPoDocEntry;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPOQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPOBalQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBargeDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverCNIC;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverTel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverAdd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceivedQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrossWeightKG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrossWeightTons;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTareWeightKG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTareWeightTons;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetWeightKG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetWeightTons;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleArrDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleArrTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleDisTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatusRemarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhsCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhsName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVendorQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colYardTypeId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colYardTypeDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBargeId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemGroup;
    }
}