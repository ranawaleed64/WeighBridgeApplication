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
    public partial class frmParameterMaster : Form
    {
        private GoodsReceiptPOController objGRPOController;
        private clsParameterMasterM objParamMasterM;
        private clsParameterMasterD objParamMasterD;
        private List<clsParameterMasterD> lstParamMasterD;
        private DataTable dtAllParameters;
        private DataTable dtValidation;
        private string mode;
        public frmParameterMaster()
        {
            InitializeComponent();
            objGRPOController = new GoodsReceiptPOController();
            dtValidation = new DataTable();
            dtValidation.Columns.Add("ParamCode", typeof(string));
            dtValidation.Columns.Add("ParamName", typeof(string));

        }
        private void PopulateAllParameters()
        {
            try
            {   
                this.dtAllParameters = objGRPOController.GetActiveParameters();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateGridViewParameters(int RowIndex)
        {
            try
            {
                if(this.dtAllParameters != null && this.dtAllParameters.Rows.Count > 0)
                {
                    DataGridViewComboBoxCell cmbParam = (DataGridViewComboBoxCell)dgvParameter.Rows[RowIndex].Cells["colParamName"];
                    cmbParam.DisplayMember = "PARAMNAME";
                    cmbParam.ValueMember = "PARAMCODE";
                    cmbParam.DataSource = dtAllParameters;
                }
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
                this.txtRemarks.Enabled = (mode == "New" || mode == "Edit");
                this.btnNew.Enabled = (mode == "Save");
                this.btnEdit.Enabled = (mode == "Save");
                this.btnAdd.Enabled = (mode == "New" || mode == "Edit");
                this.btnCancel.Enabled = (mode == "New" || mode == "Edit");
                this.btnDelete.Enabled = mode == "Save" && Convert.ToString(this.txtItemCode.Tag) == "0";
                this.dgvParameter.Enabled = (mode == "New" || mode == "Edit");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void ClearFields()
        {
            try
            {
                this.txtItemCode.Text = "";
                this.txtItemCode.Tag = "0";
                this.txtItemName.Text = "";
                this.txtRemarks.Text = "";
                this.dgvParameter.Rows.Clear();
            }
            catch(Exception ex)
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
                bool detailex = false;
                if (string.IsNullOrEmpty(this.txtItemCode.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Item Code can''t be blank \n";
                    Counter++;
                }
                if (string.IsNullOrEmpty(this.txtItemName.Text.Trim()))
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Item Name can''t be blank \n";
                    Counter++;
                }
                foreach (DataGridViewRow row in this.dgvParameter.Rows)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["colParamName"].Value)))
                    {
                        detailex = true;
                        break;
                    }
                }
                if(detailex == false)
                {
                    strMessage = strMessage + Convert.ToString(Counter) + " Parameter detail is missing \n";
                }
                this.dtValidation.Rows.Clear();
                foreach (DataGridViewRow row in this.dgvParameter.Rows)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["colParamName"].Value)))
                    {
                        dtValidation.Rows.Add(Convert.ToString(row.Cells["colParamName"].FormattedValue), Convert.ToString(row.Cells["colParamName"].FormattedValue));
                    }
                }
                if(this.dtValidation.Rows.Count > 0)
                {
                    var duplicates = dtValidation.Rows.OfType<DataRow>().GroupBy(x => x[1]).Where(x => x.Count() > 1).ToList();
                    foreach (var duplicate in duplicates)
                    {
                        foreach (var dataRow in duplicate)
                        {
                            strMessage = strMessage + Convert.ToString(Counter) + " Parameter " + Convert.ToString(dataRow["ParamName"]) + " is duplicated \n";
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
        private clsParameterMasterM PopulateObject()
        {
            try
            {
                objParamMasterM = new clsParameterMasterM();
                objParamMasterM.ItemCode = this.txtItemCode.Text;
                objParamMasterM.Remarks = this.txtRemarks.Text;
                lstParamMasterD = new List<clsParameterMasterD>();
                foreach (DataGridViewRow row in this.dgvParameter.Rows)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["colParamName"].Value)))
                    {
                        objParamMasterD = new clsParameterMasterD();
                        objParamMasterD.ParamCode = Convert.ToString(row.Cells["colParamName"].Value);
                        objParamMasterD.MinValue = Convert.ToString(row.Cells["colMinValue"].Value);
                        objParamMasterD.MaxValue = Convert.ToString(row.Cells["colMaxValue"].Value);
                        objParamMasterD.StdValue = Convert.ToString(row.Cells["colStdValue"].Value);
                        lstParamMasterD.Add(objParamMasterD);
                    }
                }
                objParamMasterM.Lst = lstParamMasterD;
                return objParamMasterM;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateFields(clsParameterMasterM objParammasterM)
        {
            try
            {
                this.txtRemarks.Text = objParammasterM.Remarks;
                this.txtItemCode.Tag = objParammasterM.Cnt;
                lstParamMasterD = new List<clsParameterMasterD>();
                int i = 0;
                if (objParammasterM.Lst != null && objParammasterM.Lst.Count > 0)
                {
                    this.dgvParameter.Rows.Clear();
                    this.dgvParameter.Rows.Add(objParammasterM.Lst.Count);
                    foreach (clsParameterMasterD d in objParammasterM.Lst)
                    {
                        PopulateGridViewParameters(i);
                        this.dgvParameter["colParamName", i].Value = d.ParamCode;
                        this.dgvParameter["colMinValue", i].Value = d.MinValue;
                        this.dgvParameter["colMaxValue", i].Value = d.MaxValue;
                        this.dgvParameter["colStdValue", i].Value = d.StdValue;
                        i = i + 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void frmParameterMaster_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateAllParameters();
                PopulateGridViewParameters(0);
                this.mode = "New";
                LockFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnItemList_Click(object sender, EventArgs e)
        {
            try
            {
                frmItemList frmItem = new frmItemList();
                frmItem.ShowDialog(this);
                if (frmItem.vItemCode != "") 
                {
                    txtItemCode.Text = frmItem.vItemCode;
                    txtItemName.Text = frmItem.vItemName;
                    clsParameterMasterM objPMaster = objGRPOController.GetParameterMasterData(this.txtItemCode.Text);
                    if (objPMaster != null)
                    {
                        PopulateFields(objPMaster);
                        this.mode = "Save";
                        LockFields();
                    }
                    else
                    {
                        this.dgvParameter.Rows.Clear();
                        this.txtRemarks.Text = "";
                        this.mode = "New";
                        LockFields();
                        this.txtRemarks.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvParameter_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                PopulateGridViewParameters(e.RowIndex);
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
                    objGRPOController.InsertParamMasterData(PopulateObject());
                    this.mode = "Save";
                    LockFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                this.mode = "New";
                LockFields();
                ClearFields();
                this.btnItemList.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                this.mode = "Edit";
                LockFields();
                this.txtRemarks.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvParameter_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (this.mode == "New" || this.mode == "Edit")
                {
                    if (!dgvParameter.Rows[e.RowIndex].IsNewRow)
                    {
                        this.dgvParameter.Rows.RemoveAt(e.RowIndex);
                    }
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
                if (!string.IsNullOrEmpty(this.txtItemCode.Text))
                {
                    if (MessageBox.Show("Sure you want to delete Record?",this.Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        objGRPOController.DeleteParamMasterData(this.txtItemCode.Text);
                        ClearFields();
                        this.mode = "New";
                        LockFields();
                    }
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
                ClearFields();
                LockFields();
                this.btnItemList.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
