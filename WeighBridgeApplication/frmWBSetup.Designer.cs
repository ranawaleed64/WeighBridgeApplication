namespace WeighBridgeApplication
{
    partial class frmWBSetup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmWBSetup));
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbStation = new System.Windows.Forms.ComboBox();
            this.lblStation = new System.Windows.Forms.Label();
            this.cmbCOMPortScale2 = new System.Windows.Forms.ComboBox();
            this.lblCOMPortScale2 = new System.Windows.Forms.Label();
            this.cmbScale2Postion = new System.Windows.Forms.ComboBox();
            this.lblScale2Pos = new System.Windows.Forms.Label();
            this.txtStartChar = new System.Windows.Forms.TextBox();
            this.lblStartChar = new System.Windows.Forms.Label();
            this.cmbParity = new System.Windows.Forms.ComboBox();
            this.lblParity = new System.Windows.Forms.Label();
            this.cmbStopBit = new System.Windows.Forms.ComboBox();
            this.lblSB = new System.Windows.Forms.Label();
            this.cmbBaudRate = new System.Windows.Forms.ComboBox();
            this.lblBR = new System.Windows.Forms.Label();
            this.cmbDBS = new System.Windows.Forms.ComboBox();
            this.lblDBS = new System.Windows.Forms.Label();
            this.txtLength = new System.Windows.Forms.TextBox();
            this.lblLength = new System.Windows.Forms.Label();
            this.cmbCOMPortScale1 = new System.Windows.Forms.ComboBox();
            this.lblCOMPortScale1 = new System.Windows.Forms.Label();
            this.cmbScale1Postion = new System.Windows.Forms.ComboBox();
            this.lblScale1Pos = new System.Windows.Forms.Label();
            this.panel8 = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel8.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.cmbStation);
            this.panel1.Controls.Add(this.lblStation);
            this.panel1.Controls.Add(this.cmbCOMPortScale2);
            this.panel1.Controls.Add(this.lblCOMPortScale2);
            this.panel1.Controls.Add(this.cmbScale2Postion);
            this.panel1.Controls.Add(this.lblScale2Pos);
            this.panel1.Controls.Add(this.txtStartChar);
            this.panel1.Controls.Add(this.lblStartChar);
            this.panel1.Controls.Add(this.cmbParity);
            this.panel1.Controls.Add(this.lblParity);
            this.panel1.Controls.Add(this.cmbStopBit);
            this.panel1.Controls.Add(this.lblSB);
            this.panel1.Controls.Add(this.cmbBaudRate);
            this.panel1.Controls.Add(this.lblBR);
            this.panel1.Controls.Add(this.cmbDBS);
            this.panel1.Controls.Add(this.lblDBS);
            this.panel1.Controls.Add(this.txtLength);
            this.panel1.Controls.Add(this.lblLength);
            this.panel1.Controls.Add(this.cmbCOMPortScale1);
            this.panel1.Controls.Add(this.lblCOMPortScale1);
            this.panel1.Controls.Add(this.cmbScale1Postion);
            this.panel1.Controls.Add(this.lblScale1Pos);
            this.panel1.Location = new System.Drawing.Point(3, 6);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(589, 187);
            this.panel1.TabIndex = 0;
            // 
            // cmbStation
            // 
            this.cmbStation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStation.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStation.FormattingEnabled = true;
            this.cmbStation.Items.AddRange(new object[] {
            "Kantar1",
            "Kantar2",
            "Kantar3",
            "Kantar4"});
            this.cmbStation.Location = new System.Drawing.Point(144, 19);
            this.cmbStation.Margin = new System.Windows.Forms.Padding(2);
            this.cmbStation.Name = "cmbStation";
            this.cmbStation.Size = new System.Drawing.Size(112, 23);
            this.cmbStation.TabIndex = 1;
            this.cmbStation.SelectedIndexChanged += new System.EventHandler(this.cmbStation_SelectedIndexChanged);
            // 
            // lblStation
            // 
            this.lblStation.AutoSize = true;
            this.lblStation.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStation.Location = new System.Drawing.Point(57, 22);
            this.lblStation.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStation.Name = "lblStation";
            this.lblStation.Size = new System.Drawing.Size(45, 15);
            this.lblStation.TabIndex = 0;
            this.lblStation.Text = "Station";
            // 
            // cmbCOMPortScale2
            // 
            this.cmbCOMPortScale2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCOMPortScale2.FormattingEnabled = true;
            this.cmbCOMPortScale2.Location = new System.Drawing.Point(368, 71);
            this.cmbCOMPortScale2.Margin = new System.Windows.Forms.Padding(2);
            this.cmbCOMPortScale2.Name = "cmbCOMPortScale2";
            this.cmbCOMPortScale2.Size = new System.Drawing.Size(112, 23);
            this.cmbCOMPortScale2.TabIndex = 9;
            this.cmbCOMPortScale2.Text = "Select Port Name";
            // 
            // lblCOMPortScale2
            // 
            this.lblCOMPortScale2.AutoSize = true;
            this.lblCOMPortScale2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCOMPortScale2.Location = new System.Drawing.Point(286, 74);
            this.lblCOMPortScale2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCOMPortScale2.Name = "lblCOMPortScale2";
            this.lblCOMPortScale2.Size = new System.Drawing.Size(59, 15);
            this.lblCOMPortScale2.TabIndex = 8;
            this.lblCOMPortScale2.Text = "COM Port";
            // 
            // cmbScale2Postion
            // 
            this.cmbScale2Postion.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbScale2Postion.FormattingEnabled = true;
            this.cmbScale2Postion.Items.AddRange(new object[] {
            "1",
            "2"});
            this.cmbScale2Postion.Location = new System.Drawing.Point(144, 71);
            this.cmbScale2Postion.Margin = new System.Windows.Forms.Padding(2);
            this.cmbScale2Postion.Name = "cmbScale2Postion";
            this.cmbScale2Postion.Size = new System.Drawing.Size(112, 23);
            this.cmbScale2Postion.TabIndex = 7;
            this.cmbScale2Postion.Text = "Select Scale No.";
            // 
            // lblScale2Pos
            // 
            this.lblScale2Pos.AutoSize = true;
            this.lblScale2Pos.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScale2Pos.Location = new System.Drawing.Point(57, 74);
            this.lblScale2Pos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblScale2Pos.Name = "lblScale2Pos";
            this.lblScale2Pos.Size = new System.Drawing.Size(86, 15);
            this.lblScale2Pos.TabIndex = 6;
            this.lblScale2Pos.Text = "Scale Number";
            // 
            // txtStartChar
            // 
            this.txtStartChar.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStartChar.Location = new System.Drawing.Point(368, 115);
            this.txtStartChar.Margin = new System.Windows.Forms.Padding(2);
            this.txtStartChar.Name = "txtStartChar";
            this.txtStartChar.Size = new System.Drawing.Size(112, 21);
            this.txtStartChar.TabIndex = 13;
            // 
            // lblStartChar
            // 
            this.lblStartChar.AutoSize = true;
            this.lblStartChar.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartChar.Location = new System.Drawing.Point(286, 120);
            this.lblStartChar.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStartChar.Name = "lblStartChar";
            this.lblStartChar.Size = new System.Drawing.Size(62, 15);
            this.lblStartChar.TabIndex = 12;
            this.lblStartChar.Text = "Start Char";
            // 
            // cmbParity
            // 
            this.cmbParity.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbParity.FormattingEnabled = true;
            this.cmbParity.Location = new System.Drawing.Point(368, 160);
            this.cmbParity.Margin = new System.Windows.Forms.Padding(2);
            this.cmbParity.Name = "cmbParity";
            this.cmbParity.Size = new System.Drawing.Size(112, 23);
            this.cmbParity.TabIndex = 21;
            this.cmbParity.Text = "Select Parity";
            // 
            // lblParity
            // 
            this.lblParity.AutoSize = true;
            this.lblParity.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblParity.Location = new System.Drawing.Point(286, 163);
            this.lblParity.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblParity.Name = "lblParity";
            this.lblParity.Size = new System.Drawing.Size(37, 15);
            this.lblParity.TabIndex = 20;
            this.lblParity.Text = "Parity";
            // 
            // cmbStopBit
            // 
            this.cmbStopBit.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStopBit.FormattingEnabled = true;
            this.cmbStopBit.Location = new System.Drawing.Point(144, 160);
            this.cmbStopBit.Margin = new System.Windows.Forms.Padding(2);
            this.cmbStopBit.Name = "cmbStopBit";
            this.cmbStopBit.Size = new System.Drawing.Size(112, 23);
            this.cmbStopBit.TabIndex = 19;
            this.cmbStopBit.Text = "Select Stop Bits";
            // 
            // lblSB
            // 
            this.lblSB.AutoSize = true;
            this.lblSB.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSB.Location = new System.Drawing.Point(82, 163);
            this.lblSB.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSB.Name = "lblSB";
            this.lblSB.Size = new System.Drawing.Size(56, 15);
            this.lblSB.TabIndex = 18;
            this.lblSB.Text = "Stop Bits";
            // 
            // cmbBaudRate
            // 
            this.cmbBaudRate.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBaudRate.FormattingEnabled = true;
            this.cmbBaudRate.Location = new System.Drawing.Point(368, 137);
            this.cmbBaudRate.Margin = new System.Windows.Forms.Padding(2);
            this.cmbBaudRate.Name = "cmbBaudRate";
            this.cmbBaudRate.Size = new System.Drawing.Size(112, 23);
            this.cmbBaudRate.TabIndex = 17;
            this.cmbBaudRate.Text = "Select Baud Rate";
            // 
            // lblBR
            // 
            this.lblBR.AutoSize = true;
            this.lblBR.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBR.Location = new System.Drawing.Point(286, 141);
            this.lblBR.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBR.Name = "lblBR";
            this.lblBR.Size = new System.Drawing.Size(65, 15);
            this.lblBR.TabIndex = 16;
            this.lblBR.Text = "Baud Rate";
            // 
            // cmbDBS
            // 
            this.cmbDBS.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDBS.FormattingEnabled = true;
            this.cmbDBS.Location = new System.Drawing.Point(144, 137);
            this.cmbDBS.Margin = new System.Windows.Forms.Padding(2);
            this.cmbDBS.Name = "cmbDBS";
            this.cmbDBS.Size = new System.Drawing.Size(112, 23);
            this.cmbDBS.TabIndex = 15;
            this.cmbDBS.Text = "Select Data Bits";
            this.cmbDBS.SelectedIndexChanged += new System.EventHandler(this.cmbDBS_SelectedIndexChanged);
            // 
            // lblDBS
            // 
            this.lblDBS.AutoSize = true;
            this.lblDBS.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDBS.Location = new System.Drawing.Point(82, 141);
            this.lblDBS.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDBS.Name = "lblDBS";
            this.lblDBS.Size = new System.Drawing.Size(57, 15);
            this.lblDBS.TabIndex = 14;
            this.lblDBS.Text = "Data Bits";
            // 
            // txtLength
            // 
            this.txtLength.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLength.Location = new System.Drawing.Point(144, 115);
            this.txtLength.Margin = new System.Windows.Forms.Padding(2);
            this.txtLength.Name = "txtLength";
            this.txtLength.Size = new System.Drawing.Size(112, 21);
            this.txtLength.TabIndex = 11;
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLength.Location = new System.Drawing.Point(94, 118);
            this.lblLength.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(45, 15);
            this.lblLength.TabIndex = 10;
            this.lblLength.Text = "Length";
            // 
            // cmbCOMPortScale1
            // 
            this.cmbCOMPortScale1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCOMPortScale1.FormattingEnabled = true;
            this.cmbCOMPortScale1.Location = new System.Drawing.Point(368, 48);
            this.cmbCOMPortScale1.Margin = new System.Windows.Forms.Padding(2);
            this.cmbCOMPortScale1.Name = "cmbCOMPortScale1";
            this.cmbCOMPortScale1.Size = new System.Drawing.Size(112, 23);
            this.cmbCOMPortScale1.TabIndex = 5;
            this.cmbCOMPortScale1.Text = "Select Port Name";
            // 
            // lblCOMPortScale1
            // 
            this.lblCOMPortScale1.AutoSize = true;
            this.lblCOMPortScale1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCOMPortScale1.Location = new System.Drawing.Point(286, 51);
            this.lblCOMPortScale1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCOMPortScale1.Name = "lblCOMPortScale1";
            this.lblCOMPortScale1.Size = new System.Drawing.Size(59, 15);
            this.lblCOMPortScale1.TabIndex = 4;
            this.lblCOMPortScale1.Text = "COM Port";
            // 
            // cmbScale1Postion
            // 
            this.cmbScale1Postion.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbScale1Postion.FormattingEnabled = true;
            this.cmbScale1Postion.Items.AddRange(new object[] {
            "1",
            "2"});
            this.cmbScale1Postion.Location = new System.Drawing.Point(144, 48);
            this.cmbScale1Postion.Margin = new System.Windows.Forms.Padding(2);
            this.cmbScale1Postion.Name = "cmbScale1Postion";
            this.cmbScale1Postion.Size = new System.Drawing.Size(112, 23);
            this.cmbScale1Postion.TabIndex = 3;
            this.cmbScale1Postion.Text = "Select Scale No.";
            // 
            // lblScale1Pos
            // 
            this.lblScale1Pos.AutoSize = true;
            this.lblScale1Pos.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScale1Pos.Location = new System.Drawing.Point(57, 51);
            this.lblScale1Pos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblScale1Pos.Name = "lblScale1Pos";
            this.lblScale1Pos.Size = new System.Drawing.Size(86, 15);
            this.lblScale1Pos.TabIndex = 2;
            this.lblScale1Pos.Text = "Scale Number";
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel8.Controls.Add(this.btnCancel);
            this.panel8.Controls.Add(this.btnAdd);
            this.panel8.Location = new System.Drawing.Point(3, 196);
            this.panel8.Margin = new System.Windows.Forms.Padding(2);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(589, 49);
            this.panel8.TabIndex = 1;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(164, 8);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(76, 33);
            this.btnCancel.TabIndex = 1;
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
            this.btnAdd.Location = new System.Drawing.Point(82, 8);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(76, 33);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // frmWBSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(597, 245);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "frmWBSetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Weigh-Bridge Setup";
            this.Load += new System.EventHandler(this.frmWBSetup_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbBaudRate;
        private System.Windows.Forms.Label lblBR;
        private System.Windows.Forms.ComboBox cmbDBS;
        private System.Windows.Forms.Label lblDBS;
        private System.Windows.Forms.TextBox txtLength;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.ComboBox cmbCOMPortScale1;
        private System.Windows.Forms.Label lblCOMPortScale1;
        private System.Windows.Forms.ComboBox cmbScale1Postion;
        private System.Windows.Forms.Label lblScale1Pos;
        private System.Windows.Forms.TextBox txtStartChar;
        private System.Windows.Forms.Label lblStartChar;
        private System.Windows.Forms.ComboBox cmbParity;
        private System.Windows.Forms.Label lblParity;
        private System.Windows.Forms.ComboBox cmbStopBit;
        private System.Windows.Forms.Label lblSB;
        private System.Windows.Forms.ComboBox cmbCOMPortScale2;
        private System.Windows.Forms.Label lblCOMPortScale2;
        private System.Windows.Forms.ComboBox cmbScale2Postion;
        private System.Windows.Forms.Label lblScale2Pos;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ComboBox cmbStation;
        private System.Windows.Forms.Label lblStation;
    }
}