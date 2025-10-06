using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WBA.Controller;

namespace WeighBridgeApplication
{
    public partial class frmWBSummaryReportGrid : Form
    {
        
        public frmWBSummaryReportGrid()
        {
            InitializeComponent();
            this.Text = Resource.WBSummary;
        }
        

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                frmWBAReports objWBAReports = new frmWBAReports();
                objWBAReports.reportName = WBAReportsName.WBSummaryReport;
                objWBAReports.FromDate = this.dtpFromDate.Value.Date;
                objWBAReports.ToDate = this.dtpToDate.Value.Date;
                objWBAReports.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmWBSummaryReportGrid_Load(object sender, EventArgs e)
        {
            try
            {
                this.dtpFromDate.Focus();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.dtpFromDate.Value = DateTime.Today;
                this.dtpToDate.Value = DateTime.Today;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
