namespace WeighBridgeApplication
{
    partial class frmDeliveryPost2SAP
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDeliveryPost2SAP));
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.dgvGrpo = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblSelected = new System.Windows.Forms.Label();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.btnPost2SAP = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cmbSearchBy = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearchBy = new System.Windows.Forms.Label();
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleLoadDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScale = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.whsCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverCNIC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoadQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrossWeightKG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrossWeightTons = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTareWeightKG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTareWeightTons = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetWeightKG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetWeightTons = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPromWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleArrDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleArrTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleLoadTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarks1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarks2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatusRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPackerId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTransCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTransName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBargeDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.groupBox5.Location = new System.Drawing.Point(0, 63);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(1956, 809);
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
            this.colDocNo,
            this.colSoNo,
            this.colDocDate,
            this.colVehicleLoadDate,
            this.colScale,
            this.colStatus,
            this.colCardCode,
            this.colCardName,
            this.colItemName,
            this.whsCode,
            this.colVehicleNo,
            this.colDriverName,
            this.colDriverCNIC,
            this.colLoadQty,
            this.colGrossWeightKG,
            this.colGrossWeightTons,
            this.colTareWeightKG,
            this.colTareWeightTons,
            this.colNetWeightKG,
            this.colNetWeightTons,
            this.colPromWeight,
            this.colVehicleArrDate,
            this.colVehicleArrTime,
            this.colVehicleLoadTime,
            this.colRemarks1,
            this.colRemarks2,
            this.colStatusRemarks,
            this.colItemCode,
            this.colPackerId,
            this.colTransCode,
            this.colTransName,
            this.colBargeDesc});
            this.dgvGrpo.EnableHeadersVisualStyles = false;
            this.dgvGrpo.Location = new System.Drawing.Point(3, 23);
            this.dgvGrpo.Name = "dgvGrpo";
            this.dgvGrpo.RowHeadersVisible = false;
            this.dgvGrpo.RowHeadersWidth = 62;
            this.dgvGrpo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvGrpo.Size = new System.Drawing.Size(1960, 777);
            this.dgvGrpo.TabIndex = 0;
            this.dgvGrpo.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrpo_CellContentClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblSelected);
            this.groupBox1.Controls.Add(this.btnClearAll);
            this.groupBox1.Controls.Add(this.btnSelectAll);
            this.groupBox1.Controls.Add(this.btnPost2SAP);
            this.groupBox1.Location = new System.Drawing.Point(3, 871);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1960, 49);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // lblSelected
            // 
            this.lblSelected.AutoSize = true;
            this.lblSelected.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelected.ForeColor = System.Drawing.Color.Black;
            this.lblSelected.Location = new System.Drawing.Point(825, 17);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.Size = new System.Drawing.Size(16, 21);
            this.lblSelected.TabIndex = 18;
            this.lblSelected.Text = "-";
            // 
            // btnClearAll
            // 
            this.btnClearAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnClearAll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClearAll.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClearAll.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearAll.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnClearAll.Location = new System.Drawing.Point(154, 14);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(144, 31);
            this.btnClearAll.TabIndex = 7;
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
            this.btnSelectAll.Location = new System.Drawing.Point(8, 14);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(141, 31);
            this.btnSelectAll.TabIndex = 6;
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
            this.btnPost2SAP.Location = new System.Drawing.Point(537, 14);
            this.btnPost2SAP.Name = "btnPost2SAP";
            this.btnPost2SAP.Size = new System.Drawing.Size(180, 31);
            this.btnPost2SAP.TabIndex = 5;
            this.btnPost2SAP.Text = "Post 2 SAP";
            this.btnPost2SAP.UseVisualStyleBackColor = false;
            this.btnPost2SAP.Click += new System.EventHandler(this.btnPost2SAP_Click);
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
            this.groupBox4.Size = new System.Drawing.Size(1156, 66);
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
            this.btnRefresh.Location = new System.Drawing.Point(858, 20);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(180, 31);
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
            "2ndWeight Date",
            "DocDate",
            "Doc No",
            "Item Name",
            "Customer Name",
            "Vehicle No",
            "Driver Name"});
            this.cmbSearchBy.Location = new System.Drawing.Point(327, 20);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(259, 26);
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
            this.btnSearch.Location = new System.Drawing.Point(714, 20);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(138, 31);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(165, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(156, 25);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearch_KeyPress);
            // 
            // lblSearchBy
            // 
            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchBy.Location = new System.Drawing.Point(18, 23);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.Size = new System.Drawing.Size(88, 19);
            this.lblSearchBy.TabIndex = 0;
            this.lblSearchBy.Text = "Search By";
            // 
            // colSelect
            // 
            this.colSelect.HeaderText = "Select";
            this.colSelect.MinimumWidth = 8;
            this.colSelect.Name = "colSelect";
            this.colSelect.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colSelect.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colSelect.Width = 60;
            // 
            // colReason
            // 
            this.colReason.HeaderText = "Reason";
            this.colReason.MinimumWidth = 8;
            this.colReason.Name = "colReason";
            this.colReason.ReadOnly = true;
            this.colReason.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colReason.Width = 180;
            // 
            // colDocNo
            // 
            this.colDocNo.HeaderText = "Doc #";
            this.colDocNo.MinimumWidth = 8;
            this.colDocNo.Name = "colDocNo";
            this.colDocNo.ReadOnly = true;
            this.colDocNo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colDocNo.Width = 70;
            // 
            // colSoNo
            // 
            this.colSoNo.HeaderText = "SONO";
            this.colSoNo.MinimumWidth = 8;
            this.colSoNo.Name = "colSoNo";
            this.colSoNo.Width = 150;
            // 
            // colDocDate
            // 
            this.colDocDate.HeaderText = "Doc Date";
            this.colDocDate.MinimumWidth = 8;
            this.colDocDate.Name = "colDocDate";
            this.colDocDate.ReadOnly = true;
            this.colDocDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colDocDate.Width = 65;
            // 
            // colVehicleLoadDate
            // 
            this.colVehicleLoadDate.HeaderText = "2nd Weight Date";
            this.colVehicleLoadDate.MinimumWidth = 8;
            this.colVehicleLoadDate.Name = "colVehicleLoadDate";
            this.colVehicleLoadDate.ReadOnly = true;
            this.colVehicleLoadDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colVehicleLoadDate.Width = 65;
            // 
            // colScale
            // 
            this.colScale.HeaderText = "Scale";
            this.colScale.MinimumWidth = 8;
            this.colScale.Name = "colScale";
            this.colScale.ReadOnly = true;
            this.colScale.Visible = false;
            this.colScale.Width = 60;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 8;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Visible = false;
            this.colStatus.Width = 65;
            // 
            // colCardCode
            // 
            this.colCardCode.HeaderText = "Vendor Code";
            this.colCardCode.MinimumWidth = 8;
            this.colCardCode.Name = "colCardCode";
            this.colCardCode.ReadOnly = true;
            this.colCardCode.Visible = false;
            this.colCardCode.Width = 65;
            // 
            // colCardName
            // 
            this.colCardName.HeaderText = "Vendor Name";
            this.colCardName.MinimumWidth = 8;
            this.colCardName.Name = "colCardName";
            this.colCardName.ReadOnly = true;
            this.colCardName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colCardName.Width = 200;
            // 
            // colItemName
            // 
            this.colItemName.HeaderText = "Item Name";
            this.colItemName.MinimumWidth = 8;
            this.colItemName.Name = "colItemName";
            this.colItemName.ReadOnly = true;
            this.colItemName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colItemName.Width = 150;
            // 
            // whsCode
            // 
            this.whsCode.HeaderText = "Whs Code";
            this.whsCode.MinimumWidth = 8;
            this.whsCode.Name = "whsCode";
            this.whsCode.Width = 150;
            // 
            // colVehicleNo
            // 
            this.colVehicleNo.HeaderText = "Vehicle No";
            this.colVehicleNo.MinimumWidth = 8;
            this.colVehicleNo.Name = "colVehicleNo";
            this.colVehicleNo.ReadOnly = true;
            this.colVehicleNo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colVehicleNo.Width = 60;
            // 
            // colDriverName
            // 
            this.colDriverName.HeaderText = "Driver Name";
            this.colDriverName.MinimumWidth = 8;
            this.colDriverName.Name = "colDriverName";
            this.colDriverName.ReadOnly = true;
            this.colDriverName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colDriverName.Width = 150;
            // 
            // colDriverCNIC
            // 
            this.colDriverCNIC.HeaderText = "DriverCNIC";
            this.colDriverCNIC.MinimumWidth = 8;
            this.colDriverCNIC.Name = "colDriverCNIC";
            this.colDriverCNIC.ReadOnly = true;
            this.colDriverCNIC.Visible = false;
            this.colDriverCNIC.Width = 150;
            // 
            // colLoadQty
            // 
            this.colLoadQty.HeaderText = "Laod Qty(Tons)";
            this.colLoadQty.MinimumWidth = 8;
            this.colLoadQty.Name = "colLoadQty";
            this.colLoadQty.ReadOnly = true;
            this.colLoadQty.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colLoadQty.Width = 65;
            // 
            // colGrossWeightKG
            // 
            this.colGrossWeightKG.HeaderText = "Gross Weight KG";
            this.colGrossWeightKG.MinimumWidth = 8;
            this.colGrossWeightKG.Name = "colGrossWeightKG";
            this.colGrossWeightKG.ReadOnly = true;
            this.colGrossWeightKG.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colGrossWeightKG.Width = 65;
            // 
            // colGrossWeightTons
            // 
            this.colGrossWeightTons.HeaderText = "Gross Weight Tons";
            this.colGrossWeightTons.MinimumWidth = 8;
            this.colGrossWeightTons.Name = "colGrossWeightTons";
            this.colGrossWeightTons.ReadOnly = true;
            this.colGrossWeightTons.Visible = false;
            this.colGrossWeightTons.Width = 65;
            // 
            // colTareWeightKG
            // 
            this.colTareWeightKG.HeaderText = "Tare Weight KG";
            this.colTareWeightKG.MinimumWidth = 8;
            this.colTareWeightKG.Name = "colTareWeightKG";
            this.colTareWeightKG.ReadOnly = true;
            this.colTareWeightKG.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colTareWeightKG.Width = 65;
            // 
            // colTareWeightTons
            // 
            this.colTareWeightTons.HeaderText = "Tare Weight Tons";
            this.colTareWeightTons.MinimumWidth = 8;
            this.colTareWeightTons.Name = "colTareWeightTons";
            this.colTareWeightTons.ReadOnly = true;
            this.colTareWeightTons.Visible = false;
            this.colTareWeightTons.Width = 65;
            // 
            // colNetWeightKG
            // 
            this.colNetWeightKG.HeaderText = "Net Weight KG";
            this.colNetWeightKG.MinimumWidth = 8;
            this.colNetWeightKG.Name = "colNetWeightKG";
            this.colNetWeightKG.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colNetWeightKG.Width = 65;
            // 
            // colNetWeightTons
            // 
            this.colNetWeightTons.HeaderText = "Net Weight Tons";
            this.colNetWeightTons.MinimumWidth = 8;
            this.colNetWeightTons.Name = "colNetWeightTons";
            this.colNetWeightTons.ReadOnly = true;
            this.colNetWeightTons.Visible = false;
            this.colNetWeightTons.Width = 65;
            // 
            // colPromWeight
            // 
            this.colPromWeight.HeaderText = "Promotion Weight";
            this.colPromWeight.MinimumWidth = 8;
            this.colPromWeight.Name = "colPromWeight";
            this.colPromWeight.Width = 150;
            // 
            // colVehicleArrDate
            // 
            this.colVehicleArrDate.HeaderText = "Vehicle Arrival Date";
            this.colVehicleArrDate.MinimumWidth = 8;
            this.colVehicleArrDate.Name = "colVehicleArrDate";
            this.colVehicleArrDate.ReadOnly = true;
            this.colVehicleArrDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colVehicleArrDate.Width = 65;
            // 
            // colVehicleArrTime
            // 
            this.colVehicleArrTime.HeaderText = "Vehicle Arrival Time";
            this.colVehicleArrTime.MinimumWidth = 8;
            this.colVehicleArrTime.Name = "colVehicleArrTime";
            this.colVehicleArrTime.ReadOnly = true;
            this.colVehicleArrTime.Visible = false;
            this.colVehicleArrTime.Width = 65;
            // 
            // colVehicleLoadTime
            // 
            this.colVehicleLoadTime.HeaderText = "Vehicle Load Time";
            this.colVehicleLoadTime.MinimumWidth = 8;
            this.colVehicleLoadTime.Name = "colVehicleLoadTime";
            this.colVehicleLoadTime.ReadOnly = true;
            this.colVehicleLoadTime.Visible = false;
            this.colVehicleLoadTime.Width = 65;
            // 
            // colRemarks1
            // 
            this.colRemarks1.HeaderText = "Remarks1";
            this.colRemarks1.MinimumWidth = 8;
            this.colRemarks1.Name = "colRemarks1";
            this.colRemarks1.ReadOnly = true;
            this.colRemarks1.Visible = false;
            this.colRemarks1.Width = 150;
            // 
            // colRemarks2
            // 
            this.colRemarks2.HeaderText = "Remarks 2";
            this.colRemarks2.MinimumWidth = 8;
            this.colRemarks2.Name = "colRemarks2";
            this.colRemarks2.ReadOnly = true;
            this.colRemarks2.Visible = false;
            this.colRemarks2.Width = 150;
            // 
            // colStatusRemarks
            // 
            this.colStatusRemarks.HeaderText = "Status Remarks";
            this.colStatusRemarks.MinimumWidth = 8;
            this.colStatusRemarks.Name = "colStatusRemarks";
            this.colStatusRemarks.ReadOnly = true;
            this.colStatusRemarks.Visible = false;
            this.colStatusRemarks.Width = 150;
            // 
            // colItemCode
            // 
            this.colItemCode.HeaderText = "Item Code";
            this.colItemCode.MinimumWidth = 8;
            this.colItemCode.Name = "colItemCode";
            this.colItemCode.ReadOnly = true;
            this.colItemCode.Visible = false;
            this.colItemCode.Width = 150;
            // 
            // colPackerId
            // 
            this.colPackerId.HeaderText = "PackerId";
            this.colPackerId.MinimumWidth = 8;
            this.colPackerId.Name = "colPackerId";
            this.colPackerId.ReadOnly = true;
            this.colPackerId.Visible = false;
            this.colPackerId.Width = 150;
            // 
            // colTransCode
            // 
            this.colTransCode.HeaderText = "Trans Code";
            this.colTransCode.MinimumWidth = 8;
            this.colTransCode.Name = "colTransCode";
            this.colTransCode.ReadOnly = true;
            this.colTransCode.Visible = false;
            this.colTransCode.Width = 150;
            // 
            // colTransName
            // 
            this.colTransName.HeaderText = "TransNmae";
            this.colTransName.MinimumWidth = 8;
            this.colTransName.Name = "colTransName";
            this.colTransName.ReadOnly = true;
            this.colTransName.Visible = false;
            this.colTransName.Width = 8;
            // 
            // colBargeDesc
            // 
            this.colBargeDesc.HeaderText = "Barge";
            this.colBargeDesc.MinimumWidth = 8;
            this.colBargeDesc.Name = "colBargeDesc";
            this.colBargeDesc.ReadOnly = true;
            this.colBargeDesc.Visible = false;
            this.colBargeDesc.Width = 8;
            // 
            // frmDeliveryPost2SAP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1156, 929);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmDeliveryPost2SAP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Unposted Delivery List";
            this.Load += new System.EventHandler(this.frmDeliveryPost2SAP_Load);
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
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReason;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleLoadDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScale;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn whsCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverCNIC;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoadQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrossWeightKG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrossWeightTons;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTareWeightKG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTareWeightTons;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetWeightKG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetWeightTons;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPromWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleArrDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleArrTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleLoadTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatusRemarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPackerId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBargeDesc;
    }
}