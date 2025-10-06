using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WBA.BEntities;
using WBA.Controller;

namespace WeighBridgeApplication
{
    public partial class frmUpdateKey : Form
    {
        AuthenticationController objAuthController;
        public frmUpdateKey()
        {
            InitializeComponent();
            objAuthController = new AuthenticationController();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                UserAuthorization.SuperUser = objAuthController.IsSuperUser(UserAuthorization.AddUser);
                if (UserAuthorization.SuperUser == "Y")
                {

                    string LicFileName = "";
                    OpenFileDialog openFile = new OpenFileDialog();
                    openFile.InitialDirectory = "c:\\";
                    openFile.Filter = "text Files (*.txt)|*.txt|All files (*.*)|*.*";
                    //openFile.FileName = String.Format("{0}.txt", txtLicKey.Text);
                    if (openFile.ShowDialog() == DialogResult.OK)
                    {
                        LicFileName = openFile.FileName;
                        txtLicKey.Text = File.ReadAllText(LicFileName);
                    }
                    //LicFileName = Path.GetFileName(openFile.FileName);

                    if (!string.IsNullOrEmpty(txtLicKey.Text))
                    {
                        objAuthController.UpdateLicenseKey(txtLicKey.Text);
                        MessageBox.Show("License Key successfully updated", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Unable to update License Key", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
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
    }
}
