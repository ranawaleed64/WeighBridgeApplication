using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WBA.BEntities;
using WBA.Controller;

namespace WeighBridgeApplication
{
    
    public partial class frmMain : Form
    {
        private GeneralController objGController;
        private AuthenticationController objAController;
        private DateTime CurrentDate;
        private DateTime licEndDate;
        private string AuthType;
        public frmMain()
        {
            try
            {
                InitializeComponent();
                objGController = new GeneralController();
                objAController = new AuthenticationController();
                administrationToolStripMenuItem.Visible = UserAuthorization.SuperUser == "Y";
                if (UserAuthorization.SuperUser != "Y")
                    this.treeVwModulePanel.Nodes["NodeAdmin"].Remove();
                goodReceiptPOToolStripMenuItem.Visible = true;// UserAuthorization.AppMode == "Single Item";
                MultiItemgoodReceiptPOToolStripMenuItem1.Visible = false; //UserAuthorization.AppMode == "Multi Item";
                //goodsReturnToolStripMenuItem.Visible = UserAuthorization.AppMode == "Single Item";
                //MultiItemgoodsReturnToolStripMenuItem1.Visible = UserAuthorization.AppMode == "Multi Item";
                deliveryToolStripMenuItem.Visible = true; // UserAuthorization.AppMode == "Single Item";
               //Change by waleed
                MultideliveryToolStripMenuItem1.Visible = false; // UserAuthorization.AppMode == "Multi Item";
                //salesReturnToolStripMenuItem.Visible = UserAuthorization.AppMode == "Single Item";
                //multisalesReturnToolStripMenuItem1.Visible = UserAuthorization.AppMode == "Multi Item";
                CurrentDate = DateTime.Now;
                licEndDate = UserAuthorization.lEndDate;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void treeVwModulePanel_AfterSelect_1(object sender, TreeViewEventArgs e)
        {
            try
            {
                if (e.Node.Text == Resource.Weighbridge)
                {
                    if (UserAuthorization.SuperUser == "Y")
                    {
                        frmWBSetup frm = new frmWBSetup();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                        MessageBox.Show(Resource.OpenMsg);
                }
                else if (e.Node.Text == Resource.SAPDetail)
                {
                    if (UserAuthorization.SuperUser == "Y")
                    {
                        frmSAPDetail frm = new frmSAPDetail();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                        MessageBox.Show(Resource.OpenMsg);
                }
                else if (e.Node.Text == Resource.UploadReport)
                {
                    frmUploadReport frm = new frmUploadReport();
                    frm.MdiParent = this;
                    frm.Show();
                }
                else if (e.Node.Text == Resource.GoodsReceiptPO)
                {
                    this.AuthType = objAController.GetAuthenticationType("Good Receipt PO");
                    if (this.AuthType != "NA")
                    {

                        if (UserAuthorization.AppMode == "Single Item")
                        {
                            frmGoodsReceiptPO frm = new frmGoodsReceiptPO();
                            frm.MdiParent = this;
                            frm.Show();
                        }
                        else
                        {
                            frmGRPOMultiItem frm = new frmGRPOMultiItem();
                            frm.MdiParent = this;
                            frm.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.ManualGRPO)
                {
                    this.AuthType = objAController.GetAuthenticationType("Good Receipt PO");
                    if (this.AuthType != "NA")
                    {
                        frmGoodsReceiptPOManual frm = new frmGoodsReceiptPOManual();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.GoodsReturn)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Return");
                    if (this.AuthType != "NA")
                    {
                        if (UserAuthorization.AppMode == "Single Item")
                        {
                            frmGoodsReturn frm = new frmGoodsReturn();
                            frm.MdiParent = this;
                            frm.Show();
                        }
                        else
                        {
                            frmGoodsReturnMultiItem frm = new frmGoodsReturnMultiItem();
                            frm.MdiParent = this;
                            frm.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }                    
                }
                else if (e.Node.Text == Resource.PostGRPO)
                {
                    this.AuthType = objAController.GetAuthenticationType("Post GRPO 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmReceiptPost2SAP frm = new frmReceiptPost2SAP("GRPO");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.PostGoodsReturn)
                {
                    this.AuthType = objAController.GetAuthenticationType("Post Return 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmReceiptPost2SAP frm = new frmReceiptPost2SAP("GoodsReturn");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.ReceivingReport)
                {
                    this.AuthType = objAController.GetAuthenticationType("Receiving Report");
                    if (this.AuthType != "NA")
                    {
                        frmReportGrid frm = new frmReportGrid("GRPO");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this report.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.GoodsReturn + " " + Resource.Report)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Return Report");
                    if (this.AuthType != "NA")
                    {
                        frmReportGrid frm = new frmReportGrid("GoodsReturn");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.WBSummary)
                {
                    this.AuthType = objAController.GetAuthenticationType("Summary Report");
                    if (this.AuthType != "NA")
                    {
                        frmWBSummaryReportGrid frm = new frmWBSummaryReportGrid();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }                   
                }
                else if (e.Node.Text == Resource.Delivery)
                {
                    this.AuthType = objAController.GetAuthenticationType("Delivery");
                    if (this.AuthType != "NA")
                    {
                        if (UserAuthorization.AppMode == "Single Item")
                        {
                            frmDelivery frm = new frmDelivery();
                            frm.MdiParent = this;
                            frm.Show();
                        }
                        else
                        {
                            frmDeliveryMultiItem frm = new frmDeliveryMultiItem();
                            frm.MdiParent = this;
                            frm.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }                    
                }
                else if (e.Node.Text == Resource.SalesReturn)
                {
                    this.AuthType = objAController.GetAuthenticationType("Sales Return");
                    if (this.AuthType != "NA")
                    {
                        if (UserAuthorization.AppMode == "Single Item")
                        {
                            frmReturns frm = new frmReturns();
                            frm.MdiParent = this;
                            frm.Show();
                        }
                        else
                        {
                            frmReturnsMultiItem frm = new frmReturnsMultiItem();
                            frm.MdiParent = this;
                            frm.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.PostDelivery)
                {
                    this.AuthType = objAController.GetAuthenticationType("Post Delivery 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmDeliveryPost2SAP frm = new frmDeliveryPost2SAP("Delivery");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.PostReturn)
                {
                    this.AuthType = objAController.GetAuthenticationType("Post Return 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmDeliveryPost2SAP frm = new frmDeliveryPost2SAP("Return");
                        frm.MdiParent = this;
                        frm.Show();

                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.DeliveryReport)
                {
                    this.AuthType = objAController.GetAuthenticationType("Delivery Report");
                    if (this.AuthType != "NA")
                    {
                        frmReportGrid frm = new frmReportGrid("Delivery");
                        frm.MdiParent = this;
                        frm.Show();

                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this report.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.SalesReturn + " " + Resource.Report)
                {
                    this.AuthType = objAController.GetAuthenticationType("Sales Return Report");
                    if (this.AuthType != "NA")
                    {
                        frmReportGrid frm = new frmReportGrid("Return");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this report.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.GoodsReceipt)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Receipt");
                    if (this.AuthType != "NA")
                    {
                        frmGoodsReceipt frm = new frmGoodsReceipt();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.GoodsIssue)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Issue");
                    if (this.AuthType != "NA")
                    {
                        frmGoodsIssue frm = new frmGoodsIssue();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.InventoryTransfer)
                {
                    this.AuthType = objAController.GetAuthenticationType("Inventory Transfer");
                    if (this.AuthType != "NA")
                    {
                        frmInventoryTransfer frm = new frmInventoryTransfer();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.ViewReport)
                {
                    this.AuthType = objAController.GetAuthenticationType("View Uploaded Report");
                    if (this.AuthType != "NA")
                    {
                        frmViewReport frm = new frmViewReport();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }                    
                }
                else if (e.Node.Text == Resource.ReceiptPost)
                {
                    this.AuthType = objAController.GetAuthenticationType("Receipt Post 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmInventoryPost2SAP frm = new frmInventoryPost2SAP("GoodsReceipt");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }                    
                }
                else if (e.Node.Text == Resource.IssuePost)
                {
                    this.AuthType = objAController.GetAuthenticationType("Issue Post 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmInventoryPost2SAP frm = new frmInventoryPost2SAP("GoodsIssue");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.TransferPost)
                {
                    this.AuthType = objAController.GetAuthenticationType("Transfer Post 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmInventoryPost2SAP frm = new frmInventoryPost2SAP("GoodsTransfer");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.GoodsReceipt + " " + Resource.Report)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Receipt Report");
                    if (this.AuthType != "NA")
                    {
                        frmInvReportGrid frm = new frmInvReportGrid("GoodsReceipt");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.GoodsIssue + " " + Resource.Report)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Issue Report");
                    if (this.AuthType != "NA")
                    {
                        frmInvReportGrid frm = new frmInvReportGrid("GoodsIssue");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (e.Node.Text == Resource.InventoryTransfer + " " + Resource.Report)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Transfer Report");
                    if (this.AuthType != "NA")
                    {
                        frmInvReportGrid frm = new frmInvReportGrid("GoodsTransfer");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }           
        }
        private void goodsReceiptPOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Good Receipt PO");
                    if (this.AuthType != "NA")
                    {
                        //if (UserAuthorization.AppMode == "Single Item")
                        //{
                        //    frmGoodsReceiptPO frm = new frmGoodsReceiptPO();
                        //    frm.MdiParent = this;
                        //    frm.Show();
                        //}
                        //else
                        {
                            frmGoodsReceiptPO_MultiplePO frm = new frmGoodsReceiptPO_MultiplePO();
                            frm.MdiParent = this;
                            frm.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(),this.Text,MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        
        
        private void returnToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            

            if (flowLayoutPanel1.IsAccessible)
            {

                flowLayoutPanel1.Hide();
            }
            else

            flowLayoutPanel1.Show();
        }

        private void SetDataFromResources()
        {
            try
            {
                fileToolStripMenuItem.Text = Resource.File;
                modulesToolStripMenuItem.Text = Resource.Module;
                helpToolStripMenuItem.Text = Resource.Help;
                closeToolStripMenuItem.Text = Resource.Close;
                exitToolStripMenuItem.Text = Resource.Exit;
                logOffToolStripMenuItem.Text = Resource.LogOff;
                administrationToolStripMenuItem.Text = Resource.Administration;
                settingToolStripMenuItem.Text = Resource.Setup;
                weighbridgeToolStripMenuItem.Text = Resource.Weighbridge;
                sAPDetailToolStripMenuItem1.Text = Resource.SAPDetail;
                toolStripMenuItem2.Text = Resource.UploadReport;
                purchaseAPToolStripMenuItem.Text = Resource.PurchaseAP;
                goodReceiptPOToolStripMenuItem.Text = Resource.GoodsReceiptPO;
                MultiItemgoodReceiptPOToolStripMenuItem1.Text = Resource.GoodsReceiptPO;
                manualGoodReceiptPOToolStripMenuItem.Text = Resource.ManualGRPO;
                goodsReturnToolStripMenuItem.Text = Resource.GoodsReturn;
                MultiItemgoodsReturnToolStripMenuItem1.Text = Resource.GoodsReturn;
                goodsReturnReportToolStripMenuItem.Text = Resource.GoodsReturn + " " + Resource.Report; 
                post2SAPToolStripMenuItem.Text = Resource.PostGRPO;
                postReturn2SAPToolStripMenuItem.Text = Resource.PostGoodsReturn;
                receivingReportToolStripMenuItem.Text = Resource.ReceivingReport;
                saleARToolStripMenuItem.Text = Resource.SaleAR;
                deliveryToolStripMenuItem.Text = Resource.Delivery;
                MultideliveryToolStripMenuItem1.Text = Resource.Delivery;
                salesReturnToolStripMenuItem.Text = Resource.SalesReturn;
                multisalesReturnToolStripMenuItem1.Text = Resource.SalesReturn;
                salesReturnReportToolStripMenuItem.Text = Resource.SalesReturn + " " + Resource.Report; 
                toolStripMenuItem1.Text = Resource.PostDelivery;
                postReturn2SAPToolStripMenuItem1.Text = Resource.PostReturn;
                deliveryReportToolStripMenuItem.Text = Resource.DeliveryReport;
                inventoryToolStripMenuItem.Text = Resource.Inventory;
                goodsIssueToolStripMenuItem.Text = Resource.GoodsIssue;
                goodsReceiptToolStripMenuItem.Text = Resource.GoodsReceipt;
                inventoryTransferToolStripMenuItem.Text = Resource.InventoryTransfer;
                receiptPost2SAPToolStripMenuItem.Text = Resource.ReceiptPost;
                issuePost2SAPToolStripMenuItem.Text = Resource.IssuePost;
                tRansferPost2SAPToolStripMenuItem.Text = Resource.TransferPost;
                summaryReportToolStripMenuItem.Text = Resource.WBSummary;

                goodsReceiptReportToolStripMenuItem.Text = Resource.GoodsReceipt + " " + Resource.Report;
                goodsIssueReportToolStripMenuItem.Text = Resource.GoodsIssue + " " + Resource.Report;
                goodsTransferReportToolStripMenuItem.Text = Resource.InventoryTransfer + " " + Resource.Report;

                if (UserAuthorization.SuperUser == "Y")
                {
                    treeVwModulePanel.Nodes["NodeAdmin"].Text = Resource.Administration;
                    treeVwModulePanel.Nodes["NodeAdmin"].Nodes["NodeAdminSet"].Text = Resource.Setup;
                    treeVwModulePanel.Nodes["NodeAdmin"].Nodes["NodeAdminSet"].Nodes["NodeWeighbridgeSetup"].Text = Resource.Weighbridge;
                    treeVwModulePanel.Nodes["NodeAdmin"].Nodes["NodeAdminSet"].Nodes["NodeSAPDetail"].Text = Resource.SAPDetail;
                    treeVwModulePanel.Nodes["NodeAdmin"].Nodes["NodeUploadReport"].Text = Resource.UploadReport;
                }

                treeVwModulePanel.Nodes["NodePAP"].Text = Resource.PurchaseAP;
                treeVwModulePanel.Nodes["NodePAP"].Nodes["NodePAPGRPO"].Text = Resource.GoodsReceiptPO;
                treeVwModulePanel.Nodes["NodePAP"].Nodes["NodePAPDirectWeightSlip"].Text = Resource.ManualGRPO;
                treeVwModulePanel.Nodes["NodePAP"].Nodes["NodePAPGR"].Text = Resource.GoodsReturn;
                treeVwModulePanel.Nodes["NodePAP"].Nodes["NodePostGRPO2SAP"].Text = Resource.PostGRPO;
                treeVwModulePanel.Nodes["NodePAP"].Nodes["NodePostReturn2SAP"].Text = Resource.PostGoodsReturn;
                treeVwModulePanel.Nodes["NodePAP"].Nodes["NodeReceivingReport"].Text = Resource.ReceivingReport;
                treeVwModulePanel.Nodes["NodePAP"].Nodes["NodeGoodsReturnReport"].Text = Resource.GoodsReturn + " " + Resource.Report;
                treeVwModulePanel.Nodes["NodePAP"].Nodes["NodeSummaryReport"].Text = Resource.WBSummary;
                treeVwModulePanel.Nodes["NodeSAR"].Text = Resource.SaleAR;
                treeVwModulePanel.Nodes["NodeSAR"].Nodes["NodeSARDEL"].Text = Resource.Delivery;
                treeVwModulePanel.Nodes["NodeSAR"].Nodes["NodeSARDRet"].Text = Resource.SalesReturn;
                treeVwModulePanel.Nodes["NodeSAR"].Nodes["NodePostDelivery2SAP"].Text = Resource.PostDelivery;
                treeVwModulePanel.Nodes["NodeSAR"].Nodes["NodePostReturn2SAP"].Text = Resource.PostReturn;
                treeVwModulePanel.Nodes["NodeSAR"].Nodes["NodeDeliveryReport"].Text = Resource.DeliveryReport;
                treeVwModulePanel.Nodes["NodeSAR"].Nodes["NodeSalesReturnReport"].Text = Resource.SalesReturn + " " + Resource.Report;
                treeVwModulePanel.Nodes["NodeInv"].Text = Resource.Inventory;
                treeVwModulePanel.Nodes["NodeInv"].Nodes["NodeInvGI"].Text = Resource.GoodsIssue;
                treeVwModulePanel.Nodes["NodeInv"].Nodes["NodeInvRec"].Text = Resource.GoodsReceipt;
                treeVwModulePanel.Nodes["NodeInv"].Nodes["NodeInvTrf"].Text = Resource.InventoryTransfer;
                treeVwModulePanel.Nodes["NodeInv"].Nodes["NodeReceiptPost2SAP"].Text = Resource.ReceiptPost;
                treeVwModulePanel.Nodes["NodeInv"].Nodes["NodeIssuePost2SAP"].Text = Resource.IssuePost;
                treeVwModulePanel.Nodes["NodeInv"].Nodes["NodeTransferPost2SAP"].Text = Resource.TransferPost;
                treeVwModulePanel.Nodes["NodeInv"].Nodes["NodeViewUploadedReport"].Text = Resource.ViewReport;
                treeVwModulePanel.Nodes["NodeInv"].Nodes["NodeInvGoodsReceiptReport"].Text = Resource.GoodsReceipt + " " + Resource.Report;
                treeVwModulePanel.Nodes["NodeInv"].Nodes["NodeInvGoodsIssueReport"].Text = Resource.GoodsIssue + " " + Resource.Report;
                treeVwModulePanel.Nodes["NodeInv"].Nodes["NodeInvGoodsTransferReport"].Text = Resource.InventoryTransfer + " " + Resource.Report;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            SetDataFromResources();
            this.Text = "Weigh-bridge App(version - Almabrooka " + Convert.ToString(this.Tag) + ")";
            //tsWelcomeUser.Text = "Welcome " + UserAuthorization.AddUser + ",    "+Resource.Station+"  === > " + UserAuthorization.Station + ",  "+Resource.COMPORT+"1 ===> " + UserAuthorization.CommPort1 + ",  "+Resource.COMPORT+"2 ===> " + UserAuthorization.CommPort2; 
            // tsWelcomeUser.Text = "Welcome " + UserAuthorization.AddUser + ",    " + Resource.Station + "  == > " + UserAuthorization.Station
            //    + ",  " + "SAP Schema ==> " + UserAuthorization.CompanyDB
            //   + ",  " + Resource.COMPORT + "1 ==> " + UserAuthorization.CommPort1 + ",  " + Resource.COMPORT + "2 ==> " + UserAuthorization.CommPort2
            //   + ",  " + "QC Req. ==> " + UserAuthorization.QCRequired + ",  " + "SO Target ==> " + UserAuthorization.SOTargetDocument
            //+ ",  " + "Post Method ==> " + UserAuthorization.PostMethod;
            lblWelComeUser.Text = "Welcome " + UserAuthorization.AddUser + ",    " + Resource.Station + "  == > " + UserAuthorization.Station
               + ",  " + "SAP Schema ==> " + UserAuthorization.CompanyDB
              + ",  " + Resource.COMPORT + "1 ==> " + UserAuthorization.CommPort1 + ",  "             
           + "Post Method ==> " + UserAuthorization.PostMethod;
            UserAuthorization.BuildNo = Convert.ToString(this.Tag);
            flowLayoutPanel1.Hide();
        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void tsBExpandSlider_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    flowLayoutPanel1.Show();
                }
               
                /*else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {

                throw;
            }

            
            //myImageList.ImageSize = new Size(50, 50);

            

        }

        private void tsBCollapseSlider_Click(object sender, EventArgs e)
        {
            try
            {
               // if (CurrentDate < licEndDate)
                {
                    flowLayoutPanel1.Hide();
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {

                throw ex;
            }
            flowLayoutPanel1.Hide();
        }

       

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                objAController.UnlockAllLockedRecords(UserAuthorization.AddUser);
                //objAController.UpdateLoginStatus(UserAuthorization.AddUser, 0);
                Application.Exit();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            objAController.UnlockAllLockedRecords(UserAuthorization.AddUser);
            //objAController.UpdateLoginStatus(UserAuthorization.AddUser, 0);
            Application.Exit();
        }

        
        private void deliveryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
               // if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Delivery");
                    if (this.AuthType != "NA")
                    {
                        frmDelivery frm = new frmDelivery();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }                    
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }

        private void goodsReturnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
               // if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Return");
                    if (this.AuthType != "NA")
                    {
                        frmGoodsReturn frm = new frmGoodsReturn();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
            }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void salesReturnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
               // if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Sales Return");
                    if (this.AuthType != "NA")
                    {
                        frmReturnDAS frm = new frmReturnDAS();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void weighbridgeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (UserAuthorization.SuperUser == "Y")
                {
                    frmWBSetup frm = new frmWBSetup();
                    frm.MdiParent = this;
                    frm.Show();
                }
                else
                    MessageBox.Show("You are not allowed to Open this Form");
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void receivingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
               // if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Receiving Report");
                    if (this.AuthType != "NA")
                    {
                        frmReportGrid frm = new frmReportGrid("GRPO");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }                    
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deliveryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Delivery Report");
                    if (this.AuthType != "NA")
                    {
                        frmReportGrid frm = new frmReportGrid("Delivery");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this report.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void post2SAPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
               // if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Post GRPO 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmReceiptPost2SAP frm = new frmReceiptPost2SAP("GRPO");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool CheckOpened(string name)
        {
            FormCollection fc = Application.OpenForms;
            foreach (Form frm in fc)
            {
                if (frm.Text == name)
                {
                    return true;
                }
            }
            return false;
        }

        private void tsNew_Click(object sender, EventArgs e)
        {
            try
            {
                //frmDelivery frmD;// = new frmDelivery();
                //if (Form.ActiveForm == frmD)
                //{
                //    MessageBox.Show("Delivery Form is active");

                //}
                //if (frmD.IsDisposed)
                //{
                //    frmD = new frmDelivery();
                //}
                //frmD.Show();
                //frmD.BringToFront();
                //frmD.Activate();

                //if (Application.OpenForms["frmDelivery"] == null)
                //{
                //    new frmDelivery().Show();
                //}

                Form fm = frmGoodsReceiptPO.ActiveForm;
                if (fm == null || fm.Text == "")
                {
                    fm = new frmGoodsReceiptPO();
                    fm.MdiParent = this;
                    fm.Dock = DockStyle.Fill;
                    fm.Show();
                }
                else if (CheckOpened(fm.Text))
                {
                    fm.WindowState = FormWindowState.Normal;
                    fm.Dock = DockStyle.Fill;
                    fm.Show();
                    fm.Focus();
                }



                //Form frmD = frmDelivery.ActiveForm;
                //if (frmD != null)
                //    MessageBox.Show("Del open");

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void tsPrinter_Click(object sender, EventArgs e)
        {
            
        }

        private void postReturn2SAPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
               // if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Post Return 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmReceiptPost2SAP frm = new frmReceiptPost2SAP("GoodsReturn");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Post Delivery 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmDeliveryPost2SAP frm = new frmDeliveryPost2SAP("Delivery");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }                    
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void postReturn2SAPToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
              //  if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Post Return 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmDeliveryPost2SAP frm = new frmDeliveryPost2SAP("Return");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void goodsReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //    if (CurrentDate < licEndDate)
                    {
                    this.AuthType = objAController.GetAuthenticationType("Goods Receipt");
                    if (this.AuthType != "NA")
                    {
                        frmGoodsReceipt frm = new frmGoodsReceipt();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void sAPDetailToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                if (UserAuthorization.SuperUser == "Y")
                {
                    frmSAPDetail frm = new frmSAPDetail();
                    frm.MdiParent = this;
                    frm.Show();
                }
                else
                    MessageBox.Show(Resource.OpenMsg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void summaryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
               // if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Summary Report");
                    if (this.AuthType != "NA")
                    {
                        frmWBSummaryReportGrid frm = new frmWBSummaryReportGrid();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void goodsIssueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Issue");
                    if (this.AuthType != "NA")
                    {
                        frmGoodsIssue frm = new frmGoodsIssue();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void inventoryTransferToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Inventory Transfer");
                    if (this.AuthType != "NA")
                    {
                        frmInventoryTransfer frm = new frmInventoryTransfer();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                //else
                {
                  //  MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            try
            {
             //   if (CurrentDate < licEndDate)
                {
                    frmUploadReport frm = new frmUploadReport();
                    frm.MdiParent = this;
                    frm.Show();
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void viewReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("View Uploaded Report");
                    if (this.AuthType != "NA")
                    {
                        frmViewReport frm = new frmViewReport();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MultiItemgoodReceiptPOToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Good Receipt PO");
                    if (this.AuthType != "NA")
                    {
                        frmGRPOMultiItem frm = new frmGRPOMultiItem();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                //else
                //{
                //    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MultiItemgoodsReturnToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Return");
                    if (this.AuthType != "NA")
                    {
                        frmGoodsReturnMultiItem frm = new frmGoodsReturnMultiItem();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                //else
                //{
                //    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MultideliveryToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Delivery");
                    if (this.AuthType != "NA")
                    {
                        frmDeliveryMultiItem frm = new frmDeliveryMultiItem();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }                    
                }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void multisalesReturnToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Sales Return");
                    if (this.AuthType != "NA")
                    {
                        frmReturnsMultiItem frm = new frmReturnsMultiItem();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void treeVwModulePanel_AfterExpand(object sender, TreeViewEventArgs e)
        {
            try
            {
                if (UserAuthorization.SuperUser == "Y")
                {
                    if (e.Node.Text == "Administration")
                    {
                        treeVwModulePanel.Nodes[1].Collapse();
                        treeVwModulePanel.Nodes[2].Collapse();
                        treeVwModulePanel.Nodes[3].Collapse();
                    }
                    else if (e.Node.Text == "Purchase-AP")
                    {
                        treeVwModulePanel.Nodes[0].Collapse();
                        treeVwModulePanel.Nodes[2].Collapse();
                        treeVwModulePanel.Nodes[3].Collapse();
                    }
                    else if (e.Node.Text == "Sales-AR")
                    {
                        treeVwModulePanel.Nodes[0].Collapse();
                        treeVwModulePanel.Nodes[1].Collapse();
                        treeVwModulePanel.Nodes[3].Collapse();
                    }
                    else if (e.Node.Text == "Inventory")
                    {
                        treeVwModulePanel.Nodes[0].Collapse();
                        treeVwModulePanel.Nodes[1].Collapse();
                        treeVwModulePanel.Nodes[2].Collapse();
                    }
                }
                else
                {
                    if (e.Node.Text == "Purchase-AP")
                    {
                        treeVwModulePanel.Nodes[1].Collapse();
                        treeVwModulePanel.Nodes[2].Collapse();
                    }
                    else if (e.Node.Text == "Sales-AR")
                    {
                        treeVwModulePanel.Nodes[0].Collapse();
                        treeVwModulePanel.Nodes[2].Collapse();
                    }
                    else if (e.Node.Text == "Inventory")
                    {
                        treeVwModulePanel.Nodes[0].Collapse();
                        treeVwModulePanel.Nodes[1].Collapse();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void receiptPost2SAPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Receipt Post 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmInventoryPost2SAP frm = new frmInventoryPost2SAP("GoodsReceipt");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                //else
                //{
                //    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void issuePost2SAPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Issue Post 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmInventoryPost2SAP frm = new frmInventoryPost2SAP("GoodsIssue");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                //else
                //{
                //    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tRansferPost2SAPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Transfer Post 2 SAP");
                    if (this.AuthType != "NA")
                    {
                        frmInventoryPost2SAP frm = new frmInventoryPost2SAP("GoodsTransfer");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                //else
                //{
                //    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                //}

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void createDatabaseObjectsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Sure you want to Create Database Objects", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    objGController.CreateDatabaseObjects();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void goodsReceiptReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Receipt Report");
                    if (this.AuthType != "NA")
                    {
                        frmInvReportGrid frm = new frmInvReportGrid("GoodsReceipt");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void goodsIssueReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Issue Report");
                    if (this.AuthType != "NA")
                    {
                        frmInvReportGrid frm = new frmInvReportGrid("GoodsIssue");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void goodsTransferReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Transfer Report");
                    if (this.AuthType != "NA")
                    {
                        frmInvReportGrid frm = new frmInvReportGrid("GoodsTransfer");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void goodsReturnReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
               // if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Goods Return Report");
                    if (this.AuthType != "NA")
                    {
                        frmReportGrid frm = new frmReportGrid("GoodsReturn");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }                    
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void salesReturnReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
               // if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Sales Return Report");
                    if (this.AuthType != "NA")
                    {
                        frmReportGrid frm = new frmReportGrid("Return");
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void logOffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FormCollection fc = Application.OpenForms;
                if (fc != null && fc.Count > 0)
                {
                    for (int i = 1; i < fc.Count; i++)
                    {
                        if (fc[i].Name == "frmMain")
                            fc[i].Hide();
                        else
                            fc[i].Close();

                    }
                }
                //objAController.UpdateLoginStatus(UserAuthorization.AddUser, 0);
                objAController.UnlockAllLockedRecords(UserAuthorization.AddUser);
                frmLogin frm = new frmLogin();
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //objAController.UpdateLoginStatus(UserAuthorization.AddUser, 0);
            objAController.UnlockAllLockedRecords(UserAuthorization.AddUser);
            Application.Exit();
        }

        private void licenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    UserAuthorization.SuperUser = objAController.IsSuperUser(UserAuthorization.AddUser);
            //    if (UserAuthorization.SuperUser == "Y")
            //    {
            //        frmUpdateKey frm = new frmUpdateKey();
            //        frm.ShowDialog();
            //    }
            //    else
            //    {
            //        MessageBox.Show("Only SuperUser can update License Key", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //}
            //catch (Exception ex)
            //{

            //    MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void licenseKeyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                UserAuthorization.SuperUser = objAController.IsSuperUser(UserAuthorization.AddUser);
                if (UserAuthorization.SuperUser == "Y")
                {
                    frmUpdateKey frm = new frmUpdateKey();
                    frm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Only SuperUser can update License Key", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            try
            {
                frmQualityControl frm = new frmQualityControl();
                frm.MdiParent = this;
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void parameterSetupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmParameterSetup frm = new frmParameterSetup();
                frm.MdiParent = this;
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void parameterMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmParameterMaster frm = new frmParameterMaster();
                frm.MdiParent = this;
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void qualityFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.AuthType = objAController.GetAuthenticationType("Quality Form");
                if (this.AuthType != "NA")
                {
                    frmQualityForm frm = new frmQualityForm();
                    frm.MdiParent = this;
                    frm.Show();
                }
                else
                {
                    MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void userRightsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmUserRights frm = new frmUserRights();
                frm.MdiParent = this;
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void manualGoodReceiptPOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Direct Weight Slip");
                    if (this.AuthType != "NA")
                    {
                        frmGoodsReceiptPOManual frm = new frmGoodsReceiptPOManual();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void userLayoutSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmUserLayoutSetting frm = new frmUserLayoutSetting();
                frm.MdiParent = this;
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void viewUploadedReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("View Uploaded Report");
                    if (this.AuthType != "NA")
                    {
                        frmViewReport frm = new frmViewReport();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void yardTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Yard Type");
                    if (this.AuthType != "NA")
                    {
                        frmYardType frm = new frmYardType();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void packerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Packer");
                    if (this.AuthType != "NA")
                    {
                        frmPacker frm = new frmPacker();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem3_Click_1(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Transport Type");
                    if (this.AuthType != "NA")
                    {
                        frmTransportType frm = new frmTransportType();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Tolerance");
                    if (this.AuthType != "NA")
                    {
                        frmTolerance frm = new frmTolerance();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            try
            {
                //if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("Destination");
                    if (this.AuthType != "NA")
                    {
                        frmDestination frm = new frmDestination();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void promotionSetupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    // if (CurrentDate < licEndDate)
            //    {
            //        this.AuthType = objAController.GetAuthenticationType("Delivery");
            //        if (this.AuthType != "NA")
            //        {
            //            frmPromotion frm = new frmPromotion();
            //            frm.MdiParent = this;
            //            frm.Show();
            //        }
            //        else
            //        {
            //            MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        }
            //    }
            //    /*
            //    else
            //    {
            //        MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //    */
            //}
            //catch (Exception ex)
            //{

            //    throw;
            //}
        }

        private void promotionSetupToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            try
            {
                // if (CurrentDate < licEndDate)
                {
                    this.AuthType = objAController.GetAuthenticationType("PromotionSetup");
                    if (this.AuthType != "NA")
                    {
                        frmPromotion frm = new frmPromotion();
                        frm.MdiParent = this;
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to access this form.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                /*
                else
                {
                    MessageBox.Show("License duration has been expired since " + licEndDate.ToShortDateString() + " Please Update your License", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                */
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
