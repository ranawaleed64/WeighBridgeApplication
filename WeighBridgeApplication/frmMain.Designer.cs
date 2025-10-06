namespace WeighBridgeApplication
{
    partial class frmMain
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Weighbridge");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("SAPDetail");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Setup", new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2});
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Authorization");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("UploadReport");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("Administration", new System.Windows.Forms.TreeNode[] {
            treeNode3,
            treeNode4,
            treeNode5});
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Direct Weight Slip");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Goods Receipt PO");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Goods Return");
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("Post GRPO 2 SAP");
            System.Windows.Forms.TreeNode treeNode11 = new System.Windows.Forms.TreeNode("Post Return 2 SAP");
            System.Windows.Forms.TreeNode treeNode12 = new System.Windows.Forms.TreeNode("Receiving Report");
            System.Windows.Forms.TreeNode treeNode13 = new System.Windows.Forms.TreeNode("Goods Return Report");
            System.Windows.Forms.TreeNode treeNode14 = new System.Windows.Forms.TreeNode("Summary Report");
            System.Windows.Forms.TreeNode treeNode15 = new System.Windows.Forms.TreeNode("Purchase-AP", new System.Windows.Forms.TreeNode[] {
            treeNode7,
            treeNode8,
            treeNode9,
            treeNode10,
            treeNode11,
            treeNode12,
            treeNode13,
            treeNode14});
            System.Windows.Forms.TreeNode treeNode16 = new System.Windows.Forms.TreeNode("Delivery");
            System.Windows.Forms.TreeNode treeNode17 = new System.Windows.Forms.TreeNode("Return");
            System.Windows.Forms.TreeNode treeNode18 = new System.Windows.Forms.TreeNode("Post Delivery 2 SAP");
            System.Windows.Forms.TreeNode treeNode19 = new System.Windows.Forms.TreeNode("Post Return 2 SAP");
            System.Windows.Forms.TreeNode treeNode20 = new System.Windows.Forms.TreeNode("Delivery Report");
            System.Windows.Forms.TreeNode treeNode21 = new System.Windows.Forms.TreeNode("Sales Return Report");
            System.Windows.Forms.TreeNode treeNode22 = new System.Windows.Forms.TreeNode("Sales-AR", new System.Windows.Forms.TreeNode[] {
            treeNode16,
            treeNode17,
            treeNode18,
            treeNode19,
            treeNode20,
            treeNode21});
            System.Windows.Forms.TreeNode treeNode23 = new System.Windows.Forms.TreeNode("Goods Issue");
            System.Windows.Forms.TreeNode treeNode24 = new System.Windows.Forms.TreeNode("Goods Receipt");
            System.Windows.Forms.TreeNode treeNode25 = new System.Windows.Forms.TreeNode("Inventory Transfer");
            System.Windows.Forms.TreeNode treeNode26 = new System.Windows.Forms.TreeNode("Receipt Post 2 SAP");
            System.Windows.Forms.TreeNode treeNode27 = new System.Windows.Forms.TreeNode("Issue Post 2 SAP");
            System.Windows.Forms.TreeNode treeNode28 = new System.Windows.Forms.TreeNode("Transfer Post 2 SAP");
            System.Windows.Forms.TreeNode treeNode29 = new System.Windows.Forms.TreeNode("Goods Receipt Report");
            System.Windows.Forms.TreeNode treeNode30 = new System.Windows.Forms.TreeNode("Goods Issue Report");
            System.Windows.Forms.TreeNode treeNode31 = new System.Windows.Forms.TreeNode("Goods Transfer Report");
            System.Windows.Forms.TreeNode treeNode32 = new System.Windows.Forms.TreeNode("View Report");
            System.Windows.Forms.TreeNode treeNode33 = new System.Windows.Forms.TreeNode("Inventory", new System.Windows.Forms.TreeNode[] {
            treeNode23,
            treeNode24,
            treeNode25,
            treeNode26,
            treeNode27,
            treeNode28,
            treeNode29,
            treeNode30,
            treeNode31,
            treeNode32});
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.BottomToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.TopToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.RightToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.LeftToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.ContentPanel = new System.Windows.Forms.ToolStripContentPanel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logOffToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modulesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.administrationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.weighbridgeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sAPDetailToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.licenseKeyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userRightsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parameterSetupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userLayoutSettingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.parameterMasterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.purchaseAPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manualGoodReceiptPOToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.goodReceiptPOToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MultiItemgoodReceiptPOToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.goodsReturnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MultiItemgoodsReturnToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.qualityFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.post2SAPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.postReturn2SAPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.receivingReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.goodsReturnReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.summaryReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saleARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deliveryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MultideliveryToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.salesReturnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.multisalesReturnToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.postReturn2SAPToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.deliveryReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salesReturnReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inventoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.goodsReceiptToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.goodsIssueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inventoryTransferToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.receiptPost2SAPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.issuePost2SAPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tRansferPost2SAPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.goodsReceiptReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.goodsIssueReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.goodsTransferReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewUploadedReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.masterDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yardTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.packerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.welcomeScreenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsMain = new System.Windows.Forms.ToolStrip();
            this.tsWelcomeUser = new System.Windows.Forms.ToolStripLabel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.treeVwModulePanel = new System.Windows.Forms.TreeView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.lblWelComeUser = new System.Windows.Forms.Label();
            this.promotionSetupToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.tsMain.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // BottomToolStripPanel
            // 
            this.BottomToolStripPanel.Location = new System.Drawing.Point(0, 0);
            this.BottomToolStripPanel.Name = "BottomToolStripPanel";
            this.BottomToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.BottomToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.BottomToolStripPanel.Size = new System.Drawing.Size(0, 0);
            // 
            // TopToolStripPanel
            // 
            this.TopToolStripPanel.Location = new System.Drawing.Point(0, 0);
            this.TopToolStripPanel.Name = "TopToolStripPanel";
            this.TopToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.TopToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.TopToolStripPanel.Size = new System.Drawing.Size(0, 0);
            // 
            // RightToolStripPanel
            // 
            this.RightToolStripPanel.Location = new System.Drawing.Point(0, 0);
            this.RightToolStripPanel.Name = "RightToolStripPanel";
            this.RightToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.RightToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.RightToolStripPanel.Size = new System.Drawing.Size(0, 0);
            // 
            // LeftToolStripPanel
            // 
            this.LeftToolStripPanel.Location = new System.Drawing.Point(0, 0);
            this.LeftToolStripPanel.Name = "LeftToolStripPanel";
            this.LeftToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.LeftToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.LeftToolStripPanel.Size = new System.Drawing.Size(0, 0);
            // 
            // ContentPanel
            // 
            this.ContentPanel.AutoScroll = true;
            this.ContentPanel.Size = new System.Drawing.Size(1343, 512);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.modulesToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1024, 32);
            this.menuStrip1.TabIndex = 11;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.closeToolStripMenuItem,
            this.exitToolStripMenuItem,
            this.logOffToolStripMenuItem});
            this.fileToolStripMenuItem.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fileToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(60, 28);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // closeToolStripMenuItem
            // 
            this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            this.closeToolStripMenuItem.Size = new System.Drawing.Size(179, 34);
            this.closeToolStripMenuItem.Text = "&Close";
            this.closeToolStripMenuItem.Click += new System.EventHandler(this.closeToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(179, 34);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // logOffToolStripMenuItem
            // 
            this.logOffToolStripMenuItem.Name = "logOffToolStripMenuItem";
            this.logOffToolStripMenuItem.Size = new System.Drawing.Size(179, 34);
            this.logOffToolStripMenuItem.Text = "Log Off";
            this.logOffToolStripMenuItem.Click += new System.EventHandler(this.logOffToolStripMenuItem_Click);
            // 
            // modulesToolStripMenuItem
            // 
            this.modulesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.administrationToolStripMenuItem,
            this.purchaseAPToolStripMenuItem,
            this.saleARToolStripMenuItem,
            this.inventoryToolStripMenuItem,
            this.reportsToolStripMenuItem,
            this.masterDataToolStripMenuItem});
            this.modulesToolStripMenuItem.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.modulesToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.modulesToolStripMenuItem.Name = "modulesToolStripMenuItem";
            this.modulesToolStripMenuItem.Size = new System.Drawing.Size(104, 28);
            this.modulesToolStripMenuItem.Text = "&Modules";
            // 
            // administrationToolStripMenuItem
            // 
            this.administrationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingToolStripMenuItem,
            this.toolStripMenuItem2,
            this.parameterMasterToolStripMenuItem});
            this.administrationToolStripMenuItem.Name = "administrationToolStripMenuItem";
            this.administrationToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.administrationToolStripMenuItem.Text = "&Administration";
            // 
            // settingToolStripMenuItem
            // 
            this.settingToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.weighbridgeToolStripMenuItem,
            this.sAPDetailToolStripMenuItem1,
            this.licenseKeyToolStripMenuItem,
            this.userRightsToolStripMenuItem,
            this.parameterSetupToolStripMenuItem,
            this.userLayoutSettingToolStripMenuItem});
            this.settingToolStripMenuItem.Name = "settingToolStripMenuItem";
            this.settingToolStripMenuItem.Size = new System.Drawing.Size(279, 34);
            this.settingToolStripMenuItem.Text = "&Setup";
            // 
            // weighbridgeToolStripMenuItem
            // 
            this.weighbridgeToolStripMenuItem.Name = "weighbridgeToolStripMenuItem";
            this.weighbridgeToolStripMenuItem.Size = new System.Drawing.Size(295, 34);
            this.weighbridgeToolStripMenuItem.Text = "&Weighbridge";
            this.weighbridgeToolStripMenuItem.Click += new System.EventHandler(this.weighbridgeToolStripMenuItem_Click);
            // 
            // sAPDetailToolStripMenuItem1
            // 
            this.sAPDetailToolStripMenuItem1.Name = "sAPDetailToolStripMenuItem1";
            this.sAPDetailToolStripMenuItem1.Size = new System.Drawing.Size(295, 34);
            this.sAPDetailToolStripMenuItem1.Text = "SAP Detail";
            this.sAPDetailToolStripMenuItem1.Click += new System.EventHandler(this.sAPDetailToolStripMenuItem1_Click);
            // 
            // licenseKeyToolStripMenuItem
            // 
            this.licenseKeyToolStripMenuItem.Name = "licenseKeyToolStripMenuItem";
            this.licenseKeyToolStripMenuItem.Size = new System.Drawing.Size(295, 34);
            this.licenseKeyToolStripMenuItem.Text = "&License Key";
            this.licenseKeyToolStripMenuItem.Click += new System.EventHandler(this.licenseKeyToolStripMenuItem_Click);
            // 
            // userRightsToolStripMenuItem
            // 
            this.userRightsToolStripMenuItem.Name = "userRightsToolStripMenuItem";
            this.userRightsToolStripMenuItem.Size = new System.Drawing.Size(295, 34);
            this.userRightsToolStripMenuItem.Text = "User Rights";
            this.userRightsToolStripMenuItem.Click += new System.EventHandler(this.userRightsToolStripMenuItem_Click);
            // 
            // parameterSetupToolStripMenuItem
            // 
            this.parameterSetupToolStripMenuItem.Name = "parameterSetupToolStripMenuItem";
            this.parameterSetupToolStripMenuItem.Size = new System.Drawing.Size(295, 34);
            this.parameterSetupToolStripMenuItem.Text = "Parameter Setup";
            this.parameterSetupToolStripMenuItem.Visible = false;
            this.parameterSetupToolStripMenuItem.Click += new System.EventHandler(this.parameterSetupToolStripMenuItem_Click);
            // 
            // userLayoutSettingToolStripMenuItem
            // 
            this.userLayoutSettingToolStripMenuItem.Name = "userLayoutSettingToolStripMenuItem";
            this.userLayoutSettingToolStripMenuItem.Size = new System.Drawing.Size(295, 34);
            this.userLayoutSettingToolStripMenuItem.Text = "User Layout Setting";
            this.userLayoutSettingToolStripMenuItem.Click += new System.EventHandler(this.userLayoutSettingToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(279, 34);
            this.toolStripMenuItem2.Text = "Upload Report";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // parameterMasterToolStripMenuItem
            // 
            this.parameterMasterToolStripMenuItem.Name = "parameterMasterToolStripMenuItem";
            this.parameterMasterToolStripMenuItem.Size = new System.Drawing.Size(279, 34);
            this.parameterMasterToolStripMenuItem.Text = "Parameter Master";
            this.parameterMasterToolStripMenuItem.Visible = false;
            this.parameterMasterToolStripMenuItem.Click += new System.EventHandler(this.parameterMasterToolStripMenuItem_Click);
            // 
            // purchaseAPToolStripMenuItem
            // 
            this.purchaseAPToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.manualGoodReceiptPOToolStripMenuItem,
            this.goodReceiptPOToolStripMenuItem,
            this.MultiItemgoodReceiptPOToolStripMenuItem1,
            this.goodsReturnToolStripMenuItem,
            this.MultiItemgoodsReturnToolStripMenuItem1,
            this.qualityFormToolStripMenuItem,
            this.post2SAPToolStripMenuItem,
            this.postReturn2SAPToolStripMenuItem,
            this.receivingReportToolStripMenuItem,
            this.goodsReturnReportToolStripMenuItem,
            this.summaryReportToolStripMenuItem});
            this.purchaseAPToolStripMenuItem.Name = "purchaseAPToolStripMenuItem";
            this.purchaseAPToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.purchaseAPToolStripMenuItem.Text = "&Purchase-AP";
            // 
            // manualGoodReceiptPOToolStripMenuItem
            // 
            this.manualGoodReceiptPOToolStripMenuItem.Enabled = false;
            this.manualGoodReceiptPOToolStripMenuItem.Name = "manualGoodReceiptPOToolStripMenuItem";
            this.manualGoodReceiptPOToolStripMenuItem.Size = new System.Drawing.Size(309, 34);
            this.manualGoodReceiptPOToolStripMenuItem.Text = "Direct Weight Slip";
            this.manualGoodReceiptPOToolStripMenuItem.Visible = false;
            this.manualGoodReceiptPOToolStripMenuItem.Click += new System.EventHandler(this.manualGoodReceiptPOToolStripMenuItem_Click);
            // 
            // goodReceiptPOToolStripMenuItem
            // 
            this.goodReceiptPOToolStripMenuItem.Name = "goodReceiptPOToolStripMenuItem";
            this.goodReceiptPOToolStripMenuItem.Size = new System.Drawing.Size(309, 34);
            this.goodReceiptPOToolStripMenuItem.Text = "&Raw Material";
            this.goodReceiptPOToolStripMenuItem.Click += new System.EventHandler(this.goodsReceiptPOToolStripMenuItem_Click);
            // 
            // MultiItemgoodReceiptPOToolStripMenuItem1
            // 
            this.MultiItemgoodReceiptPOToolStripMenuItem1.Enabled = false;
            this.MultiItemgoodReceiptPOToolStripMenuItem1.Name = "MultiItemgoodReceiptPOToolStripMenuItem1";
            this.MultiItemgoodReceiptPOToolStripMenuItem1.Size = new System.Drawing.Size(309, 34);
            this.MultiItemgoodReceiptPOToolStripMenuItem1.Text = "Good &Receipt PO";
            this.MultiItemgoodReceiptPOToolStripMenuItem1.Visible = false;
            this.MultiItemgoodReceiptPOToolStripMenuItem1.Click += new System.EventHandler(this.MultiItemgoodReceiptPOToolStripMenuItem1_Click);
            // 
            // goodsReturnToolStripMenuItem
            // 
            this.goodsReturnToolStripMenuItem.Enabled = false;
            this.goodsReturnToolStripMenuItem.Name = "goodsReturnToolStripMenuItem";
            this.goodsReturnToolStripMenuItem.Size = new System.Drawing.Size(309, 34);
            this.goodsReturnToolStripMenuItem.Text = "&Goods Return";
            this.goodsReturnToolStripMenuItem.Visible = false;
            this.goodsReturnToolStripMenuItem.Click += new System.EventHandler(this.goodsReturnToolStripMenuItem_Click);
            // 
            // MultiItemgoodsReturnToolStripMenuItem1
            // 
            this.MultiItemgoodsReturnToolStripMenuItem1.Enabled = false;
            this.MultiItemgoodsReturnToolStripMenuItem1.Name = "MultiItemgoodsReturnToolStripMenuItem1";
            this.MultiItemgoodsReturnToolStripMenuItem1.Size = new System.Drawing.Size(309, 34);
            this.MultiItemgoodsReturnToolStripMenuItem1.Text = "&Goods Return";
            this.MultiItemgoodsReturnToolStripMenuItem1.Visible = false;
            this.MultiItemgoodsReturnToolStripMenuItem1.Click += new System.EventHandler(this.MultiItemgoodsReturnToolStripMenuItem1_Click);
            // 
            // qualityFormToolStripMenuItem
            // 
            this.qualityFormToolStripMenuItem.Enabled = false;
            this.qualityFormToolStripMenuItem.Name = "qualityFormToolStripMenuItem";
            this.qualityFormToolStripMenuItem.Size = new System.Drawing.Size(309, 34);
            this.qualityFormToolStripMenuItem.Text = "Quality Form";
            this.qualityFormToolStripMenuItem.Visible = false;
            this.qualityFormToolStripMenuItem.Click += new System.EventHandler(this.qualityFormToolStripMenuItem_Click);
            // 
            // post2SAPToolStripMenuItem
            // 
            this.post2SAPToolStripMenuItem.Name = "post2SAPToolStripMenuItem";
            this.post2SAPToolStripMenuItem.Size = new System.Drawing.Size(309, 34);
            this.post2SAPToolStripMenuItem.Text = "Raw Material Post";
            this.post2SAPToolStripMenuItem.Click += new System.EventHandler(this.post2SAPToolStripMenuItem_Click);
            // 
            // postReturn2SAPToolStripMenuItem
            // 
            this.postReturn2SAPToolStripMenuItem.Enabled = false;
            this.postReturn2SAPToolStripMenuItem.Name = "postReturn2SAPToolStripMenuItem";
            this.postReturn2SAPToolStripMenuItem.Size = new System.Drawing.Size(309, 34);
            this.postReturn2SAPToolStripMenuItem.Text = "Post Return 2 SAP";
            this.postReturn2SAPToolStripMenuItem.Visible = false;
            this.postReturn2SAPToolStripMenuItem.Click += new System.EventHandler(this.postReturn2SAPToolStripMenuItem_Click);
            // 
            // receivingReportToolStripMenuItem
            // 
            this.receivingReportToolStripMenuItem.Enabled = false;
            this.receivingReportToolStripMenuItem.Name = "receivingReportToolStripMenuItem";
            this.receivingReportToolStripMenuItem.Size = new System.Drawing.Size(309, 34);
            this.receivingReportToolStripMenuItem.Text = "Receiving Report";
            this.receivingReportToolStripMenuItem.Visible = false;
            this.receivingReportToolStripMenuItem.Click += new System.EventHandler(this.receivingReportToolStripMenuItem_Click);
            // 
            // goodsReturnReportToolStripMenuItem
            // 
            this.goodsReturnReportToolStripMenuItem.Enabled = false;
            this.goodsReturnReportToolStripMenuItem.Name = "goodsReturnReportToolStripMenuItem";
            this.goodsReturnReportToolStripMenuItem.Size = new System.Drawing.Size(309, 34);
            this.goodsReturnReportToolStripMenuItem.Text = "Goods Return Report";
            this.goodsReturnReportToolStripMenuItem.Visible = false;
            this.goodsReturnReportToolStripMenuItem.Click += new System.EventHandler(this.goodsReturnReportToolStripMenuItem_Click);
            // 
            // summaryReportToolStripMenuItem
            // 
            this.summaryReportToolStripMenuItem.Enabled = false;
            this.summaryReportToolStripMenuItem.Name = "summaryReportToolStripMenuItem";
            this.summaryReportToolStripMenuItem.Size = new System.Drawing.Size(309, 34);
            this.summaryReportToolStripMenuItem.Text = "Summary Report";
            this.summaryReportToolStripMenuItem.Visible = false;
            this.summaryReportToolStripMenuItem.Click += new System.EventHandler(this.summaryReportToolStripMenuItem_Click);
            // 
            // saleARToolStripMenuItem
            // 
            this.saleARToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.deliveryToolStripMenuItem,
            this.MultideliveryToolStripMenuItem1,
            this.salesReturnToolStripMenuItem,
            this.multisalesReturnToolStripMenuItem1,
            this.toolStripMenuItem1,
            this.postReturn2SAPToolStripMenuItem1,
            this.deliveryReportToolStripMenuItem,
            this.salesReturnReportToolStripMenuItem});
            this.saleARToolStripMenuItem.Name = "saleARToolStripMenuItem";
            this.saleARToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.saleARToolStripMenuItem.Text = "&Sale-AR";
            // 
            // deliveryToolStripMenuItem
            // 
            this.deliveryToolStripMenuItem.Name = "deliveryToolStripMenuItem";
            this.deliveryToolStripMenuItem.Size = new System.Drawing.Size(301, 34);
            this.deliveryToolStripMenuItem.Text = "&Delivery";
            this.deliveryToolStripMenuItem.Click += new System.EventHandler(this.deliveryToolStripMenuItem_Click);
            // 
            // MultideliveryToolStripMenuItem1
            // 
            this.MultideliveryToolStripMenuItem1.Enabled = false;
            this.MultideliveryToolStripMenuItem1.Name = "MultideliveryToolStripMenuItem1";
            this.MultideliveryToolStripMenuItem1.Size = new System.Drawing.Size(301, 34);
            this.MultideliveryToolStripMenuItem1.Text = "Delivery";
            this.MultideliveryToolStripMenuItem1.Visible = false;
            this.MultideliveryToolStripMenuItem1.Click += new System.EventHandler(this.MultideliveryToolStripMenuItem1_Click);
            // 
            // salesReturnToolStripMenuItem
            // 
            this.salesReturnToolStripMenuItem.Enabled = false;
            this.salesReturnToolStripMenuItem.Name = "salesReturnToolStripMenuItem";
            this.salesReturnToolStripMenuItem.Size = new System.Drawing.Size(301, 34);
            this.salesReturnToolStripMenuItem.Text = "&Sales Return";
            this.salesReturnToolStripMenuItem.Visible = false;
            this.salesReturnToolStripMenuItem.Click += new System.EventHandler(this.salesReturnToolStripMenuItem_Click);
            // 
            // multisalesReturnToolStripMenuItem1
            // 
            this.multisalesReturnToolStripMenuItem1.Enabled = false;
            this.multisalesReturnToolStripMenuItem1.Name = "multisalesReturnToolStripMenuItem1";
            this.multisalesReturnToolStripMenuItem1.Size = new System.Drawing.Size(301, 34);
            this.multisalesReturnToolStripMenuItem1.Text = "&Sales Return";
            this.multisalesReturnToolStripMenuItem1.Visible = false;
            this.multisalesReturnToolStripMenuItem1.Click += new System.EventHandler(this.multisalesReturnToolStripMenuItem1_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(301, 34);
            this.toolStripMenuItem1.Text = "Post Delivery 2 SAP";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // postReturn2SAPToolStripMenuItem1
            // 
            this.postReturn2SAPToolStripMenuItem1.Enabled = false;
            this.postReturn2SAPToolStripMenuItem1.Name = "postReturn2SAPToolStripMenuItem1";
            this.postReturn2SAPToolStripMenuItem1.Size = new System.Drawing.Size(301, 34);
            this.postReturn2SAPToolStripMenuItem1.Text = "Post Return 2 SAP";
            this.postReturn2SAPToolStripMenuItem1.Visible = false;
            this.postReturn2SAPToolStripMenuItem1.Click += new System.EventHandler(this.postReturn2SAPToolStripMenuItem1_Click);
            // 
            // deliveryReportToolStripMenuItem
            // 
            this.deliveryReportToolStripMenuItem.Enabled = false;
            this.deliveryReportToolStripMenuItem.Name = "deliveryReportToolStripMenuItem";
            this.deliveryReportToolStripMenuItem.Size = new System.Drawing.Size(301, 34);
            this.deliveryReportToolStripMenuItem.Text = "Delivery Report";
            this.deliveryReportToolStripMenuItem.Visible = false;
            this.deliveryReportToolStripMenuItem.Click += new System.EventHandler(this.deliveryReportToolStripMenuItem_Click);
            // 
            // salesReturnReportToolStripMenuItem
            // 
            this.salesReturnReportToolStripMenuItem.Enabled = false;
            this.salesReturnReportToolStripMenuItem.Name = "salesReturnReportToolStripMenuItem";
            this.salesReturnReportToolStripMenuItem.Size = new System.Drawing.Size(301, 34);
            this.salesReturnReportToolStripMenuItem.Text = "Sales Return Report";
            this.salesReturnReportToolStripMenuItem.Visible = false;
            this.salesReturnReportToolStripMenuItem.Click += new System.EventHandler(this.salesReturnReportToolStripMenuItem_Click);
            // 
            // inventoryToolStripMenuItem
            // 
            this.inventoryToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.goodsReceiptToolStripMenuItem,
            this.goodsIssueToolStripMenuItem,
            this.inventoryTransferToolStripMenuItem,
            this.receiptPost2SAPToolStripMenuItem,
            this.issuePost2SAPToolStripMenuItem,
            this.tRansferPost2SAPToolStripMenuItem,
            this.goodsReceiptReportToolStripMenuItem,
            this.goodsIssueReportToolStripMenuItem,
            this.goodsTransferReportToolStripMenuItem});
            this.inventoryToolStripMenuItem.Enabled = false;
            this.inventoryToolStripMenuItem.Name = "inventoryToolStripMenuItem";
            this.inventoryToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.inventoryToolStripMenuItem.Text = "&Inventory";
            this.inventoryToolStripMenuItem.Visible = false;
            // 
            // goodsReceiptToolStripMenuItem
            // 
            this.goodsReceiptToolStripMenuItem.Name = "goodsReceiptToolStripMenuItem";
            this.goodsReceiptToolStripMenuItem.Size = new System.Drawing.Size(324, 34);
            this.goodsReceiptToolStripMenuItem.Text = "Goods &Receipt";
            this.goodsReceiptToolStripMenuItem.Click += new System.EventHandler(this.goodsReceiptToolStripMenuItem_Click);
            // 
            // goodsIssueToolStripMenuItem
            // 
            this.goodsIssueToolStripMenuItem.Name = "goodsIssueToolStripMenuItem";
            this.goodsIssueToolStripMenuItem.Size = new System.Drawing.Size(324, 34);
            this.goodsIssueToolStripMenuItem.Text = "Goods &Issue";
            this.goodsIssueToolStripMenuItem.Click += new System.EventHandler(this.goodsIssueToolStripMenuItem_Click);
            // 
            // inventoryTransferToolStripMenuItem
            // 
            this.inventoryTransferToolStripMenuItem.Name = "inventoryTransferToolStripMenuItem";
            this.inventoryTransferToolStripMenuItem.Size = new System.Drawing.Size(324, 34);
            this.inventoryTransferToolStripMenuItem.Text = "Inventory &Transfer";
            this.inventoryTransferToolStripMenuItem.Click += new System.EventHandler(this.inventoryTransferToolStripMenuItem_Click);
            // 
            // receiptPost2SAPToolStripMenuItem
            // 
            this.receiptPost2SAPToolStripMenuItem.Name = "receiptPost2SAPToolStripMenuItem";
            this.receiptPost2SAPToolStripMenuItem.Size = new System.Drawing.Size(324, 34);
            this.receiptPost2SAPToolStripMenuItem.Text = "Receipt Post 2 SAP";
            this.receiptPost2SAPToolStripMenuItem.Click += new System.EventHandler(this.receiptPost2SAPToolStripMenuItem_Click);
            // 
            // issuePost2SAPToolStripMenuItem
            // 
            this.issuePost2SAPToolStripMenuItem.Name = "issuePost2SAPToolStripMenuItem";
            this.issuePost2SAPToolStripMenuItem.Size = new System.Drawing.Size(324, 34);
            this.issuePost2SAPToolStripMenuItem.Text = "Issue Post 2 SAP";
            this.issuePost2SAPToolStripMenuItem.Click += new System.EventHandler(this.issuePost2SAPToolStripMenuItem_Click);
            // 
            // tRansferPost2SAPToolStripMenuItem
            // 
            this.tRansferPost2SAPToolStripMenuItem.Name = "tRansferPost2SAPToolStripMenuItem";
            this.tRansferPost2SAPToolStripMenuItem.Size = new System.Drawing.Size(324, 34);
            this.tRansferPost2SAPToolStripMenuItem.Text = "Transfer Post 2 SAP";
            this.tRansferPost2SAPToolStripMenuItem.Click += new System.EventHandler(this.tRansferPost2SAPToolStripMenuItem_Click);
            // 
            // goodsReceiptReportToolStripMenuItem
            // 
            this.goodsReceiptReportToolStripMenuItem.Name = "goodsReceiptReportToolStripMenuItem";
            this.goodsReceiptReportToolStripMenuItem.Size = new System.Drawing.Size(324, 34);
            this.goodsReceiptReportToolStripMenuItem.Text = "Goods Receipt Report";
            this.goodsReceiptReportToolStripMenuItem.Click += new System.EventHandler(this.goodsReceiptReportToolStripMenuItem_Click);
            // 
            // goodsIssueReportToolStripMenuItem
            // 
            this.goodsIssueReportToolStripMenuItem.Name = "goodsIssueReportToolStripMenuItem";
            this.goodsIssueReportToolStripMenuItem.Size = new System.Drawing.Size(324, 34);
            this.goodsIssueReportToolStripMenuItem.Text = "Goods Issue Report";
            this.goodsIssueReportToolStripMenuItem.Click += new System.EventHandler(this.goodsIssueReportToolStripMenuItem_Click);
            // 
            // goodsTransferReportToolStripMenuItem
            // 
            this.goodsTransferReportToolStripMenuItem.Name = "goodsTransferReportToolStripMenuItem";
            this.goodsTransferReportToolStripMenuItem.Size = new System.Drawing.Size(324, 34);
            this.goodsTransferReportToolStripMenuItem.Text = "Goods Transfer Report";
            this.goodsTransferReportToolStripMenuItem.Click += new System.EventHandler(this.goodsTransferReportToolStripMenuItem_Click);
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewUploadedReportToolStripMenuItem});
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.reportsToolStripMenuItem.Text = "Reports";
            // 
            // viewUploadedReportToolStripMenuItem
            // 
            this.viewUploadedReportToolStripMenuItem.Name = "viewUploadedReportToolStripMenuItem";
            this.viewUploadedReportToolStripMenuItem.Size = new System.Drawing.Size(317, 34);
            this.viewUploadedReportToolStripMenuItem.Text = "View Uploaded Report";
            this.viewUploadedReportToolStripMenuItem.Click += new System.EventHandler(this.viewUploadedReportToolStripMenuItem_Click);
            // 
            // masterDataToolStripMenuItem
            // 
            this.masterDataToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yardTypeToolStripMenuItem,
            this.packerToolStripMenuItem,
            this.toolStripMenuItem3,
            this.toolStripMenuItem4,
            this.toolStripMenuItem5,
            this.promotionSetupToolStripMenuItem1});
            this.masterDataToolStripMenuItem.Name = "masterDataToolStripMenuItem";
            this.masterDataToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.masterDataToolStripMenuItem.Text = "Master Data";
            // 
            // yardTypeToolStripMenuItem
            // 
            this.yardTypeToolStripMenuItem.Name = "yardTypeToolStripMenuItem";
            this.yardTypeToolStripMenuItem.Size = new System.Drawing.Size(296, 34);
            this.yardTypeToolStripMenuItem.Text = "Yard Type";
            this.yardTypeToolStripMenuItem.Click += new System.EventHandler(this.yardTypeToolStripMenuItem_Click);
            // 
            // packerToolStripMenuItem
            // 
            this.packerToolStripMenuItem.Name = "packerToolStripMenuItem";
            this.packerToolStripMenuItem.Size = new System.Drawing.Size(296, 34);
            this.packerToolStripMenuItem.Text = "Vehicle Registration";
            this.packerToolStripMenuItem.Click += new System.EventHandler(this.packerToolStripMenuItem_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(296, 34);
            this.toolStripMenuItem3.Text = "Barge";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.toolStripMenuItem3_Click_1);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(296, 34);
            this.toolStripMenuItem4.Text = "Tolerance";
            this.toolStripMenuItem4.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(296, 34);
            this.toolStripMenuItem5.Text = "Destination";
            this.toolStripMenuItem5.Click += new System.EventHandler(this.toolStripMenuItem5_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.welcomeScreenToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.helpToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(67, 28);
            this.helpToolStripMenuItem.Text = "&Help";
            // 
            // welcomeScreenToolStripMenuItem
            // 
            this.welcomeScreenToolStripMenuItem.Name = "welcomeScreenToolStripMenuItem";
            this.welcomeScreenToolStripMenuItem.Size = new System.Drawing.Size(271, 34);
            this.welcomeScreenToolStripMenuItem.Text = "&Welcome Screen";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(271, 34);
            this.aboutToolStripMenuItem.Text = "&About";
            // 
            // tsMain
            // 
            this.tsMain.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsMain.ImageScalingSize = new System.Drawing.Size(25, 25);
            this.tsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsWelcomeUser});
            this.tsMain.Location = new System.Drawing.Point(0, 24);
            this.tsMain.Name = "tsMain";
            this.tsMain.Size = new System.Drawing.Size(1024, 25);
            this.tsMain.TabIndex = 12;
            this.tsMain.Visible = false;
            // 
            // tsWelcomeUser
            // 
            this.tsWelcomeUser.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsWelcomeUser.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsWelcomeUser.ForeColor = System.Drawing.Color.Black;
            this.tsWelcomeUser.Name = "tsWelcomeUser";
            this.tsWelcomeUser.Size = new System.Drawing.Size(122, 20);
            this.tsWelcomeUser.Text = "Welcome Message";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Location = new System.Drawing.Point(0, 663);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1024, 22);
            this.statusStrip1.TabIndex = 13;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.flowLayoutPanel1.Controls.Add(this.treeVwModulePanel);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanel1.ForeColor = System.Drawing.Color.White;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 32);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(204, 631);
            this.flowLayoutPanel1.TabIndex = 15;
            // 
            // treeVwModulePanel
            // 
            this.treeVwModulePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(97)))));
            this.treeVwModulePanel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeVwModulePanel.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.treeVwModulePanel.ForeColor = System.Drawing.Color.White;
            this.treeVwModulePanel.ImageIndex = 0;
            this.treeVwModulePanel.ImageList = this.imageList1;
            this.treeVwModulePanel.ItemHeight = 30;
            this.treeVwModulePanel.Location = new System.Drawing.Point(3, 3);
            this.treeVwModulePanel.Name = "treeVwModulePanel";
            treeNode1.Name = "NodeWeighbridgeSetup";
            treeNode1.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode1.Text = "Weighbridge";
            treeNode2.Name = "NodeSAPDetail";
            treeNode2.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode2.Text = "SAPDetail";
            treeNode3.ImageIndex = -2;
            treeNode3.Name = "NodeAdminSet";
            treeNode3.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode3.Text = "Setup";
            treeNode4.ImageIndex = -2;
            treeNode4.Name = "NodeAdminAuth";
            treeNode4.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode4.Text = "Authorization";
            treeNode5.Name = "NodeUploadReport";
            treeNode5.NodeFont = new System.Drawing.Font("Arial", 9F);
            treeNode5.Text = "UploadReport";
            treeNode6.ImageIndex = 0;
            treeNode6.Name = "NodeAdmin";
            treeNode6.Text = "Administration";
            treeNode6.ToolTipText = "Admin";
            treeNode7.Name = "NodePAPDirectWeightSlip";
            treeNode7.Text = "Direct Weight Slip";
            treeNode8.ImageIndex = 1;
            treeNode8.Name = "NodePAPGRPO";
            treeNode8.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode8.Text = "Goods Receipt PO";
            treeNode9.ImageIndex = 1;
            treeNode9.Name = "NodePAPGR";
            treeNode9.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode9.Text = "Goods Return";
            treeNode10.Name = "NodePostGRPO2SAP";
            treeNode10.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode10.Text = "Post GRPO 2 SAP";
            treeNode11.Name = "NodePostReturn2SAP";
            treeNode11.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode11.Text = "Post Return 2 SAP";
            treeNode12.Name = "NodeReceivingReport";
            treeNode12.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode12.Text = "Receiving Report";
            treeNode13.Name = "NodeGoodsReturnReport";
            treeNode13.Text = "Goods Return Report";
            treeNode14.Name = "NodeSummaryReport";
            treeNode14.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode14.Text = "Summary Report";
            treeNode15.ImageIndex = 1;
            treeNode15.Name = "NodePAP";
            treeNode15.Text = "Purchase-AP";
            treeNode16.ImageIndex = 2;
            treeNode16.Name = "NodeSARDEL";
            treeNode16.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode16.Text = "Delivery";
            treeNode17.ImageIndex = 2;
            treeNode17.Name = "NodeSARDRet";
            treeNode17.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode17.Text = "Return";
            treeNode18.Name = "NodePostDelivery2SAP";
            treeNode18.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode18.Text = "Post Delivery 2 SAP";
            treeNode19.Name = "NodePostReturn2SAP";
            treeNode19.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode19.Text = "Post Return 2 SAP";
            treeNode20.Name = "NodeDeliveryReport";
            treeNode20.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode20.Text = "Delivery Report";
            treeNode21.Name = "NodeSalesReturnReport";
            treeNode21.Text = "Sales Return Report";
            treeNode22.ImageIndex = 2;
            treeNode22.Name = "NodeSAR";
            treeNode22.Text = "Sales-AR";
            treeNode23.ImageIndex = 3;
            treeNode23.Name = "NodeInvGI";
            treeNode23.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode23.Text = "Goods Issue";
            treeNode24.ImageIndex = 3;
            treeNode24.Name = "NodeInvRec";
            treeNode24.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode24.Text = "Goods Receipt";
            treeNode25.ImageIndex = 3;
            treeNode25.Name = "NodeInvTrf";
            treeNode25.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode25.Text = "Inventory Transfer";
            treeNode26.Name = "NodeReceiptPost2SAP";
            treeNode26.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode26.Text = "Receipt Post 2 SAP";
            treeNode27.Name = "NodeIssuePost2SAP";
            treeNode27.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode27.Text = "Issue Post 2 SAP";
            treeNode28.Name = "NodeTransferPost2SAP";
            treeNode28.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode28.Text = "Transfer Post 2 SAP";
            treeNode29.Name = "NodeInvGoodsReceiptReport";
            treeNode29.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode29.Text = "Goods Receipt Report";
            treeNode30.Name = "NodeInvGoodsIssueReport";
            treeNode30.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode30.Text = "Goods Issue Report";
            treeNode31.Name = "NodeInvGoodsTransferReport";
            treeNode31.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode31.Text = "Goods Transfer Report";
            treeNode32.Name = "NodeViewUploadedReport";
            treeNode32.NodeFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            treeNode32.Text = "View Report";
            treeNode33.ImageIndex = 3;
            treeNode33.Name = "NodeInv";
            treeNode33.Text = "Inventory";
            this.treeVwModulePanel.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode6,
            treeNode15,
            treeNode22,
            treeNode33});
            this.treeVwModulePanel.SelectedImageIndex = 0;
            this.treeVwModulePanel.Size = new System.Drawing.Size(201, 555);
            this.treeVwModulePanel.TabIndex = 0;
            this.treeVwModulePanel.AfterExpand += new System.Windows.Forms.TreeViewEventHandler(this.treeVwModulePanel_AfterExpand);
            this.treeVwModulePanel.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeVwModulePanel_AfterSelect_1);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "admin1.jpg");
            this.imageList1.Images.SetKeyName(1, "purchase1.jpg");
            this.imageList1.Images.SetKeyName(2, "Sales3.jpg");
            this.imageList1.Images.SetKeyName(3, "inventory1.png");
            // 
            // lblWelComeUser
            // 
            this.lblWelComeUser.AutoSize = true;
            this.lblWelComeUser.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelComeUser.Location = new System.Drawing.Point(214, 3);
            this.lblWelComeUser.Name = "lblWelComeUser";
            this.lblWelComeUser.Size = new System.Drawing.Size(0, 21);
            this.lblWelComeUser.TabIndex = 17;
            // 
            // promotionSetupToolStripMenuItem1
            // 
            this.promotionSetupToolStripMenuItem1.Name = "promotionSetupToolStripMenuItem1";
            this.promotionSetupToolStripMenuItem1.Size = new System.Drawing.Size(296, 34);
            this.promotionSetupToolStripMenuItem1.Text = "Promotion Setup";
            this.promotionSetupToolStripMenuItem1.Click += new System.EventHandler(this.promotionSetupToolStripMenuItem1_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1024, 685);
            this.Controls.Add(this.lblWelComeUser);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.tsMain);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Tag = "1.64";
            this.Text = "Weigh-bridge App(version - Almabrooka Live )";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMain_FormClosed);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tsMain.ResumeLayout(false);
            this.tsMain.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modulesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem administrationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem purchaseAPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem goodReceiptPOToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saleARToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inventoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStrip tsMain;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripMenuItem settingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem goodsReturnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deliveryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salesReturnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem goodsIssueToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem goodsReceiptToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inventoryTransferToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem welcomeScreenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.ToolStripPanel BottomToolStripPanel;
        private System.Windows.Forms.ToolStripPanel TopToolStripPanel;
        private System.Windows.Forms.ToolStripPanel RightToolStripPanel;
        private System.Windows.Forms.ToolStripPanel LeftToolStripPanel;
        private System.Windows.Forms.ToolStripContentPanel ContentPanel;
        private System.Windows.Forms.TreeView treeVwModulePanel;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripLabel tsWelcomeUser;
        private System.Windows.Forms.ToolStripMenuItem weighbridgeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem receivingReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deliveryReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem post2SAPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem postReturn2SAPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem postReturn2SAPToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem sAPDetailToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem summaryReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem MultiItemgoodReceiptPOToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem MultiItemgoodsReturnToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem MultideliveryToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem multisalesReturnToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem receiptPost2SAPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem issuePost2SAPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tRansferPost2SAPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem goodsReceiptReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem goodsIssueReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem goodsTransferReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem goodsReturnReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salesReturnReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logOffToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem licenseKeyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parameterSetupToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parameterMasterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem qualityFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userRightsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manualGoodReceiptPOToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userLayoutSettingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewUploadedReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem masterDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yardTypeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem packerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.Label lblWelComeUser;
        private System.Windows.Forms.ToolStripMenuItem promotionSetupToolStripMenuItem1;
    }
}