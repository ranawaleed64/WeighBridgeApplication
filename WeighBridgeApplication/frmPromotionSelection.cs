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

namespace WeighBridgeApplication
{
    public partial class frmPromotionSelection : Form
    {
        public string SelectedItemCode { get; private set; }
        public string ItemName { get; private set; }
        public string Quantity { get; private set; }

        public frmPromotionSelection(List<PromotionItem> items)
        {
            InitializeComponent();

            // Force Qty column as decimal with 3 decimals
            dgvItem.Columns["colQaty"].ValueType = typeof(decimal);
            dgvItem.Columns["colQaty"].DefaultCellStyle.Format = "N3";
            dgvItem.Columns["colQaty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


            // Load into grid
            foreach (var item in items)
            {

                int rowIndex = dgvItem.Rows.Add();
                DataGridViewRow row = dgvItem.Rows[rowIndex];
                row.Cells["colSRNO"].Value = item.SrNo;
                row.Cells["colItemCode"].Value = item.ItemCode;
                row.Cells["colItemName"].Value = item.ItemName;
                row.Cells["colQaty"].Value = item.Qty;


                row.Cells["colSRNO"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                row.Cells["colItemCode"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                row.Cells["colItemName"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;


                dgvItem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvItem.AutoResizeColumns();
            }
        }

        private void dgvItem_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            var selectedRows = new List<DataGridViewRow>();

            foreach (DataGridViewRow r in dgvItem.Rows)
            {
                if (r.IsNewRow) continue;

                bool isChecked = false;
                var cell = r.Cells["colApplicable"] as DataGridViewCheckBoxCell;
                if (cell != null && cell.Value != null)
                    isChecked = Convert.ToBoolean(cell.Value);

                if (isChecked) selectedRows.Add(r);
            }

            if (selectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedRows.Count > 1)
            {
                MessageBox.Show("Please select only one item.", "Multiple Selections", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // exactly one selected
            var row = selectedRows[0];
            SelectedItemCode = Convert.ToString(row.Cells["colItemCode"].Value);
            ItemName = Convert.ToString(row.Cells["colItemName"].Value);
            Quantity = Convert.ToString(row.Cells["colQaty"].Value);

            this.DialogResult = DialogResult.OK; // signal success to caller
            this.Close();
        }
    }
}
