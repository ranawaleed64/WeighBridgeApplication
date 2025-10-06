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
    public partial class frmUserLayoutSetting : Form
    {
        private WBSetupController objWBController;
        DataTable dtUsers, dtForm, dtLayout, dtLayoutSet;
        private int Id_Col;
        public frmUserLayoutSetting()
        {
            InitializeComponent();
            objWBController = new WBSetupController();
            dtForm = objWBController.GetWBAFormsForPrintLayout();
        }
        private void PopulateFormName(int index)
        {
            try
            {                
                if(this.dtForm != null && this.dtForm.Rows.Count > 0)
                {
                    DataGridViewComboBoxCell colFormName = (DataGridViewComboBoxCell)dgvSetting.Rows[index].Cells[0];
                    colFormName.DisplayMember = "Descr";
                    colFormName.ValueMember = "FldValue";
                    colFormName.DataSource = dtForm;
                }
            }
            catch(Exception  ex)
            {
                throw ex;
            }
        }

        private void dgvSetting_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 1)
                    PopulateLayouName(e.RowIndex);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSetting_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == this.dgvSetting.Rows[e.RowIndex].Cells["colItemList"].ColumnIndex)
                {
                    frmItemList frmItemList = new frmItemList();
                    frmItemList.ShowDialog(this);
                    if (!string.IsNullOrEmpty(frmItemList.vItemCode))
                    {
                        this.dgvSetting.Rows[e.RowIndex].Cells["colItemCode"].Value = frmItemList.vItemCode;
                        this.dgvSetting.Rows[e.RowIndex].Cells["colItemName"].Value = frmItemList.vItemName;
                        this.dgvSetting.CurrentCell = this.dgvSetting.Rows[e.RowIndex].Cells["colCardList"];
                    }
                }
                else if (e.ColumnIndex == this.dgvSetting.Rows[e.RowIndex].Cells["colCardList"].ColumnIndex)
                {
                    string Value = Convert.ToString(((DataGridViewComboBoxCell)dgvSetting.Rows[e.RowIndex].Cells[0]).Value);
                    string CardType = "";
                    if (Value == "OPDN")
                        CardType = "S";
                    else
                        CardType = "C";
                    frmBusinessPartner frmItemList = new frmBusinessPartner(CardType);
                    frmItemList.ShowDialog(this);
                    if (!string.IsNullOrEmpty(frmItemList.vCardCode))
                    {
                        this.dgvSetting.Rows[e.RowIndex].Cells["colCardCode"].Value = frmItemList.vCardCode;
                        this.dgvSetting.Rows[e.RowIndex].Cells["colCardName"].Value = frmItemList.vCardName;
                        this.dgvSetting.CurrentCell = this.dgvSetting.Rows[e.RowIndex].Cells["colCardList"];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSetting_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                PopulateFormName(e.RowIndex);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.btnAdd.Enabled = this.cmbUsers.SelectedIndex != 0;
                this.dgvSetting.ReadOnly = this.cmbUsers.SelectedIndex == 0;
                PopulateUserLayoutSetting();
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
                if (Convert.ToString(this.cmbUsers.SelectedValue) == "-1")
                {
                    MessageBox.Show("Please select user", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    List<clsUserLayoutSetting> lst = new List<clsUserLayoutSetting>();
                    clsUserLayoutSetting objULS;
                    foreach (DataGridViewRow d in this.dgvSetting.Rows)
                    {
                        objULS = new clsUserLayoutSetting();
                        if (!string.IsNullOrEmpty(Convert.ToString(d.Cells["colFormName"].Value)) && !string.IsNullOrEmpty(Convert.ToString(d.Cells["colLayoutName"].Value)))
                        {
                            objULS.FormName = Convert.ToString(d.Cells["colFormName"].Value);
                            objULS.LayoutName = Convert.ToString(d.Cells["colLayoutName"].Value);
                            objULS.ItemCode = Convert.ToString(d.Cells["colItemCode"].Value);
                            objULS.CardCode = Convert.ToString(d.Cells["colCardCode"].Value);
                            Int32.TryParse(Convert.ToString(d.Cells["colId_Col"].Value), out this.Id_Col);
                            objULS.Id_Col = this.Id_Col;
                            lst.Add(objULS);
                        }
                    }
                    if (lst.Count > 0)
                    {
                        objWBController.UpdateUserLayoutSetting(UserAuthorization.AddUser,Convert.ToString(this.cmbUsers.SelectedValue), lst);
                        MessageBox.Show("User Default Layouts saved successfully", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        PopulateUserLayoutSetting();
                    }
                    else
                        MessageBox.Show("Please eneter detail", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                this.cmbUsers.SelectedIndex = 0;
                this.dgvSetting.Rows.Clear();
                //this.dgvSetting.Rows.Add(1);
                PopulateFormName(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateLayouName(int index)
        {
            try
            {
                string Value = Convert.ToString(((DataGridViewComboBoxCell)dgvSetting.Rows[index].Cells[0]).Value);
                if (!string.IsNullOrEmpty(Value))
                {
                    dtLayout = objWBController.GetWBALayoutForPrintLayout(Value);  
                    if (this.dtLayout != null && this.dtLayout.Rows.Count > 0)
                    {
                        DataGridViewComboBoxCell colLayoutName = (DataGridViewComboBoxCell)dgvSetting.Rows[index].Cells[1];
                        colLayoutName.DisplayMember = "Name";
                        colLayoutName.ValueMember = "Name";
                        colLayoutName.DataSource = dtLayout;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PopulateUserLayoutSetting()
        {
            try
            {
                dtLayoutSet = objWBController.GetWBAUserLayoutSetting(Convert.ToString(this.cmbUsers.SelectedValue));
                if (this.dtLayoutSet != null && this.dtLayoutSet.Rows.Count > 0)
                {
                    this.dgvSetting.Rows.Clear();
                    this.dgvSetting.Rows.Add(dtLayoutSet.Rows.Count);
                    int i = 0;
                    foreach (DataRow dr in this.dtLayoutSet.Rows)
                    {
                        PopulateFormName(i);
                        this.dgvSetting[0, i].Value = dr["FORMNAME"];
                        PopulateLayouName(i);
                        this.dgvSetting[1, i].Value = dr["LAYOUTNAME"];
                        this.dgvSetting[2, i].Value = dr["ITEMCODE"];
                        this.dgvSetting[3, i].Value = dr["ITEMNAME"];
                        this.dgvSetting[5, i].Value = dr["CARDCODE"];
                        this.dgvSetting[6, i].Value = dr["CARDNAME"];
                        this.dgvSetting[8, i].Value = dr["IID_COL"];
                        i = i + 1;
                    }
                }
                else
                    this.dgvSetting.Rows.Clear();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void frmUserLayoutSetting_Load(object sender, EventArgs e)
        {
            try
            {
                dtUsers = objWBController.GetWBAAllUserList();
                if (dtUsers != null && dtUsers.Rows.Count > 0)
                {
                    DataRow d = dtUsers.NewRow();
                    d["USER_CODE"] = "-1";
                    d["U_NAME"] = "Select User";
                    dtUsers.Rows.InsertAt(d, 0);
                    this.cmbUsers.DataSource = dtUsers;
                    this.cmbUsers.DisplayMember = "U_NAME";
                    this.cmbUsers.ValueMember = "USER_CODE";
                    this.cmbUsers.SelectedIndex = 0;
                    if (this.dgvSetting.Rows.Count == 0)
                        this.dgvSetting.Rows.Add();
                    PopulateFormName(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(),this.Text,MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}
