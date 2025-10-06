namespace WeighBridgeApplication
{
    partial class frmChangeLog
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvChangeLog = new System.Windows.Forms.DataGridView();
            this.colLineNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInstanceNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreatedTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnShowDiff = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChangeLog)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvChangeLog);
            this.groupBox1.Location = new System.Drawing.Point(6, -4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(960, 467);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // dgvChangeLog
            // 
            this.dgvChangeLog.AllowUserToAddRows = false;
            this.dgvChangeLog.AllowUserToDeleteRows = false;
            this.dgvChangeLog.AllowUserToResizeColumns = false;
            this.dgvChangeLog.AllowUserToResizeRows = false;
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
            this.colInstanceNo,
            this.colCreatedBy,
            this.colCreatedDate,
            this.colCreatedTime,
            this.colUpdatedBy,
            this.colUpdatedDate,
            this.colUpdatedTime});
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
            this.dgvChangeLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChangeLog.Size = new System.Drawing.Size(947, 450);
            this.dgvChangeLog.TabIndex = 1;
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
            // colInstanceNo
            // 
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colInstanceNo.DefaultCellStyle = dataGridViewCellStyle2;
            this.colInstanceNo.HeaderText = "Instance No";
            this.colInstanceNo.Name = "colInstanceNo";
            this.colInstanceNo.ReadOnly = true;
            this.colInstanceNo.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colInstanceNo.Width = 70;
            // 
            // colCreatedBy
            // 
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colCreatedBy.DefaultCellStyle = dataGridViewCellStyle3;
            this.colCreatedBy.HeaderText = "Created By";
            this.colCreatedBy.Name = "colCreatedBy";
            this.colCreatedBy.ReadOnly = true;
            this.colCreatedBy.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colCreatedBy.Width = 112;
            // 
            // colCreatedDate
            // 
            this.colCreatedDate.HeaderText = "Created Date";
            this.colCreatedDate.Name = "colCreatedDate";
            this.colCreatedDate.ReadOnly = true;
            this.colCreatedDate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // colCreatedTime
            // 
            this.colCreatedTime.HeaderText = "Created Time";
            this.colCreatedTime.Name = "colCreatedTime";
            this.colCreatedTime.ReadOnly = true;
            this.colCreatedTime.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // colUpdatedBy
            // 
            this.colUpdatedBy.HeaderText = "Updated By";
            this.colUpdatedBy.Name = "colUpdatedBy";
            this.colUpdatedBy.ReadOnly = true;
            this.colUpdatedBy.Width = 112;
            // 
            // colUpdatedDate
            // 
            this.colUpdatedDate.HeaderText = "Updated Date";
            this.colUpdatedDate.Name = "colUpdatedDate";
            this.colUpdatedDate.ReadOnly = true;
            // 
            // colUpdatedTime
            // 
            this.colUpdatedTime.HeaderText = "Updated Time";
            this.colUpdatedTime.Name = "colUpdatedTime";
            this.colUpdatedTime.ReadOnly = true;
            // 
            // btnShowDiff
            // 
            this.btnShowDiff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnShowDiff.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnShowDiff.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnShowDiff.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnShowDiff.ForeColor = System.Drawing.Color.White;
            this.btnShowDiff.Location = new System.Drawing.Point(569, 466);
            this.btnShowDiff.Name = "btnShowDiff";
            this.btnShowDiff.Size = new System.Drawing.Size(155, 30);
            this.btnShowDiff.TabIndex = 1;
            this.btnShowDiff.Text = "Show Differences";
            this.btnShowDiff.UseVisualStyleBackColor = false;
            this.btnShowDiff.Click += new System.EventHandler(this.btnShowDiff_Click);
            // 
            // frmChangeLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(972, 499);
            this.Controls.Add(this.btnShowDiff);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.Name = "frmChangeLog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Change Log";
            this.Load += new System.EventHandler(this.frmChangeLog_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChangeLog)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvChangeLog;
        private System.Windows.Forms.Button btnShowDiff;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInstanceNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedTime;
    }
}