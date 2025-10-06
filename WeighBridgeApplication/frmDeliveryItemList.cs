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
    public partial class frmDeliveryItemList : Form
    {
        public List<ItemSelection> SelectedItems { get; set; } = new List<ItemSelection>();

        public string vItemCode;
        public string vItemName;
        public string vItemGroup;
        public string vSOBalQty;
        private string vCardCode;
        public string vLoadQty;

        private DeliveryController objDelController;
        public frmDeliveryItemList()
        {
            InitializeComponent();
            objDelController = new DeliveryController();
        }
        public frmDeliveryItemList(string CardCode)
        {
            InitializeComponent();
            this.vCardCode = CardCode;
            objDelController = new DeliveryController();
        }

        private void frmDeliveryItemList_Load(object sender, EventArgs e)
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
                DataTable dt = objDelController.GetSOItemsData(this.txtSearch.Text, SearchBy, this.vCardCode);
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
                dgvItem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvItem.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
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

        private void btnRefresh_Click_1(object sender, EventArgs e)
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

        private void dgvItem_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try 
            {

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

        private void txtSearch_KeyPress_1(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == Convert.ToChar(13))
            {
                this.cmbSearchBy.Focus();
            }
        }

        private void cmbSearchBy_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                this.btnSearch.Focus();
            }
        }

        private void dgvItem_KeyDown(object sender, KeyEventArgs e)
        {
            //try 
            //{

            //    var dgv = (DataGridView)sender;
            //    if (dgv.CurrentCell == null) return;

            //    if (e.Control && e.KeyCode == Keys.Space)
            //    {
            //        var row = dgv.CurrentRow;
            //        if (row != null) row.Selected = !row.Selected;
            //        e.Handled = true;
            //        return;
            //    }

            //    if (e.Control && (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down))
            //    {
            //        int rowIndex = dgv.CurrentCell.RowIndex;
            //        int colIndex = dgv.CurrentCell.ColumnIndex;

            //        int next = rowIndex + (e.KeyCode == Keys.Down ? 1 : -1);
            //        if (next >= 0 && next < dgv.Rows.Count)                   
            //        {
            //            dgv.CurrentCell = dgv.Rows[next].Cells[colIndex];
            //        }
            //        e.Handled = true;
            //    }
            //}
            //catch(Exception ex)
            //{

            //}
        }

        private void dgvItem_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            // Only validate Load Qty column
            if (dgvItem.Columns[e.ColumnIndex].Name == "colItemQty" && e.FormattedValue != null)
            {
                string input = e.FormattedValue.ToString();
                if (!decimal.TryParse(input, out decimal loadQty))
                {
                    MessageBox.Show("Please enter a valid number for Load Qty.", "Invalid Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true; // block leaving cell
                    return;
                }

                // Get Balance Qty from the same row
                decimal balanceQty = 0m;
                var cellValue = dgvItem.Rows[e.RowIndex].Cells["colBalQty"].Value;
                if (cellValue != null) decimal.TryParse(cellValue.ToString(), out balanceQty);

                if (loadQty > balanceQty)
                {
                    MessageBox.Show("Load Qty cannot be greater than Balance Qty (" + balanceQty + ").",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true; // block leaving cell
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // clear previous selections if needed
            SelectedItems.Clear();

            bool anyChecked = false;

            foreach (DataGridViewRow row in dgvItem.Rows)
            {
                if (row.IsNewRow) continue;

                var chkCell = row.Cells["colcheck"] as DataGridViewCheckBoxCell;
                bool isChecked = chkCell != null && chkCell.Value != null && Convert.ToBoolean(chkCell.Value);

                if (isChecked)
                {
                    anyChecked = true;

                    var cellValue = row.Cells["colItemQty"].Value;
                    if (cellValue == null || string.IsNullOrWhiteSpace(cellValue.ToString()))
                    {
                        MessageBox.Show("Please set Load Quantity before proceeding.",
                                        "Missing Quantity",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                        return; // stop if any checked row has no qty
                    }

                    string itemCode = Convert.ToString(row.Cells["colItemCode"].Value);
                    string itemName = Convert.ToString(row.Cells["colItemName"].Value);
                    string itemGroup = Convert.ToString(row.Cells["colItemGroup"].Value);
                    string soBalQty = Convert.ToString(row.Cells["colBalQty"].Value);
                    string loadQty = Convert.ToString(row.Cells["colItemQty"].Value);

                    SelectedItems.Add(new ItemSelection
                    {
                        ItemCode = itemCode,
                        ItemName = itemName,
                        ItemGroup = itemGroup,
                        SOBalQty = Convert.ToDouble(soBalQty),
                        LoadQty = loadQty
                    });
                }
            }

            if (!anyChecked)
            {
                MessageBox.Show("Please select at least one item by checking the box.",
                                "No Selection",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            this.Hide();
            this.Owner?.Activate();
        }
    }
}
