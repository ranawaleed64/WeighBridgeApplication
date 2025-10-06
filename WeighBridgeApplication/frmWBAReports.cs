using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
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
using WeighBridgeApplication.Reports;

namespace WeighBridgeApplication
{
    public partial class frmWBAReports : Form
    {
        public WBAReportsName reportName;
        public int DocNo;
        public DateTime FromDate;
        public DateTime ToDate;
        public string CardCode;
        public string CardName;
        public string ItemCode;
        public string ItemName;
        public string DriverName;
        public string VehicleNo;

        public string strFromDate;
        public string strToDate;
        public string strCardCode;
        public string strItemCode;
        public string strDriverName;
        public string strVehicleNo;
        public string strReportName;
        public string strLayoutName;
        public string strIsShowLiters;
        string path;
        public frmWBAReports()
        {
            InitializeComponent();
        }

        private void WBAReports_Load(object sender, EventArgs e)
        {
            try
            {
                path = UserAuthorization.ReportPath;//System.IO.Path.GetDirectoryName(Application.ExecutablePath) + @"\Reports\";
                if (reportName == WBAReportsName.ManualGRPOLayout)
                {
                    PrintManualGRPOLayout();
                }
                else if (reportName == WBAReportsName.GRPOLayout)
                {
                    PrintGRPOLayout();
                }
                else if (reportName == WBAReportsName.DeliveryLayout)
                {
                    PrintDeliveryLayout();
                }
                else if (reportName == WBAReportsName.DeliveryNote)
                {
                    PrintDeliveryNote();
                }
                else if (reportName == WBAReportsName.GoodsReturnLayout)
                {
                    PrintGoodsReturnLayout();
                }
                else if (reportName == WBAReportsName.ReturnsLayout)
                {
                    PrintReturnsLayout();
                }
                else if (reportName == WBAReportsName.ReceivingReport)
                {
                    PrintReceivingReport();
                }
                else if (reportName == WBAReportsName.GoodsReturnReport)
                {
                    PrintGoodsReturnReport();
                }
                else if (reportName == WBAReportsName.DeliveryReport)
                {
                    PrintDeliveryReport();
                }
                else if (reportName == WBAReportsName.ReturnReport)
                {
                    PrintReturnReport();
                }
                else if (reportName == WBAReportsName.WBSummaryReport)
                {
                    PrintWBSummaryReport();
                }
                else if (reportName == WBAReportsName.GoodsIssueLayout)
                {
                    GoodsIssueLayout();
                }
                else if (reportName == WBAReportsName.UploadedReport)
                {
                    PrintUploadedReport();
                }
                else if (reportName == WBAReportsName.GoodsReceiptReport)
                {
                    PrintGoodsReceiptReport();
                }
                else if (reportName == WBAReportsName.GoodsIssueReport)
                {
                    PrintGoodsIssueReport();
                }
                else if (reportName == WBAReportsName.GoodsTransferReport)
                {
                    PrintGoodsTransferReport();
                }
                else if (reportName == WBAReportsName.QCLayout)
                {
                    PrintQCLayout();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
        private void PrintGRPOLayout()
        {
            try
            {
                try
                {
                    ReportDocument report = new ReportDocument();
                    //report.Load(path + "GRPOLayout.rpt");
                    report.Load(path + strLayoutName + ".rpt");
                    SetReportDatabaseConnection(report);
                    ParameterField DocNoParamField = new ParameterField();
                    ParameterDiscreteValue DocNoParamValue = new ParameterDiscreteValue();
                    ParameterFields paramFields = new ParameterFields();
                    DocNoParamField.Name = "DocNum";
                    DocNoParamValue.Value = DocNo.ToString();
                    DocNoParamField.CurrentValues.Add(DocNoParamValue);
                    paramFields.Add(DocNoParamField);
                    rptViewer.ParameterFieldInfo = paramFields;                    
                    rptViewer.ReportSource = report;
                    rptViewer.RefreshReport();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void PrintManualGRPOLayout()
        {
            try
            {
                try
                {
                    ReportDocument report = new ReportDocument();
                    report.Load(path + "ManualGRPOLayout.rpt");
                    ParameterField DocNoParamField = new ParameterField();
                    ParameterDiscreteValue DocNoParamValue = new ParameterDiscreteValue();
                    ParameterFields paramFields = new ParameterFields();
                    DocNoParamField.Name = "DocNo";
                    DocNoParamValue.Value = DocNo;
                    DocNoParamField.CurrentValues.Add(DocNoParamValue);
                    paramFields.Add(DocNoParamField);
                    rptViewer.ParameterFieldInfo = paramFields;
                    SetReportDatabaseConnection(report);
                    rptViewer.ReportSource = report;
                    rptViewer.RefreshReport();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        private void PrintDeliveryLayout()
        {
            try
            {
                path = System.IO.Path.GetDirectoryName(Application.ExecutablePath) + @"\Reports\";
                ReportDocument report = new ReportDocument();
                report.Load(path + strLayoutName + ".rpt");
                SetReportDatabaseConnection(report);
                ParameterField DocNoParamField = new ParameterField();
                ParameterDiscreteValue DocNoParamValue = new ParameterDiscreteValue();
                ParameterFields paramFields = new ParameterFields();
                DocNoParamField.Name = "DocNum";
                DocNoParamValue.Value = DocNo.ToString();
                DocNoParamField.CurrentValues.Add(DocNoParamValue);
                paramFields.Add(DocNoParamField);
                rptViewer.ParameterFieldInfo = paramFields;                
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PrintDeliveryNote()
        {
            try
            {
                path = System.IO.Path.GetDirectoryName(Application.ExecutablePath) + @"\Reports\";
                ReportDocument report = new ReportDocument();
                report.Load(path + strLayoutName + ".rpt");
                SetReportDatabaseConnection(report);
                ParameterField DocNoParamField = new ParameterField();
                ParameterDiscreteValue DocNoParamValue = new ParameterDiscreteValue();
                ParameterFields paramFields = new ParameterFields();
                DocNoParamField.Name = "DocNum";
                DocNoParamValue.Value = DocNo.ToString();
                DocNoParamField.CurrentValues.Add(DocNoParamValue);
                paramFields.Add(DocNoParamField);
                rptViewer.ParameterFieldInfo = paramFields;                
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void PrintGoodsReturnLayout()
        {
            try
            {
                //GoodsReturnLayout report = new GoodsReturnLayout();
                ReportDocument report = new ReportDocument();
                report.Load(path + "GoodsReturnLayout.rpt");
                report.RecordSelectionFormula = "";
                report.RecordSelectionFormula += "{Command_1.DOCNO} = " + DocNo;
                SetReportDatabaseConnection(report);
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PrintReturnsLayout()
        {
            try
            {
                //ReturnLayout report = new ReturnLayout();
                ReportDocument report = new ReportDocument();
                report.Load(path + "ReturnLayout.rpt");
                report.RecordSelectionFormula = "";
                report.RecordSelectionFormula += "{Command_1.DOCNO} = " + DocNo;
                SetReportDatabaseConnection(report);
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void GoodsIssueLayout()
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(path + "GoodsIssueLayout.rpt");
                ParameterField DocNoParamField = new ParameterField();
                ParameterDiscreteValue DocNoParamValue = new ParameterDiscreteValue();
                ParameterFields paramFields = new ParameterFields();
                DocNoParamField.Name = "DocNo";
                DocNoParamValue.Value = DocNo;
                DocNoParamField.CurrentValues.Add(DocNoParamValue);
                paramFields.Add(DocNoParamField);
                rptViewer.ParameterFieldInfo = paramFields;
                SetReportDatabaseConnection(report);
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PrintQCLayout()
        {
            try
            {
                try
                {
                    ReportDocument report = new ReportDocument();
                    report.Load(path + "QCLayout.rpt");
                    ParameterField DocNoParamField = new ParameterField();
                    ParameterDiscreteValue DocNoParamValue = new ParameterDiscreteValue();
                    ParameterFields paramFields = new ParameterFields();
                    DocNoParamField.Name = "DocNo";
                    DocNoParamValue.Value = DocNo;
                    DocNoParamField.CurrentValues.Add(DocNoParamValue);
                    paramFields.Add(DocNoParamField);
                    rptViewer.ParameterFieldInfo = paramFields;
                    SetReportDatabaseConnection(report);
                    rptViewer.ReportSource = report;
                    rptViewer.RefreshReport();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void PrintUploadedReport()
        {
            try
            {
                ReportDocument report = new ReportDocument();
                report.Load(UserAuthorization.ReportPath + strReportName);
                SetReportDatabaseConnection(report);
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void PrintReceivingReport()
        {
            try
            {
                ReportDocument report = new ReportDocument();
                if (strIsShowLiters == "No")
                    report.Load(path + "ReceivingDetailReport.rpt");
                else
                    report.Load(path + "ReceivingDetailReport_Liters.rpt");
                report.RecordSelectionFormula = "";
                strFromDate = string.Format("{0}/{1}/{2}", FromDate.Year, FromDate.Month, FromDate.Day);
                strToDate = string.Format("{0}/{1}/{2}", ToDate.Year, ToDate.Month, ToDate.Day);
                strCardCode = CardCode;
                strItemCode = ItemCode;
                
                report.RecordSelectionFormula = report.RecordSelectionFormula + " {Command.VEHICLEDISCHDATE}>= CDate(#" + strFromDate + "#) ";
                report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.VEHICLEDISCHDATE}<= CDate(#" + strToDate + "#)  ";
                if (!string.IsNullOrEmpty(strCardCode))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.CARDCODE} = '" + strCardCode + "'";
                if (!string.IsNullOrEmpty(strItemCode))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.ITEMCODE} = '" + strItemCode + "'";

                if (!string.IsNullOrEmpty(strDriverName))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.DRIVERNAME} Like '*" + strDriverName + "*'";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.VEHICLENO} Like '*" + strVehicleNo + "*'";

                report.RecordSelectionFormula = report.RecordSelectionFormula +  " AND  1 =1 ";


                FormulaFieldDefinition strheader = report.DataDefinition.FormulaFields["fmfHeader"];
                strheader.Text = "'";
                strheader.Text += " Date : " + FromDate.ToString("dd/MM/yyyy") + "";
                strheader.Text += " To " + ToDate.ToString("dd/MM/yyyy") + "";
                if (!string.IsNullOrEmpty(strCardCode))
                    strheader.Text += " Vendor " + strCardCode + "";
                if (!string.IsNullOrEmpty(strItemCode))
                    strheader.Text += " Item " + strItemCode + "";
                if (!string.IsNullOrEmpty(strDriverName))
                    strheader.Text += " Driver " + strDriverName + "";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    strheader.Text += " Vehicle No " + strVehicleNo + "";
                strheader.Text += "'";
                
                SetReportDatabaseConnection(report);               
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void PrintGoodsReturnReport()
        {
            try
            {
                ReportDocument report = new ReportDocument();
                if (strIsShowLiters == "No")
                    report.Load(path + "GoodsReturnDetailReport.rpt");
                else
                    report.Load(path + "GoodsReturnDetailReport_Liters.rpt");
                report.RecordSelectionFormula = "";
                strFromDate = string.Format("{0}/{1}/{2}", FromDate.Year, FromDate.Month, FromDate.Day);
                strToDate = string.Format("{0}/{1}/{2}", ToDate.Year, ToDate.Month, ToDate.Day);
                strCardCode = CardCode;
                strItemCode = ItemCode;

                report.RecordSelectionFormula = report.RecordSelectionFormula + " {Command.VEHICLEDISCHDATE}>= CDate(#" + strFromDate + "#) ";
                report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.VEHICLEDISCHDATE}<= CDate(#" + strToDate + "#)  ";
                if (!string.IsNullOrEmpty(strCardCode))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.CARDCODE} = '" + strCardCode + "'";
                if (!string.IsNullOrEmpty(strItemCode))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.ITEMCODE} = '" + strItemCode + "'";

                if (!string.IsNullOrEmpty(strDriverName))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.DRIVERNAME} Like '*" + strDriverName + "*'";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.VEHICLENO} Like '*" + strVehicleNo + "*'";

                report.RecordSelectionFormula = report.RecordSelectionFormula + " AND  1 =1 ";


                FormulaFieldDefinition strheader = report.DataDefinition.FormulaFields["fmfHeader"];
                strheader.Text = "'";
                strheader.Text += " Date : " + FromDate.ToString("dd/MM/yyyy") + "";
                strheader.Text += " To " + ToDate.ToString("dd/MM/yyyy") + "";
                if (!string.IsNullOrEmpty(strCardCode))
                    strheader.Text += " Vendor " + strCardCode + "";
                if (!string.IsNullOrEmpty(strItemCode))
                    strheader.Text += " Item " + strItemCode + "";
                if (!string.IsNullOrEmpty(strDriverName))
                    strheader.Text += " Driver " + strDriverName + "";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    strheader.Text += " Vehicle No " + strVehicleNo + "";
                strheader.Text += "'";

                SetReportDatabaseConnection(report);
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void PrintDeliveryReport()
        {
            try
            {
                ReportDocument report = new ReportDocument();
                if (strIsShowLiters == "No")
                    report.Load(path+ "DeliveryDetailReport.rpt");
                else
                    report.Load(path + "DeliveryDetailReport_Liters.rpt");
                report.RecordSelectionFormula = "";
                strFromDate = string.Format("{0}/{1}/{2}", FromDate.Year, FromDate.Month, FromDate.Day);
                strToDate = string.Format("{0}/{1}/{2}", ToDate.Year, ToDate.Month, ToDate.Day);
                report.RecordSelectionFormula = report.RecordSelectionFormula + " {Command.VEHICLELOADDATE}>= CDate(#" + strFromDate + "#) And ";
                report.RecordSelectionFormula = report.RecordSelectionFormula + " {Command.VEHICLELOADDATE}<= CDate(#" + strToDate + "#) ";

                strCardCode = CardCode;
                strItemCode = ItemCode;

                if (!string.IsNullOrEmpty(strCardCode))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.CARDCODE} = '" + strCardCode + "'";
                if (!string.IsNullOrEmpty(strItemCode))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.ITEMCODE} = '" + strItemCode + "'";

                if (!string.IsNullOrEmpty(strDriverName))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.DRIVERNAME} Like '*" + strDriverName.ToUpper() + "*'";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.VEHICLENO} Like '*" + strVehicleNo.ToUpper() + "*'";
                report.RecordSelectionFormula = report.RecordSelectionFormula + " AND  1 =1 ";
                FormulaFieldDefinition strheader = report.DataDefinition.FormulaFields["fmfHeader"];
                strheader.Text = "'";
                strheader.Text += " Date : " + FromDate.ToString("dd/MM/yyyy") + "";
                strheader.Text += " To " + ToDate.ToString("dd/MM/yyyy") + "";
                if (!string.IsNullOrEmpty(strCardCode))
                    strheader.Text += " Customer " + strCardCode + "";
                if (!string.IsNullOrEmpty(strItemCode))
                    strheader.Text += " Item " + strItemCode + "";
                if (!string.IsNullOrEmpty(strDriverName))
                    strheader.Text += " Driver " + strDriverName + "";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    strheader.Text += " Vehicle No " + strVehicleNo + "";
                strheader.Text += "'";
                
                SetReportDatabaseConnection(report);
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void PrintReturnReport()
        {
            try
            {
                ReportDocument report = new ReportDocument();
                if (strIsShowLiters == "No")
                    report.Load(path + "ReturnDetailReport.rpt");
                else
                    report.Load(path + "ReturnDetailReport_Liters.rpt");
                report.RecordSelectionFormula = "";
                strFromDate = string.Format("{0}/{1}/{2}", FromDate.Year, FromDate.Month, FromDate.Day);
                strToDate = string.Format("{0}/{1}/{2}", ToDate.Year, ToDate.Month, ToDate.Day);
                report.RecordSelectionFormula = report.RecordSelectionFormula + " {Command.VEHICLEDISDATE}>= CDate(#" + strFromDate + "#) And ";
                report.RecordSelectionFormula = report.RecordSelectionFormula + " {Command.VEHICLEDISDATE}<= CDate(#" + strToDate + "#) ";

                strCardCode = CardCode;
                strItemCode = ItemCode;

                if (!string.IsNullOrEmpty(strCardCode))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.CARDCODE} = '" + strCardCode + "'";
                if (!string.IsNullOrEmpty(strItemCode))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.ITEMCODE} = '" + strItemCode + "'";

                if (!string.IsNullOrEmpty(strDriverName))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.DRIVERNAME} Like '*" + strDriverName.ToUpper() + "*'";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.VEHICLENO} Like '*" + strVehicleNo.ToUpper() + "*'";
                report.RecordSelectionFormula = report.RecordSelectionFormula + " AND  1 =1 ";
                FormulaFieldDefinition strheader = report.DataDefinition.FormulaFields["fmfHeader"];
                strheader.Text = "'";
                strheader.Text += " Date : " + FromDate.ToString("dd/MM/yyyy") + "";
                strheader.Text += " To " + ToDate.ToString("dd/MM/yyyy") + "";
                if (!string.IsNullOrEmpty(strCardCode))
                    strheader.Text += " Customer " + strCardCode + "";
                if (!string.IsNullOrEmpty(strItemCode))
                    strheader.Text += " Item " + strItemCode + "";
                if (!string.IsNullOrEmpty(strDriverName))
                    strheader.Text += " Driver " + strDriverName + "";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    strheader.Text += " Vehicle No " + strVehicleNo + "";
                strheader.Text += "'";

                SetReportDatabaseConnection(report);
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void PrintGoodsReceiptReport()
        {
            try
            {
                //GoodsReceiptDetailReport report = new GoodsReceiptDetailReport();
                ReportDocument report = new ReportDocument();
                report.Load(path + "GoodsReceiptDetailReport.rpt");
                report.RecordSelectionFormula = "";
                strFromDate = string.Format("{0}/{1}/{2}", FromDate.Year, FromDate.Month, FromDate.Day);
                strToDate = string.Format("{0}/{1}/{2}", ToDate.Year, ToDate.Month, ToDate.Day);
                report.RecordSelectionFormula = report.RecordSelectionFormula + " {Command.VEHICLEDISCHDATE}>= CDate(#" + strFromDate + "#) And ";
                report.RecordSelectionFormula = report.RecordSelectionFormula + " {Command.VEHICLEDISCHDATE}<= CDate(#" + strToDate + "#) ";
                strItemCode = ItemCode;

                if (!string.IsNullOrEmpty(strItemCode))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.ITEMCODE} = '" + strItemCode + "'";

                if (!string.IsNullOrEmpty(strDriverName))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.DRIVERNAME} Like '*" + strDriverName.ToUpper() + "*'";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.VEHICLENO} Like '*" + strVehicleNo.ToUpper() + "*'";
                report.RecordSelectionFormula = report.RecordSelectionFormula + " AND  1 =1 ";
                FormulaFieldDefinition strheader = report.DataDefinition.FormulaFields["fmfHeader"];
                strheader.Text = "'";
                strheader.Text += " Date : " + FromDate.ToString("dd/MM/yyyy") + "";
                strheader.Text += " To " + ToDate.ToString("dd/MM/yyyy") + "";
                if (!string.IsNullOrEmpty(strItemCode))
                    strheader.Text += " Item " + strItemCode + "";
                if (!string.IsNullOrEmpty(strDriverName))
                    strheader.Text += " Driver " + strDriverName + "";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    strheader.Text += " Vehicle No " + strVehicleNo + "";
                strheader.Text += "'";

                SetReportDatabaseConnection(report);
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PrintGoodsIssueReport()
        {
            try
            {
                //GoodsIssueDetailReport report = new GoodsIssueDetailReport();
                ReportDocument report = new ReportDocument();
                report.Load(path + "GoodsIssueDetailReport.rpt");
                report.RecordSelectionFormula = "";
                strFromDate = string.Format("{0}/{1}/{2}", FromDate.Year, FromDate.Month, FromDate.Day);
                strToDate = string.Format("{0}/{1}/{2}", ToDate.Year, ToDate.Month, ToDate.Day);
                report.RecordSelectionFormula = report.RecordSelectionFormula + " {Command.VEHICLEDISCHDATE}>= CDate(#" + strFromDate + "#) And ";
                report.RecordSelectionFormula = report.RecordSelectionFormula + " {Command.VEHICLEDISCHDATE}<= CDate(#" + strToDate + "#) ";
                strItemCode = ItemCode;

                if (!string.IsNullOrEmpty(strItemCode))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.ITEMCODE} = '" + strItemCode + "'";

                if (!string.IsNullOrEmpty(strDriverName))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.DRIVERNAME} Like '*" + strDriverName.ToUpper() + "*'";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.VEHICLENO} Like '*" + strVehicleNo.ToUpper() + "*'";
                report.RecordSelectionFormula = report.RecordSelectionFormula + " AND  1 =1 ";
                FormulaFieldDefinition strheader = report.DataDefinition.FormulaFields["fmfHeader"];
                strheader.Text = "'";
                strheader.Text += " Date : " + FromDate.ToString("dd/MM/yyyy") + "";
                strheader.Text += " To " + ToDate.ToString("dd/MM/yyyy") + "";
                if (!string.IsNullOrEmpty(strItemCode))
                    strheader.Text += " Item " + strItemCode + "";
                if (!string.IsNullOrEmpty(strDriverName))
                    strheader.Text += " Driver " + strDriverName + "";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    strheader.Text += " Vehicle No " + strVehicleNo + "";
                strheader.Text += "'";

                SetReportDatabaseConnection(report);
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PrintGoodsTransferReport()
        {
            try
            {
                //GoodsTransferDetailReport report = new GoodsTransferDetailReport();
                ReportDocument report = new ReportDocument();
                report.Load(path + "GoodsTransferDetailReport.rpt");
                report.RecordSelectionFormula = "";
                strFromDate = string.Format("{0}/{1}/{2}", FromDate.Year, FromDate.Month, FromDate.Day);
                strToDate = string.Format("{0}/{1}/{2}", ToDate.Year, ToDate.Month, ToDate.Day);
                report.RecordSelectionFormula = report.RecordSelectionFormula + " {Command.VEHICLEDISCHDATE}>= CDate(#" + strFromDate + "#) And ";
                report.RecordSelectionFormula = report.RecordSelectionFormula + " {Command.VEHICLEDISCHDATE}<= CDate(#" + strToDate + "#) ";
                strItemCode = ItemCode;

                if (!string.IsNullOrEmpty(strItemCode))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.ITEMCODE} = '" + strItemCode + "'";

                if (!string.IsNullOrEmpty(strDriverName))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.DRIVERNAME} Like '*" + strDriverName.ToUpper() + "*'";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    report.RecordSelectionFormula = report.RecordSelectionFormula + " AND {Command.VEHICLENO} Like '*" + strVehicleNo.ToUpper() + "*'";
                report.RecordSelectionFormula = report.RecordSelectionFormula + " AND  1 =1 ";
                FormulaFieldDefinition strheader = report.DataDefinition.FormulaFields["fmfHeader"];
                strheader.Text = "'";
                strheader.Text += " Date : " + FromDate.ToString("dd/MM/yyyy") + "";
                strheader.Text += " To " + ToDate.ToString("dd/MM/yyyy") + "";
                if (!string.IsNullOrEmpty(strItemCode))
                    strheader.Text += " Item " + strItemCode + "";
                if (!string.IsNullOrEmpty(strDriverName))
                    strheader.Text += " Driver " + strDriverName + "";
                if (!string.IsNullOrEmpty(strVehicleNo))
                    strheader.Text += " Vehicle No " + strVehicleNo + "";
                strheader.Text += "'";

                SetReportDatabaseConnection(report);
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PrintWBSummaryReport()
        {
            try
            {
                //WeighbridgeSummaryReport report = new WeighbridgeSummaryReport();
                ReportDocument report = new ReportDocument();
                report.Load(path + "WeighbridgeSummaryReport.rpt");
                strFromDate = string.Format("{0}/{1}/{2}", FromDate.Year, FromDate.Month, FromDate.Day);
                strToDate = string.Format("{0}/{1}/{2}", ToDate.Year, ToDate.Month, ToDate.Day);

                ParameterField startDateParamField = new ParameterField();
                ParameterField endDateParamField = new ParameterField();

                ParameterDiscreteValue startDateParamValue = new ParameterDiscreteValue();
                ParameterDiscreteValue endDateParamValue = new ParameterDiscreteValue();

                ParameterFields paramFields = new ParameterFields();

                startDateParamField.Name = "FromDate";
                endDateParamField.Name = "ToDate";

                //set the parameter value
                startDateParamValue.Value = strFromDate;//DateTime.ParseExact(strStartDate, "MM/dd/yyyy", null).Date.ToString("yyyy/MM/dd");
                endDateParamValue.Value = strToDate;//DateTime.ParseExact(strEndDate, "MM/dd/yyyy", null).Date.ToString("yyyy/MM/dd");

                //add the parameter value in the ParameterField object
                startDateParamField.CurrentValues.Add(startDateParamValue);
                endDateParamField.CurrentValues.Add(endDateParamValue);

                //add the parameter in the ParameterFields object
                paramFields.Add(startDateParamField);
                paramFields.Add(endDateParamField);

                rptViewer.ParameterFieldInfo = paramFields;
                
                SetReportDatabaseConnection(report);
                rptViewer.ReportSource = report;
                rptViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void SetReportDatabaseConnection(ReportDocument report)
        {
            try
            {
                String server = "", db = "", dbuser = "", dbpassword = "";

                server =  UserAuthorization.IP;
               // server = "192.168.20.3";
                db = UserAuthorization.CompanyDB;
                dbuser = UserAuthorization.DbUserName;
                dbpassword = UserAuthorization.DbPassword;
                report.SetDatabaseLogon(dbuser, dbpassword, server, db);
                foreach (CrystalDecisions.CrystalReports.Engine.Table Table in report.Database.Tables)
                {
                    CrystalDecisions.Shared.TableLogOnInfo Logon;
                    Logon = Table.LogOnInfo;
                    Logon.ConnectionInfo = GetConnectionInfo(server, db, dbuser, dbpassword);

                    Table.ApplyLogOnInfo(Logon);

                }
                foreach (ReportDocument rpt in report.Subreports)
                {
                    rpt.SetDatabaseLogon(dbuser, dbpassword, server, db);
                    foreach (CrystalDecisions.CrystalReports.Engine.Table Table in rpt.Database.Tables)
                    {

                        CrystalDecisions.Shared.TableLogOnInfo Logon;
                        Logon = Table.LogOnInfo;
                        Logon.ConnectionInfo = GetConnectionInfo(server, db, dbuser, dbpassword);
                        Table.ApplyLogOnInfo(Logon);
                    }

                }
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                crConnectionInfo.DatabaseName = db;
                crConnectionInfo.Password = dbpassword;
                crConnectionInfo.UserID = dbuser;
                crConnectionInfo.ServerName = server;
                foreach (CrystalDecisions.CrystalReports.Engine.Section section in report.ReportDefinition.Sections)
                {
                    foreach (CrystalDecisions.CrystalReports.Engine.ReportObject reportObject in section.ReportObjects)
                    {
                        if (reportObject.Kind == ReportObjectKind.SubreportObject)
                        {
                            SubreportObject subReport = (SubreportObject)reportObject;
                            ReportDocument subDocument = subReport.OpenSubreport(subReport.SubreportName);

                            foreach (CrystalDecisions.CrystalReports.Engine.Table table in subDocument.Database.Tables)
                            {
                                TableLogOnInfo logOnInfo = table.LogOnInfo;
                                logOnInfo.ConnectionInfo = crConnectionInfo;
                                table.ApplyLogOnInfo(logOnInfo);

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static ConnectionInfo GetConnectionInfo(string serverName, string databaseName, string userID, string password)
        {
            return new ConnectionInfo
            {
                ServerName = "192.168.20.3",// serverName,
                UserID = userID,
                Password = password,
                DatabaseName = databaseName,
                IntegratedSecurity = false,

                Type = ConnectionInfoType.CRQE
            };
        }
    }
}
