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
    public partial class frmTolerance : Form
    {
        private GeneralController objGController;
        private DataTable dt;
        private string allowedCharacterSet = "1234567890.\b";
        decimal TRate;
        public frmTolerance()
        {
            InitializeComponent();
            objGController = new GeneralController();
        }

        private void ClearFields()
        {
            try
            {
                this.txtProductName.Text = "";
                this.txtProductName.Tag = "0";
                this.txtToleranceRate.Text = "";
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
                if (string.IsNullOrEmpty(this.txtProductName.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Code can''t be blank \n";
                    Counter++;
                }                
                if (string.IsNullOrEmpty(Convert.ToString(this.txtProductName.Tag)) || Convert.ToString(this.txtProductName.Tag) == "0")  
                {
                    foreach(DataGridViewRow row in this.dgvYardType.Rows)
                    {
                        if(Convert.ToString(row.Cells["colProductName"].Value) == this.txtProductName.Text.Trim())
                        {
                            strMessage = strMessage + Convert.ToString(Counter) + " This Product Name already exists at line "+ Convert.ToString(row.Cells["colSRNO"].Value) + " \n";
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
        private void PopulateAllTolerance()
        {
            try
            {
                this.btnDelete.Enabled = false;
                this.dgvYardType.Rows.Clear();
                this.dt = objGController.GetAllTolerance();
                if (this.dt != null && this.dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvYardType.Rows.Add();
                        var row = dgvYardType.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colID"].Value = dr["ID"];
                        row.Cells["colProductName"].Value = dr["TNAME"];
                        row.Cells["colToleranceRate"].Value = Convert.ToDecimal(dr["TRATE"]).ToString("#,##0.##");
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
        private void frmYardType_Load(object sender, EventArgs e)
        {
            try
            {
                this.txtProductName.Tag = "0";
                PopulateAllTolerance();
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
                    decimal.TryParse(this.txtToleranceRate.Text, out this.TRate);
                    objGController.InsertToleranceData(Convert.ToString(this.txtProductName.Tag),this.txtProductName.Text.Trim(), this.TRate, this.txtRemarks.Text);
                    ClearFields();
                    PopulateAllTolerance();
                    this.txtProductName.Enabled = true;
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
                this.txtProductName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }        
        private void dgvYardType_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    this.txtProductName.Text = Convert.ToString(this.dgvYardType.Rows[e.RowIndex].Cells["colProductName"].Value);
                    this.txtProductName.Tag = Convert.ToString(this.dgvYardType.Rows[e.RowIndex].Cells["colID"].Value);
                    this.txtToleranceRate.Text = Convert.ToDecimal(this.dgvYardType.Rows[e.RowIndex].Cells["colToleranceRate"].Value).ToString("#,##0.##");
                    this.txtRemarks.Text = Convert.ToString(this.dgvYardType.Rows[e.RowIndex].Cells["colRemarks"].Value);
                    this.btnDelete.Enabled = Convert.ToInt16(this.dgvYardType.Rows[e.RowIndex].Cells["colCnt"].Value) == 0;
                    this.txtProductName.Focus();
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
                    objGController.DeleteTolerance(Convert.ToString(this.txtProductName.Tag));
                    PopulateAllTolerance();
                    this.txtProductName.Enabled = true;
                    ClearFields();
                    this.txtProductName.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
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
        private void txtToleranceRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                setIntegerAllowedOnly(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
