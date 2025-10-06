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
    public partial class frmQualityControl : Form
    {
        private string mode;
        private GoodsReceiptPOController objGRPOController;
        private int DocNo, PONo,GRPONo;
        public frmQualityControl()
        {
            InitializeComponent();
            objGRPOController = new GoodsReceiptPOController();
        }

        private clsHeaderInfo PopulateObject()
        {
            try
            {
                clsHeaderInfo objHeaderInfo = new clsHeaderInfo();
                int.TryParse(this.txtPONO.Text, out this.PONo);
                objHeaderInfo.PONo = this.PONo;
                int.TryParse(this.txtGRPONo.Text, out this.GRPONo);
                objHeaderInfo.GRPONo = this.GRPONo;
                objHeaderInfo.DocDate = DateTime.Today;
                objHeaderInfo.Hectoliter = string.IsNullOrEmpty(txtHectoliter.Text) ? 0 : Convert.ToDecimal(this.txtHectoliter.Text);
                objHeaderInfo.Sedimentation = string.IsNullOrEmpty(txtSedimentation.Text) ? 0 : Convert.ToDecimal(this.txtSedimentation.Text);
                objHeaderInfo.Moisture = string.IsNullOrEmpty(txtMoisture.Text) ? 0 : Convert.ToDecimal(this.txtMoisture.Text);
                objHeaderInfo.Protein = string.IsNullOrEmpty(txtProtein.Text) ? 0 : Convert.ToDecimal(this.txtProtein.Text);
                objHeaderInfo.Gluten = string.IsNullOrEmpty(txtGluten.Text) ? 0 : Convert.ToDecimal(txtGluten.Text);
                objHeaderInfo.ModifiedDelyaedSed = string.IsNullOrEmpty(txtModDelSed.Text) ? 0 : Convert.ToDecimal(txtModDelSed.Text);
                objHeaderInfo.ForeignMaterials = string.IsNullOrEmpty(txtFMaterials.Text) ? 0 : Convert.ToDecimal(txtFMaterials.Text);
                objHeaderInfo.OtherVariants = string.IsNullOrEmpty(txtOtherVar.Text) ? 0 : Convert.ToDecimal(txtOtherVar.Text);
                objHeaderInfo.Shruken = string.IsNullOrEmpty(txtShrukenBK.Text) ? 0 : Convert.ToDecimal(txtShrukenBK.Text);
                objHeaderInfo.MoldDamage = string.IsNullOrEmpty(txtMoldDamage.Text) ? 0 : Convert.ToDecimal(txtMoldDamage.Text);
                objHeaderInfo.DurumWheat = string.IsNullOrEmpty(txtDurumWheat.Text) ? 0 : Convert.ToDecimal(txtDurumWheat.Text);
                objHeaderInfo.Barley = string.IsNullOrEmpty(txtBarley.Text) ? 0 : Convert.ToDecimal(txtBarley.Text);
                objHeaderInfo.Sunn = string.IsNullOrEmpty(txtSunn.Text) ? 0 : Convert.ToDecimal(txtSunn.Text);
                objHeaderInfo.StorageInsectDamage = string.IsNullOrEmpty(txtStorageInsect.Text) ? 0 : Convert.ToDecimal(txtStorageInsect.Text);
                objHeaderInfo.ManifestNo = txtManifestNo.Text;
                objHeaderInfo.ExpectedSecondWt = string.IsNullOrEmpty(txtExpSecWt.Text) ? 0 : Convert.ToDecimal(txtExpSecWt.Text);
                objHeaderInfo.LogisticSupplier = txtLogSupplier.Text;
                objHeaderInfo.PerTonLog = string.IsNullOrEmpty(txtPerTonLog.Text) ? 0 : Convert.ToDecimal(txtPerTonLog.Text);
                objHeaderInfo.WheatLoadedTons = string.IsNullOrEmpty(txtWheatLoadTon.Text) ? 0 : Convert.ToDecimal(txtWheatLoadTon.Text);
                objHeaderInfo.CustomFee = string.IsNullOrEmpty(txtCustomFee.Text) ? 0 : Convert.ToDecimal(txtCustomFee.Text);
                objHeaderInfo.TestFee = string.IsNullOrEmpty(txtTestFee.Text) ? 0 : Convert.ToDecimal(txtTestFee.Text);
                objHeaderInfo.TestInvoiceNo = txtInvNo.Text;                
                return objHeaderInfo;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateFields()
        {
            try
            {
                DataTable dt = objGRPOController.GetQualityResults(this.txtPONO.Text, this.txtGRPONo.Text);
                if (dt != null && dt.Rows.Count > 0)
                {
                    this.txtHectoliter.Text = Convert.ToDecimal(dt.Rows[0]["HECTOLITER"]).ToString("#,###.####");
                    this.txtSedimentation.Text = Convert.ToDecimal(dt.Rows[0]["SEDIMENTATION"]).ToString("#,###.####");
                    this.txtMoisture.Text = Convert.ToDecimal(dt.Rows[0]["MOISTURE"]).ToString("#,###.####");
                    this.txtProtein.Text = Convert.ToDecimal(dt.Rows[0]["PROTEIN"]).ToString("#,###.####");
                    this.txtGluten.Text = Convert.ToDecimal(dt.Rows[0]["GLUTEN"]).ToString("#,###.####");
                    this.txtModDelSed.Text = Convert.ToDecimal(dt.Rows[0]["MODDELSED"]).ToString("#,###.####");
                    this.txtFMaterials.Text = Convert.ToDecimal(dt.Rows[0]["FRGNMAT"]).ToString("#,###.####");
                    this.txtOtherVar.Text = Convert.ToDecimal(dt.Rows[0]["OTHERVAR"]).ToString("#,###.####");
                    this.txtShrukenBK.Text = Convert.ToDecimal(dt.Rows[0]["SHRANDBROKERNALS"]).ToString("#,###.####");
                    this.txtMoldDamage.Text = Convert.ToDecimal(dt.Rows[0]["MOLDDAM"]).ToString("#,###.####");
                    this.txtBarley.Text = Convert.ToDecimal(dt.Rows[0]["BARLEY"]).ToString("#,###.####");
                    this.txtStorageInsect.Text = Convert.ToDecimal(dt.Rows[0]["STANDINSDAMAGE"]).ToString("#,###.####");
                    this.txtSunn.Text = Convert.ToDecimal(dt.Rows[0]["SUNN"]).ToString("#,###.####");
                    this.txtDurumWheat.Text = Convert.ToDecimal(dt.Rows[0]["DURUMWHEAT"]).ToString("#,###.####");
                    //this.txtExpSecWt.Text = Convert.ToDecimal(dt.Rows[0]["EXPSECWT"]).ToString("#,###.####");
                    this.txtManifestNo.Text = Convert.ToDecimal(dt.Rows[0]["MANIFESTNO"]).ToString("#,###.####");
                    //this.txtNetWeight.Text = Convert.ToString(dt.Rows[0]["NETWTM"]);
                    this.txtLogSupplier.Text = Convert.ToString(dt.Rows[0]["LOGISTICSUPP"]);
                    this.txtPerTonLog.Text = Convert.ToDecimal(dt.Rows[0]["PERTONLOG"]).ToString("#,###.####");
                    this.txtWheatLoadTon.Text = Convert.ToDecimal(dt.Rows[0]["WHEATLOADTON"]).ToString("#,###.####");
                    this.txtCustomFee.Text = Convert.ToDecimal(dt.Rows[0]["CUSTOMFEE"]).ToString("#,###.####");
                    this.txtTestFee.Text = Convert.ToDecimal(dt.Rows[0]["TESTFEE"]).ToString("#,###.####");
                    this.txtInvNo.Text = Convert.ToString(dt.Rows[0]["TESTINVOICENO"]);
                    this.txtRemarks.Text = Convert.ToString(dt.Rows[0]["REMARKS"]);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private void LockFields()
        {
            try
            {                
                this.txtPONO.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtGRPONo.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtHectoliter.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtSedimentation.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtMoisture.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtProtein.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtGluten.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtModDelSed.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtFMaterials.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtOtherVar.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtShrukenBK.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtMoldDamage.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtDurumWheat.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtBarley.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtStorageInsect.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtSunn.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtExpSecWt.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtManifestNo.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtLogSupplier.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtPerTonLog.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtWheatLoadTon.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtCustomFee.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtTestFee.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtInvNo.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtRemarks.Enabled = (this.mode == "New" || this.mode == "Save");
                this.btnAdd.Enabled = (this.mode == "New" || this.mode == "Save");
                this.btnPrint.Enabled = (this.mode == "Posted" || this.mode == "Save");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearFields()
        {
            try
            {
                this.txtPONO.Text = "";               
                this.txtHectoliter.Text = "";
                this.txtSedimentation.Text = "";
                this.txtMoisture.Text = "";
                this.txtProtein.Text = "";
                this.txtGluten.Text = "";
                this.txtModDelSed.Text = "";
                this.txtFMaterials.Text = "";
                this.txtOtherVar.Text = "";
                this.txtShrukenBK.Text = "";
                this.txtMoldDamage.Text = "";
                this.txtDurumWheat.Text = "";
                this.txtBarley.Text = "";
                this.txtStorageInsect.Text = "";
                this.txtSunn.Text = "";
                this.txtExpSecWt.Text = "";
                this.txtManifestNo.Text = "";
                this.txtLogSupplier.Text = "";
                this.txtPerTonLog.Text = "";
                this.txtWheatLoadTon.Text = "";
                this.txtCustomFee.Text = "";
                this.txtTestFee.Text = "";
                this.txtInvNo.Text = "";
                this.txtRemarks.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateData())
                {
                    //this.txtDocNo.Text = objGRPOController.InsertGRPODataFloor(PopulateObject());
                    objGRPOController.InsertQualityResults(PopulateObject());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnSOList_Click(object sender, EventArgs e)
        {
            try
            {
                this.txtPONO.Text = "1";
                this.txtGRPONo.Text = "2";
                PopulateFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateData()
        {
            try
            {
                string strMessage = "";
                int Counter = 1;
                bool vFlag = true;
                if (string.IsNullOrEmpty(this.txtPONO.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.PONoMsg + ". \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtGRPONo.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.GRPOMsg + ". \n";
                    Counter++;
                }                
                if (strMessage != string.Empty)
                {
                    MessageBox.Show(strMessage, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    vFlag = false;
                }
                return vFlag;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void frmQualityControl_Load(object sender, EventArgs e)
        {
            try
            {

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
