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
    public partial class frmDestination : Form
    {
        private GeneralController objGController;
        private DataTable dt;
        public frmDestination()
        {
            InitializeComponent();
            objGController = new GeneralController();
        }

        private void ClearFields()
        {
            try
            {
                this.txtCode.Text = "";
                this.txtCode.Tag = "0";
                this.txtName.Text = "";
                this.txtRemarks.Text = "";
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
                if (string.IsNullOrEmpty(this.txtCode.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Code can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtName.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Name can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(Convert.ToString(this.txtCode.Tag)) || Convert.ToString(this.txtCode.Tag) == "0")
                {
                    foreach(DataGridViewRow row in this.dgvPacker.Rows)
                    {
                        if(Convert.ToString(row.Cells["colCode"].Value) == this.txtCode.Text.Trim())
                        {
                            strMessage = strMessage + Convert.ToString(Counter) + " This Code already exists at line "+ Convert.ToString(row.Cells["colSRNO"].Value) + " \n";
                            Counter++;
                            break;
                        }
                    }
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
        private void PopulateAllDestination()
        {
            try
            {
                this.btnDelete.Enabled = false;
                this.dgvPacker.Rows.Clear();
                this.dt = objGController.GetAllDestination();
                if (this.dt != null && this.dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvPacker.Rows.Add();
                        var row = dgvPacker.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colID"].Value = dr["ID"];
                        row.Cells["colCode"].Value = dr["CODE"];
                        row.Cells["colName"].Value = dr["NAME"];
                        row.Cells["colRemarks"].Value = dr["Remarks"];
                        row.Cells["colCnt"].Value = dr["CNT"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void frmPacker_Load(object sender, EventArgs e)
        {
            try
            {
                this.txtCode.Tag = "0";
                PopulateAllDestination();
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
                    objGController.InsertDestinationData(Convert.ToString(this.txtCode.Tag),this.txtCode.Text.Trim(), this.txtName.Text, this.txtRemarks.Text);
                    ClearFields();
                    PopulateAllDestination();
                    this.txtCode.Enabled = true;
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
                ClearFields();
                this.txtCode.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }        
        private void dgvPacker_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    this.txtCode.Text = Convert.ToString(this.dgvPacker.Rows[e.RowIndex].Cells["colCode"].Value);
                    this.txtCode.Tag = Convert.ToString(this.dgvPacker.Rows[e.RowIndex].Cells["colID"].Value);
                    this.txtName.Text = Convert.ToString(this.dgvPacker.Rows[e.RowIndex].Cells["colName"].Value);
                    this.txtRemarks.Text = Convert.ToString(this.dgvPacker.Rows[e.RowIndex].Cells["colRemarks"].Value);
                    this.btnDelete.Enabled = Convert.ToInt16(this.dgvPacker.Rows[e.RowIndex].Cells["colCnt"].Value) == 0;
                    this.txtCode.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if(MessageBox.Show("Sure you want to Delete?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    objGController.DeleteDestination(Convert.ToString(this.txtCode.Tag));
                    PopulateAllDestination();
                    this.txtCode.Enabled = true;
                    ClearFields();
                    this.txtCode.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
