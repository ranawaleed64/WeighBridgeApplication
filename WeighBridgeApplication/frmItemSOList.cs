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
    public partial class frmItemSOList : Form
    {
        public List<ItemSelection> SelectedItems { get; set; } = new List<ItemSelection>();

        public string vItemCode;
        public string vItemName;
        public string vItemGroup;
        public string vSOBalQty;
        private string vCardCode;
        public string vLoadQty;

        private DeliveryController objDelController;
        public frmItemSOList()
        {
            InitializeComponent();
            objDelController = new DeliveryController();
        }

        public frmItemSOList(string CardCode)
        {
            InitializeComponent();
            this.vCardCode = CardCode;
            objDelController = new DeliveryController();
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
                PopulateSOItems();
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void PopulateSOItems()
        {
            try
            {
                string SearchBy = "";
                if (this.cmbSearchBy.Text == Resource.ItemCode)
                    SearchBy = "ITEMCODE";
                else if (this.cmbSearchBy.Text == Resource.ItemName)
                    SearchBy = "ITEMNAME";               
                DataTable dt = objDelController.GetSOItemsData(this.txtSearch.Text,SearchBy,this.vCardCode);
                dgvItem.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {
                    int i = 0;
                    dgvItem.Rows.Add(dt.Rows.Count);
                    foreach (DataRow dr in dt.Rows)
                    {
                        this.dgvItem.Rows[i].Cells["colSRNO"].Value = (i + 1);
                        this.dgvItem.Rows[i].Cells["colItemCode"].Value = dr["ITEMCODE"];
                        this.dgvItem.Rows[i].Cells["colItemName"].Value = dr["ITEMNAME"];
                        this.dgvItem.Rows[i].Cells["colItemGroup"].Value = dr["ITEMGROUP"];
                        this.dgvItem.Rows[i].Cells["colOrderQty"].Value = Convert.ToDecimal(dr["ORDERQTY"]).ToString("#,##0.00##");
                        this.dgvItem.Rows[i].Cells["colBalQty"].Value = Convert.ToDecimal(dr["BALQTY"]).ToString("#,##0.00##");
                        i++;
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
                PopulateSOItems();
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
                PopulateSOItems();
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

                    var cellValue = this.dgvItem.Rows[e.RowIndex].Cells["colItemQty"].Value;


                    if (cellValue == null || string.IsNullOrWhiteSpace(cellValue.ToString()))
                    {
                        MessageBox.Show("Please set Load Quantity before proceeding.",
                                        "Missing Quantity",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                        return;
                    }


                    vItemCode = Convert.ToString(this.dgvItem.Rows[e.RowIndex].Cells["colItemCode"].Value);
                    vItemName = Convert.ToString(this.dgvItem.Rows[e.RowIndex].Cells["colItemName"].Value);
                    vItemGroup = Convert.ToString(this.dgvItem.Rows[e.RowIndex].Cells["colItemGroup"].Value);
                    vSOBalQty = Convert.ToString(this.dgvItem.Rows[e.RowIndex].Cells["colBalQty"].Value);
                    vLoadQty = Convert.ToString(this.dgvItem.Rows[e.RowIndex].Cells["colItemQty"].Value);
                    this.Hide();
                    this.Owner.Activate();
                }

                //if (dgvItem.SelectedRows.Count == 0) return;

                //foreach (DataGridViewRow row in dgvItem.SelectedRows)
                //{
                //    var cellValue = row.Cells["colItemQty"].Value;

                //    if (cellValue == null || string.IsNullOrWhiteSpace(cellValue.ToString()))
                //    {
                //        MessageBox.Show("Please set Load Quantity before proceeding.",
                //                        "Missing Quantity",
                //                        MessageBoxButtons.OK,
                //                        MessageBoxIcon.Warning);
                //        return; // stop if any row has no qty
                //    }

                //    string itemCode = Convert.ToString(row.Cells["colItemCode"].Value);
                //    string itemName = Convert.ToString(row.Cells["colItemName"].Value);
                //    string itemGroup = Convert.ToString(row.Cells["colItemGroup"].Value);
                //    string soBalQty = Convert.ToString(row.Cells["colBalQty"].Value);
                //    string loadQty = Convert.ToString(row.Cells["colItemQty"].Value);


                //    SelectedItems.Add(new ItemSelection
                //    {
                //        ItemCode = itemCode,
                //        ItemName = itemName,
                //        ItemGroup = itemGroup,
                //        SOBalQty = Convert.ToDouble(soBalQty),
                //        LoadQty = loadQty
                //    });
                //}

                //this.Hide();
                //this.Owner.Activate();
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
