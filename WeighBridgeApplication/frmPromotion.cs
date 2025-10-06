using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WBA.BEntities;
using WBA.Controller;

namespace WeighBridgeApplication
{
    public partial class frmPromotion : Form
    {
        private DeliveryController objPromotionCont;
        private bool _selectAll = false;

        public frmPromotion()
        {
            objPromotionCont = new DeliveryController();
            InitializeComponent();
        }

        public void populateGrid()
        {
            try

            {

                DataTable dtH = objPromotionCont.GetHeader();


                if (dtH.Rows.Count > 0)                             
                {
                   

                    dataGridView4.Rows.Clear();
                    if (dtH != null && dtH.Rows.Count > 0)
                    {
                        int i = 0;
                        dataGridView4.Rows.Add(dtH.Rows.Count);
                        foreach (DataRow dr in dtH.Rows)
                        {
                            var row = this.dataGridView4.Rows[i];
                            
                            row.Cells["Column14"].Value = dr["HeaderId"];
                            row.Cells["Column10"].Value = dr["DocNo"];
                           
                            if (dr["IsActive"].ToString() == "True")
                            {
                                row.Cells["Column11"].Value = "Yes";
                            }
                            else
                            {
                                row.Cells["Column11"].Value = "No";
                            }
                            row.Cells["Column12"].Value = Convert.ToDateTime(dr["FromDate"]).ToString("yyyy-MM-dd");
                            row.Cells["Column13"].Value = Convert.ToDateTime(dr["ToDate"]).ToString("yyyy-MM-dd");

                            // Assign color based on row index
                            if (i % 2 == 0)
                                row.DefaultCellStyle.BackColor = Color.LightBlue;
                            else
                                row.DefaultCellStyle.BackColor = Color.LightGreen;

                            i++;
                        }

                    }
                }

                }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    
        private bool ValidateData()
        {
            try
            {
                string strMessage = "";
                int Counter = 1;
                bool vFlag = false;

                if (dateTimePicker1.Value.Date >= dateTimePicker2.Value.Date)
                {
                    MessageBox.Show(
                        "From Date must be less than To Date.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    dateTimePicker1.Focus();
                    return false;
                }

                if(dataGridView1.Rows.Count <= 1 && dataGridView2.Rows.Count <= 1 )
                {
                    MessageBox.Show("Please Load data into Grid for process.", "Selection Required.");
                    return false;
                }

                // Collect Items from dataGridView2 (Column6=ItemCode, Column7=checkbox)
                var items = new List<string>();
                foreach (DataGridViewRow r in dataGridView2.Rows)
                {
                    if (r.IsNewRow) continue;
                    bool applicable = Convert.ToBoolean(r.Cells["Column7"].Value ?? false);
                    if (!applicable) continue;

                    var code = Convert.ToString(r.Cells["Column6"].Value)?.Trim();
                    if (!string.IsNullOrEmpty(code)) items.Add(code);
                }

                // Collect Regions from dataGridView1 (Column3=RName, Column4=checkbox)
                var regions = new List<string>();
                foreach (DataGridViewRow r in dataGridView1.Rows)
                {
                    if (r.IsNewRow) continue;
                    bool applicable = Convert.ToBoolean(r.Cells["Column4"].Value ?? false);
                    if (!applicable) continue;

                    var rname = Convert.ToString(r.Cells["Column3"].Value)?.Trim();
                    if (!string.IsNullOrEmpty(rname)) regions.Add(rname);
                }

                // Collect Business Partners from dataGridView3 (dataGridViewTextBoxColumn2=CardCode, dataGridViewCheckBoxColumn1=checkbox)
                var cardCodes = new List<string>();
                foreach (DataGridViewRow r in dataGridView3.Rows)
                {
                    if (r.IsNewRow) continue;
                    bool applicable = Convert.ToBoolean(r.Cells["dataGridViewCheckBoxColumn1"].Value ?? false);
                    if (!applicable) continue;

                    var cc = Convert.ToString(r.Cells["dataGridViewTextBoxColumn2"].Value)?.Trim();
                    if (!string.IsNullOrEmpty(cc)) cardCodes.Add(cc);
                }

                // Convert lists to SQL IN() style strings
                string itemsSql = string.Join(",", items.Distinct().Select(x => $"'{x}'"));
                string regionsSql = string.Join(",", regions.Distinct().Select(x => $"N'{x}'")); // N'..' for unicode
                string cardsSql = string.Join(",", cardCodes.Distinct().Select(x => $"'{x}'"));

                int excludeHeaderId = 1; // or whatever you set

                // Build the SQL query string
                string query = @"";
                 itemsSql = string.Join(",", items.Select(x => $"'{x}'"));
                 regionsSql = string.Join(",", regions.Select(x => $"N'{x}'"));
                 cardsSql = string.Join(",", cardCodes.Select(x => $"'{x}'"));
                if(checkBox1.Checked == true)
                {
                    foreach (var d in items)
                    {

                        query = $@"Select * From
                (Select *,Row_Number() Over (Partition by ""RName"",ItemCode,CardCode Order By ItemCode) LN From

                (Select x.RName,x.ItemCode,x.HeaderId,CardCode,Count(*) as ""Count""
                ,Row_Number() Over (Partition By HeaderId,CardCode  Order By ""RName"") RN
                From 

	                (
	                SELECT Distinct
                        H.""HeaderId"",
                        T2.""ItemCode"",
                       T2.RangeItm,t1.RName
	                   ,Row_Number() Over (Partition By H.HeaderId,T1.""RName"",T2.""ItemCode"",T3.""CardCode"" Order By T1.""RName"") RN
	                   ,T3.CardCode
                    FROM WB_Header H
                    INNER JOIN WB_Region T1 ON H.""HeaderId"" = T1.""HeaderId""
                    INNER JOIN WB_Items  T2 ON H.""HeaderId"" = T2.""HeaderId"" 
	                INNER JOIN WB_BusinessPartner  T3 on H.""HeaderId"" = T3.""HeaderId"" and T3.IsImportant=1 And H.IsActive = 1
                    WHERE T1.""IsPromo"" = 1 AND t2.ItemCode = '{d}'
  and 	  H.ToDate Between '{this.dateTimePicker1.Value.Date.ToString("yyyy-MM-dd")}' And '{this.dateTimePicker2.Value.Date.ToString("yyyy-MM-dd")}'
	                )x
	

                Where x.""RN""=1 and RName In  ({regionsSql})
	                and x.""CardCode"" IN ({cardsSql})
	                Group By x.RName,x.ItemCode,x.HeaderId,CardCode
	                ) x 
	                --Order By x.HeaderId 
	                ) W 

	                --Where W.LN > 1
	";
                        DataTable dd = objPromotionCont.GetPromotion(query);
                        if (dd.Rows.Count > 0)
                        {

                            DataRow rg = dd.Rows[0];

                            //if (rg.Table.Columns.Contains("HeaderId"))


                            strMessage = "This item Selection Already Exists in criteria. " + Convert.ToString(rg["HeaderId"]);
                            //Counter++;
                            break;
                        }


                    }

                }

                foreach (DataGridViewRow dgvr in this.dataGridView2.Rows)
                {
                    decimal AllowQty = 0;
                  string itemCode =   Convert.ToString(dgvr.Cells["Column6"].Value);
                    decimal.TryParse(Convert.ToString(dgvr.Cells["dataGridViewTextBoxColumn6"].Value), out AllowQty);
                    bool isApplicable = false;
                    if (dgvr.Cells["Column7"].Value != null && dgvr.Cells["Column7"].Value != DBNull.Value)
                    {
                        isApplicable = Convert.ToBoolean(dgvr.Cells["Column7"].Value);
                    }

                    if (!string.IsNullOrEmpty(itemCode) && AllowQty <=0 && isApplicable)
                    {
                        strMessage = "Allow Quantity is not define in Items Grid. "+ Counter;
                        Counter++;
                        break;
                    }
                }
                if (strMessage != string.Empty)
                {
                    MessageBox.Show(strMessage, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    vFlag = false;
                }
                else
                    vFlag = true;
                return vFlag;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private void frmPromotion_Load(object sender, EventArgs e)
        {
            try
            {

                //this.tabControl1.Dock = DockStyle.Fill;
                //this.dataGridView4.Dock = DockStyle.Fill;

                dataGridView2.Columns["dataGridViewTextBoxColumn4"].ValueType = typeof(decimal); // Min Qty
                dataGridView2.Columns["Column15"].ValueType = typeof(decimal);                   // Range
                dataGridView2.Columns["dataGridViewTextBoxColumn6"].ValueType = typeof(decimal);

                dataGridView2.Columns["dataGridViewTextBoxColumn4"].DefaultCellStyle.Format = "N2";
                dataGridView2.Columns["Column15"].DefaultCellStyle.Format = "N2";
                dataGridView2.Columns["dataGridViewTextBoxColumn6"].DefaultCellStyle.Format = "N2";


                populateGrid();
                dataGridView4.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                 //                this.WindowState = FormWindowState.Maximized;


                

                //this.MaximizeBox = false;

                

                //this.FormBorderStyle = FormBorderStyle.FixedDialog; 


                //this.WindowState = FormWindowState.Maximized; 

                return;
            

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == this.dataGridView2.Rows[e.RowIndex].Cells["Column16"].ColumnIndex)
                {

                    frmItemList frmBPList = new frmItemList("Promotion");
                    frmBPList.ShowDialog(this);

                    if (!string.IsNullOrEmpty(frmBPList.vItemCode))
                    {
                        this.dataGridView2.Rows[e.RowIndex].Cells["Column5"].Value = (e.RowIndex + 1);
                        this.dataGridView2.Rows[e.RowIndex].Cells["Column6"].Value = frmBPList.vItemCode;
                        this.dataGridView2.Rows[e.RowIndex].Cells["Column8"].Value = frmBPList.vItemName;
                        if (e.RowIndex == this.dataGridView2.Rows.Count - 1)
                            this.dataGridView2.Rows.Add(1);
                        //this.dgvItemDetail.CurrentCell = this.dgvItemDetail.Rows[e.RowIndex].Cells["colGetWeight"];
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                var gv = (DataGridView)sender;
                var chkCol = gv.Columns["Column4"] as DataGridViewCheckBoxColumn;
                if (chkCol == null || e.ColumnIndex != chkCol.Index) return;

                _selectAll = !_selectAll; 

                gv.SuspendLayout();
                foreach (DataGridViewRow r in gv.Rows)
                {
                    if (!r.IsNewRow)
                        r.Cells[chkCol.Index].Value = _selectAll;
                }
                gv.ResumeLayout();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView2_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                var gv = (DataGridView)sender;
                var chkCol = gv.Columns["Column7"] as DataGridViewCheckBoxColumn;
                if (chkCol == null || e.ColumnIndex != chkCol.Index) return;

                _selectAll = !_selectAll;

                gv.SuspendLayout();
                foreach (DataGridViewRow r in gv.Rows)
                {
                    if (!r.IsNewRow)
                        r.Cells[chkCol.Index].Value = _selectAll;
                }
                gv.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
       


        private static bool ToBool(object v)
        {
            if (v == null || v == DBNull.Value) return false;

            // Already a bool?
            var vb = v as bool?;           // works in C# 6
            if (vb.HasValue) return vb.Value;

            // String cases
            var s = v.ToString().Trim();
            if (s.Length == 0) return false;
            bool parsed;
            if (bool.TryParse(s, out parsed)) return parsed;
            if (s == "1" || s.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("y", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("true", StringComparison.OrdinalIgnoreCase)) return true;
            if (s == "0" || s.Equals("no", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("n", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;

            // Numeric fallback
            int i;
            if (int.TryParse(s, out i)) return i != 0;

            // Last resort
            try { return Convert.ToBoolean(v); } 
            catch(Exception ex)
            { return false; }
        }

        private static string CellString(DataGridViewRow row, string colName)
        {
            if (!row.DataGridView.Columns.Contains(colName)) return null;
            var cell = row.Cells[colName];
            var v = (cell != null) ? (cell.Value) : null;
            return (v == null || v == DBNull.Value) ? null : v.ToString().Trim();
        }

        private static bool CellBool(DataGridViewRow row, string colName)
        {
            try 
            {

                if (!row.DataGridView.Columns.Contains(colName)) return false;
                var cell = row.Cells[colName];
                object raw = (cell != null) ? (cell.EditedFormattedValue ?? cell.Value) : null;
                return ToBool(raw);
            }
            catch (Exception ex) 
            {
                return false;
            }
        }
        private int GenerateDocNo()
        {
           
            return new Random().Next(1000, 9999); 

            
        }

        private static clsPromotionHeaderInfo BuildModelFromForm(
    int docNo, DateTime fromDate, DateTime toDate,string ProType, 
    DataGridView dgvRegions, DataGridView dgvItems, DataGridView dgvCustomers)
        {
            var m = new clsPromotionHeaderInfo
            {
                DocNo = docNo,
                FromDate = fromDate,
                ToDate = toDate,
                PromotionType = ProType,
                Remarks = "",
                AddUser = ""
            };

            // Commit any in-place edits so EditedFormattedValue is accurate
            dgvRegions.EndEdit();
            dgvItems.EndEdit();
            dgvCustomers.EndEdit();

            // Regions
            foreach (DataGridViewRow r in dgvRegions.Rows)
            {
                if (r.IsNewRow) continue;
                var id = CellString(r, "Column2");
                var name = CellString(r, "Column3");
                // Read AllowQty from the textbox column and parse to decimal
                decimal allowQty = 0m;
                object raw = r.Cells["Column9"].Value; // <-- ensure this is the correct Column Name
                if (raw != null && raw != DBNull.Value)
                {
                    // TryParse avoids exceptions; use InvariantCulture to handle dot decimals consistently
                    decimal.TryParse(Convert.ToString(raw), NumberStyles.Any, CultureInfo.InvariantCulture, out allowQty);
                }
                var app = CellBool(r, "Column4");
                if (!string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(name))
                    m.LstRegions.Add(new clsRegionInfo { RId = id, RName = name,AllowQty = allowQty, IsPromo = app });
            }

            // Items
            bool hasTaxCol = dgvItems.Columns.Contains("IsTaxable");
            foreach (DataGridViewRow r in dgvItems.Rows)
            {
                if (r.IsNewRow) continue;
                var code = CellString(r, "Column6");
                var name = CellString(r, "Column8");

                // Read AllowQty from the textbox column and parse to decimal
                decimal allowQty = 0m;
                object raw = r.Cells["dataGridViewTextBoxColumn6"].Value; // <-- ensure this is the correct Column Name
                if (raw != null && raw != DBNull.Value)
                {
                    // TryParse avoids exceptions; use InvariantCulture to handle dot decimals consistently
                    decimal.TryParse(Convert.ToString(raw), NumberStyles.Any, CultureInfo.InvariantCulture, out allowQty);
                }


                // Read AllowQty from the textbox column and parse to decimal
                decimal minqty = 0m;
                object raw1 = r.Cells["dataGridViewTextBoxColumn4"].Value; // <-- ensure this is the correct Column Name
                if (raw1 != null && raw1 != DBNull.Value)
                {
                    // TryParse avoids exceptions; use InvariantCulture to handle dot decimals consistently
                    decimal.TryParse(Convert.ToString(raw1), NumberStyles.Any, CultureInfo.InvariantCulture, out minqty);
                }
                //Range Item 
                decimal rangeItm = 0m;
                object raw2 = r.Cells["Column15"].Value; // <-- ensure this is the correct Column Name
                if (raw2 != null && raw2 != DBNull.Value)
                {
                    // TryParse avoids exceptions; use InvariantCulture to handle dot decimals consistently
                    decimal.TryParse(Convert.ToString(raw2), NumberStyles.Any, CultureInfo.InvariantCulture, out rangeItm);
                }


                var tax = CellBool(r, "Column7");
                if (!string.IsNullOrWhiteSpace(code) && !string.IsNullOrWhiteSpace(name))
                    m.LstItems.Add(new clsItemInfo { ItemCode = code, ItemName = name, AllowQty = allowQty,MinQty = minqty, IsTaxable = tax,RangeItm = rangeItm });
            }

            // Customers
            foreach (DataGridViewRow r in dgvCustomers.Rows)
            {
                if (r.IsNewRow) continue;               
                var code = CellString(r, "dataGridViewTextBoxColumn2");
                var name = CellString(r, "dataGridViewTextBoxColumn3");


                // Read AllowQty from the textbox column and parse to decimal
                decimal allowQty = 0m;
                object raw = r.Cells["dataGridViewTextBoxColumn5"].Value; // <-- ensure this is the correct Column Name
                if (raw != null && raw != DBNull.Value)
                {
                    // TryParse avoids exceptions; use InvariantCulture to handle dot decimals consistently
                    decimal.TryParse(Convert.ToString(raw), NumberStyles.Any, CultureInfo.InvariantCulture, out allowQty);
                }

                var imp = CellBool(r, "dataGridViewCheckBoxColumn1");
                m.LstCustomers.Add(new clsCustomerInfo
                {
                    CardCode = code,
                    CardName = name,
                    AllowQty = allowQty,
                    IsImportant = imp,
                    AddedBy = ""
                });
            }

            return m;
        }

        
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                int docNum = GenerateDocNo();
                if(ValidateData() == true)
                {

                    clsPromotionHeaderInfo obj = BuildModelFromForm(docNum, this.dateTimePicker1.Value.Date, this.dateTimePicker2.Value.Date, checkBox1.Checked.ToString(),
                        dataGridView1, dataGridView2, dataGridView3);
                    if(button2.Text == "Save")
                    {
                        objPromotionCont.InsertPromotion(obj);

                    }
                    else
                    {
                         
                        objPromotionCont.InsertPromotion(obj, textBox1.Text);
                    }
                    dataGridView1.Rows.Clear();
                    dataGridView2.Rows.Clear();
                    dataGridView3.Rows.Clear();
                    checkBox1.Checked = false;
                   
                    populateGrid();
                }
       
                
            }
            catch (Exception ex)
            {

            }
        }
        
        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {

                dateTimePicker1.Enabled = true;
                dataGridView2.Columns["dataGridViewTextBoxColumn4"].DefaultCellStyle.NullValue = "0.00";
              
                dataGridView2.Columns["Column16"].Visible = true;
                dataGridView2.Columns["Column15"].DefaultCellStyle.NullValue = "0.00";
                dataGridView2.Columns["dataGridViewTextBoxColumn6"].DefaultCellStyle.NullValue = "0.00";
                dateTimePicker1.Text = DateTime.Now.ToString();
                dateTimePicker2.Text = DateTime.Now.ToString();
                checkBox1.Checked = false;
                textBox1.Text = "";
                button2.Text = "Save";
                DataTable dt = objPromotionCont.GetALLRegions();

                dataGridView1.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {
                    int i = 0;
                    dataGridView1.Rows.Add(dt.Rows.Count);
                    foreach (DataRow dr in dt.Rows)
                    {
                        this.dataGridView1.Rows[i].Cells["Column1"].Value = (i + 1);
                        this.dataGridView1.Rows[i].Cells["Column2"].Value = dr["Code"];
                        this.dataGridView1.Rows[i].Cells["Column3"].Value = dr["Name"];
                        // Assign color based on row index
                        //if (i % 2 == 0)
                        //    this.dataGridView1.RowsDefaultCellStyle.BackColor = Color.LightBlue;
                        //else
                        //    this.dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.Navy;


                        i++;
                    }
                }


                //Items List

                dataGridView2.Rows.Clear();

                this.dataGridView2.Rows.Add(1);
                

                //Items List

                dt = objPromotionCont.GetBP();

                dataGridView3.Rows.Clear();
                if (dt != null && dt.Rows.Count > 0)
                {
                    int i = 0;
                    dataGridView3.Rows.Add(dt.Rows.Count);
                    foreach (DataRow dr in dt.Rows)
                    {
                        this.dataGridView3.Rows[i].Cells["dataGridViewTextBoxColumn1"].Value = (i + 1);
                        this.dataGridView3.Rows[i].Cells["dataGridViewTextBoxColumn2"].Value = dr["CARDCODE"];
                        this.dataGridView3.Rows[i].Cells["dataGridViewTextBoxColumn3"].Value = dr["CARDNAME"];
                    


                        i++;
                    }
                }
                dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView4.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                button2.Enabled = true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

      
        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            try
            {
                //if ( e.TabPage.Text == "Customer")
                //{
                //    e.Cancel = true; // Block selecting Customer
                //}
                //else if ( e.TabPage.Text == "Region")
                //{
                //    e.Cancel = true; // Block selecting Regions
                //}
                //else
                //{
                //    // Allow both tabs
                //    e.Cancel = false;
                //    return;
                //}
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       
        private void Decimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                // allow digits, one dot, and backspace
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                }

                // only allow one decimal point
                TextBox tb = sender as TextBox;
                if (e.KeyChar == '.' && tb.Text.Contains("."))
                {
                    e.Handled = true;
                }
            }
            catch (Exception ex) 
            {
            }
        }
        private void dataGridView2_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {

                if (dataGridView2.CurrentCell.OwningColumn.Name == "dataGridViewTextBoxColumn4" || dataGridView2.CurrentCell.OwningColumn.Name == "dataGridViewTextBoxColumn6" || dataGridView2.CurrentCell.OwningColumn.Name == "Column15")
                {
                    var tb = e.Control as TextBox;
                    if (tb != null)
                    {
                        tb.KeyPress -= Decimal_KeyPress; 
                        tb.KeyPress += Decimal_KeyPress;
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dtpDateFrom_ValueChanged(object sender, EventArgs e)
        {
            try 
            {
                
                //DataTable dtH = objPromotionCont.GetHeader("");
                

                //if (dtH.Rows.Count > 0)
                //{


                //    dataGridView4.Rows.Clear();
                //    if (dtH != null && dtH.Rows.Count > 0)
                //    {
                //        int i = 0;

                //        //dataGridView4.Rows.Add(dtH.Rows.Count);
                //        //int i = 0;
                //        dataGridView4.Rows.Add(dtH.Rows.Count);
                //        foreach (DataRow dr in dtH.Rows)
                //        {
                //            var row = this.dataGridView4.Rows[i];

                //            row.Cells["Column14"].Value = dr["HeaderId"];
                //            row.Cells["Column10"].Value = dr["DocNo"];
                //            row.Cells["Column11"].Value = dr["IsActive"];
                //            row.Cells["Column12"].Value = dr["FromDate"];
                //            row.Cells["Column13"].Value = dr["ToDate"];

                //            // Assign color based on row index
                //            if (i % 2 == 0)
                //                row.DefaultCellStyle.BackColor = Color.LightBlue;
                //            else
                //                row.DefaultCellStyle.BackColor = Color.LightGreen;

                //            i++;
                //        }

                //    }
                //}

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frmPromotion_Resize(object sender, EventArgs e)
        {

            //if (this.WindowState == FormWindowState.Minimized) return;

            //int margin = 30;
            //int topMargin = 9;
            //int panelHeight = 86;
            //int buttonPanelHeight = 75;
            //int gap = 10;

            //int availableWidth = this.ClientSize.Width - 3 * margin;
            //if (availableWidth < 0) availableWidth = 0; // Prevent negative widths

            //int panelWidth = availableWidth / 2;

            //int rightX = margin + panelWidth + margin;

            //// Left top: panel1
            //panel1.Location = new Point(margin, topMargin);
            //panel1.Size = new Size(panelWidth, panelHeight);

            //// Right top: panel4
            //panel4.Location = new Point(rightX, topMargin);
            //panel4.Size = new Size(panelWidth, panelHeight);

            //// Left middle: panel2 (tab control container)
            //panel2.Location = new Point(margin, panel1.Bottom + gap);
            //panel2.Size = new Size(panelWidth, this.ClientSize.Height - panel2.Top - buttonPanelHeight - gap - margin);

            //// Right middle: panel5 (dataGridView4 container)
            //panel5.Location = new Point(rightX, panel4.Bottom + gap);
            //panel5.Size = new Size(panelWidth, panel2.Height);

            //// Left bottom: panel3 (buttons)
            //panel3.Location = new Point(margin, panel2.Bottom + gap);
            //panel3.Size = new Size(panelWidth, buttonPanelHeight);
        }

        private void dataGridView3_CellDoubleClick_2(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                // System.Diagnostics.Debug.WriteLine(ex);
            }

        }

        private void dataGridView3_ColumnHeaderMouseClick_3(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {

                var gv = (DataGridView)sender;
                var chkCol = gv.Columns["dataGridViewCheckBoxColumn1"] as DataGridViewCheckBoxColumn;
                if (chkCol == null || e.ColumnIndex != chkCol.Index) return;

                _selectAll = !_selectAll;

                gv.SuspendLayout();
                foreach (DataGridViewRow r in gv.Rows)
                {
                    if (!r.IsNewRow)
                        r.Cells[chkCol.Index].Value = _selectAll;
                }
                gv.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_ColumnHeaderMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                var gv = (DataGridView)sender;
                var chkCol = gv.Columns["Column4"] as DataGridViewCheckBoxColumn;
                if (chkCol == null || e.ColumnIndex != chkCol.Index) return;

                _selectAll = !_selectAll;

                gv.SuspendLayout();
                foreach (DataGridViewRow r in gv.Rows)
                {
                    if (!r.IsNewRow)
                        r.Cells[chkCol.Index].Value = _selectAll;
                }
                gv.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView2_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                if (e.ColumnIndex == this.dataGridView2.Rows[e.RowIndex].Cells["Column16"].ColumnIndex)
                {

                    frmItemList frmBPList = new frmItemList("Promotion");
                    frmBPList.ShowDialog(this);

                    //if (!string.IsNullOrEmpty(frmBPList.vItemCode))
                    //{
                    //    this.dataGridView2.Rows[e.RowIndex].Cells["Column5"].Value = (e.RowIndex + 1);
                    //    this.dataGridView2.Rows[e.RowIndex].Cells["Column6"].Value = frmBPList.vItemCode;
                    //    this.dataGridView2.Rows[e.RowIndex].Cells["Column8"].Value = frmBPList.vItemName;
                    //    if (e.RowIndex == this.dataGridView2.Rows.Count - 1)
                    //        this.dataGridView2.Rows.Add(1);

                    //}
                    if (frmBPList.SelectedItems != null && frmBPList.SelectedItems.Count > 0)
                    {
                        int rowIndex = e.RowIndex;

                        foreach (var item in frmBPList.SelectedItems)
                        {
                            // fill current row
                            this.dataGridView2.Rows[rowIndex].Cells["Column5"].Value = (rowIndex + 1);
                            this.dataGridView2.Rows[rowIndex].Cells["Column6"].Value = item.ItemCode;
                            this.dataGridView2.Rows[rowIndex].Cells["Column8"].Value = item.ItemName;

                            // if this was the last row, add a new one for next item
                            if (rowIndex == this.dataGridView2.Rows.Count - 1)
                            {
                                this.dataGridView2.Rows.Add(1);
                            }

                            rowIndex++;
                        }
                    }

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView2_ColumnHeaderMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                var gv = (DataGridView)sender;
                var chkCol = gv.Columns["Column7"] as DataGridViewCheckBoxColumn;
                if (chkCol == null || e.ColumnIndex != chkCol.Index) return;

                _selectAll = !_selectAll;

                gv.SuspendLayout();
                foreach (DataGridViewRow r in gv.Rows)
                {
                    if (!r.IsNewRow)
                        r.Cells[chkCol.Index].Value = _selectAll;
                }
                gv.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView2_EditingControlShowing_1(object sender, DataGridViewEditingControlShowingEventArgs e)
        {

            try
            {

                if (dataGridView2.CurrentCell.OwningColumn.Name == "dataGridViewTextBoxColumn4" || dataGridView2.CurrentCell.OwningColumn.Name == "dataGridViewTextBoxColumn6" || dataGridView2.CurrentCell.OwningColumn.Name == "Column15")
                {
                    var tb = e.Control as TextBox;
                    if (tb != null)
                    {
                        tb.KeyPress -= Decimal_KeyPress;
                        tb.KeyPress += Decimal_KeyPress;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView2_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {

        }

        private void dataGridView4_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                if (e.RowIndex >= 0)
                {
                    string headerEn = Convert.ToString(this.dataGridView4.Rows[e.RowIndex].Cells["Column14"].Value);

                    DataTable dtH = objPromotionCont.GetHeader(headerEn);

                    //Check Data if exist 

                    if (dtH.Rows.Count > 0)
                    {
                        dateTimePicker1.Enabled = false;
                        DateTime fromDate = Convert.ToDateTime(dtH.Rows[0]["FromDate"]);
                        DateTime toDate = Convert.ToDateTime(dtH.Rows[0]["ToDate"]);
                        int HId = Convert.ToInt32(dtH.Rows[0]["HeaderId"]);
                        textBox1.Text = HId.ToString();
                        // Set values in DateTimePickers promotiontype
                        dateTimePicker1.Value = fromDate;
                        dateTimePicker2.Value = toDate;
                        checkBox1.Checked = Convert.ToBoolean(dtH.Rows[0]["IsActive"]);
                        //Set Regions
                        DataTable dtRG = objPromotionCont.GetHeader(HId);

                        dataGridView1.Rows.Clear();
                        if (dtRG != null && dtRG.Rows.Count > 0)
                        {
                            int i = 0;
                            dataGridView1.Rows.Add(dtRG.Rows.Count);
                            foreach (DataRow dr in dtRG.Rows)
                            {
                                this.dataGridView1.Rows[i].Cells["Column1"].Value = dr["RId"];
                                this.dataGridView1.Rows[i].Cells["Column2"].Value = dr["RId"];
                                this.dataGridView1.Rows[i].Cells["Column3"].Value = dr["RName"];
                                int dbValue = Convert.ToInt32(dr["IsPromo"]); 
                                DataGridViewCheckBoxColumn col = (DataGridViewCheckBoxColumn)dataGridView1.Columns["Column4"];
                                col.TrueValue = 1;
                                col.FalseValue = 0;
                                col.IndeterminateValue = DBNull.Value;
                                dataGridView1.Rows[i].Cells["Column4"].Value = dbValue;
                                i++;
                            }
                        }
                        //Set In Items
                        DataTable dtITM = objPromotionCont.GetItems(HId);

                        dataGridView2.Rows.Clear();

                        dataGridView2.Columns["Column16"].Visible = false;
                        if (dtITM != null && dtITM.Rows.Count > 0)
                        {
                            int i = 0;
                            dataGridView2.Rows.Add(dtITM.Rows.Count);
                            foreach (DataRow dr in dtITM.Rows)
                            {
                                this.dataGridView2.Rows[i].Cells["Column5"].Value = i;
                                this.dataGridView2.Rows[i].Cells["Column6"].Value = dr["ItemCode"];
                                this.dataGridView2.Rows[i].Cells["Column8"].Value = dr["itemName"];

                                this.dataGridView2.Rows[i].Cells["dataGridViewTextBoxColumn6"].Value = dr["AllowQty"];
                                this.dataGridView2.Rows[i].Cells["dataGridViewTextBoxColumn4"].Value = dr["MinQty"];
                                this.dataGridView2.Rows[i].Cells["Column15"].Value = dr["RangeItm"];

                                int dbValue = Convert.ToInt32(dr["IsTaxable"]);


                                DataGridViewCheckBoxColumn col = (DataGridViewCheckBoxColumn)dataGridView2.Columns["Column7"];
                                col.TrueValue = 1;
                                col.FalseValue = 0;
                                col.IndeterminateValue = DBNull.Value;
                                dataGridView2.Rows[i].Cells["Column7"].Value = dbValue;
                                i++;
                            }
                        }
                        //Set In BP
                        DataTable dtBP = objPromotionCont.GETBP(HId);

                        dataGridView3.Rows.Clear();
                        if (dtBP != null && dtBP.Rows.Count > 0)
                        {
                            int i = 0;
                            dataGridView3.Rows.Add(dtBP.Rows.Count);
                            foreach (DataRow dr in dtBP.Rows)
                            {
                                this.dataGridView3.Rows[i].Cells["dataGridViewTextBoxColumn1"].Value = i;
                                this.dataGridView3.Rows[i].Cells["dataGridViewTextBoxColumn2"].Value = dr["CardCode"];
                                this.dataGridView3.Rows[i].Cells["dataGridViewTextBoxColumn3"].Value = dr["CardName"];

                                //this.dataGridView2.Rows[i].Cells["dataGridViewTextBoxColumn6"].Value = dr["AllowQty"];
                                //this.dataGridView2.Rows[i].Cells["dataGridViewTextBoxColumn4"].Value = dr["MinQty"];

                                int dbValue = Convert.ToInt32(dr["IsImportant"]);


                                DataGridViewCheckBoxColumn col = (DataGridViewCheckBoxColumn)dataGridView3.Columns["dataGridViewCheckBoxColumn1"];
                                col.TrueValue = 1;
                                col.FalseValue = 0;
                                col.IndeterminateValue = DBNull.Value;
                                dataGridView3.Rows[i].Cells["dataGridViewCheckBoxColumn1"].Value = dbValue;
                                i++;
                            }
                        }

                        //button2.Enabled = false;
                        button2.Text = "Update";
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbPostStatus_SelectedValueChanged(object sender, EventArgs e)

        {

            string postStatus = cmbPostStatus.Text.Equals("Yes", StringComparison.OrdinalIgnoreCase) ? "True" : "False";


            DataTable dtH = objPromotionCont.GetHeader("", DateTime.ParseExact(dtpDateFrom.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd"), DateTime.ParseExact(dtpDateTo.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd"), postStatus);

            //Check Data if exist 


            if (dtH.Rows.Count > 0)

            {


                dataGridView4.Rows.Clear();

                if (dtH != null && dtH.Rows.Count > 0)

                {

                    int i = 0;

                    dataGridView4.Rows.Add(dtH.Rows.Count);

                    foreach (DataRow dr in dtH.Rows)
                    {
                        var row = this.dataGridView4.Rows[i];

                        row.Cells["Column14"].Value = dr["HeaderId"];
                        row.Cells["Column10"].Value = dr["DocNo"];
                        //row.Cells["Column11"].Value = dr["IsActive"];

                        if (dr["IsActive"].ToString() == "True")
                        {
                            row.Cells["Column11"].Value = "Yes";
                        }
                        else
                        {
                            row.Cells["Column11"].Value = "No";
                        }
                        row.Cells["Column12"].Value = Convert.ToDateTime(dr["FromDate"]).ToString("yyyy-MM-dd");
                        row.Cells["Column13"].Value = Convert.ToDateTime(dr["ToDate"]).ToString("yyyy-MM-dd");

                        // Assign color based on row index
                        if (i % 2 == 0)
                            row.DefaultCellStyle.BackColor = Color.LightBlue;
                        else
                            row.DefaultCellStyle.BackColor = Color.LightGreen;

                        i++;
                    }

                }
            }
        }
        private void RefreshSrNo()
        {
            for (int i = 0; i < dataGridView2.Rows.Count; i++)
            {
                if (!dataGridView2.Rows[i].IsNewRow) // skip last empty row
                {
                    dataGridView2.Rows[i].Cells["Column5"].Value = (i + 1).ToString();
                }
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // Ensure valid row and column
                if (e.RowIndex >= 0 && dataGridView2.Columns[e.ColumnIndex].Name == "colDelLine")
                {
                    // Ask for confirmation (optional)
                    var confirm = MessageBox.Show(
                        "Are you sure you want to delete this row?",
                        "Delete Row",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        dataGridView2.Rows.RemoveAt(e.RowIndex);
                        RefreshSrNo(); 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView2_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Exception is FormatException)
            {
                e.ThrowException = false;
                dataGridView2.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0m; // default value
            }
        }

        private void dataGridView2_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {

            string colName = dataGridView2.Columns[e.ColumnIndex].Name;

            if (colName == "dataGridViewTextBoxColumn4" || // Min Qty
                colName == "Column15" ||                  // Range
                colName == "dataGridViewTextBoxColumn6")  // Allow Qty
            {
                var txt = Convert.ToString(e.FormattedValue);

                if (string.IsNullOrWhiteSpace(txt))
                {
                    dataGridView2.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0m;
                    return;
                }

                if (!decimal.TryParse(txt, out var num))
                {
                    e.Cancel = true; // block invalid entry
                    MessageBox.Show("Enter a valid numeric value.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    dataGridView2.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = num;
                }
            }
        }

        private void btnRefereshGrid_Click(object sender, EventArgs e)
        {


            string postStatus = cmbPostStatus.Text.Equals("Yes", StringComparison.OrdinalIgnoreCase) ? "True" : "False";


            DataTable dtH = objPromotionCont.GetHeader("", DateTime.ParseExact(dtpDateFrom.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd"), DateTime.ParseExact(dtpDateTo.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd"), postStatus);

            //Check Data if exist 


            if (dtH.Rows.Count > 0)

            {


                dataGridView4.Rows.Clear();

                if (dtH != null && dtH.Rows.Count > 0)

                {

                    int i = 0;

                    dataGridView4.Rows.Add(dtH.Rows.Count);

                    foreach (DataRow dr in dtH.Rows)
                    {
                        var row = this.dataGridView4.Rows[i];

                        row.Cells["Column14"].Value = dr["HeaderId"];
                        row.Cells["Column10"].Value = dr["DocNo"];
                        //row.Cells["Column11"].Value = dr["IsActive"];

                        if (dr["IsActive"].ToString() == "True")
                        {
                            row.Cells["Column11"].Value = "Yes";
                        }
                        else
                        {
                            row.Cells["Column11"].Value = "No";
                        }
                        row.Cells["Column12"].Value = Convert.ToDateTime(dr["FromDate"]).ToString("yyyy-MM-dd");
                        row.Cells["Column13"].Value = Convert.ToDateTime(dr["ToDate"]).ToString("yyyy-MM-dd");

                        // Assign color based on row index
                        if (i % 2 == 0)
                            row.DefaultCellStyle.BackColor = Color.LightBlue;
                        else
                            row.DefaultCellStyle.BackColor = Color.LightGreen;

                        i++;
                    }

                }
            }
        }
    }
}
