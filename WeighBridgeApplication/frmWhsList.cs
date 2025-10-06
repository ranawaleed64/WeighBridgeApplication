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
    public partial class frmWhsList : Form
    {
        public string vWhsCode;
        public string vWhsName;
        private string BPLId;
        private InventoryController objInvController;
        public frmWhsList()
        {
            InitializeComponent();
            objInvController = new InventoryController();
        }
        public frmWhsList(string bplid)
        {
            InitializeComponent();
            objInvController = new InventoryController();
            this.BPLId = bplid;
        }

        private void frmWhsList_Load(object sender, EventArgs e)
        {
            try
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(UserAuthorization.CultureName);                
                this.cmbSearchBy.Items.Clear();
                this.cmbSearchBy.Items.Add(Resource.WhsCode);
                this.cmbSearchBy.Items.Add(Resource.WhsName);                
                this.colSRNO.HeaderText = Resource.SRNo;
                this.colWhsCode.HeaderText = Resource.WhsCode;
                this.colWhsName.HeaderText = Resource.WhsName;                
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.cmbSearchBy.SelectedIndex = 1;
                PopulateWarehouse();
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateWarehouse()
        {
            try
            {
                string SearchBy = "";
                if (this.cmbSearchBy.Text == Resource.WhsCode)
                    SearchBy = "WHSCODE";
                else if (this.cmbSearchBy.Text == Resource.WhsName)
                    SearchBy = "WHSNAME";               
                DataTable dt = objInvController.GetWarehousesData(this.txtSearch.Text,SearchBy,this.BPLId);
                dgvWhs.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvWhs.Rows.Add();
                        var row = dgvWhs.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colWhsCode"].Value = dr["WHSCODE"];
                        row.Cells["colWhsName"].Value = dr["WHSNAME"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                PopulateWarehouse();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                this.txtSearch.Text = "";
                PopulateWarehouse();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvWhs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    vWhsCode = Convert.ToString(this.dgvWhs.Rows[e.RowIndex].Cells["colWhsCode"].Value);
                    vWhsName = Convert.ToString(this.dgvWhs.Rows[e.RowIndex].Cells["colWhsName"].Value);
                    this.Hide();
                    this.Owner.Activate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.cmbSearchBy.Focus();
            }
        }

        private void cmbSearchBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.btnSearch.Focus();
            }
        }
    }
}
