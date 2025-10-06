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
    public partial class frmUserRights : Form
    {
        private WBSetupController objWBController;
        DataTable dtUsers,dtRights,dtForm,dtReport;

        private void cmbUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateRights();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if(Convert.ToString(this.cmbUsers.SelectedValue) == "-1")
                {
                    MessageBox.Show("Please select user",this.Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
                else
                {
                    List<clsRights> lst = new List<clsRights>();
                    clsRights objRights;
                    foreach(DataGridViewRow d in this.dgvRights.Rows)
                    {
                        objRights = new clsRights();
                        objRights.FormName = Convert.ToString(d.Cells["colFormName"].Value);
                        objRights.AuthType = Convert.ToString(d.Cells["colAuthType"].Value);
                        lst.Add(objRights);
                    }
                    objWBController.UpdateUserRight(Convert.ToString(this.cmbUsers.SelectedValue), lst);
                    MessageBox.Show("Rights updated successfully");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void btnFullAuthorization_Click(object sender, EventArgs e)
        {
            try
            {
                if(Convert.ToString(cmbUsers.SelectedValue) != "-1" && this.dgvRights.Rows.Count > 0)
                {
                    foreach (DataGridViewRow d in this.dgvRights.Rows)
                    {
                        d.Cells["colAuthType"].Value = "FA";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void btnNoAuthorization_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToString(cmbUsers.SelectedValue) != "-1" && this.dgvRights.Rows.Count > 0)
                {
                    foreach (DataGridViewRow d in this.dgvRights.Rows)
                    {
                        d.Cells["colAuthType"].Value = "NA";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void cmbModuleName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateRights();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateRights();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtFormName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateRights();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public frmUserRights()
        {
            InitializeComponent();
            objWBController = new WBSetupController();
            dtForm = new DataTable();
            dtForm.Columns.Add("Value",typeof(string));
            dtForm.Columns.Add("TEXT", typeof(string));
            dtReport = new DataTable();
            dtReport.Columns.Add("Value", typeof(string));
            dtReport.Columns.Add("TEXT", typeof(string));
            dtForm.Rows.Add("NA", "No Authorization");
            dtForm.Rows.Add("FA", "Full Authorization");
            dtForm.Rows.Add("RO", "Read Only");

            dtReport.Rows.Add("NA", "No Authorization");
            dtReport.Rows.Add("FA", "Full Authorization");
        }
        private void PopulateRights()
        {
            try
            {
                string modulename = Convert.ToString(this.cmbModuleName.Text) == "All" ? "" : Convert.ToString(this.cmbModuleName.Text);
                string category = Convert.ToString(this.cmbCategory.Text) == "All" ? "" : Convert.ToString(this.cmbCategory.Text);
                dtRights = objWBController.GetWBARights(Convert.ToString(this.cmbUsers.SelectedValue),modulename,category,txtFormName.Text.Trim().ToUpper());
                if (this.dtRights != null && this.dtRights.Rows.Count > 0)
                {
                    this.dgvRights.Rows.Clear();
                    this.dgvRights.Rows.Add(dtRights.Rows.Count);
                    int i = 0;
                    foreach (DataRow dr in this.dtRights.Rows)
                    {
                        this.dgvRights[0, i].Value = dr["MODULENAME"];
                        this.dgvRights[1, i].Value = dr["CATEGORY"];
                        this.dgvRights[2, i].Value = dr["FORMNAME"];
                        DataGridViewComboBoxCell cmbRight = (DataGridViewComboBoxCell)dgvRights.Rows[i].Cells[3];
                        //cmbRight.Items.Clear();
                        if (cmbRight.Items.Count == 0)
                        {
                            cmbRight.DisplayMember = "TEXT";
                            cmbRight.ValueMember = "Value";
                            if (Convert.ToString(dr["CATEGORY"]) == "Form")
                                cmbRight.DataSource = dtForm;
                            else
                                cmbRight.DataSource = dtReport;
                        }
                        cmbRight.Value = Convert.ToString(dr["AUTHTYPE"]);
                        i = i + 1;
                    }
                }
                else
                    this.dgvRights.Rows.Clear();
                this.btnAdd.Enabled = (this.dtRights != null && this.dtRights.Rows.Count > 0) && this.cmbUsers.SelectedIndex > 0;
                this.btnFullAuthorization.Enabled = (this.dtRights != null && this.dtRights.Rows.Count > 0) && this.cmbUsers.SelectedIndex > 0;
                this.btnNoAuthorization.Enabled = (this.dtRights != null && this.dtRights.Rows.Count > 0) && this.cmbUsers.SelectedIndex > 0;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private void frmUserRights_Load(object sender, EventArgs e)
        {
            try
            {
                this.cmbModuleName.SelectedIndex = 0;
                this.cmbCategory.SelectedIndex = 0;
                dtUsers = objWBController.GetWBAUserList();
                if(dtUsers != null && dtUsers.Rows.Count > 0)
                {
                    DataRow d = dtUsers.NewRow();
                    d["USER_CODE"] = "-1";
                    d["U_NAME"] = "Select User";
                    dtUsers.Rows.InsertAt(d,0);
                    this.cmbUsers.DataSource = dtUsers;
                    this.cmbUsers.DisplayMember = "U_NAME";
                    this.cmbUsers.ValueMember = "USER_CODE";
                    this.cmbUsers.SelectedIndex = 0;
                    PopulateRights();
                }
                
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
