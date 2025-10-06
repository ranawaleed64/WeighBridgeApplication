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
    public partial class frmChangeLogDetail : Form
    {
        private GeneralController objGeneralController;
        private string vDocType;
        private string vDocNum;
        private string vInstance1;
        private string vInstance2;
        private int rowIndex;
        private DataTable dtChangeLog;
        private DataRow dr;
        public frmChangeLogDetail()
        {
            InitializeComponent();
            objGeneralController = new GeneralController();
        }
        public frmChangeLogDetail(string DocType, string DocNum,string Instance1,string Instance2)
        {
            InitializeComponent();
            vDocType = DocType;
            vDocNum = DocNum;
            vInstance1 = Instance1;
            vInstance2 = Instance2;
            dtChangeLog = new DataTable();
            dtChangeLog.Columns.Add("FieldName", typeof(string));
            dtChangeLog.Columns.Add("OldValue", typeof(string));
            dtChangeLog.Columns.Add("NewValue", typeof(string));
            objGeneralController = new GeneralController();
        }

        private void frmChangeLogDetail_Load(object sender, EventArgs e)
        {
            try
            {
                dtChangeLog.Rows.Clear();
                DataTable dtRows;
                DataTable dt = objGeneralController.GetDocumentChangeLogDetail(vDocType, vDocNum, vInstance1, vInstance2);
                if(dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataColumn dc in dt.Columns)
                    {
                        if(dc.ColumnName != "AMENDNO" && Convert.ToString(dt.Rows[0][dc.ColumnName]) != Convert.ToString(dt.Rows[1][dc.ColumnName]))
                        {
                            dr = dtChangeLog.NewRow();
                            dr["FieldName"] = dc.ColumnName;
                            
                            if (dc.DataType == typeof(decimal))
                            {
                                dr["OldValue"] = Convert.ToDecimal(dt.Rows[0][dc]).ToString("#,##0.####");
                                dr["NewValue"] = Convert.ToDecimal(dt.Rows[1][dc]).ToString("#,##0.####");
                            }
                            else if (dc.DataType == typeof(DateTime))
                            {
                                dr["OldValue"] = Convert.ToDateTime(dt.Rows[0][dc]).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(dt.Rows[0][dc]).ToString("dd/MM/yyyy");
                                dr["NewValue"] = Convert.ToDateTime(dt.Rows[1][dc]).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(dt.Rows[1][dc]).ToString("dd/MM/yyyy");
                            }
                            else if (dc.DataType == typeof(TimeSpan))
                            {
                                dr["OldValue"] = Convert.ToString(dt.Rows[0][dc]) == "00:00:00" ? "" : Convert.ToString(dt.Rows[0][dc]);
                                dr["NewValue"] = Convert.ToString(dt.Rows[1][dc]) == "00:00:00" ? "" : Convert.ToString(dt.Rows[1][dc]);
                            }
                            else
                            {
                                dr["OldValue"] = Convert.ToString(dt.Rows[0][dc]);
                                dr["NewValue"] = Convert.ToString(dt.Rows[1][dc]);
                            }
                            dtChangeLog.Rows.Add(dr);
                        }
                    }
                    if(vDocType == "QualityForm" || vDocType == "Delivery" || vDocType == "Return" || vDocType == "GoodsReceipt" || vDocType == "GoodsIssue" || vDocType == "GoodsTransfer")
                    {
                        dtRows = objGeneralController.GetDocumentChangeLogRowDetail(vDocType, vDocNum, vInstance1, vInstance2);
                        if(dtRows != null && dtRows.Rows.Count > 0)
                        {
                            int Count = dtRows.Rows.Count / 2;
                            int index = 0;
                            string PrimaryColumn = "";
                            for (int i = 0; i < Count; i++)
                            {
                                PrimaryColumn = Convert.ToString(dtRows.Rows[index]["IID_COL"]);
                                foreach (DataColumn dc in dtRows.Columns)
                                {
                                    if (dc.ColumnName != "AMENDNO" && Convert.ToString(dtRows.Rows[index][dc.ColumnName]) != Convert.ToString(dtRows.Rows[index+1][dc.ColumnName]))
                                    {
                                        dr = dtChangeLog.NewRow();
                                        dr["FieldName"] = PrimaryColumn + " - "+dc.ColumnName;

                                        if (dc.DataType == typeof(decimal))
                                        {
                                            dr["OldValue"] = Convert.ToDecimal(dtRows.Rows[index][dc]).ToString("#,##0.####");
                                            dr["NewValue"] = Convert.ToDecimal(dtRows.Rows[index+1][dc]).ToString("#,##0.####");
                                        }
                                        else if (dc.DataType == typeof(DateTime))
                                        {
                                            dr["OldValue"] = Convert.ToDateTime(dtRows.Rows[index][dc]).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(dtRows.Rows[index][dc]).ToString("dd/MM/yyyy");
                                            dr["NewValue"] = Convert.ToDateTime(dtRows.Rows[index+1][dc]).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(dtRows.Rows[index+1][dc]).ToString("dd/MM/yyyy");
                                        }
                                        else if (dc.DataType == typeof(TimeSpan))
                                        {
                                            dr["OldValue"] = Convert.ToString(dtRows.Rows[index][dc]) == "00:00:00" ? "" : Convert.ToString(dtRows.Rows[index][dc]);
                                            dr["NewValue"] = Convert.ToString(dtRows.Rows[index+1][dc]) == "00:00:00" ? "" : Convert.ToString(dtRows.Rows[index+1][dc]);
                                        }
                                        else
                                        {
                                            dr["OldValue"] = Convert.ToString(dtRows.Rows[index][dc]);
                                            dr["NewValue"] = Convert.ToString(dtRows.Rows[index+1][dc]);
                                        }
                                        dtChangeLog.Rows.Add(dr);
                                    }
                                } // foreach (DataColumn dc in dt.Columns)
                                index = index + 2;
                            }  // for (int i = 0; i <= Count; i++)
                        }  // if(dtRows != null && dtRows.Rows.Count > 0) 
                        dtRows = objGeneralController.GetDocumentChangeLogRowDetailAddDed(vDocType, vDocNum, vInstance1, vInstance2);
                        if (dtRows != null && dtRows.Rows.Count > 0)
                        {                            
                            string PrimaryColumn = "";
                            string Action = "";
                            for (int i = 0; i < dtRows.Rows.Count; i++)
                            {
                                PrimaryColumn = Convert.ToString(dtRows.Rows[i]["IID_COL"]);
                                Action = Convert.ToString(dtRows.Rows[i]["Action"]);
                                foreach (DataColumn dc in dtRows.Columns)
                                {
                                    if (dc.ColumnName != "AMENDNO" && dc.ColumnName != "DOCNO" && dc.ColumnName != "IID_COL" && dc.ColumnName != "Action")
                                    {
                                        dr = dtChangeLog.NewRow();
                                        dr["FieldName"] = PrimaryColumn + " - " + dc.ColumnName;

                                        if (dc.DataType == typeof(decimal))
                                        {
                                            dr["OldValue"] = Action;
                                            dr["NewValue"] = Convert.ToDecimal(dtRows.Rows[i][dc]).ToString("#,##0.####");
                                        }
                                        else if (dc.DataType == typeof(DateTime))
                                        {
                                            dr["OldValue"] = Action;
                                            dr["NewValue"] = Convert.ToDateTime(dtRows.Rows[i][dc]).ToString("dd/MM/yyyy") == "01/01/1900" ? "" : Convert.ToDateTime(dtRows.Rows[i][dc]).ToString("dd/MM/yyyy");
                                        }
                                        else if (dc.DataType == typeof(TimeSpan))
                                        {
                                            dr["OldValue"] = Action;
                                            dr["NewValue"] = Convert.ToString(dtRows.Rows[i][dc]) == "00:00:00" ? "" : Convert.ToString(dtRows.Rows[i][dc]);
                                        }
                                        else
                                        {
                                            dr["OldValue"] = Action;
                                            dr["NewValue"] = Convert.ToString(dtRows.Rows[i][dc]);
                                        }
                                        dtChangeLog.Rows.Add(dr);
                                    }
                                } // foreach (DataColumn dc in dt.Columns)
                            }  // for (int i = 0; i <= Count; i++)
                        }  // if(dtRows != null && dtRows.Rows.Count > 0)                                           
                    }
                    if (dtChangeLog != null && dtChangeLog.Rows.Count > 0)
                    {
                        foreach (DataRow d in this.dtChangeLog.Rows)
                        {
                            rowIndex = this.dgvChangeLog.Rows.Add();
                            var row = this.dgvChangeLog.Rows[rowIndex];
                            row.Cells["colLineNum"].Value = (rowIndex + 1);
                            row.Cells["colChangedField"].Value = d["FieldName"];
                            row.Cells["colPreviousValue"].Value = d["OldValue"];
                            row.Cells["colNewValue"].Value = d["NewValue"];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
