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
    public partial class frmChangeLog : Form
    {
        private GeneralController objGeneralController;
        private string vDocType;
        private string vDocNum;
        private int rowIndex;
        private string vInstance1, vInstance2;
        public frmChangeLog()
        {
            InitializeComponent();
            objGeneralController = new GeneralController();
        }
        public frmChangeLog(string DocType, string DocNum)
        {
            InitializeComponent();
            vDocType = DocType;
            vDocNum = DocNum;
            objGeneralController = new GeneralController();
        }
        private void frmChangeLog_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = objGeneralController.GetDocumentChangeLog(vDocType, vDocNum);
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        rowIndex = this.dgvChangeLog.Rows.Add();
                        var row = this.dgvChangeLog.Rows[rowIndex];
                        row.Cells["colLineNum"].Value = (rowIndex + 1);
                        row.Cells["colInstanceNo"].Value = dr["AMENDNO"];
                        row.Cells["colCreatedBy"].Value = dr["ADDUSER"];
                        row.Cells["colCreatedDate"].Value = Convert.ToDateTime(dr["ADDDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colCreatedTime"].Value = dr["ADDTIME"];
                        row.Cells["colUpdatedBy"].Value = dr["UPDATEUSER"];
                        row.Cells["colUpdatedDate"].Value = dr["UPDATEDATE"] == DBNull.Value ? "" : Convert.ToDateTime(dr["UPDATEDATE"]).ToString("dd/MM/yyyy");
                        row.Cells["colUpdatedTime"].Value = dr["UPDATETIME"];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowDiff_Click(object sender, EventArgs e)
        {
            try
            {
                if(this.dgvChangeLog.SelectedRows.Count != 2)
                {
                    MessageBox.Show("Please select 2 row which You want to compare",this.Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
                else
                {
                    try
                    {
                        if(Convert.ToInt32(this.dgvChangeLog.SelectedRows[0].Cells["colInstanceNo"].Value) < Convert.ToInt32(this.dgvChangeLog.SelectedRows[1].Cells["colInstanceNo"].Value))
                        {
                            vInstance1 = Convert.ToString(this.dgvChangeLog.SelectedRows[0].Cells["colInstanceNo"].Value);
                            vInstance2 = Convert.ToString(this.dgvChangeLog.SelectedRows[1].Cells["colInstanceNo"].Value);
                        }
                        else
                        {
                            vInstance1 = Convert.ToString(this.dgvChangeLog.SelectedRows[1].Cells["colInstanceNo"].Value);
                            vInstance2 = Convert.ToString(this.dgvChangeLog.SelectedRows[0].Cells["colInstanceNo"].Value);
                        }
                        frmChangeLogDetail frmChangeLog = new frmChangeLogDetail(vDocType, vDocNum, vInstance1, vInstance2);
                        frmChangeLog.ShowDialog(this);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
