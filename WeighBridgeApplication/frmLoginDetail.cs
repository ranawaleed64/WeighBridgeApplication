using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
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
    public partial class frmLoginDetail : Form
    {
        AuthenticationController objAuthController;
        public frmLoginDetail()
        {
            InitializeComponent();
        }

        private void frmLoginDetail_Load(object sender, EventArgs e)
        {
            try
            {
                UserAuthorization.AppServer = Decrypt(ConfigurationManager.AppSettings["Server"]);
                UserAuthorization.AppCompanyDB = Decrypt(ConfigurationManager.AppSettings["CompanyDB"]);
                UserAuthorization.AppDbUserName = Decrypt(ConfigurationManager.AppSettings["DbUserName"]);
                UserAuthorization.AppDbPassword = Decrypt(ConfigurationManager.AppSettings["DbPassword"]);

                //UserAuthorization.AppServer = ConfigurationManager.AppSettings["Server"];
                //UserAuthorization.AppCompanyDB = ConfigurationManager.AppSettings["CompanyDB"];
                //UserAuthorization.AppDbUserName = ConfigurationManager.AppSettings["DbUserName"];
                //UserAuthorization.AppDbPassword = ConfigurationManager.AppSettings["DbPassword"];
                this.txtServer.Text = UserAuthorization.AppServer;
                this.txtCompany.Text = UserAuthorization.AppCompanyDB;
                this.txtCompany.Tag = UserAuthorization.AppCompanyDB;
                this.txtDBUserCode.Text = UserAuthorization.AppDbUserName;
                this.txtDBPassword.Text = UserAuthorization.AppDbPassword;
                this.txtUserCode.Text = "manager";
                this.cmbLanguage.SelectedIndex = 0;
                this.cmbStation.SelectedIndex = 0;
                if (this.cmbLanguage.SelectedIndex == 0)
                    UserAuthorization.CultureName = "en-GB";
                else
                    UserAuthorization.CultureName = "tr-TR";
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);
                objAuthController = new AuthenticationController();
                List<string> lst = objAuthController.GetAllStation();
                if (lst != null && lst.Count > 0)
                {
                    this.cmbStation.Items.Clear();
                    foreach (string s in lst)
                    {
                        this.cmbStation.Items.Add(s);
                    }
                    this.cmbStation.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                int vLicenseCount = 0;
                UserAuthorization.AppServer = this.txtServer.Text;
                UserAuthorization.AppCompanyDB = this.txtCompany.Text;
                UserAuthorization.AppDbUserName = this.txtDBUserCode.Text;
                UserAuthorization.AppDbPassword = this.txtDBPassword.Text;
                objAuthController = new AuthenticationController();
                int UserCode = objAuthController.IsAuthenticated(this.txtUserCode.Text, txtPassword.Text);
                if (UserCode > 0)
                {
                    Configuration configuration = ConfigurationManager.OpenExeConfiguration(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    configuration.AppSettings.Settings["Server"].Value = Encrypt(txtServer.Text);
                    configuration.AppSettings.Settings["CompanyDB"].Value = Encrypt(this.txtCompany.Text);
                    configuration.AppSettings.Settings["DbUserName"].Value = Encrypt(this.txtDBUserCode.Text);
                    configuration.AppSettings.Settings["DbPassword"].Value = Encrypt(this.txtDBPassword.Text);
                    /*
                    configuration.AppSettings.Settings["Server"].Value = txtServer.Text;
                    configuration.AppSettings.Settings["CompanyDB"].Value = this.txtCompany.Text;
                    configuration.AppSettings.Settings["DbUserName"].Value = this.txtDBUserCode.Text;
                    configuration.AppSettings.Settings["DbPassword"].Value = this.txtDBPassword.Text;
                    */
                    configuration.Save();
                    ConfigurationManager.RefreshSection("appSettings");
                    /*
                    Configuration configuration = ConfigurationManager.OpenExeConfiguration(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    configuration.AppSettings.Settings["Server"].Value = txtServer.Text;
                    configuration.AppSettings.Settings["CompanyDB"].Value = this.txtCompany.Text;
                    configuration.AppSettings.Settings["DbUserName"].Value = this.txtDBUserCode.Text;
                    configuration.AppSettings.Settings["DbPassword"].Value = this.txtDBPassword.Text;
                    configuration.Save();
                    ConfigurationManager.RefreshSection("appSettings");
                    */
                    //ObjectCreationController objOCController = new ObjectCreationController();
                    UserAuthorization.UserCode = UserCode;
                    UserAuthorization.AddUser = this.txtUserCode.Text;
                   if(this.txtCompany.Text.Trim() != Convert.ToString(this.txtCompany.Tag))
                    {
                            objAuthController.UpdateComapnyDB(this.txtCompany.Text);
                    }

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

        private void btnExit_Click(object sender, EventArgs e)
        {
            try
            {
                objAuthController.UpdateLoginStatus(UserAuthorization.AddUser, 0);
                this.txtUserCode.Text = "manager";
                this.txtPassword.Text = "";
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string Encrypt(string clearText)
        {
            try
            {
                string EncryptionKey = "MAKV2SPBNI99212";
                byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(clearBytes, 0, clearBytes.Length);
                            cs.Close();
                        }
                        clearText = Convert.ToBase64String(ms.ToArray());
                    }
                }
                return clearText;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private string Decrypt(string cipherText)
        {
            try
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
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
