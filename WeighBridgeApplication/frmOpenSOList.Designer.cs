namespace WeighBridgeApplication
{
    partial class frmOpenSOList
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
            this.dgvOpenSOS = new System.Windows.Forms.DataGridView();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnMoveToDelivery = new System.Windows.Forms.Button();
            this.cmbOperator = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cmbSearchBy = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearchBy = new System.Windows.Forms.Label();
            this.colSRNO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col1stWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col2ndWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSONo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSODate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSODocEntry = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSOQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSOBalQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhsCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhsName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUomCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBagsBulk = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenSOS)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvOpenSOS
            // 
            this.dgvOpenSOS.AllowUserToAddRows = false;
            this.dgvOpenSOS.AllowUserToDeleteRows = false;
            this.dgvOpenSOS.AllowUserToOrderColumns = true;
            this.dgvOpenSOS.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOpenSOS.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOpenSOS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOpenSOS.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSRNO,
            this.colVehicleNo,
            this.col1stWeight,
            this.col2ndWeight,
            this.colSONo,
            this.colSODate,
            this.colSODocEntry,
            this.colCardCode,
            this.colCardName,
            this.colCustRef,
            this.colItemName,
            this.colSOQty,
            this.colSOBalQty,
            this.colLineNum,
            this.colItemCode,
            this.colWhsCode,
            this.colWhsName,
            this.colUomCode,
            this.colSubArea,
            this.colBagsBulk,
            this.colWeight});
            this.dgvOpenSOS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOpenSOS.EnableHeadersVisualStyles = false;
            this.dgvOpenSOS.Location = new System.Drawing.Point(3, 18);
            this.dgvOpenSOS.Name = "dgvOpenSOS";
            this.dgvOpenSOS.ReadOnly = true;
            this.dgvOpenSOS.RowHeadersVisible = false;
            this.dgvOpenSOS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOpenSOS.Size = new System.Drawing.Size(1393, 630);
            this.dgvOpenSOS.TabIndex = 0;
            this.dgvOpenSOS.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOpenPOS_CellContentDoubleClick);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.dgvOpenSOS);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(0, 49);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(1399, 651);
            this.groupBox5.TabIndex = 1;
            this.groupBox5.TabStop = false;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnMoveToDelivery);
            this.groupBox4.Controls.Add(this.cmbOperator);
            this.groupBox4.Controls.Add(this.btnRefresh);
            this.groupBox4.Controls.Add(this.cmbSearchBy);
            this.groupBox4.Controls.Add(this.btnSearch);
            this.groupBox4.Controls.Add(this.txtSearch);
            this.groupBox4.Controls.Add(this.lblSearchBy);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox4.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(0, 0);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(1399, 49);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            // 
            // btnMoveToDelivery
            // 
            this.btnMoveToDelivery.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnMoveToDelivery.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMoveToDelivery.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMoveToDelivery.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnMoveToDelivery.Location = new System.Drawing.Point(797, 8);
            this.btnMoveToDelivery.Name = "btnMoveToDelivery";
            this.btnMoveToDelivery.Size = new System.Drawing.Size(148, 38);
            this.btnMoveToDelivery.TabIndex = 6;
            this.btnMoveToDelivery.Text = "Move To Delivery";
            this.btnMoveToDelivery.UseVisualStyleBackColor = false;
            this.btnMoveToDelivery.Click += new System.EventHandler(this.btnMoveToDelivery_Click);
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
            this.cmbOperator.Location = new System.Drawing.Point(385, 15);
            this.cmbOperator.Name = "cmbOperator";
            this.cmbOperator.Size = new System.Drawing.Size(101, 24);
            this.cmbOperator.TabIndex = 3;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRefresh.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnRefresh.Location = new System.Drawing.Point(626, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(148, 38);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Show All";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // cmbSearchBy
            // 
            this.cmbSearchBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchBy.FormattingEnabled = true;
            this.cmbSearchBy.Items.AddRange(new object[] {
            "SO No",
            "Item Name",
            "Customer Name",
            "Customer Ref.",
            "Vehicle No"});
            this.cmbSearchBy.Location = new System.Drawing.Point(255, 15);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(126, 24);
            this.cmbSearchBy.TabIndex = 2;
            this.cmbSearchBy.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbSearchBy_KeyPress);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSearch.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.LawnGreen;
            this.btnSearch.Location = new System.Drawing.Point(504, 8);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(123, 38);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(129, 15);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(121, 22);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearch_KeyPress);
            // 
            // lblSearchBy
            // 
            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchBy.Location = new System.Drawing.Point(14, 18);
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
            // colVehicleNo
            // 
            this.colVehicleNo.HeaderText = "Vehicle No";
            this.colVehicleNo.Name = "colVehicleNo";
            this.colVehicleNo.ReadOnly = true;
            // 
            // col1stWeight
            // 
            this.col1stWeight.HeaderText = "1st Weight";
            this.col1stWeight.Name = "col1stWeight";
            this.col1stWeight.ReadOnly = true;
            this.col1stWeight.Width = 80;
            // 
            // col2ndWeight
            // 
            this.col2ndWeight.HeaderText = "2nd Weight";
            this.col2ndWeight.Name = "col2ndWeight";
            this.col2ndWeight.ReadOnly = true;
            this.col2ndWeight.Width = 80;
            // 
            // colSONo
            // 
            this.colSONo.HeaderText = "SO #";
            this.colSONo.Name = "colSONo";
            this.colSONo.ReadOnly = true;
            this.colSONo.Width = 60;
            // 
            // colSODate
            // 
            this.colSODate.HeaderText = "SO Date";
            this.colSODate.Name = "colSODate";
            this.colSODate.ReadOnly = true;
            this.colSODate.Width = 65;
            // 
            // colSODocEntry
            // 
            this.colSODocEntry.HeaderText = "SO DocEntry";
            this.colSODocEntry.Name = "colSODocEntry";
            this.colSODocEntry.ReadOnly = true;
            this.colSODocEntry.Visible = false;
            this.colSODocEntry.Width = 65;
            // 
            // colCardCode
            // 
            this.colCardCode.HeaderText = "Customer Code";
            this.colCardCode.Name = "colCardCode";
            this.colCardCode.ReadOnly = true;
            // 
            // colCardName
            // 
            this.colCardName.HeaderText = "Customer Name";
            this.colCardName.Name = "colCardName";
            this.colCardName.ReadOnly = true;
            // 
            // colCustRef
            // 
            this.colCustRef.HeaderText = "Customer Ref.";
            this.colCustRef.Name = "colCustRef";
            this.colCustRef.ReadOnly = true;
            // 
            // colItemName
            // 
            this.colItemName.HeaderText = "Item Name";
            this.colItemName.Name = "colItemName";
            this.colItemName.ReadOnly = true;
            // 
            // colSOQty
            // 
            this.colSOQty.HeaderText = "SO Qty";
            this.colSOQty.Name = "colSOQty";
            this.colSOQty.ReadOnly = true;
            this.colSOQty.Width = 65;
            // 
            // colSOBalQty
            // 
            this.colSOBalQty.HeaderText = "SO Remaining Qty";
            this.colSOBalQty.Name = "colSOBalQty";
            this.colSOBalQty.ReadOnly = true;
            this.colSOBalQty.Width = 75;
            // 
            // colLineNum
            // 
            this.colLineNum.HeaderText = "Line #";
            this.colLineNum.Name = "colLineNum";
            this.colLineNum.ReadOnly = true;
            this.colLineNum.Width = 50;
            // 
            // colItemCode
            // 
            this.colItemCode.HeaderText = "Item Code";
            this.colItemCode.Name = "colItemCode";
            this.colItemCode.ReadOnly = true;
            // 
            // colWhsCode
            // 
            this.colWhsCode.HeaderText = "Whs Code";
            this.colWhsCode.Name = "colWhsCode";
            this.colWhsCode.ReadOnly = true;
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
            this.colUomCode.HeaderText = "UomCode";
            this.colUomCode.Name = "colUomCode";
            this.colUomCode.ReadOnly = true;
            this.colUomCode.Visible = false;
            // 
            // colSubArea
            // 
            this.colSubArea.HeaderText = "colSubArea";
            this.colSubArea.Name = "colSubArea";
            this.colSubArea.ReadOnly = true;
            this.colSubArea.Visible = false;
            // 
            // colBagsBulk
            // 
            this.colBagsBulk.HeaderText = "BagsBulk";
            this.colBagsBulk.Name = "colBagsBulk";
            this.colBagsBulk.ReadOnly = true;
            this.colBagsBulk.Visible = false;
            // 
            // colWeight
            // 
            this.colWeight.HeaderText = "Weight";
            this.colWeight.Name = "colWeight";
            this.colWeight.ReadOnly = true;
            this.colWeight.Visible = false;
            // 
            // frmOpenSOList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1399, 700);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frmOpenSOList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Open Sale Order List";
            this.Load += new System.EventHandler(this.frmOpenSOList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenSOS)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvOpenSOS;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ComboBox cmbSearchBy;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearchBy;
        private System.Windows.Forms.ComboBox cmbOperator;
        private System.Windows.Forms.Button btnMoveToDelivery;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSRNO;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col1stWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn col2ndWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSONo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSODate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSODocEntry;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCardName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSOQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSOBalQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhsCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhsName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUomCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBagsBulk;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWeight;
    }
}