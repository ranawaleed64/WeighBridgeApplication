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
    public partial class frmUser : Form
    {
        private clsUserCreationDO ObjAuthCont;
        private string mode;
        public frmUser()
        {
            InitializeComponent();
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            try
            {
                //System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-gb");

                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");
                this.lblUserCode.Text = Resource.UserCode;
                this.lblUserName.Text = Resource.UserName;
                this.lblPassword.Text = Resource.Password;
                this.lblAuthRole.Text = Resource.AuthorizationRole;
                this.lblBranch.Text = Resource.Branch;
                this.lblWBSet.Text = Resource.WBSetting;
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
                this.txtUserCode.Text = "";
                this.txtUserName.Text = "";
                this.txtPassword.Text = "";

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
                if (string.IsNullOrEmpty(this.txtUserCode.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.UserCodeMsg + ". \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtUserName.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.UserNameMsg + ". \n";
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
                    bool isSucceded = true;// ObjAuthCont.InsertUserData(PopulateUserData());
                    if (isSucceded)
                    {
                        MessageBox.Show("Successful");
                    }
                    else
                    {
                        MessageBox.Show("Not Successful");
                        ClearFields();
                    }
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private clsUserCreationDO PopulateUserData()
        {
            try
            {
                clsUserCreationDO objUA = new clsUserCreationDO();
                objUA.userCode = txtUserCode.Text;
                objUA.userName = txtUserName.Text;
                objUA.password = txtPassword.Text;
                if (ckbSuperUser.Checked)
                    objUA.superUser = "Y";
                else
                    objUA.superUser = "N";
                return objUA;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }
        private void LockFields()
        {
            try
            {
                this.txtUserCode.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtUserName.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtPassword.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cbxAuthRole.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cbxBranch.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cbxWBSetting.Enabled = (this.mode == "New" || this.mode == "Save");
                this.ckbSuperUser.Enabled = (this.mode == "New" || this.mode == "Save");
                this.ckbActive.Enabled = (this.mode == "New" || this.mode == "Save");
                this.ckbWeight.Enabled = (this.mode == "New" || this.mode == "Save");
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
