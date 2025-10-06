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
    public partial class frmTransportType : Form
    {
        private GeneralController objGController;
        private DataTable dt;
        private decimal WeightFrom, WeightTo;
        private string allowedCharacterSet = "1234567890.\b";
        public frmTransportType()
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
                this.txtWeightFrom.Text = "";
                this.txtWeightTo.Text = "";
                this.txtRemarks.Text = "";
                this.cmbStatus.SelectedIndex = 0;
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
                    foreach(DataGridViewRow row in this.dgvYardType.Rows)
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
        private void PopulateAllTRansportType()
        {
            try
            {
                this.btnDelete.Enabled = false;
                this.dgvYardType.Rows.Clear();
                this.dt = objGController.GetAllTransportType();
                if (this.dt != null && this.dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvYardType.Rows.Add();
                        var row = dgvYardType.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colID"].Value = dr["ID"];
                        row.Cells["colCode"].Value = dr["CODE"];
                        row.Cells["colName"].Value = dr["NAME"];
                        row.Cells["colWeightFrom"].Value = Convert.ToDecimal(dr["WEIGHTFROM"]).ToString("#,##0.###");
                        row.Cells["colWeightTo"].Value = Convert.ToDecimal(dr["WEIGHTTO"]).ToString("#,##0.###");
                        row.Cells["colRemarks"].Value = dr["Remarks"];
                        row.Cells["colStatus"].Value = dr["TStatus"];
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
                this.cmbStatus.SelectedIndex = 0;
                this.txtCode.Tag = "0";
                PopulateAllTRansportType();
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
                    decimal.TryParse(this.txtWeightFrom.Text, out this.WeightFrom);
                    decimal.TryParse(this.txtWeightTo.Text, out this.WeightTo);
                    objGController.InsertTransportTypeData(Convert.ToString(this.txtCode.Tag),this.txtCode.Text.Trim(), this.txtName.Text, this.WeightFrom, this.WeightTo, this.txtRemarks.Text,this.cmbStatus.Text);
                    ClearFields();
                    PopulateAllTRansportType();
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
        private void dgvYardType_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    this.txtCode.Text = Convert.ToString(this.dgvYardType.Rows[e.RowIndex].Cells["colCode"].Value);
                    this.txtCode.Tag = Convert.ToString(this.dgvYardType.Rows[e.RowIndex].Cells["colID"].Value);
                    this.txtName.Text = Convert.ToString(this.dgvYardType.Rows[e.RowIndex].Cells["colName"].Value);
                    this.txtWeightFrom.Text = Convert.ToString(this.dgvYardType.Rows[e.RowIndex].Cells["colWeightFrom"].Value);
                    this.txtWeightTo.Text = Convert.ToString(this.dgvYardType.Rows[e.RowIndex].Cells["colWeightTo"].Value);
                    this.txtRemarks.Text = Convert.ToString(this.dgvYardType.Rows[e.RowIndex].Cells["colRemarks"].Value);
                    this.cmbStatus.Text = Convert.ToString(this.dgvYardType.Rows[e.RowIndex].Cells["colStatus"].Value);
                    this.btnDelete.Enabled = Convert.ToInt16(this.dgvYardType.Rows[e.RowIndex].Cells["colCnt"].Value) == 0;
                    this.txtCode.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtWeightFrom_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtWeightTo_KeyPress(object sender, KeyPressEventArgs e)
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
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if(MessageBox.Show("Sure you want to Delete?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    objGController.DeleteTransportType(Convert.ToString(this.txtCode.Tag));
                    PopulateAllTRansportType();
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
