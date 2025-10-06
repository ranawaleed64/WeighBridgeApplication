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
    public partial class frmParameterSetup : Form
    {
        private GoodsReceiptPOController objGRPOController;
        private DataTable dt;
        public frmParameterSetup()
        {
            InitializeComponent();
            objGRPOController = new GoodsReceiptPOController();
        }

        private void ClearFields()
        {
            try
            {
                this.txtParamCode.Text = "";
                this.txtParamCode.Tag = "";
                this.txtParamName.Text = "";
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
                if (string.IsNullOrEmpty(this.txtParamCode.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Parameter Code can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtParamName.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Parameter Name can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(Convert.ToString(this.txtParamCode.Tag)))
                {
                    foreach(DataGridViewRow row in this.dgvParameter.Rows)
                    {
                        if(Convert.ToString(row.Cells["colParamCode"].Value) == this.txtParamCode.Text.Trim())
                        {
                            strMessage = strMessage + Convert.ToString(Counter) + " This parameter already exists at line "+ Convert.ToString(row.Cells["colSRNO"].Value) + " \n";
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
        private void PopulateAllParameters()
        {
            try
            {
                this.btnDelete.Enabled = false;
                this.dgvParameter.Rows.Clear();
                this.dt = objGRPOController.GetAllParameters();
                if (this.dt != null && this.dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvParameter.Rows.Add();
                        var row = dgvParameter.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colParamCode"].Value = dr["PARAMCODE"];
                        row.Cells["colParamName"].Value = dr["PARAMNAME"];
                        row.Cells["colCnt"].Value = dr["CNT"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void frmParameterSetup_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateAllParameters();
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
                    objGRPOController.InsertParamSetupData(this.txtParamCode.Text.Trim(), this.txtParamName.Text);
                    ClearFields();
                    PopulateAllParameters();
                    this.txtParamCode.Enabled = true;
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
                this.txtParamCode.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }        
        private void dgvParameter_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    this.txtParamCode.Text = Convert.ToString(this.dgvParameter.Rows[e.RowIndex].Cells["colParamCode"].Value);
                    this.txtParamCode.Tag = Convert.ToString(this.dgvParameter.Rows[e.RowIndex].Cells["colParamCode"].Value);
                    this.txtParamName.Text = Convert.ToString(this.dgvParameter.Rows[e.RowIndex].Cells["colParamName"].Value);
                    this.btnDelete.Enabled = Convert.ToInt16(this.dgvParameter.Rows[e.RowIndex].Cells["colCnt"].Value) == 0;
                    this.txtParamCode.Enabled = false;
                    this.txtParamName.Focus();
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
                    objGRPOController.DeleteParameter(this.txtParamCode.Text);
                    PopulateAllParameters();
                    this.txtParamCode.Enabled = true;
                    ClearFields();
                    this.txtParamCode.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
