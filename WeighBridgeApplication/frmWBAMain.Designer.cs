namespace WeighBridgeApplication
{
    partial class frmWBAMain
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Setting");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("User Rights");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Administration", new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2});
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Goods Receipt PO");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Goods Return");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("Purchase - AP", new System.Windows.Forms.TreeNode[] {
            treeNode4,
            treeNode5});
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Delivery");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Goods Return");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Sales - AR", new System.Windows.Forms.TreeNode[] {
            treeNode7,
            treeNode8});
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("Goods Issue");
            System.Windows.Forms.TreeNode treeNode11 = new System.Windows.Forms.TreeNode("Goods Receipt");
            System.Windows.Forms.TreeNode treeNode12 = new System.Windows.Forms.TreeNode("Inventory Transfer");
            System.Windows.Forms.TreeNode treeNode13 = new System.Windows.Forms.TreeNode("Inventory", new System.Windows.Forms.TreeNode[] {
            treeNode10,
            treeNode11,
            treeNode12});
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.moduleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.purchaseAPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.goodsReceiptPOToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.goodsReturnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.AllowItemReorder = true;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.moduleToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1630, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // moduleToolStripMenuItem
            // 
            this.moduleToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.purchaseAPToolStripMenuItem});
            this.moduleToolStripMenuItem.Name = "moduleToolStripMenuItem";
            this.moduleToolStripMenuItem.Size = new System.Drawing.Size(72, 24);
            this.moduleToolStripMenuItem.Text = "Module";
            // 
            // purchaseAPToolStripMenuItem
            // 
            this.purchaseAPToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.goodsReceiptPOToolStripMenuItem,
            this.goodsReturnToolStripMenuItem});
            this.purchaseAPToolStripMenuItem.Name = "purchaseAPToolStripMenuItem";
            this.purchaseAPToolStripMenuItem.Size = new System.Drawing.Size(181, 26);
            this.purchaseAPToolStripMenuItem.Text = "Purchase-AP";
            // 
            // goodsReceiptPOToolStripMenuItem
            // 
            this.goodsReceiptPOToolStripMenuItem.Name = "goodsReceiptPOToolStripMenuItem";
            this.goodsReceiptPOToolStripMenuItem.Size = new System.Drawing.Size(204, 26);
            this.goodsReceiptPOToolStripMenuItem.Text = "Goods Receipt PO";
            this.goodsReceiptPOToolStripMenuItem.Click += new System.EventHandler(this.goodsReceiptPOToolStripMenuItem_Click);
            // 
            // goodsReturnToolStripMenuItem
            // 
            this.goodsReturnToolStripMenuItem.Name = "goodsReturnToolStripMenuItem";
            this.goodsReturnToolStripMenuItem.Size = new System.Drawing.Size(204, 26);
            this.goodsReturnToolStripMenuItem.Text = "Goods Return";
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1630, 25);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // treeView1
            // 
            this.treeView1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.treeView1.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.treeView1.Location = new System.Drawing.Point(0, 56);
            this.treeView1.Name = "treeView1";
            treeNode1.Name = "NodeAdminSet";
            treeNode1.Text = "Setting";
            treeNode2.Name = "NodeAdminUR";
            treeNode2.Text = "User Rights";
            treeNode3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            treeNode3.Name = "NodeAdmin";
            treeNode3.Text = "Administration";
            treeNode4.Name = "NodePurchaseAPGRPO";
            treeNode4.Text = "Goods Receipt PO";
            treeNode5.Name = "NodePurchaseAPGR";
            treeNode5.Text = "Goods Return";
            treeNode6.Name = "NodePurchaseAP";
            treeNode6.Text = "Purchase - AP";
            treeNode7.Name = "NodeSaleAR";
            treeNode7.Text = "Delivery";
            treeNode8.Name = "NodeSaleARGR";
            treeNode8.Text = "Goods Return";
            treeNode9.Name = "NodeSaleAR";
            treeNode9.Text = "Sales - AR";
            treeNode10.Name = "NodeInvGI";
            treeNode10.Text = "Goods Issue";
            treeNode11.Name = "NodeInvGR";
            treeNode11.Text = "Goods Receipt";
            treeNode12.Name = "NodeInvIT";
            treeNode12.Text = "Inventory Transfer";
            treeNode13.Name = "NodeInventory";
            treeNode13.Text = "Inventory";
            this.treeView1.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode3,
            treeNode6,
            treeNode9,
            treeNode13});
            this.treeView1.Size = new System.Drawing.Size(215, 482);
            this.treeView1.TabIndex = 3;
            // 
            // frmWBAMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1630, 657);
            this.Controls.Add(this.treeView1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmWBAMain";
            this.Text = "frmWBAMain";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem moduleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem purchaseAPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem goodsReceiptPOToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem goodsReturnToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.TreeView treeView1;
    }
}