namespace WeighBridgeApplication
{
    partial class frmChangeLogDetail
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvChangeLog = new System.Windows.Forms.DataGridView();
            this.colNewValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPreviousValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChangedField = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChangeLog)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvChangeLog);
            this.groupBox1.Location = new System.Drawing.Point(3, -6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(781, 726);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // dgvChangeLog
            // 
            this.dgvChangeLog.AllowUserToAddRows = false;
            this.dgvChangeLog.AllowUserToDeleteRows = false;
            this.dgvChangeLog.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvChangeLog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvChangeLog.ColumnHeadersHeight = 40;
            this.dgvChangeLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvChangeLog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLineNum,
            this.colChangedField,
            this.colPreviousValue,
            this.colNewValue});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvChangeLog.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvChangeLog.EnableHeadersVisualStyles = false;
            this.dgvChangeLog.Location = new System.Drawing.Point(7, 10);
            this.dgvChangeLog.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvChangeLog.Name = "dgvChangeLog";
            this.dgvChangeLog.ReadOnly = true;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvChangeLog.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvChangeLog.RowHeadersVisible = false;
            this.dgvChangeLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvChangeLog.Size = new System.Drawing.Size(767, 711);
            this.dgvChangeLog.TabIndex = 1;
            // 
            // colNewValue
            // 
            this.colNewValue.HeaderText = "New Value";
            this.colNewValue.Name = "colNewValue";
            this.colNewValue.ReadOnly = true;
            this.colNewValue.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colNewValue.Width = 150;
            // 
            // colPreviousValue
            // 
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colPreviousValue.DefaultCellStyle = dataGridViewCellStyle3;
            this.colPreviousValue.HeaderText = "Previous Value";
            this.colPreviousValue.Name = "colPreviousValue";
            this.colPreviousValue.ReadOnly = true;
            this.colPreviousValue.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colPreviousValue.Width = 150;
            // 
            // colChangedField
            // 
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colChangedField.DefaultCellStyle = dataGridViewCellStyle2;
            this.colChangedField.HeaderText = "Changed Field";
            this.colChangedField.Name = "colChangedField";
            this.colChangedField.ReadOnly = true;
            this.colChangedField.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colChangedField.Width = 250;
            // 
            // colLineNum
            // 
            this.colLineNum.Frozen = true;
            this.colLineNum.HeaderText = "LineNum";
            this.colLineNum.Name = "colLineNum";
            this.colLineNum.ReadOnly = true;
            this.colLineNum.Visible = false;
            this.colLineNum.Width = 250;
            // 
            // frmChangeLogDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 726);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.Name = "frmChangeLogDetail";
            this.Text = "Change Log Detail";
            this.Load += new System.EventHandler(this.frmChangeLogDetail_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChangeLog)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvChangeLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChangedField;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPreviousValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNewValue;
    }
}