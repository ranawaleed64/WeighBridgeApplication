using CrystalDecisions.Windows.Forms;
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
    public partial class frmItemList : Form
    {
        public List<ItemInfo> SelectedItems { get; private set; } = new List<ItemInfo>();

        public string vItemCode;
        public string vItemName;
        public string vManBatch;
        public string vUOM;
        public string vFrom  = "";
        private InventoryController objInvController;
        public frmItemList(string frmName = "")
        {
            InitializeComponent();
            objInvController = new InventoryController();
            vFrom = frmName;
        }

        private void frmItemList_Load(object sender, EventArgs e)
        {
            try
            {
                this.cmbSearchBy.Items.Clear();
                this.cmbSearchBy.Items.Add(Resource.ItemCode);
                this.cmbSearchBy.Items.Add(Resource.ItemName);                
                this.colSRNO.HeaderText = Resource.SRNo;
                this.colItemCode.HeaderText = Resource.ItemCode;
                this.colItemName.HeaderText = Resource.ItemName;                
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.cmbSearchBy.SelectedIndex = 1;
                if (!string.IsNullOrWhiteSpace(vFrom))
                {
                    PopulateItems("PromotionForm");
                }
                else
                {

                    PopulateItems();
                }
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateItems(string PromotionItems = "")
        {
            try
            {
                string SearchBy = "";
                if (this.cmbSearchBy.Text == Resource.ItemCode)
                    SearchBy = "ITEMCODE";
                else if (this.cmbSearchBy.Text == Resource.ItemName)
                    SearchBy = "ITEMNAME";
                DataTable dt;
                if (!string.IsNullOrEmpty(PromotionItems))
                {
                    dt = objInvController.GetItemsData(this.txtSearch.Text, SearchBy, PromotionItems);
                }
                else
                {
                    dt = objInvController.GetItemsData(this.txtSearch.Text, SearchBy);
                }
                dgvItem.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvItem.Rows.Add();
                        var row = dgvItem.Rows[rowIndex];
                        row.Cells["colSRNO"].Value = (rowIndex + 1);
                        row.Cells["colItemCode"].Value = dr["ITEMCODE"];
                        row.Cells["colItemName"].Value = dr["ITEMNAME"];
                        row.Cells["colManBatch"].Value = dr["MANBATCH"];
                        row.Cells["colUOM"].Value = dr["UOM"];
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
                PopulateItems();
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
                PopulateItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvItem_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    if (!string.IsNullOrWhiteSpace(vFrom))
                    {
                        foreach (DataGridViewRow row in dgvItem.SelectedRows)
                        {
                            string itemCode = Convert.ToString(row.Cells["colItemCode"].Value);
                            string itemName = Convert.ToString(row.Cells["colItemName"].Value);
                            string manBatch = Convert.ToString(row.Cells["colManBatch"].Value);
                            string uom = Convert.ToString(row.Cells["colUOM"].Value);

                            
                            SelectedItems.Add(new ItemInfo
                            {
                                ItemCode = itemCode,
                                ItemName = itemName,
                                ManBatch = manBatch,
                                UOM = uom
                            });
                        }
                    }
                    else
                    {
                        vItemCode = Convert.ToString(this.dgvItem.Rows[e.RowIndex].Cells["colItemCode"].Value);
                        vItemName = Convert.ToString(this.dgvItem.Rows[e.RowIndex].Cells["colItemName"].Value);
                        vManBatch = Convert.ToString(this.dgvItem.Rows[e.RowIndex].Cells["colManBatch"].Value);
                        vUOM = Convert.ToString(this.dgvItem.Rows[e.RowIndex].Cells["colUOM"].Value);
                    }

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

    public class ItemInfo
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string ManBatch { get; set; }
        public string UOM { get; set; }
    }

}
