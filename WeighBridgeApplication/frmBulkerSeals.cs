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
    public partial class frmBulkerSeals : Form
    {
        public List<string> vlstBulkerSerials = new List<string>();
        private InventoryController objInvController;
        public frmBulkerSeals()
        {
            InitializeComponent();
            objInvController = new InventoryController();
        }

        private void frmItemList_Load(object sender, EventArgs e)
        {
            try
            {
                this.dgvBulkerSeals.Rows.Clear();
                foreach (string s in vlstBulkerSerials)
                {
                    this.dgvBulkerSeals.Rows.Add(1);
                    this.dgvBulkerSeals.Rows[this.dgvBulkerSeals.Rows.Count - 1].Cells["colSRNO"].Value = this.dgvBulkerSeals.Rows.Count;
                    this.dgvBulkerSeals.Rows[this.dgvBulkerSeals.Rows.Count - 1].Cells["colBulkerSeal"].Value = s;
                }       
                this.txtBulkerSeal.Focus();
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
                    if (!dgvBulkerSeals.Rows[e.RowIndex].IsNewRow)
                    {
                        this.dgvBulkerSeals.Rows.RemoveAt(e.RowIndex);
                        for (int i = 0; i < this.dgvBulkerSeals.Rows.Count; i++)
                        {
                            this.dgvBulkerSeals.Rows[i].Cells["colSRNO"].Value = (i + 1);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtBulkerSeal_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == Convert.ToChar(13))
                {
                    if (!string.IsNullOrEmpty(this.txtBulkerSeal.Text.Trim()))
                    {
                        this.dgvBulkerSeals.Rows.Add(1);
                        this.dgvBulkerSeals.Rows[this.dgvBulkerSeals.Rows.Count - 1].Cells["colSRNO"].Value = this.dgvBulkerSeals.Rows.Count;
                        this.dgvBulkerSeals.Rows[this.dgvBulkerSeals.Rows.Count-1].Cells["colBulkerSeal"].Value = this.txtBulkerSeal.Text;
                        this.txtBulkerSeal.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                vlstBulkerSerials.Clear();
                for (int i = 0; i < this.dgvBulkerSeals.Rows.Count; i++)
                {
                    vlstBulkerSerials.Add(Convert.ToString(this.dgvBulkerSeals.Rows[i].Cells["colBulkerSeal"].Value));
                }
                this.Close();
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
                this.Close();
            }            
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
}
    }
}
