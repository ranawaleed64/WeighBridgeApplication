using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WBA.BEntities;
using WBA.Controller;

namespace WeighBridgeApplication
{
    public partial class frmSAPDetail : Form
    {
        private WBSetupController objWBController;
        private AuthenticationController objAuthController;
        public frmSAPDetail()
        {
            InitializeComponent();
            objWBController = new WBSetupController();
            objAuthController = new AuthenticationController(); 
        }

        private void frmSAPDetail_Load(object sender, EventArgs e)
        {
            try
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);
                DataTable dt = objWBController.GetSAPDetail();
                if (dt != null && dt.Rows.Count > 0)
                {
                    this.txtCompany.Text = Convert.ToString(dt.Rows[0]["COMPANY"]);
                    this.txtDBUserCode.Text = Convert.ToString(dt.Rows[0]["DBUSERCODE"]);
                    this.txtDBPassword.Text = Convert.ToString(dt.Rows[0]["DBPASSWORD"]);
                    this.txtSAPUserCode.Text = Convert.ToString(dt.Rows[0]["SAPUSERCODE"]);
                    this.txtSAPPassword.Text = Convert.ToString(dt.Rows[0]["SAPPASSWORD"]);
                    this.cmbAppMode.Text = Convert.ToString(dt.Rows[0]["APPMODE"]);
                    this.txtServer.Text = Convert.ToString(dt.Rows[0]["SERVER"]);
                    this.txtSLDServer.Text = Convert.ToString(dt.Rows[0]["SDLSERVER"]);
                    this.txtLicServer.Text = Convert.ToString(dt.Rows[0]["LICSERVER"]);
                    this.txtIP.Text = Convert.ToString(dt.Rows[0]["IP"]);
                    this.txtAttPath.Text = Convert.ToString(dt.Rows[0]["ATTPATH"]);
                    this.cmbPostMethod.Text = Convert.ToString(dt.Rows[0]["POSTMETHOD"]);
                    this.cmbQCRequired.Text = Convert.ToString(dt.Rows[0]["QCREQUIRED"]);
                    this.cmbSOTargetDoc.Text = Convert.ToString(dt.Rows[0]["SOTARGETDOC"]);
                    this.cmbChangeQC.Text = Convert.ToString(dt.Rows[0]["CHANGEQC"]);
                    this.txtCompany.Focus();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void ClearFields()
        {
            try
            {
                this.txtCompany.Text = "";
                this.txtDBUserCode.Text = "";
                this.txtDBPassword.Text = "";
                this.txtSAPUserCode.Text = "";
                this.txtSAPPassword.Text = "";
                this.cmbAppMode.SelectedIndex = 0;
                this.cmbPostMethod.SelectedIndex = 0;
                this.cmbQCRequired.SelectedIndex = 0;
                this.cmbSOTargetDoc.SelectedIndex = 1;
                this.cmbChangeQC.SelectedIndex = 0;
                this.txtServer.Text = "";
                this.txtSLDServer.Text = "";
                this.txtLicServer.Text = "";
                this.txtIP.Text = "";
                this.txtAttPath.Text = "";
                

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateSAPDetail()
        {
            try
            {
                UserAuthorization.CompanyDB = this.txtCompany.Text;
                UserAuthorization.DbUserName = this.txtDBUserCode.Text;
                UserAuthorization.DbPassword = this.txtDBPassword.Text;
                UserAuthorization.SAPUserName = this.txtSAPUserCode.Text;
                UserAuthorization.SAPPassword = this.txtSAPPassword.Text;
                UserAuthorization.AppMode = this.cmbAppMode.Text;
                UserAuthorization.Server = this.txtServer.Text;
                UserAuthorization.SLDServer = this.txtSLDServer.Text;
                UserAuthorization.LicenseServer = this.txtLicServer.Text;
                UserAuthorization.IP = this.txtIP.Text;
                UserAuthorization.ReportPath = this.txtAttPath.Text;
                UserAuthorization.PostMethod = this.cmbPostMethod.Text;
                UserAuthorization.QCRequired = this.cmbQCRequired.Text;
                UserAuthorization.SOTargetDocument = this.cmbSOTargetDoc.Text;
                UserAuthorization.ChangeQC = this.cmbChangeQC.Text;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private bool ValidateData()
        {
            try
            {
                string strMessage = "";
                int Counter = 1;
                bool vFlag = true;
                if (string.IsNullOrEmpty(this.txtCompany.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "Comapny can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtDBUserCode.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "Database User Code can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtDBPassword.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "Database Password can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtSAPUserCode.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "SAP User Code can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtSAPPassword.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "SAP Password can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtServer.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "Server can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtSLDServer.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "SLD Server can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtLicServer.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "License Server can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtIP.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "IP can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtAttPath.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "Attachment Path can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.cmbAppMode.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "Application Mode can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.cmbPostMethod.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "Posting Method can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.cmbQCRequired.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "QC Required Mode can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.cmbChangeQC.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + "Change QC option can''t be blank \n";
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateData())
                {
                    PopulateSAPDetail();
                    objWBController.InsertSAPDetail();
                    MessageBox.Show("Record saved successfully");
                    objAuthController.GetSAPDetail(UserAuthorization.Station);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void LockFields()
        {
            try
            {
                this.txtCompany.Enabled = UserAuthorization.SuperUser == "Y";
                this.txtDBUserCode.Enabled = UserAuthorization.SuperUser == "Y";
                this.txtDBPassword.Enabled = UserAuthorization.SuperUser == "Y";
                this.txtSAPUserCode.Enabled = UserAuthorization.SuperUser == "Y";
                this.txtSAPPassword.Enabled = UserAuthorization.SuperUser == "Y";
                this.cmbAppMode.Enabled = UserAuthorization.SuperUser == "Y";
                this.txtServer.Enabled = UserAuthorization.SuperUser == "Y";
                this.txtSLDServer.Enabled = UserAuthorization.SuperUser == "Y";
                this.txtLicServer.Enabled = UserAuthorization.SuperUser == "Y";
                this.txtIP.Enabled = UserAuthorization.SuperUser == "Y";
                this.txtAttPath.Enabled = UserAuthorization.SuperUser == "Y";
                this.cmbQCRequired.Enabled = UserAuthorization.SuperUser == "Y";
                this.cmbSOTargetDoc.Enabled = UserAuthorization.SuperUser == "Y";
                this.cmbChangeQC.Enabled = UserAuthorization.SuperUser == "Y";
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
