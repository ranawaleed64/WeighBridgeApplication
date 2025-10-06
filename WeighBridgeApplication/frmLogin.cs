using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WBA.BEntities;
using WBA.Controller;

namespace WeighBridgeApplication
{
    public partial class frmLogin : Form
    {
        AuthenticationController objAuthController;
        public frmLogin()
        {
            try
            {
                InitializeComponent();
                UserAuthorization.AppServer = Decrypt(ConfigurationManager.AppSettings["Server"]);
                UserAuthorization.AppCompanyDB = Decrypt(ConfigurationManager.AppSettings["CompanyDB"]);
                UserAuthorization.AppDbUserName = Decrypt(ConfigurationManager.AppSettings["DbUserName"]);
                UserAuthorization.AppDbPassword = Decrypt(ConfigurationManager.AppSettings["DbPassword"]);
                //UserAuthorization.AppServer = ConfigurationManager.AppSettings["Server"];
                //UserAuthorization.AppCompanyDB = ConfigurationManager.AppSettings["CompanyDB"];
                //UserAuthorization.AppDbUserName = ConfigurationManager.AppSettings["DbUserName"];
                //UserAuthorization.AppDbPassword = ConfigurationManager.AppSettings["DbPassword"];
                objAuthController = new AuthenticationController();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SetDataFromResources()
        {
            try
            {
                this.lblUserCode.Text = Resource.UserID;
                this.lblPassword.Text = Resource.Password;
                this.lblLanguage.Text = Resource.Language;
                this.btnLogin.Text = Resource.OK;
                this.btnExit.Text = Resource.Exit;
                this.lblStation.Text = Resource.Station;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                int vLicenseCount = 0;
                int UserCode = objAuthController.IsAuthenticated(this.txtUserCode.Text, txtPassword.Text);
                if (UserCode > 0)
                {
                    //ObjectCreationController objOCController = new ObjectCreationController();
                    UserAuthorization.UserCode = UserCode;
                    UserAuthorization.AddUser = this.txtUserCode.Text;
                    UserAuthorization.SuperUser = objAuthController.IsSuperUser(this.txtUserCode.Text);
                    UserAuthorization.Station = this.cmbStation.Text;
                    objAuthController.GetSAPDetail(UserAuthorization.Station);
                    // Because they want to Post Entries By Login User
                    UserAuthorization.SAPUserName = this.txtUserCode.Text;
                    UserAuthorization.SAPPassword = this.txtPassword.Text;
                    UserAuthorization.UserBranches = objAuthController.GetUserBranches(this.txtUserCode.Text);
                    
                    //--------- Check Application License, date and Count
                    /*
                    UserAuthorization.vProductKey = objAuthController.getAppProductKey("WB");
                    UserAuthorization.HanaLicKey = objAuthController.getHanaLicenseKey();
                    //UserAuthorization.DecPrdKey = Decrypt(UserAuthorization.vProductKey);
                    FillVariableData(UserAuthorization.DecPrdKey);
                    string compDB = UserAuthorization.CompanyDB;
                    string HanaLicenseKey = UserAuthorization.HanaLicKey;
                    DateTime cDate = DateTime.Now;
                    //lEndDate = Convert.ToDateTime("2022/04/11");
                    DateTime lEndDate2 = DateTime.Now; //UserAuthorization.lEndDate.AddDays(-10);
                    double DateDiff = 50;// (lEndDate2 - cDate).Days;
                    //if (compDB == UserAuthorization.licDBName )
                    if (HanaLicenseKey == UserAuthorization.HanaLicKey)
                    {
                       // if (cDate < lEndDate)
                       // {
                            if (DateDiff >0 && DateDiff <= 10)
                            {
                                MessageBox.Show("License duration will expire on " + UserAuthorization.lEndDate.ToShortDateString() + " Please renew your contract", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            objAuthController.GetSAPDetail(UserAuthorization.Station);
                            objAuthController.InsertNewUserinLog(this.txtUserCode.Text);
                            vLicenseCount = objAuthController.CheckActiveLicenseCount();

                           // if (vLicenseCount < UserAuthorization.vLicAllowed)
                            {*/
                    //objAuthController.UpdateLoginStatus(this.txtUserCode.Text, 1);
                    frmMain objMain = new frmMain();
                    this.Hide();
                    objMain.Show();
                    objMain.WindowState = FormWindowState.Maximized;
                    /*
                            }                            
                    }
                    else
                    {
                        MessageBox.Show("Client License values not matched! Please contact Vendor ", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }*/
                }
                else
                {
                    MessageBox.Show("Invalid User Code or Password", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillVariableData(string DecPrdKey)
        {
            try
            {
                string pattern = "|";
                DateTime dtS, dtE;
                int vNoofUsersAllowed = 0;
                List<int> list = GetPositions(DecPrdKey, pattern);
                int[] posX = new int[4];
                int position = 0, position1 = 0, position2 = 0, position3 = 0;
                for (int i = 0; i < list.Count; i++)
                {
                    posX[i] = list[i];
                    //MessageBox.Show(posX[i].ToString());
                    if (i == 0)
                    {
                        position = posX[i];
                        //MessageBox.Show(DecPrdKey.Substring(0, posX[i]));
                        //UserAuthorization.licDBName = DecPrdKey.Substring(0, posX[i]);
                        UserAuthorization.HanaLicKey = DecPrdKey.Substring(0, posX[i]);
                    }
                    else if (i == 1)
                    {
                        position1 = posX[i];
                        //MessageBox.Show(DecPrdKey.Substring(position + 1, posX[i] - 1 - position));
                        UserAuthorization.lStartDate = Convert.ToDateTime(DecPrdKey.Substring(position + 1, posX[i] - 1 - position));
                    }
                    else if (i == 2)
                    {
                        position2 = posX[i];
                        //MessageBox.Show(DecPrdKey.Substring(position1 + 1, posX[i] - 1 - position1));
                        UserAuthorization.lEndDate = Convert.ToDateTime(DecPrdKey.Substring(position1 + 1, posX[i] - 1 - position1));
                    }
                    else if (i == 3)
                    {
                        position3 = posX[i];
                        //MessageBox.Show(DecPrdKey.Substring(position2 + 1, posX[i] - 1 - position2));
                        UserAuthorization.vLicAllowed = Convert.ToInt32(DecPrdKey.Substring(position2 + 1, posX[i] - 1 - position2));
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public List<int> GetPositions(string source, string searchString)
        {
            List<int> ret = new List<int>();
            int len = searchString.Length;
            int start = -len;
            while (true)
            {
                start = source.IndexOf(searchString, start + len);
                if (start == -1)
                {
                    break;
                }
                else
                {
                    ret.Add(start);
                }
            }
            return ret;
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            try
            {
                objAuthController.UpdateLoginStatus(UserAuthorization.AddUser, 0);
                this.txtUserCode.Text = "";
                this.txtPassword.Text = "";
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string Decrypt(string cipherText)
        {
            string EncryptionKey = "MAKV2SPBNI99212";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            try
            {                
                this.cmbLanguage.SelectedIndex = 0;
                this.cmbStation.SelectedIndex = 0;
                if (this.cmbLanguage.SelectedIndex == 0)
                    UserAuthorization.CultureName = "en-GB";
                else
                    UserAuthorization.CultureName = "tr-TR";
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);
                SetDataFromResources();
                
                List<string> lst = objAuthController.GetAllStation();
                if(lst != null && lst.Count > 0)
                {
                    this.cmbStation.Items.Clear();
                    foreach(string s in lst)
                    {
                        this.cmbStation.Items.Add(s);
                    }
                    this.cmbStation.SelectedIndex = 0;
                }
                //this.txtUserCode.Text = "manager";
                //this.txtPassword.Text = "1234";
                //btnLogin.Focus();
                this.txtUserCode.Text = "";
                this.txtPassword.Text = "";
                this.txtUserCode.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtUserCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.txtPassword.Focus();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
            //if (e.KeyCode == Keys.Enter)
            //    this.cmbLanguage.Focus();
        }

        private void cmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.cmbLanguage.SelectedIndex == 0)
                    UserAuthorization.CultureName = "en-GB";
                else
                    UserAuthorization.CultureName = "tr-TR";
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);
                SetDataFromResources();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void ChangeDropDownValue(System.Windows.Forms.ComboBox cID)
        {
            try
            {
                if (cID.Items.Count > 0)
                {
                    int index = cID.SelectedIndex;
                    if (index < cID.Items.Count - 1)
                        cID.SelectedIndex = index + 1;
                    else
                        cID.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void cmbLanguage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.cmbStation.Focus();
            }
            else if (e.KeyCode == Keys.Space)
            {
                ChangeDropDownValue(this.cmbLanguage);
                e.Handled = true;
            }            
        }

        private void txtUserCode_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtUserCode.Text.Trim()))
                {
                 this.cmbStation.Text =  objAuthController.GetUserStation(this.txtUserCode.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbStation_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Space)
            {
                ChangeDropDownValue(this.cmbStation);
                e.Handled = true;
            }
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            try
            {
                frmLoginDetail objLoginDetail = new frmLoginDetail();
                this.Hide();
                objLoginDetail.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
