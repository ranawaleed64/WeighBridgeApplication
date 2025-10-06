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
    
    public partial class frmBPList : Form
    {
        string strForm;
        GeneralController obGC = new GeneralController();
        public string vCardCode;
        public string vCardName;


        public frmBPList()
        {
            InitializeComponent();
        }
        public frmBPList(string strform)
        {
            InitializeComponent();
            strForm = strform;
            
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                PopulateBPGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmBPList_Load(object sender, EventArgs e)
        {
            try
            {
                this.cmbSearchBy.Items.Clear();
                this.cmbSearchBy.Items.Add(Resource.CardCode);
                this.cmbSearchBy.Items.Add(Resource.CardName);
                this.colhCardCode.HeaderText = Resource.CardCode;
                this.colhCardName.HeaderText = Resource.CardName;
                this.btnSearch.Text = Resource.Search;
                this.btnRefresh.Text = Resource.ShowAll;
                this.lblSearchBy.Text = Resource.SearchBy;
                this.cmbSearchBy.SelectedIndex = 0;
                PopulateBPGrid();
                this.txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void PopulateBPGrid()
        {
            try
            {
                string SearchBy = "";
                if (this.cmbSearchBy.Text == Resource.CardCode)
                    SearchBy = "CARDCODE";
                else if (this.cmbSearchBy.Text == Resource.CardName)
                    SearchBy = "CARDNAME";
                DataTable dt = obGC.GetBPData(strForm,this.txtSearch.Text, SearchBy);
                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvBP.Rows.Clear();
                    dgvBP.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
                    foreach (DataRow dr in dt.Rows)
                    {
                        int rowIndex = dgvBP.Rows.Add();
                        var row = dgvBP.Rows[rowIndex];
                        row.Cells["colhSrNO"].Value = (rowIndex + 1);
                        row.Cells["colhCardCode"].Value = dr["CARDCODE"];
                        row.Cells["colhCardName"].Value = dr["CARDNAME"];
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void dgvBP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    
                    vCardCode = Convert.ToString(this.dgvBP.Rows[e.RowIndex].Cells["colhCardCode"].Value);
                    vCardName = Convert.ToString(this.dgvBP.Rows[e.RowIndex].Cells["colhCardName"].Value);
                    
                    this.Hide();
                    this.Owner.Activate();
                }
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
                this.cmbSearchBy.SelectedIndex = 0;
                PopulateBPGrid();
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
