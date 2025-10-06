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
    public partial class frmViewReport : Form
    {
        private WBSetupController objWBController;
        private AuthenticationController objAController;
        private string AuthType;
        DataTable dt;
        public frmViewReport()
        {
            InitializeComponent();
        }

        private void frmViewReport_Load(object sender, EventArgs e)
        {
            try
            {
                
                objWBController = new WBSetupController();
                objAController = new AuthenticationController();
                dt = objWBController.GetReportNames();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach(DataRow dr in dt.Rows)
                    {
                        this.cmbReportNames.Items.Add(Convert.ToString(dr["REPORTNAME"]));
                    }
                    this.cmbReportNames.SelectedIndex = 0;
                    this.btnViewReport.Enabled = true;
                }
                else
                    this.btnViewReport.Enabled = false;
                this.cmbReportNames.Focus();
                this.btnDeleteReport.Visible = UserAuthorization.SuperUser == "Y" && cmbReportNames.Items.Count > 0;
                this.btnDeleteReport.Enabled = UserAuthorization.SuperUser == "Y" && cmbReportNames.Items.Count > 0;
            }
            catch (Exception ex)
            {
                this.btnDeleteReport.Visible = UserAuthorization.SuperUser == "Y" && cmbReportNames.Items.Count > 0;
                this.btnDeleteReport.Enabled = UserAuthorization.SuperUser == "Y" && cmbReportNames.Items.Count > 0;
                MessageBox.Show(ex.Message.ToString(),this.Text,MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void btnUploadFile_Click(object sender, EventArgs e)
        {
            try
            {
                this.AuthType = objAController.GetAuthenticationType(this.cmbReportNames.Text);
                if (this.AuthType != "NA")
                {
                    frmWBAReports objWBAReports = new frmWBAReports();
                    objWBAReports.reportName = WBAReportsName.UploadedReport;
                    objWBAReports.strReportName = this.cmbReportNames.Text + ".rpt";
                    objWBAReports.Show();
                }
                else
                {
                    MessageBox.Show("You are not authorized to access this Report.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteReport_Click(object sender, EventArgs e)
        {
            try
            {
                if(MessageBox.Show("Sure you want to Delete Report " + this.cmbReportNames.Text,this.Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    objWBController.DeleteReport(this.cmbReportNames.Text);
                    dt = objWBController.GetReportNames();
                    this.cmbReportNames.Items.Clear();
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            this.cmbReportNames.Items.Add(Convert.ToString(dr["REPORTNAME"]));
                        }
                        this.cmbReportNames.SelectedIndex = 0;
                        this.btnViewReport.Enabled = true;
                    }
                    else
                        this.btnViewReport.Enabled = false;
                    this.btnDeleteReport.Visible = UserAuthorization.SuperUser == "Y" && cmbReportNames.Items.Count > 0;
                    this.btnDeleteReport.Enabled = UserAuthorization.SuperUser == "Y" && cmbReportNames.Items.Count > 0;
                    this.cmbReportNames.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
