using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WBA.BEntities;
using WBA.Controller;

namespace WeighBridgeApplication
{
    public partial class frmWBSetup : Form
    {
        //SerialPort serialPort1;
        private string allowedCharacterSet = "1234567890.\b";
        private string mode;
        private clsWBSetupDO objWBA;
        private WBSetupController objWBController;
        private AuthenticationController objAuthController;


        #region Start Code for Helper Methods
        void setIntegerAllowedOnly(object sender, KeyPressEventArgs e)
        {
            if (allowedCharacterSet.Contains(e.KeyChar.ToString()))
            {
                if (e.KeyChar.ToString() == "." && (sender as TextBox).Text.Contains("."))
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        private void SetDataFromResources()
        {
            try
            {
                this.lblStation.Text = Resource.Station;
                this.lblScale1Pos.Text = Resource.Scale + "1";
                this.lblScale2Pos.Text = Resource.Scale + "2";
                this.lblCOMPortScale1.Text = Resource.COMPORT + "1";
                this.lblCOMPortScale2.Text = Resource.COMPORT + "2";
                this.lblLength.Text = Resource.Length;
                this.lblStartChar.Text = Resource.StartChar;
                this.lblDBS.Text = Resource.DataBits;
                this.lblBR.Text = Resource.BaudRate;
                this.lblSB.Text = Resource.StopBit;
                this.lblParity.Text = Resource.Parity;
                this.btnAdd.Text = Resource.Add;
                this.btnCancel.Text = Resource.Cancel;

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
                this.txtLength.Enabled = (this.mode == "New" || this.mode == "Save");
                this.txtStartChar.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cmbScale1Postion.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cmbScale2Postion.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cmbCOMPortScale1.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cmbCOMPortScale2.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cmbStopBit.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cmbParity.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cmbDBS.Enabled = (this.mode == "New" || this.mode == "Save");
                this.cmbBaudRate.Enabled = (this.mode == "New" || this.mode == "Save");
                this.btnAdd.Enabled = (this.mode == "New" || this.mode == "Save");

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
                this.cmbCOMPortScale1.SelectedIndex = -1;
                this.cmbCOMPortScale2.SelectedIndex = -1;
                this.cmbScale1Postion.SelectedIndex =-1;
                this.cmbScale2Postion.SelectedIndex = -1;
                this.txtLength.Tag = "";
                this.txtStartChar.Tag = "";
                this.cmbBaudRate.SelectedIndex = -1;
                this.cmbDBS.SelectedIndex = -1;
                this.cmbParity.SelectedIndex = -1;
                this.cmbStopBit.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private clsWBSetupDO PopulateObject()
        {
            try
            {

                objWBA = new clsWBSetupDO();
                objWBA.WBLocation = this.cmbStation.Text.Replace("Kantar", "");
                objWBA.WBLocName = this.cmbStation.Text;
                objWBA.Scale1 = this.cmbScale1Postion.Text;
                objWBA.Scale2 = this.cmbScale2Postion.Text;
                objWBA.PortName1 = this.cmbCOMPortScale1.Text;
                objWBA.PortName2 = this.cmbCOMPortScale2.Text;
                
                objWBA.vLength =  Convert.ToInt32(this.txtLength.Text);
                objWBA.StartChar = this.txtStartChar.Text;
                objWBA.DataBits = Convert.ToInt32(this.cmbDBS.Text);
                objWBA.BaudRate = Convert.ToInt32(this.cmbBaudRate.Text);
                objWBA.StopBits = Convert.ToInt32(this.cmbStopBit.Text);
                objWBA.Parity = this.cmbParity.Text;
                objWBA.UserCode = UserAuthorization.UserCode;
                objWBA.AddUser = UserAuthorization.AddUser;


                UserAuthorization.CommPort1 = objWBA.PortName1;
                UserAuthorization.CommPort2 = objWBA.PortName2;
                UserAuthorization.Length = objWBA.vLength;
                UserAuthorization.StartChar = objWBA.StartChar;
                UserAuthorization.DataBits = objWBA.DataBits;
                UserAuthorization.BaudRate = objWBA.BaudRate;
                UserAuthorization.StopBits = objWBA.StopBits;
                UserAuthorization.Parity = objWBA.Parity;
                


                return objWBA;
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
                if (cmbScale1Postion.Text == cmbScale2Postion.Text)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.WBScaleMsg + ". \n";
                    Counter++;
                }
                if (cmbCOMPortScale1.Text == cmbCOMPortScale2.Text)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + ". " + Resource.WBCOMMsg + ". \n";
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
        #endregion End Code for Helper Methods
        public frmWBSetup()
        {
            InitializeComponent();
        }

        private void frmWBSetup_Load(object sender, EventArgs e)
        {
            try
            {
                objAuthController = new AuthenticationController();
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);
                SetDataFromResources();
                getCOMPORTS();
                getBaudRates();
                getParity();
                getDataBits();
                getStopBits();
                this.mode = "New";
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
                LockFields();
                this.cmbStation.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void getStopBits()
        {
            cmbStopBit.Items.Add(1);
            cmbStopBit.Items.Add(2);
            cmbStopBit.Items.Add(3);
            cmbStopBit.SelectedIndex = 0;
        }

        private void getDataBits()
        {
            cmbDBS.Items.Add(7);
            cmbDBS.Items.Add(8);
            cmbDBS.Items.Add(9);
        }

        private void getParity()
        {
            cmbParity.Items.Add("None");
            cmbParity.Items.Add("Even");
            cmbParity.Items.Add("Odd");
            cmbParity.SelectedIndex = 0;
        }

        private void getBaudRates()
        {
            cmbBaudRate.Items.Add(300);
            cmbBaudRate.Items.Add(600);
            cmbBaudRate.Items.Add(1200);
            cmbBaudRate.Items.Add(2400);
            cmbBaudRate.Items.Add(9600);
            cmbBaudRate.Items.Add(14400);
            cmbBaudRate.Items.Add(19200);
            cmbBaudRate.Items.Add(38400);
            //cmbBaudRate.SelectedIndex = 4;
            //cmbBaudRate.SelectedText = "Select Baud Rate";
        }

        private void getCOMPORTS()
        {
            string[] portNames = SerialPort.GetPortNames();
            foreach (var portName in portNames)
            {
                cmbCOMPortScale1.Items.Add(portName);
                cmbCOMPortScale2.Items.Add(portName);
            }
            cmbCOMPortScale1.SelectedIndex = -1;
            cmbCOMPortScale2.SelectedIndex = -1;

        }

        private void cmbDBS_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateData())
                {
                    objWBController = new WBSetupController();
                    objWBController.InsertWBSetup(PopulateObject());
                    MessageBox.Show("Record Successfully Saved");
                    this.mode = "Save";
                    LockFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.mode = "New";
                LockFields();
                ClearFields();
                this.btnAdd.Text = Resource.Add;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objWBController = new WBSetupController();
                DataTable dt = objWBController.checkWBID(cmbStation.Text);
                if (dt != null && dt.Rows.Count > 0)
                {
                    cmbScale1Postion.Text = dt.Rows[0]["Scale1"].ToString();
                    cmbScale2Postion.Text = dt.Rows[0]["Scale2"].ToString();
                    cmbCOMPortScale1.Text = dt.Rows[0]["PortName1"].ToString();
                    cmbCOMPortScale2.Text = dt.Rows[0]["PortName2"].ToString();
                    txtLength.Text = dt.Rows[0]["MLENGTH"].ToString();
                    txtStartChar.Text = dt.Rows[0]["STARTCHAR"].ToString();
                    cmbDBS.Text = dt.Rows[0]["DATABITS"].ToString();
                    cmbBaudRate.Text = dt.Rows[0]["BAUDRATE"].ToString();
                    cmbStopBit.Text = dt.Rows[0]["STOPBITS"].ToString();
                    cmbParity.Text = dt.Rows[0]["PARITY"].ToString();
                    btnAdd.Text = "Update";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
