using Data_Access;
using IMS.Helpers;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using PayrollDataAccess;
using System.Configuration;
namespace IMS.Common
{
    public partial class Dashboard : System.Web.UI.Page
    {
        string sql = "", sqlno, sqlrelchk;
        SqlDatabase db;
        DataTable srch;
        DateTime _StartDate, _EndDate;
        private static DateTime _sessionEntryDate;
        private static string _StrSessionEntryDate;
        private int _MorningFuelSurvey = 0;
        private int _EveningFuelSurvey = 0;
        decimal ConsolidateId = 0M;
        private int workflowcount;
        private static readonly DateTime DeoPendingFrom = new DateTime(2026, 1, 1);
        private DateTime earliestPendingDeoDate;
        CommonModel model = new CommonModel();

        protected void Page_Load(object sender, EventArgs e)
        {

            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            //
            //if ((Session["DEODt"] == null && Session["mRoleID"].ToString().Trim() == "1") || (Session["EODDt"] == null && Session["mRoleID"].ToString().Trim() == "2"))
            //{
            //    mpeChange.Show();
            //}
            //if (Session["DEODt"] != null && Session["mRoleID"].ToString().Trim() == "1")
            //{
            //    txtDEOEntryDate.Text = Convert.ToDateTime(Session["DEODt"]).ToString();
            //}
            //else if (Session["EODDt"] != null && Session["mRoleID"].ToString().Trim() == "2")
            //{
            //    txtdate.Text = Convert.ToDateTime(Session["EODDt"]).ToString("dd-MMM-yyyy");
            //}
            if (!IsPostBack)
            {
                try
                {
                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsDashbord"]))
                    {
                        if (Session["EId"] != null)
                        {
                            auditorPanel.Visible = false;
                            Panel1.Visible = true;
                            BindReturnedCashpayout();
                            BindReturnedBankDrop();
                            BindReturnPhysicalInventory();
                            BindInvoiceInventory();
                            BindDEOSales();
                            BindOtherInventory();
                            BindPaperStatus();
                            BindReturnInventory();
                            BindCreditInventory();
                            DisplayLastEntry();
                            hdnwork.Value = workflowcount.ToString();
                            if (Session["mRoleID"].ToString().Trim() != "2")
                            {
                                pnlCreditStatus.Visible = true;
                                pnlBankReconsile.Visible = true;
                                BindCreditCardStatus();
                                BindBankReconsileStatus();
                            }
                            else { pnlCreditStatus.Visible = false; pnlBankReconsile.Visible = false; }
                            if (Session["mRoleID"] != null)
                            {
                                if (Session["mRoleID"].ToString().Trim() == "2" || (Session["stype"] != null && Session["stype"].ToString().Trim() == "2"))
                                {
                                    dvEOD.Style["display"] = "inline-block";
                                    dvEODLast.Style["display"] = "inline-block";

                                    dvDEOSalesEntry.Style["display"] = "none";
                                    dvDEOLastSalesEntry.Style["display"] = "none";
                                    dbind();

                                    ssvrPanel.Style["display"] = "none";
                                    gvDEAlert.Style["display"] = "inline-block";
                                    this.gvDEAlert.Visible = false;
                                    ssvrPanel.Visible = false;
                                }
                                else
                                {
                                    dvEOD.Style["display"] = "none";
                                    dvEODLast.Style["display"] = "none";
                                    this.gvDEAlert.Visible = true;
                                    ssvrPanel.Visible = true;
                                }
                            }
                            if (Session["SiteInfo"].ToString().Length > 10)
                                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='" + Session["VId"].ToString() + "' AND [SiteCode] IN(" + Session["SiteInfo"].ToString() + ") ORDER BY [SiteName]", "SiteName", "SiteCode");
                            else
                                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='" + Session["VId"].ToString() + "' AND [SiteCode] IN('" + Session["SiteInfo"].ToString() + "') ORDER BY [SiteName]", "SiteName", "SiteCode");
                            ddlSite.SelectedValue = Session["SId"].ToString();
                            if (ddlSite.Items.Count < 2)
                            {
                                ddlSite.Enabled = false;
                            }
                            else
                            {
                                ddlSite.Enabled = false;
                            }
                            ddlSite.SelectedValue.ToString();
                            if (Session["mRoleID"].ToString().Trim() == "1" || (Session["stype"] != null && Session["stype"].ToString() == "1"))
                            {
                                ssvrPanel.Style["display"] = "visible";
                                DateTime date = DateTime.Now.Date;
                                var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
                                var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
                                var result = new CommonProvider().GetSSVREODFileList(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString()).OrderByDescending(cc => cc.EODFileId).Take(31);
                                gvDEAlert.DataSource = result;
                                gvDEAlert.DataBind();
                                dvDEOLastSalesEntry.Style["display"] = "inline-block";
                                dvDEOSalesEntry.Style["display"] = "inline-block";
                                dvDEOLastSalesEntry.Visible = dvDEOSalesEntry.Visible = txtDEOLastEntryDate.Visible = txtDEOEntryDate.Visible = true;
                                string openDate = Session["DEODt"] == null ? txtDEOEntryDate.Text : Session["DEODt"].ToString();
                                if (BlocksNewDeoDate(openDate))
                                {
                                    Session["DEODt"] = null;
                                    txtDEOEntryDate.Text = "";
                                    string pendingOn = earliestPendingDeoDate == DateTime.MinValue ? "01-Jan-2026" : earliestPendingDeoDate.ToString("dd-MMM-yyyy");
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "deoPendingDate", "alert('DEO entries are still pending. The earliest pending date is " + pendingOn + ". Complete that date before starting a later date.');", true);
                                }
                                DEODateBind();
                                if (!string.IsNullOrWhiteSpace(txtDEOLastEntryDate.Text))
                                    _StrSessionEntryDate = txtDEOLastEntryDate.Text;
                                pendingInvoices.Style["display"] = "block";

                            }
                            sql = "";
                            if (!string.IsNullOrWhiteSpace(txtdate.Text))
                                _sessionEntryDate = Convert.ToDateTime(txtdate.Text);
                            BindFuelSurvey();
                            if (!string.IsNullOrWhiteSpace(txtdate.Text))
                            {
                                lblFSDate.Text = txtdate.Text;
                            }
                            else
                            {
                                lblFSDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                            }

                            if (Session["mRoleID"].ToString().Trim() == "2")
                            {
                                if (Session["EODDt"] != null) { txtdate.Text = Session["EODDt"].ToString(); }
                                if (!string.IsNullOrWhiteSpace(txtdate.Text))
                                    _sessionEntryDate = Convert.ToDateTime(txtdate.Text);

                                if (_MorningFuelSurvey > 0 && _EveningFuelSurvey > 0)
                                {
                                    BindFuelSurvey();
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('\"Fuel Servey Not Added\" Please Do It On Piority.');", true);
                                    return;
                                }

                            }

                            if (Session["mRoleID"].ToString().Trim() == "3")
                            {
                                auditorPanel.Visible = true;
                                ssvrPanel.Visible = false;
                                //Panel1.Visible = false;
                                BindInvoices();
                                dvEODLast.Visible = dvEOD.Visible = txtLastDate.Visible = txtdate.Visible = false;
                            }
                            if (Session["mRoleID"].ToString().Trim() == "1")
                            {
                                auditorPanel.Visible = true;
                                BindInvoices();
                                BindPendingInvoices();
                            }

                        }
                        else
                        {
                            Response.Redirect("../default.aspx");
                        }
                    }
                    else
                    {
                        dvDEOLastSalesEntry.Style["display"] = "block";
                        dvDEOSalesEntry.Style["display"] = "block";
                    }

                }
                catch (Exception ex)
                {
                    //Helpers.Logger.LogError(ex, "Dashboard");
                    throw ex;
                }
            }

        }
        void DisplayLastEntry()
        {
            srch = Query.ShowResult.FetchDataTable("EXEC usp_GetLastDateEntry '" + Session["SId"].ToString() + "','" + Session["mRoleID"].ToString() + "'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    if (Session["mRoleID"].ToString() == "1")
                    { txtDEOLastEntryDate.Text = srch.Rows[0]["SaleDate"].ToString(); }
                    if (Session["mRoleID"].ToString() == "2")
                    { txtLastDate.Text = srch.Rows[0]["SaleDate"].ToString(); }

                }
                else
                {
                }
            }
        }
        void BindReturnedCashpayout()
        {
            //List<CashPayoutModel> result = new CommonProvider().GetReturnedCashpayout();
            sql = "";
            sql = "EXEC [dbo].[usp_GetCurrentStatus] '" + Session["EId"].ToString() + "'," + Convert.ToInt32(Session["mRoleID"]) + ",'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvRejectedCashPayout.DataSource = dt;
                gvRejectedCashPayout.DataBind();
                workflowcount++;
            }
            else { rcp.Visible = false; }
        }
        void gvbind()
        {
            srch = PayrollQuery.ShowResult.FetchDataTable("SELECT [dbo].[udf_Emp]([EmpId]) AS [Employee],[ShiftName] [Shift],[ShiftTime] [Shift Time],[InTime] [In Time],[OutTime] [Out Time],[TotHrs] [Hours],Remark,CONVERT(Varchar(100),AttendanceDate,103)AttendanceDate  FROM [tbl_Attendance] WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND EmpId='" + Session["EId"].ToString() + "' and AttendanceDate='" + txtdate.Text + "'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    gvAtten.DataSource = srch;
                    gvAtten.DataBind();

                }
                else
                {
                    gvAtten.DataSource = gvAtten.EmptyDataText;
                    gvAtten.DataBind();
                }
                gvAtten.Dispose(); gvAtten = null;
            }
        }
        //void BindPaperStatus()
        //{
        //    sql = "";
        //    sql = "EXEC [dbo].[usp_GetAuditPaperStatusList] '" + Session["SId"].ToString() + "'";
        //    DataTable dt = Query.ShowResult.FetchDataTable(sql);
        //    if (dt.Rows.Count > 0)
        //    {
        //        gvPaperStatus.DataSource = dt;
        //        gvPaperStatus.DataBind();
        //    }
        //}
        void BindPaperStatus()
        {
            if (Session["SId"] == null)
                return;

            DataTable full = AuditDateGate.GetPaperWorkAuditStatus(Session["SId"].ToString());
            DateTime pending;
            if (AuditDateGate.TryGetEarliestPending(full, out pending))
            {
                ViewState["EarliestPendingAudit"] = pending.ToString("yyyy-MM-dd");
                AuditDateGate.Remember(Session["SId"].ToString(), pending);
            }
            else
            {
                ViewState["EarliestPendingAudit"] = "";
                AuditDateGate.Remember(Session["SId"].ToString(), null);
            }

            DataTable dt = AuditDateGate.Last30Days(full);
            gvPaperStatus.DataSource = dt;
            gvPaperStatus.DataBind();
        }

        protected void gvPaperStatus_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            if (e.Row.RowType != System.Web.UI.WebControls.DataControlRowType.DataRow)
                return;

            DataRowView row = e.Row.DataItem as DataRowView;
            if (row == null || !row.Row.Table.Columns.Contains("TransactionDate"))
                return;

            string earliest = Convert.ToString(ViewState["EarliestPendingAudit"]);
            DateTime rowDate;
            DateTime pendingDate;
            if (string.IsNullOrEmpty(earliest))
                return;
            if (!AuditDateGate.TryParseAuditDate(Convert.ToString(row["TransactionDate"]), out rowDate))
                return;
            if (!AuditDateGate.TryParseAuditDate(earliest, out pendingDate))
                return;
            if (rowDate.Date != pendingDate.Date)
                return;

            e.Row.BackColor = System.Drawing.Color.FromArgb(255, 243, 205);
            e.Row.ToolTip = AuditDateGate.PendingMessage(pendingDate);
        }
        void BindReturnedBankDrop()
        {
            //List<BankDropModel> result = new CommonProvider().GetReturnedBankDrop();
            sql = "";
            sql = "EXEC [dbo].[usp_GetCurrentStatusBankDrops] '" + Session["EId"].ToString() + "'," + Convert.ToInt32(Session["mRoleID"]) + ",'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvReturnedBankdrop.DataSource = dt;
                gvReturnedBankdrop.DataBind();
                workflowcount++;
            }
            else { rbp.Visible = false; }
        }
        void BindReturnPhysicalInventory()
        {
            //List<BankDropModel> result = new CommonProvider().GetReturnedBankDrop();
            sql = "";
            sql = "EXEC [dbo].[usp_GetPhysicalInventoryReturn] '" + Session["EId"].ToString() + "'," + Convert.ToInt32(Session["mRoleID"]) + ",'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvReturnPhysicalInventory.DataSource = dt;
                gvReturnPhysicalInventory.DataBind();
                workflowcount++;
            }
            else { rpi.Visible = false; }
        }
        void BindInvoiceInventory()
        {
            //List<BankDropModel> result = new CommonProvider().GetReturnedBankDrop();
            sql = "";
            sql = "EXEC [dbo].[usp_GetCurrentInvoiceStatus] '" + Session["EId"].ToString() + "'," + Convert.ToInt32(Session["mRoleID"]) + ",'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvInvoice.DataSource = dt;
                gvInvoice.DataBind();
                IV.Visible = true;
                workflowcount++;
            }
            else { IV.Visible = false; }
        }
        void BindDEOSales()
        {
            //List<BankDropModel> result = new CommonProvider().GetReturnedBankDrop();
            sql = "";
            sql = "EXEC [dbo].[usp_GetAuditDEOSalesList] '" + Session["EId"].ToString() + "'," + Convert.ToInt32(Session["mRoleID"]) + ",'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvdeosalesreturn.DataSource = dt;
                gvdeosalesreturn.DataBind();
                Div3.Visible = true;
                workflowcount++;
            }
            else { Div3.Visible = false; }
        }
        void BindCreditCardStatus()
        {
            //List<BankDropModel> result = new CommonProvider().GetReturnedBankDrop();
            sql = "";
            sql = "EXEC [dbo].[usp_GetCreditCardReconcileStatus]";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvCreditCardStatus.DataSource = dt;
                gvCreditCardStatus.DataBind();
            }
        }
        void BindBankReconsileStatus()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetBankReconsileStatus]'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                grvBankreconsile.DataSource = dt;
                grvBankreconsile.DataBind();
            }
        }
        void BindOtherInventory()
        {
            //List<BankDropModel> result = new CommonProvider().GetReturnedBankDrop();
            sql = "";
            sql = "EXEC [dbo].[usp_GetOtherInventoryReturn] '" + Session["EId"].ToString() + "'," + Convert.ToInt32(Session["mRoleID"]) + ",'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvReturnOtherInventory.DataSource = dt;
                gvReturnOtherInventory.DataBind();
                ROI.Visible = true;
                workflowcount++;
            }
            else { ROI.Visible = false; }
        }
        void BindReturnInventory()
        {
            //List<BankDropModel> result = new CommonProvider().GetReturnedBankDrop();
            sql = "";
            sql = "EXEC [dbo].[usp_GetReturnInvoice] '" + Session["EId"].ToString() + "'," + Convert.ToInt32(Session["mRoleID"]) + ",'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvReturnInvoice.DataSource = dt;
                gvReturnInvoice.DataBind();
                Div4.Visible = true;
                workflowcount++;
            }
            else { Div4.Visible = false; }
        }
        void BindCreditInventory()
        {

            sql = "";
            sql = "EXEC [dbo].[usp_GetCreditInvoice] '" + Session["EId"].ToString() + "'," + Convert.ToInt32(Session["mRoleID"]) + ",'" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvCreditInvoice.DataSource = dt;
                gvCreditInvoice.DataBind();
                Div5.Visible = true;
                workflowcount++;
            }
            else { Div5.Visible = false; }
        }
        //void BindFuelSale()
        //{

        //    sql = "";
        //    sql = "EXEC [dbo].[usp_GetFuelSaleAlert] '" + Session["EId"].ToString() + "'," + Convert.ToInt32(Session["mRoleID"]) + "";
        //    DataTable dt = Query.ShowResult.FetchDataTable(sql);
        //    if (dt.Rows.Count > 0)
        //    {
        //        gvFuelSale.DataSource = dt;
        //        gvFuelSale.DataBind();
        //        Div6.Visible = true;
        //    }
        //    else { Div6.Visible = false; }
        //}
        public decimal GetConsolidateId()
        {
            ConsolidateId = new ConsolidateProvider().GetConsolidateFileId(Session["EId"].ToString(), txtdate.Text, Session["SId"].ToString());
            return ConsolidateId;
        }
        public void BindInvoices()
        {
            //DateTime date = DateTime.Now.Date;
            //var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            //var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            //List<InvoiceModel> lstInvoice = new InvoiceProvider().GetInvoicesForAuditor(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString());
            //grdMonthlyInvoices.DataSource = lstInvoice;
            //grdMonthlyInvoices.DataBind();

            //DateTime date = DateTime.Now.Date;
            //var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            //var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            //List<InvoiceModel> lstInvoice = new InvoiceProvider().GetInvoicesForAuditor(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString());
            //grdMonthlyInvoices.DataSource = lstInvoice;
            //grdMonthlyInvoices.DataBind();

            sql = "";
            sql = "EXEC [dbo].[usp_GetInvoicesForAuditor] '" + Session["SId"].ToString() + "'";
            DataSet ds = Query.ShowResult.FetchDataSet(sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                grdMonthlyInvoices.DataSource = ds.Tables[0];
                grdMonthlyInvoices.DataBind();

            }
            else
            {
                grdMonthlyInvoices.DataSource = null;
                grdMonthlyInvoices.DataBind();
            }

        }
        void BindPendingInvoices()
        {
            sql = "";
            // Purchase Invoice
            sql = "EXEC [dbo].[usp_GetDEOInvoiceList] '" + txtDEOEntryDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            //Credit invoice
            sql = "EXEC [dbo].[usp_GetDEOCreditInvoiceList] '" + txtDEOEntryDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dtcredit = Query.ShowResult.FetchDataTable(sql);
            dt.Merge(dtcredit);
            // Return Invoice
            sql = "EXEC [dbo].[usp_GetDEOCreditReturnInvoiceList] '" + txtDEOEntryDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dtReturn = Query.ShowResult.FetchDataTable(sql);           
            dt.Merge(dtReturn);
            if (dt.Rows.Count > 0)
            {
                grdPendingInvoices.DataSource = dt;
                grdPendingInvoices.DataBind();

            }
        }
        void BindEntryStatus(DateTime TransactionDate)
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetEntryStatus] '" + TransactionDate.ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "'";
            DataSet ds = Query.ShowResult.FetchDataSet(sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvEntryStatus.DataSource = ds.Tables[0];
                gvEntryStatus.DataBind();

            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                gvDeoEntryStatus.DataSource = ds.Tables[1];
                gvDeoEntryStatus.DataBind();

            }
        }
        //private void BindPendingInvoices()
        //{
        //List<CommonModel> result = new CommonProvider().GetPendingInvoices();
        //    grdPendingInvoices.DataSource = result;
        //    grdPendingInvoices.DataBind();
        //}

        //public void BindInvoicesForDEO()
        //{
        //    DateTime date = DateTime.Now.Date;
        //    var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
        //    var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
        //    _siteId = Session["SId"].ToString();
        //    List<InvoiceModel> lstInvoice = new InvoiceProvider().GetInvoicesByStatus(firstDayOfMonth, lastDayOfMonth, 0);
        //    grdMonthlyInvoices.DataSource = lstInvoice;
        //    grdMonthlyInvoices.DataBind();
        //}
        //public void BindInvoicesForAuditor()
        //{
        //    DateTime date = DateTime.Now.Date;
        //    var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
        //    var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
        //    _siteId = Session["SId"].ToString();
        //    List<InvoiceModel> lstInvoice = new InvoiceProvider().GetInvoicesByStatus(firstDayOfMonth, lastDayOfMonth, 1);
        //    grdMonthlyInvoices.DataSource = lstInvoice;
        //    grdMonthlyInvoices.DataBind();
        //}
        //public string[] getChartData()
        //{
        //    string[] abc = new string[5];
        //    decimal TotFuel = 0M, TotTobacco = 0M, TotMilk = 0M, TotLotto = 0M, TotOther = 0M, SubTotal = 0M;
        //    ItemModel model = new ItemModel();
        //    DateTime date = DateTime.Now.Date;
        //    var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
        //    var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
        //    var fuelList = new CommonProvider().GetSalesDocVoucherTotalAmount(firstDayOfMonth, lastDayOfMonth, ItemCategoryEnum.Fuel, Session["SId"].ToString());
        //    var TobaccoList = new CommonProvider().GetDeoSalesDocVoucherTotalAmount(firstDayOfMonth, lastDayOfMonth, ItemCategoryEnum.Tobacco, Session["SId"].ToString());
        //    var LottoList = new CommonProvider().GetSalesDocVoucherTotalAmount(firstDayOfMonth, lastDayOfMonth, ItemCategoryEnum.Lotto, Session["SId"].ToString());
        //    var MilkList = new CommonProvider().GetSalesDocVoucherTotalAmount(firstDayOfMonth, lastDayOfMonth, ItemCategoryEnum.Milk, Session["SId"].ToString());
        //    var OtherList = new CommonProvider().GetSalesDocVoucherTotalAmount(firstDayOfMonth, lastDayOfMonth, ItemCategoryEnum.Other, Session["SId"].ToString());
        //    var TenderList = new CommonProvider().GetDeoTenderDocVoucherTotalAmount(firstDayOfMonth, lastDayOfMonth, ItemCategoryEnum.Tender, Session["SId"].ToString());
        //    TotFuel = fuelList.Sum(cc => cc.TotalAmount);
        //    TotTobacco = TobaccoList.Sum(cc => cc.TotalAmount);
        //    TotMilk = MilkList.Sum(cc => cc.TotalAmount);
        //    TotLotto = LottoList.Sum(cc => cc.TotalAmount);
        //    TotOther = LottoList.Sum(cc => cc.TotalAmount);
        //    SubTotal = TotFuel + TotLotto + TotMilk + TotTobacco + TotOther;
        //    if (SubTotal > 0)
        //    {
        //        //abc[0] = Math.Round((TotFuel * 100 / SubTotal)).ToString("0.00")+"%";
        //        //abc[1] = Math.Round((TotTobacco * 100 / SubTotal)).ToString("0.00") + "%";
        //        //abc[2] = Math.Round((TotLotto * 100 / SubTotal)).ToString("0.00") + "%";
        //        //abc[3] = Math.Round((TotMilk * 100 / SubTotal)).ToString("0.00") + "%";
        //        //abc[4] = Math.Round((TotOther * 100 / SubTotal)).ToString("0.00") + "%";
        //        abc[0] = Math.Round((TotFuel * 100 / SubTotal)).ToString("0.00");
        //        abc[1] = Math.Round((TotTobacco * 100 / SubTotal)).ToString("0.00");
        //        abc[2] = Math.Round((TotLotto * 100 / SubTotal)).ToString("0.00");
        //        abc[3] = Math.Round((TotMilk * 100 / SubTotal)).ToString("0.00");
        //        abc[4] = Math.Round((TotOther * 100 / SubTotal)).ToString("0.00");
        //    }
        //    else
        //    {
        //        abc[0] = "0";
        //        abc[1] = "0";
        //        abc[2] = "0";
        //        abc[3] = "0";
        //        abc[4] = "0";
        //    }
        //    lblTotalDonut.Text = SubTotal.ToString("0.00");// Math.Round((Convert.ToDouble(abc[0].Replace("%", "")) + Convert.ToDouble(abc[1].Replace("%", "")) + Convert.ToDouble(abc[2].Replace("%", "")) + Convert.ToDouble(abc[3].Replace("%", "")) + Convert.ToDouble(abc[4].Replace("%", "")))).ToString("0.00");


        //    return abc;
        //}

        //public void BindMonthlyFuelGrid()
        //{
        //    ItemModel model = new ItemModel();
        //    DateTime date = DateTime.Now.Date;
        //    var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
        //    var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
        //    var fuelList = new CommonProvider().GetSalesDocVoucherTotalAmount(firstDayOfMonth, lastDayOfMonth, ItemCategoryEnum.Fuel, Session["SId"].ToString());
        //    var TobaccoList = new CommonProvider().GetDeoSalesDocVoucherTotalAmount(firstDayOfMonth, lastDayOfMonth, ItemCategoryEnum.Tobacco, Session["SId"].ToString());
        //    var LottoList = new CommonProvider().GetSalesDocVoucherTotalAmount(firstDayOfMonth, lastDayOfMonth, ItemCategoryEnum.Lotto, Session["SId"].ToString());
        //    var MilkList = new CommonProvider().GetSalesDocVoucherTotalAmount(firstDayOfMonth, lastDayOfMonth, ItemCategoryEnum.Milk, Session["SId"].ToString());
        //    var TenderList = new CommonProvider().GetDeoTenderDocVoucherTotalAmount(firstDayOfMonth, lastDayOfMonth, ItemCategoryEnum.Tender, Session["SId"].ToString());
        //    var OtherList = new CommonProvider().GetSalesDocVoucherTotalAmount(firstDayOfMonth, lastDayOfMonth, ItemCategoryEnum.Other, Session["SId"].ToString());
        //    decimal fuelAmount, tobaccoAmount, lottoAmount, milkAmount, tenderAmount = 0M, otherAmount = 0M;
        //    fuelAmount = fuelList.Sum(cc => cc.TotalAmount);
        //    tobaccoAmount = TobaccoList.Sum(cc => cc.TotalAmount);
        //    lottoAmount = LottoList.Sum(cc => cc.TotalAmount);
        //    milkAmount = MilkList.Sum(cc => cc.TotalAmount);
        //    tenderAmount = TenderList.Sum(cc => cc.TotalAmount);
        //    otherAmount = OtherList.Sum(cc => cc.TotalAmount);
        //    if (fuelAmount > 0M)
        //        lblFuelSaleAmount.Text = "$ " + fuelAmount.ToString("#.##");
        //    else
        //        lblFuelSaleAmount.Text = "$ " + "0";
        //    if (tobaccoAmount > 0M)
        //        lblTobaccoSaleAmount.Text = "$ " + tobaccoAmount.ToString("#.##");
        //    else
        //        lblTobaccoSaleAmount.Text = "$ " + "0";
        //    if (lottoAmount > 0M)
        //        lblLottoSaleAmount.Text = "$ " + lottoAmount.ToString("#.##");
        //    else
        //        lblLottoSaleAmount.Text = "$ " + "0";
        //    if (milkAmount > 0M)
        //        lblMilkSaleAmount.Text = "$ " + milkAmount.ToString("#.##");
        //    else
        //        lblMilkSaleAmount.Text = "$ " + "0";
        //    if (tenderAmount > 0M)
        //        lblTenderSaleAmount.Text = "$ " + tenderAmount.ToString("#.##");
        //    else
        //        lblTenderSaleAmount.Text = "$ " + "0";

        //    if (otherAmount > 0M)
        //        lblOtherSaleAmount.Text = "$ " + otherAmount.ToString("#.##");
        //    else
        //        lblOtherSaleAmount.Text = "$ " + "0";
        //    lblGrandTotalOfSale.Text = "CAD " + (fuelAmount + tobaccoAmount + lottoAmount + milkAmount + tenderAmount + otherAmount).ToString("#.##");
        //    //lblOtherSaleAmount.Text = "$ 0";
        //    //gvFuel.DataSource = lst;
        //    //gvFuel.DataBind();
        //}
        //public void BindWeeklySale()
        //{
        //    ItemModel model = new ItemModel();
        //    DateTime date = DateTime.Now.Date;
        //    DateTime Firstday = date.AddDays(-(int)date.DayOfWeek);
        //    DateTime Endaday = Firstday.AddDays(6);
        //    var fuelList = new CommonProvider().GetSalesDocVoucherTotalAmount(Firstday, Endaday, ItemCategoryEnum.Fuel, Session["SId"].ToString());
        //    var TobaccoList = new CommonProvider().GetSalesDocVoucherTotalAmount(Firstday, Endaday, ItemCategoryEnum.Tobacco, Session["SId"].ToString());
        //    var LottoList = new CommonProvider().GetSalesDocVoucherTotalAmount(Firstday, Endaday, ItemCategoryEnum.Lotto, Session["SId"].ToString());
        //    var MilkList = new CommonProvider().GetSalesDocVoucherTotalAmount(Firstday, Endaday, ItemCategoryEnum.Milk, Session["SId"].ToString());
        //    var TenderList = new CommonProvider().GetSalesDocVoucherTotalAmount(Firstday, Endaday, ItemCategoryEnum.Tender, Session["SId"].ToString());
        //    decimal fuelAmount, tobaccoAmount, lottoAmount, milkAmount, tenderAmount = 0M;
        //    fuelAmount = fuelList.Sum(cc => cc.TotalAmount);
        //    tobaccoAmount = TobaccoList.Sum(cc => cc.TotalAmount);
        //    lottoAmount = LottoList.Sum(cc => cc.TotalAmount);
        //    milkAmount = MilkList.Sum(cc => cc.TotalAmount);
        //    tenderAmount = TenderList.Sum(cc => cc.TotalAmount);
        //    if (fuelAmount > 0M)
        //        lblGrossFuelDoll.Text = "$ " + fuelAmount.ToString("#.##");
        //    else
        //        lblGrossFuelDoll.Text = "$ " + "0";
        //    if (tobaccoAmount > 0M)
        //        lblTobaccoGross.Text = "$ " + tobaccoAmount.ToString("#.##");
        //    else
        //        lblTobaccoGross.Text = "$ " + "0";
        //    if (lottoAmount > 0M)
        //        lblLottoGross.Text = "$ " + lottoAmount.ToString("#.##");
        //    else
        //        lblLottoGross.Text = "$ " + "0";
        //    if (milkAmount > 0M)
        //        lblMilkGross.Text = "$ " + milkAmount.ToString("#.##");
        //    else
        //        lblMilkGross.Text = "$ " + "0";
        //    if (tenderAmount > 0M)
        //        lblTendetGross.Text = "$ " + tenderAmount.ToString("#.##");
        //    else
        //        lblTendetGross.Text = "$ " + "0";

        //    //gvFuel.DataSource = lst;
        //    //gvFuel.DataBind();
        //}
        public void BindFuelSurvey()
        {
            string morningSurveyLinkD, morningSurveyLinkG, eveningSurveyLinkD, eveningSurveyLinkG = string.Empty;
            decimal morningOurFuelPriceMD = 0M, morningOurFuelPriceMG = 0M, EveningOurFuelPriceED = 0M, eveningOurFuelPriceEG = 0M, morningCompetitorFulePriceMD = 0M;
            decimal morningCompetitorFulePriceMG = 0M, eveningCompetitorFulePriceEG = 0M, eveningCompetitorFulePriceED = 0M;
            var fuelSurveyResult = new CommonProvider().GetFuelSurveyByDay(_sessionEntryDate.Date, Session["SId"].ToString());
            morningOurFuelPriceMD = fuelSurveyResult.Where(cc => cc.SurveyShift == "Morning" && cc.SaleType == "Diesel").Select(cc => cc.OurPrice).FirstOrDefault();
            morningOurFuelPriceMG = fuelSurveyResult.Where(cc => cc.SurveyShift == "Morning" && cc.SaleType == "Gas").Select(cc => cc.OurPrice).FirstOrDefault();

            EveningOurFuelPriceED = fuelSurveyResult.Where(cc => cc.SurveyShift == "Evening" && cc.SaleType == "Diesel").Select(cc => cc.OurPrice).FirstOrDefault();
            eveningOurFuelPriceEG = fuelSurveyResult.Where(cc => cc.SurveyShift == "Evening" && cc.SaleType == "Gas").Select(cc => cc.OurPrice).FirstOrDefault();

            morningCompetitorFulePriceMD = fuelSurveyResult.Where(cc => cc.SurveyShift == "Morning" && cc.SaleType == "Diesel").Select(cc => cc.CompatitorPrice).FirstOrDefault();
            morningCompetitorFulePriceMG = fuelSurveyResult.Where(cc => cc.SurveyShift == "Morning" && cc.SaleType == "Gas").Select(cc => cc.CompatitorPrice).FirstOrDefault();

            eveningCompetitorFulePriceED = fuelSurveyResult.Where(cc => cc.SurveyShift == "Evening" && cc.SaleType == "Diesel").Select(cc => cc.CompatitorPrice).FirstOrDefault();
            eveningCompetitorFulePriceEG = fuelSurveyResult.Where(cc => cc.SurveyShift == "Evening" && cc.SaleType == "Gas").Select(cc => cc.CompatitorPrice).FirstOrDefault();

            morningSurveyLinkD = fuelSurveyResult.Where(cc => cc.SurveyShift == "Morning" && cc.SaleType == "Diesel").Select(cc => cc.SaleLink).FirstOrDefault();
            eveningSurveyLinkD = fuelSurveyResult.Where(cc => cc.SurveyShift == "Evening" && cc.SaleType == "Diesel").Select(cc => cc.SaleLink).FirstOrDefault();

            morningSurveyLinkG = fuelSurveyResult.Where(cc => cc.SurveyShift == "Morning" && cc.SaleType == "Gas").Select(cc => cc.SaleLink).FirstOrDefault();
            eveningSurveyLinkG = fuelSurveyResult.Where(cc => cc.SurveyShift == "Evening" && cc.SaleType == "Gas").Select(cc => cc.SaleLink).FirstOrDefault();

            if (morningSurveyLinkD != null)
            {
                lblMorMD.Text = morningSurveyLinkD;
                dvOkFS.Style["display"] = "visible";
                aMor.HRef = "../../FileUpload/" + morningSurveyLinkD;
                _MorningFuelSurvey = 1;
                lblOurMorningFuelPriceMD.Text = morningOurFuelPriceMD.ToString("#.##");
                lblCompetitorMorningPriceMD.Text = morningCompetitorFulePriceMD.ToString("#.##");
            }
            else
                dvOkFS.Style["display"] = "none";
            if (morningSurveyLinkG != null)
            {
                lblMorMG.Text = morningSurveyLinkG;
                dvOkMG.Style["display"] = "visible";
                aMor.HRef = "../../FileUpload/" + morningSurveyLinkG;
                _MorningFuelSurvey = 1;
                lblOurMorningFuelPriceMG.Text = morningOurFuelPriceMG.ToString("#.##");
                lblCompetitorMorningPriceMG.Text = morningCompetitorFulePriceMG.ToString("#.##");
            }
            else
                dvOkMG.Style["display"] = "none";

            if (eveningSurveyLinkD != null)
            {
                lblEveED.Text = eveningSurveyLinkD;
                dvOkFS2.Style["display"] = "visible";
                aEve.HRef = "../../FileUpload/" + eveningSurveyLinkD;
                _EveningFuelSurvey = 1;
                lblOurEveningFuelPriceED.Text = EveningOurFuelPriceED.ToString("#.##");
                lblCompetitorEveningPriceED.Text = eveningCompetitorFulePriceED.ToString("#.##");
            }
            else
                dvOkFS2.Style["display"] = "none";
            if (eveningSurveyLinkG != null)
            {
                lblEveEG.Text = eveningSurveyLinkG;
                dvOkEG.Style["display"] = "visible";
                aEve.HRef = "../../FileUpload/" + eveningSurveyLinkG;
                _EveningFuelSurvey = 1;
                lblOurEveningFuelPriceEG.Text = eveningOurFuelPriceEG.ToString("#.##");
                lblCompetitorEveningPriceEG.Text = eveningCompetitorFulePriceEG.ToString("#.##");
            }
            else
                dvOkEG.Style["display"] = "none";
        }
        public void BindEodAmountsGrid()
        {
            DateTime date = DateTime.Now.Date;
            var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            List<ConsolidateModel> result = new CommonProvider().GetEODsAmountByMonth(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString());

            gvEodsAmount.DataSource = result;
            gvEodsAmount.DataBind();
        }
        private DataTable MakeNamesTable()
        {
            DataTable namesTable = new DataTable("Names");

            DataColumn SaleDocDate = new DataColumn();
            SaleDocDate.DataType = System.Type.GetType("System.String");
            SaleDocDate.ColumnName = "SaleDocDate";
            namesTable.Columns.Add(SaleDocDate);

            DataColumn SiteId = new DataColumn();
            SiteId.DataType = System.Type.GetType("System.String");
            SiteId.ColumnName = "SiteId";
            namesTable.Columns.Add(SiteId);

            DataColumn SaleType = new DataColumn();
            SaleType.DataType = System.Type.GetType("System.String");
            SaleType.ColumnName = "SaleType";
            namesTable.Columns.Add(SaleType);
            //namesTable.Columns["BudgetHeadid"].Unique = true;

            DataColumn Status = new DataColumn();
            Status.DataType = System.Type.GetType("System.String");
            Status.ColumnName = "Status";
            namesTable.Columns.Add(Status);

            DataColumn InitiateComment = new DataColumn();
            InitiateComment.DataType = System.Type.GetType("System.String");
            InitiateComment.ColumnName = "InitiateComment";
            namesTable.Columns.Add(InitiateComment);

            DataColumn PendingSince = new DataColumn();
            PendingSince.DataType = System.Type.GetType("System.String");
            PendingSince.ColumnName = "PendingSince";
            namesTable.Columns.Add(PendingSince);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTable.Columns.Add(srno);

            return namesTable;
        }

        //void BinSaleCount()
        //{
        //    DateTime date = DateTime.Now.Date;
        //    DateTime firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
        //    DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
        //    List<SalesDocVoucherModel> fuelResult = new CommonProvider().GetSalesCountOnDashboard(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString(), ItemCategoryEnum.Fuel);
        //    List<SalesDocVoucherModel> milkResult = new CommonProvider().GetSalesCountOnDashboard(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString(), ItemCategoryEnum.Milk);
        //    List<SalesDocVoucherModel> lottoResult = new CommonProvider().GetSalesCountOnDashboard(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString(), ItemCategoryEnum.Lotto);
        //    List<SalesDocVoucherModel> tobaccoResult = new CommonProvider().GetSalesCountOnDashboard(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString(), ItemCategoryEnum.Tobacco);
        //    List<SalesDocVoucherModel> tenderResult = new CommonProvider().GetSalesCountOnDashboard(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString(), ItemCategoryEnum.Tender);
        //    List<SalesDocVoucherModel> otherResult = new CommonProvider().GetSalesCountOnDashboard(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString(), ItemCategoryEnum.Other);
        //    lblFuelCount.Text = "( " + fuelResult.Count.ToString() + " )";
        //    lblTobaccoCount.Text = "( " + tobaccoResult.Count.ToString() + " )";
        //    lblLottoCount.Text = "( " + lottoResult.Count.ToString() + " )";
        //    lblMilkCount.Text = "( " + milkResult.Count.ToString() + " )";
        //    lblTenderCount.Text = "( " + tenderResult.Count.ToString() + " )";
        //    lblOtherCount.Text = "( " + otherResult.Count.ToString() + " )";
        //}
        void PenApproval()
        {
            //DataTable srch = null;
            DataTable table;
            table = MakeNamesTable();
            //DataRow row;
            //row = table.NewRow();
            //row["SaleDocDate"] = "";
            //row["SiteId"] = "";
            //row["SaleType"] = "";
            //row["Status"] = "";
            //row["InitiateComment"] = "";
            //table.Rows.Add(row);
            DataTable dt7PenApp = Query.ShowResult.FetchDataTable("SELECT Convert(varchar,[SaleDocDate],106) AS [SaleDocDate],[dbo].[udf_Site]([SiteId]) AS [SiteNm],[SaleType],CASE WHEN [Status]=0 THEN [dbo].[udf_Designation](App1) WHEN [Status]=2 THEN [dbo].[udf_Designation](App2) WHEN [Status]=3 THEN [dbo].[udf_Designation](App3) WHEN [Status]=4 THEN [dbo].[udf_Designation](App4) WHEN [Status]=5 THEN [dbo].[udf_Designation](App5) END AS [Status],[InitiateComment],CASE WHEN [Status]=2 THEN Convert(varchar,[InitiateDate],106) WHEN [Status]=3 THEN Convert(varchar,[App2Date],106) WHEN [Status]=4 THEN Convert(varchar,[App3Date],106) WHEN [Status]=5 THEN Convert(varchar,[App4Date],106) END AS [PendingSince] FROM [tbl_EODFuel] WHERE Status<>'7' AND CompId='" + Session["VId"].ToString() + "' AND SaleDocDate<'" + DateTime.Now.AddDays(-7).ToString("dd-MMM-yyyy") + "' AND SiteId='" + Session["SId"].ToString() + "'");
            if (dt7PenApp != null)
            {
                foreach (DataRow rw in dt7PenApp.Rows)
                {
                    table.Rows.Add(rw["SaleDocDate"].ToString(), rw["SiteNm"].ToString(), rw["SaleType"].ToString(), rw["Status"].ToString(), rw["InitiateComment"].ToString(), rw["PendingSince"].ToString());
                }
                gvAfter7Pending.DataSource = dt7PenApp;
                gvAfter7Pending.DataBind();
                dt7PenApp.Dispose(); dt7PenApp.Clear(); dt7PenApp = null;
            }
            dt7PenApp = Query.ShowResult.FetchDataTable("SELECT Convert(varchar,[SaleDocDate],106) AS [SaleDocDate],[dbo].[udf_Site]([SiteId]) AS [SiteNm],[SaleType],CASE WHEN [Status]=0 THEN [dbo].[udf_Designation](App1) WHEN [Status]=2 THEN [dbo].[udf_Designation](App2) WHEN [Status]=3 THEN [dbo].[udf_Designation](App3) WHEN [Status]=4 THEN [dbo].[udf_Designation](App4) WHEN [Status]=5 THEN [dbo].[udf_Designation](App5) END AS [Status],[InitiateComment],CASE WHEN [Status]=2 THEN Convert(varchar,[InitiateDate],106) WHEN [Status]=3 THEN Convert(varchar,[App2Date],106) WHEN [Status]=4 THEN Convert(varchar,[App3Date],106) WHEN [Status]=5 THEN Convert(varchar,[App4Date],106) END AS [PendingSince] FROM [tbl_EODLotto] WHERE Status<>'7' AND CompId='" + Session["VId"].ToString() + "' AND SaleDocDate<'" + DateTime.Now.AddDays(-7).ToString("dd-MMM-yyyy") + "' AND SiteId='" + Session["SId"].ToString() + "'");
            if (dt7PenApp != null)
            {
                foreach (DataRow rw1 in dt7PenApp.Rows)
                {
                    table.Rows.Add(rw1["SaleDocDate"].ToString(), rw1["SiteNm"].ToString(), rw1["SaleType"].ToString(), rw1["Status"].ToString(), rw1["InitiateComment"].ToString(), rw1["PendingSince"].ToString());
                }
                dt7PenApp.Dispose(); dt7PenApp.Clear(); dt7PenApp = null;
            }
            dt7PenApp = Query.ShowResult.FetchDataTable("SELECT Convert(varchar,[SaleDocDate],106) AS [SaleDocDate],[dbo].[udf_Site]([SiteId]) AS [SiteNm],[SaleType],CASE WHEN [Status]=0 THEN [dbo].[udf_Designation](App1) WHEN [Status]=2 THEN [dbo].[udf_Designation](App2) WHEN [Status]=3 THEN [dbo].[udf_Designation](App3) WHEN [Status]=4 THEN [dbo].[udf_Designation](App4) WHEN [Status]=5 THEN [dbo].[udf_Designation](App5) END AS [Status],[InitiateComment],CASE WHEN [Status]=2 THEN Convert(varchar,[InitiateDate],106) WHEN [Status]=3 THEN Convert(varchar,[App2Date],106) WHEN [Status]=4 THEN Convert(varchar,[App3Date],106) WHEN [Status]=5 THEN Convert(varchar,[App4Date],106) END AS [PendingSince] FROM [tbl_EODMilk] WHERE Status<>'7' AND CompId='" + Session["VId"].ToString() + "' AND SaleDocDate<'" + DateTime.Now.AddDays(-7).ToString("dd-MMM-yyyy") + "' AND tbl_EODFuel.SiteId='" + Session["SId"].ToString() + "'");
            if (dt7PenApp != null)
            {
                foreach (DataRow rw2 in dt7PenApp.Rows)
                {
                    table.Rows.Add(rw2["SaleDocDate"].ToString(), rw2["SiteNm"].ToString(), rw2["SaleType"].ToString(), rw2["Status"].ToString(), rw2["InitiateComment"].ToString(), rw2["PendingSince"].ToString());
                }
                dt7PenApp.Dispose(); dt7PenApp.Clear(); dt7PenApp = null;
            }
            dt7PenApp = Query.ShowResult.FetchDataTable("SELECT Convert(varchar,[SaleDocDate],106) AS [SaleDocDate],[dbo].[udf_Site]([SiteId]) AS [SiteNm],[SaleType],CASE WHEN [Status]=0 THEN [dbo].[udf_Designation](App1) WHEN [Status]=2 THEN [dbo].[udf_Designation](App2) WHEN [Status]=3 THEN [dbo].[udf_Designation](App3) WHEN [Status]=4 THEN [dbo].[udf_Designation](App4) WHEN [Status]=5 THEN [dbo].[udf_Designation](App5) END AS [Status],[InitiateComment],CASE WHEN [Status]=2 THEN Convert(varchar,[InitiateDate],106) WHEN [Status]=3 THEN Convert(varchar,[App2Date],106) WHEN [Status]=4 THEN Convert(varchar,[App3Date],106) WHEN [Status]=5 THEN Convert(varchar,[App4Date],106) END AS [PendingSince] FROM [tbl_EODOther] WHERE Status<>'7' AND CompId='" + Session["VId"].ToString() + "' AND SaleDocDate<'" + DateTime.Now.AddDays(-7).ToString("dd-MMM-yyyy") + "' AND tbl_EODFuel.SiteId='" + Session["SId"].ToString() + "'");
            if (dt7PenApp != null)
            {
                foreach (DataRow rw3 in dt7PenApp.Rows)
                {
                    table.Rows.Add(rw3["SaleDocDate"].ToString(), rw3["SiteNm"].ToString(), rw3["SaleType"].ToString(), rw3["Status"].ToString(), rw3["InitiateComment"].ToString(), rw3["PendingSince"].ToString());
                }
                dt7PenApp.Dispose(); dt7PenApp.Clear(); dt7PenApp = null;
            }
            dt7PenApp = Query.ShowResult.FetchDataTable("SELECT Convert(varchar,[SaleDocDate],106) AS [SaleDocDate],[dbo].[udf_Site]([SiteId]) AS [SiteNm],[SaleType],CASE WHEN [Status]=0 THEN [dbo].[udf_Designation](App1) WHEN [Status]=2 THEN [dbo].[udf_Designation](App2) WHEN [Status]=3 THEN [dbo].[udf_Designation](App3) WHEN [Status]=4 THEN [dbo].[udf_Designation](App4) WHEN [Status]=5 THEN [dbo].[udf_Designation](App5) END AS [Status],[InitiateComment],CASE WHEN [Status]=2 THEN Convert(varchar,[InitiateDate],106) WHEN [Status]=3 THEN Convert(varchar,[App2Date],106) WHEN [Status]=4 THEN Convert(varchar,[App3Date],106) WHEN [Status]=5 THEN Convert(varchar,[App4Date],106) END AS [PendingSince] FROM [tbl_EODTobacco] WHERE Status<>'7' AND CompId='" + Session["VId"].ToString() + "' AND SaleDocDate<'" + DateTime.Now.AddDays(-7).ToString("dd-MMM-yyyy") + "' AND tbl_EODFuel.SiteId='" + Session["SId"].ToString() + "'");
            if (dt7PenApp != null)
            {
                foreach (DataRow rw4 in dt7PenApp.Rows)
                {
                    table.Rows.Add(rw4["SaleDocDate"].ToString(), rw4["SiteNm"].ToString(), rw4["SaleType"].ToString(), rw4["Status"].ToString(), rw4["InitiateComment"].ToString(), rw4["PendingSince"].ToString());
                }
                dt7PenApp.Dispose(); dt7PenApp.Clear(); dt7PenApp = null;
            }
            if (table.Rows.Count > 0)
            {
                gvAfter7Pending.DataSource = table;
                gvAfter7Pending.DataBind();
            }
            else
            {
                gvAfter7Pending.DataSource = gvAfter7Pending.EmptyDataText;
                gvAfter7Pending.DataBind();
            }

        }
        //void weekly()
        //{
        //    if (DateTime.Now.DayOfWeek.ToString().Trim() == "Monday")
        //    {
        //        _StartDate = DateTime.Now;
        //        _EndDate = DateTime.Now.AddDays(6);
        //    }
        //    else if (DateTime.Now.DayOfWeek.ToString().Trim() == "Tuesday")
        //    {
        //        _StartDate = DateTime.Now.AddDays(-1);
        //        _EndDate = DateTime.Now.AddDays(5);
        //    }
        //    else if (DateTime.Now.DayOfWeek.ToString().Trim() == "Wednesday")
        //    {
        //        _StartDate = DateTime.Now.AddDays(-2);
        //        _EndDate = DateTime.Now.AddDays(4);
        //    }
        //    else if (DateTime.Now.DayOfWeek.ToString().Trim() == "Thursday")
        //    {
        //        _StartDate = DateTime.Now.AddDays(-3);
        //        _EndDate = DateTime.Now.AddDays(3);
        //    }
        //    else if (DateTime.Now.DayOfWeek.ToString().Trim() == "Friday")
        //    {
        //        _StartDate = DateTime.Now.AddDays(-4);
        //        _EndDate = DateTime.Now.AddDays(2);
        //    }
        //    else if (DateTime.Now.DayOfWeek.ToString().Trim() == "Saturday")
        //    {
        //        _StartDate = DateTime.Now.AddDays(-5);
        //        _EndDate = DateTime.Now.AddDays(1);
        //    }
        //    else if (DateTime.Now.DayOfWeek.ToString().Trim() == "Sunday")
        //    {
        //        _StartDate = DateTime.Now.AddDays(-6);
        //        _EndDate = DateTime.Now;
        //    }

        //    sql = "";
        //    sql = "SELECT SUM([SoldQty]) AS [SoldQty],SUM([SoldAmt]) AS [SoldAmt]  FROM [tbl_EODFuelDetail] WHERE [SaleDocDate] BETWEEN '" + _StartDate.ToString("dd-MMM-yyyy") + "' AND '" + _EndDate.ToString("dd-MMM-yyyy") + "' AND [SiteId]='" + ddlSite.SelectedValue + "'";
        //    DataSet dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            //lblGrossFuelLtr.Text = dsresign.Tables[0].Rows[0]["SoldQty"].ToString();
        //            lblGrossFuelDoll.Text = dsresign.Tables[0].Rows[0]["SoldAmt"].ToString();
        //        }
        //        dsresign.Dispose();
        //    }

        //    sql = "";
        //    sql = "SELECT SUM([SoldAmt]) AS [SoldAmt]  FROM [tbl_EODTobaccoDetail] WHERE [SaleDocDate] BETWEEN '" + _StartDate.ToString("dd-MMM-yyyy") + "' AND '" + _EndDate.ToString("dd-MMM-yyyy") + "' AND [SiteId]='" + ddlSite.SelectedValue + "'";
        //    dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            lblTobaccoGross.Text = dsresign.Tables[0].Rows[0]["SoldAmt"].ToString();
        //        }
        //        dsresign.Dispose();
        //    }

        //    sql = "";
        //    sql = "SELECT SUM([SoldAmt]) AS [SoldAmt]  FROM [tbl_EODOtherDetail] WHERE [SaleDocDate] BETWEEN '" + _StartDate.ToString("dd-MMM-yyyy") + "' AND '" + _EndDate.ToString("dd-MMM-yyyy") + "' AND [SaleItem] IN('Gift Card','Phone Card')";
        //    dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            //  lblPhoneGiftGross.Text = dsresign.Tables[0].Rows[0]["SoldAmt"].ToString();
        //        }
        //        dsresign.Dispose();
        //    }

        //    sql = "";
        //    sql = "SELECT SUM([SoldAmt]) AS [SoldAmt]  FROM [tbl_EODLottodetail] WHERE [SaleDocDate] BETWEEN '" + _StartDate.ToString("dd-MMM-yyyy") + "' AND '" + _EndDate.ToString("dd-MMM-yyyy") + "' AND [SiteId]='" + ddlSite.SelectedValue + "'";
        //    dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            lblLottoGross.Text = dsresign.Tables[0].Rows[0]["SoldAmt"].ToString();
        //        }
        //        dsresign.Dispose();
        //    }

        //    sql = "";
        //    sql = "SELECT SUM([CStoreSale]) AS [SoldAmt]  FROM [tbl_CStore] WHERE [SaleDate] BETWEEN '" + _StartDate.ToString("dd-MMM-yyyy") + "' AND '" + _EndDate.ToString("dd-MMM-yyyy") + "' AND [SiteId]='" + ddlSite.SelectedValue + "'";
        //    dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            // lblCStoreGross.Text = dsresign.Tables[0].Rows[0]["SoldAmt"].ToString();
        //        }
        //        dsresign.Dispose();
        //    }
        //}
        void curSale()
        {
            double TotFuel = 0.00, TotTobacco = 0.00, TotMilk = 0.00, TotLotto = 0.00, TotOther = 0.00, SubTotal = 0.00;
            sql = "";
            //sql = "SELECT a.[SaleItem],SUM(a.[SoldAmt]) AS [DocCount]  FROM [tbl_EODFuelDetail] a INNER JOIN [tbl_EODFuel] b ON a.[SaleDocId]=b.[SaleDocId] WHERE ((b.Status<>7) OR b.[Status] IS NULL) AND b.[SaleDocDate]='" + DateTime.Now.ToString("dd-MMM-yyyy") + "' AND b.[SiteId]='" + ddlSite.SelectedValue + "' GROUP BY a.[SaleType],a.[SaleItem] HAVING SUM(a.[SoldQty])>0";
            sql = "SELECT a.[SaleItem],SUM(a.[SoldAmt]) AS [DocCount]  FROM [tbl_EODFuelDetail] a INNER JOIN [tbl_EODFuel] b ON a.[SaleDocId]=b.[SaleDocId] WHERE YEAR(b.[SaleDocDate])='" + DateTime.Now.ToString("yyyy") + "' AND MONTH(b.[SaleDocDate])='" + DateTime.Now.ToString("MM") + "' AND b.[SiteId]='" + ddlSite.SelectedValue + "' GROUP BY a.[SaleType],a.[SaleItem] HAVING SUM(a.[SoldQty])>0";//((b.Status<>7) OR b.[Status] IS NULL) AND
            DataSet dsresign = db.ExecuteDataSet(CommandType.Text, sql);
            //gvFuel.DataSource = dsresign.Tables[0];
            //gvFuel.DataBind();
            foreach (DataRow rw in dsresign.Tables[0].Rows)
            {
                TotFuel += Convert.ToDouble(rw["DocCount"].ToString());
            }
            dsresign.Dispose();


            sql = "";
            sql = "SELECT a.[SaleItem],SUM(a.[SoldAmt]) AS [DocCount]  FROM [tbl_EODTobaccoDetail] a INNER JOIN [tbl_EODTobacco] b ON a.[SaleDocId]=b.[SaleDocId] WHERE YEAR(b.[SaleDocDate])='" + DateTime.Now.ToString("yyyy") + "' AND MONTH(b.[SaleDocDate])='" + DateTime.Now.ToString("MM") + "' AND b.[SiteId]='" + ddlSite.SelectedValue + "'  GROUP BY a.[SaleType],a.[SaleItem] HAVING SUM(a.[SoldQty])>0";//a.[SaleType],
            dsresign = db.ExecuteDataSet(CommandType.Text, sql);
            //gvTobacco.DataSource = dsresign.Tables[0];
            //gvTobacco.DataBind();
            foreach (DataRow rw in dsresign.Tables[0].Rows)
            {
                TotTobacco += Convert.ToDouble(rw["DocCount"].ToString());
            }
            dsresign.Dispose();


            sql = "";
            sql = "SELECT a.[SaleItem],SUM(a.[SoldAmt]) AS [DocCount]  FROM [tbl_EODOtherDetail] a INNER JOIN [tbl_EODOther] b ON a.[SaleDocId]=b.[SaleDocId] WHERE YEAR(b.[SaleDocDate])='" + DateTime.Now.ToString("yyyy") + "' AND MONTH(b.[SaleDocDate])='" + DateTime.Now.ToString("MM") + "' AND b.[SiteId]='" + ddlSite.SelectedValue + "' GROUP BY a.[SaleType],a.[SaleItem] HAVING SUM(a.[SoldQty])>0";
            dsresign = db.ExecuteDataSet(CommandType.Text, sql);
            //gvOther.DataSource = dsresign.Tables[0];
            //gvOther.DataBind();
            foreach (DataRow rw in dsresign.Tables[0].Rows)
            {
                TotOther += Convert.ToDouble(rw["DocCount"].ToString());
            }
            dsresign.Dispose();



            sql = "";
            sql = "SELECT a.[SaleItem],SUM(a.[VendorPayout])+SUM(a.[LotteryPayout])+SUM(a.[SafeDrop]) AS [DocCount]  FROM [tbl_EODTenderDetail] a INNER JOIN [tbl_EODTender] b ON a.[SaleDocId]=b.[SaleDocId] WHERE YEAR(b.[SaleDocDate])='" + DateTime.Now.ToString("yyyy") + "' AND MONTH(b.[SaleDocDate])='" + DateTime.Now.ToString("MM") + "' AND b.[SiteId]='" + ddlSite.SelectedValue + "' GROUP BY a.[SaleType],a.[SaleItem] HAVING (SUM(a.[VendorPayout])+SUM(a.[LotteryPayout])+SUM(a.[SafeDrop]))>0";//a.[SaleType],
            dsresign = db.ExecuteDataSet(CommandType.Text, sql);
            //gvTender.DataSource = dsresign.Tables[0];
            //gvTender.DataBind();
            dsresign.Dispose();



            //sql = "";
            //sql = "SELECT a.[SaleItem],SUM(a.[SoldAmt]) AS [DocCount]  FROM [tbl_EODLottodetail] a INNER JOIN [tbl_EODLotto] b ON a.[SaleDocId]=b.[SaleDocId] WHERE YEAR(b.[SaleDocDate])='" + DateTime.Now.ToString("yyyy") + "' AND MONTH(b.[SaleDocDate])='" + DateTime.Now.ToString("MM") + "' AND b.[SiteId]='" + ddlSite.SelectedValue + "' GROUP BY a.[SaleType],a.[SaleItem] HAVING SUM(a.[SoldQty])>0";//a.[SaleType],
            //dsresign = db.ExecuteDataSet(CommandType.Text, sql);
            ////gvLotto.DataSource = dsresign.Tables[0];
            ////gvLotto.DataBind();
            //foreach (DataRow rw in dsresign.Tables[0].Rows)
            //{
            //    TotLotto += Convert.ToDouble(rw["DocCount"].ToString());
            //}
            //dsresign.Dispose();


            //sql = "";
            //sql = "SELECT a.[SaleItem],SUM(a.[SoldAmt]) AS [DocCount]  FROM [tbl_EODMilkdetail] a INNER JOIN [tbl_EODMilk] b ON a.[SaleDocId]=b.[SaleDocId] WHERE YEAR(b.[SaleDocDate])='" + DateTime.Now.ToString("yyyy") + "' AND MONTH(b.[SaleDocDate])='" + DateTime.Now.ToString("MM") + "' AND b.[SiteId]='" + ddlSite.SelectedValue + "'  GROUP BY a.[SaleType],a.[SaleItem] HAVING SUM(a.[SoldQty])>0";//a.[SaleType],
            //dsresign = db.ExecuteDataSet(CommandType.Text, sql);
            ////gvMilk.DataSource = dsresign.Tables[0];
            ////gvMilk.DataBind();
            //foreach (DataRow rw in dsresign.Tables[0].Rows)
            //{
            //    TotMilk += Convert.ToDouble(rw["DocCount"].ToString());
            //}
            //dsresign.Dispose();
            //SubTotal = TotFuel + TotLotto + TotMilk + TotTobacco + TotOther;
            //lblTotalDonut.Text = "CAD : " + SubTotal.ToString("0.00"); lblTotalDonut1.Text = "CAD : " + SubTotal.ToString("0.00");

        }
        //void appPending()
        //{
        //    sql = "";
        //    sql = "SELECT COUNT([SaleDocId]) AS [SaleDocId] FROM [tbl_EODFuel] WHERE (Status<>7)";
        //    DataSet dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    //gvFuel.DataSource = dsresign.Tables[0];
        //    //gvFuel.DataBind();
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            lblFuelCount.Text = "(" + dsresign.Tables[0].Rows[0]["SaleDocId"].ToString() + ")";
        //        }
        //        dsresign.Dispose();
        //    }

        //    sql = "";
        //    sql = "SELECT COUNT([SaleDocId]) AS [DocCount] FROM [tbl_EODTobacco] WHERE (Status<>7) ";
        //    dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            lblTobaccoCount.Text = "(" + dsresign.Tables[0].Rows[0]["DocCount"].ToString() + ")";
        //        }
        //        dsresign.Dispose();
        //    }
        //    sql = "";
        //    sql = "SELECT COUNT([SaleDocId]) AS [DocCount] FROM [tbl_EODOther] WHERE (Status<>7) ";
        //    dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            lblOtherCount.Text = "(" + dsresign.Tables[0].Rows[0]["DocCount"].ToString() + ")";
        //        }
        //        dsresign.Dispose();
        //    }
        //    sql = "";
        //    sql = "SELECT COUNT([SaleDocId]) AS [DocCount] FROM [tbl_EODTender] WHERE (Status<>7) ";
        //    dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            lblTenderCount.Text = "(" + dsresign.Tables[0].Rows[0]["DocCount"].ToString() + ")";
        //        }
        //        dsresign.Dispose();
        //    }

        //    sql = "";
        //    sql = "SELECT COUNT([SaleDocId]) AS [DocCount] FROM [tbl_EODLotto] WHERE (Status<>7) ";
        //    dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            lblLottoCount.Text = "(" + dsresign.Tables[0].Rows[0]["DocCount"].ToString() + ")";
        //        }
        //        dsresign.Dispose();
        //    }

        //    sql = "";
        //    sql = "SELECT COUNT([SaleDocId]) AS [DocCount] FROM [tbl_EODMilk] WHERE (Status<>7) ";
        //    dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            lblMilkCount.Text = "(" + dsresign.Tables[0].Rows[0]["DocCount"].ToString() + ")";
        //        }
        //        dsresign.Dispose();
        //    }
        //    sql = "";
        //    sql = "SELECT COUNT([TransactionDocId]) AS [DocCount]  FROM [tbl_EODCashOut] WHERE (Status<>7) ";
        //    dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            // lblCashPayOutCount.Text = "(" + dsresign.Tables[0].Rows[0]["DocCount"].ToString() + ")";
        //        }
        //        dsresign.Dispose();
        //    }
        //    sql = "";
        //    sql = "SELECT COUNT([SaleDocId]) AS [DocCount]  FROM [tbl_EODBankDrop] WHERE (Status<>7) ";
        //    dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            // lblBankDropCount.Text = "(" + dsresign.Tables[0].Rows[0]["DocCount"].ToString() + ")";
        //        }
        //        dsresign.Dispose();
        //    }
        //    sql = "";
        //    sql = "SELECT COUNT([SettlementId]) AS [DocCount]  FROM [tbl_SettlementAdvice] WHERE (Status<>7) ";
        //    dsresign = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (dsresign != null)
        //    {
        //        if (dsresign.Tables[0].Rows.Count > 0)
        //        {
        //            // lblSettlementCount.Text = "(" + dsresign.Tables[0].Rows[0]["DocCount"].ToString() + ")";
        //        }
        //        dsresign.Dispose();
        //    }

        //}

        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            //weekly();
            //curSale();

            //BindMonthlyFuelGrid();
            //BindWeeklySale();
            //BindEodAmountsGrid();
            //BinSaleCount();
            DateTime date = DateTime.Now.Date;
            var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            var result = new CommonProvider().GetSSVREODFileList(firstDayOfMonth, lastDayOfMonth, Session["SId"].ToString()).OrderByDescending(cc => cc.EODFileId).Take(31);
            gvDEAlert.DataSource = result;
            gvDEAlert.DataBind();
            Session["SId"] = ddlSite.SelectedValue.ToString();
        }

        protected void txtDEOEntryDate_TextChanged(object sender, EventArgs e)
        {
            if (txtDEOEntryDate.Text.Trim() != "")
            {
                if (BlocksNewDeoDate(txtDEOEntryDate.Text))
                {
                    txtDEOEntryDate.Text = "";
                    Session["DEODt"] = null;
                    string pendingOn = earliestPendingDeoDate == DateTime.MinValue ? "01-Jan-2026" : earliestPendingDeoDate.ToString("dd-MMM-yyyy");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('DEO entries are still pending. The earliest pending date is " + pendingOn + ". Complete that date before starting a later date.');", true);
                    return;
                }
                txtDEOEntryDate.BorderColor = System.Drawing.Color.DimGray;
                lblFSDate.Text = txtDEOEntryDate.Text;
                try
                {
                    DataTable dtssvr = Query.ShowResult.FetchDataTable("SELECT SaleDate FROM tbl_ConsolidateFile WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND SaleDate='" + txtDEOEntryDate.Text.Trim() + "'");
                    if (dtssvr.Rows.Count > 0)
                    {
                        if (Session["mRoleID"].ToString().Trim() == "1" || Session["stype"].ToString().Trim() == "1")
                        {
                            DataTable dtDEOEnty = Query.ShowResult.FetchDataTable("SELECT [EntryDate] FROM [Tbl_DEOEntryDate] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitBy]='" + Session["EId"].ToString() + "'");
                            if (dtDEOEnty != null)
                            {
                                if (dtDEOEnty.Rows.Count > 0)
                                {
                                    Query.ShowResult.DMLanguage("UPDATE [Tbl_DEOEntryDate] SET [EntryDate]='" + txtDEOEntryDate.Text + "' WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitBy]='" + Session["EId"].ToString() + "'");
                                }
                                else
                                {
                                    Query.ShowResult.DMLanguage("INSERT INTO [Tbl_DEOEntryDate]([CompId],[SiteId],[EntryDate],[InitBy]) VALUES('" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDEOEntryDate.Text + "','" + Session["EId"].ToString() + "')");
                                }
                                dtDEOEnty.Dispose(); dtDEOEnty.Clear(); dtDEOEnty = null;
                            }
                            else
                            {
                                txtDEOEntryDate.Text = "";
                            }
                            //Session["EODDt"] = txtDEOEntryDate.Text;
                            Session["DEODt"] = txtDEOEntryDate.Text;
                            sql = "";
                            sql = "SELECT TOP(1) GeneralComment  FROM [tbl_EODFile] WHERE [InitDate]='" + txtDEOEntryDate.Text + "' AND SiteId='" + Session["SId"].ToString() + "'";
                            DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
                            if (ds != null)
                            {
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    lblgcomment.Text = ds.Tables[0].Rows[0]["GeneralComment"].ToString();
                                }
                                else { lblgcomment.Text = ""; }
                                ds.Dispose(); ds.Clear(); ds = null;
                            }
                            else { lblgcomment.Text = ""; }
                        }
                    }
                    else
                    {
                        Session["DEODt"] = null;
                        txtDEOEntryDate.Focus();
                        txtDEOEntryDate.BorderColor = System.Drawing.Color.Red;
                        if (ViewState["date"] != null) { mpeChange.Show(); }
                        txtDEOEntryDate.Text = "";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('please select another date, selected date not consolidate by ssvr!...!');", true); return;
                    }
                }
                catch
                {
                    txtDEOEntryDate.Text = "";
                }
            }
            else
            {
                Session["DEODt"] = null;
                txtDEOEntryDate.Focus();
                txtDEOEntryDate.BorderColor = System.Drawing.Color.Red;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter entry date...!');", true); return;
            }
            BindPendingInvoices();
        }

        protected void lnkSelect(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            DateTime TransactionDate = Convert.ToDateTime(e.CommandArgument.ToString());
            BindEntryStatus(TransactionDate);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ModalView", "<script>$('#myModal').modal('show');</script>", false);
        }

        protected void txtdate_TextChanged(object sender, EventArgs e)
        {
            if (txtdate.Text.Trim() != "")
            {
                lblFSDate.Text = txtdate.Text;
                //Session["EODDt"] = txtdate.Text;
                DataTable dtPreviousDate = Query.ShowResult.FetchDataTable("SELECT top 1 SaleDocDate FROM tbl_ConsolidateFile  WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' ORDER BY SaleDocDate DESC");
                if (dtPreviousDate.Rows.Count > 0)
                {
                    DateTime dtprevious = Convert.ToDateTime(dtPreviousDate.Rows[0]["SaleDocDate"].ToString()).AddDays(1);
                    DateTime dtlastentry = Convert.ToDateTime(dtPreviousDate.Rows[0]["SaleDocDate"].ToString());
                    if (Convert.ToDateTime(txtdate.Text.Trim()) > dtlastentry)
                    {
                        if (Convert.ToInt32(hdnwork.Value) > 0)
                        {
                            txtdate.Text = "";
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please clear the pending workflows and then process the data for the next date.');", true);
                            return;
                        }
                    }
                    if (Convert.ToDateTime(txtdate.Text.Trim()) <= dtprevious)
                    {
                        txtdate.BorderColor = System.Drawing.Color.DimGray;
                        try
                        {
                            DataTable dtEnty = Query.ShowResult.FetchDataTable("SELECT [InitDate] FROM [tbl_EntryDate] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitBy]='" + Session["EId"].ToString() + "'");

                            if (dtEnty != null)
                            {
                                if (dtEnty.Rows.Count > 0)
                                {
                                    Query.ShowResult.DMLanguage("UPDATE [tbl_EntryDate] SET [InitDate]='" + txtdate.Text + "' WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitBy]='" + Session["EId"].ToString() + "'");
                                }
                                else
                                {
                                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EntryDate]([CompId],[SiteId],[InitDate],[InitBy]) VALUES('" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtdate.Text + "','" + Session["EId"].ToString() + "')");
                                }
                                dtEnty.Dispose(); dtEnty.Clear(); dtEnty = null;
                            }
                            else
                            {
                                txtdate.Text = "";
                            }
                            Session["EODDt"] = txtdate.Text;
                            _sessionEntryDate = Convert.ToDateTime(txtdate.Text);
                            BindFuelSurvey();
                            gvbind();
                        }
                        catch
                        {
                            txtdate.Text = "";
                        }
                        sql = "";
                        sql = "SELECT TOP(1) GeneralComment  FROM [tbl_EODFile] WHERE [InitDate]='" + txtdate.Text + "' AND SiteId='" + Session["SId"].ToString() + "'";
                        DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
                        if (ds != null)
                        {
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                lblgcomment.Text = ds.Tables[0].Rows[0]["GeneralComment"].ToString();
                            }
                            else { lblgcomment.Text = ""; }
                            ds.Dispose(); ds.Clear(); ds = null;
                        }
                        else { lblgcomment.Text = ""; }
                    }
                    else
                    {
                        Helpers.Logger.LogMessage("PreviousDate=" + dtprevious + "CurrectDate=" + Convert.ToDateTime(txtdate.Text.Trim()), "SSVR Date");
                        txtdate.Text = "";
                        Session["EODDt"] = null;
                        txtdate.Focus();
                        txtdate.BorderColor = System.Drawing.Color.Red;
                        if (ViewState["date"] != null) { mpeChange.Show(); }
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid Date Please change date...!');", true); return;
                    }
                }
                else
                {
                    Helpers.Logger.LogMessage(dtPreviousDate.Rows.Count.ToString(), "SSVR Date");
                    Session["EODDt"] = null;
                    txtdate.Focus();
                    txtdate.BorderColor = System.Drawing.Color.Red;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter entry date...!');", true); return;
                }

            }

        }
        protected void txtEntDate_TextChanged(object sender, EventArgs e)
        {
            if (Session["mRoleID"].ToString().Trim() == "2")
            {
                Session["EODDt"] = txtEntDate.Text;
                txtdate.Text = txtEntDate.Text;
                txtdate_TextChanged(null, null);
                mpeChange.Hide();
            }
            if (Session["mRoleID"].ToString().Trim() == "1")
            {
                Session["DEODt"] = txtEntDate.Text;
                txtDEOEntryDate.Text = txtEntDate.Text;
                txtDEOEntryDate_TextChanged(null, null);
                mpeChange.Hide();
            }
            ViewState["date"] = "1";
        }
        void dbind()
        {
            if (Session["mRoleID"].ToString().Trim() == "2")
            {
                DataTable dtEnty = Query.ShowResult.FetchDataTable("SELECT TOP(1) [LastUpdatedDate],[InitDate] FROM [tbl_EntryDate] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitBy]='" + Session["EId"].ToString() + "' and LastUpdatedDate is not null ORDER BY LastUpdatedDate DESC");
                if (dtEnty != null)
                {
                    if (dtEnty.Rows.Count > 0)
                    {
                        //txtdate.Text = Convert.ToDateTime(dtEnty.Rows[0]["InitDate"].ToString()).ToString("dd-MMM-yyyy");
                        if (string.IsNullOrWhiteSpace(txtdate.Text))
                        {
                            txtdate.Focus();
                            txtdate.BorderColor = System.Drawing.Color.Red;
                        }
                        else
                        {
                            txtdate.BorderColor = System.Drawing.Color.DimGray;
                            Session["EODDt"] = txtdate.Text;
                        }

                        //if (dtEnty.Rows[0]["LastUpdatedDate"].ToString().Trim() != "")
                        //    txtLastDate.Text = Convert.ToDateTime(dtEnty.Rows[0]["LastUpdatedDate"].ToString()).ToString("dd-MMM-yyyy");
                        //else
                        //    txtLastDate.Text = "";
                        DataTable dtFind = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitBy]='" + Session["EId"].ToString() + "' AND [InitDate]='" + txtdate.Text + "'");
                        if (dtFind != null)
                        {
                            if (dtFind.Rows.Count > 0)
                            {
                                //txtdate.Enabled = false;
                                DataTable dtEnable = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_ConsolidateFile] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitiateBy]='" + Session["EId"].ToString() + "' AND [SaleDate]='" + txtdate.Text + "'");
                                if (dtEnable != null)
                                {
                                    if (dtEnable.Rows.Count > 0)
                                    {
                                        Query.ShowResult.DMLanguage("UPDATE [tbl_EntryDate] SET [LastUpdatedDate]='" + dtEnable.Rows[0]["SaleDate"].ToString().Trim() + "' WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitBy]='" + Session["EId"].ToString() + "'");
                                        txtdate.Text = "";
                                        //txtdate.Enabled = true;
                                    }
                                    else
                                    {
                                        //txtdate.Enabled = false;
                                    }
                                    dtEnable.Dispose(); dtEnable.Clear(); dtEnable = null;
                                }
                                else
                                {
                                    //txtdate.Enabled = false;
                                }
                            }
                            else
                            {
                                txtdate.Text = "";
                                txtdate.Enabled = true;
                            }
                            dtFind.Dispose(); dtFind.Clear(); dtFind = null;
                        }
                        else
                        {
                            txtdate.Text = "";
                            txtdate.Enabled = true;
                        }

                    }
                    else
                    {
                        txtdate.Text = "";
                        txtdate.Enabled = true;
                    }
                    dtEnty.Dispose(); dtEnty.Clear(); dtEnty = null;
                }
                else
                {
                    txtdate.Text = "";
                    txtdate.Enabled = true;
                }
                //BindFuelSurvey();
                //Session["EODDt"] = txtdate.Text;
            }

        }
        private static bool SequentialDeoEntryCheckEnabled
        {
            get
            {
                string value = ConfigurationManager.AppSettings["SequentialDeoEntryCheck"];
                if (string.IsNullOrWhiteSpace(value))
                    return true;
                value = value.Trim();
                if (string.Equals(value, "false", StringComparison.OrdinalIgnoreCase) || value == "0")
                    return false;
                if (string.Equals(value, "true", StringComparison.OrdinalIgnoreCase) || value == "1")
                    return true;
                return true;
            }
        }

        private bool HasOpenDeoEntry(out DateTime earliestPending)
        {
            earliestPending = DateTime.MinValue;
            if (Session["SId"] == null)
                return false;

            string siteId = Session["SId"].ToString().Replace("'", "''");
            string pendingSql = @"
DECLARE @from date = '" + DeoPendingFrom.ToString("yyyy-MM-dd") + @"';
DECLARE @to date = '" + DateTime.Today.ToString("yyyy-MM-dd") + @"';
DECLARE @site varchar(50) = '" + siteId + @"';
;WITH work AS (
    SELECT CAST(SaleDate AS date) AS SaleDate
    FROM tbl_CStore WITH (NOLOCK)
    WHERE SiteId = @site AND CAST(SaleDate AS date) BETWEEN @from AND @to
    UNION
    SELECT CAST(SaleDate AS date)
    FROM tbl_ConsolidateFile WITH (NOLOCK)
    WHERE SiteId = @site AND CAST(SaleDate AS date) BETWEEN @from AND @to
),
pending AS (
    SELECT w.SaleDate
    FROM work w
    WHERE NOT EXISTS (
        SELECT 1 FROM tbl_CStorPark p WITH (NOLOCK)
        WHERE p.SiteId = @site AND CAST(p.SaleDocDate AS date) = w.SaleDate
    )
)
SELECT MIN(SaleDate) AS EarliestPending FROM pending";

            DataTable status = Query.ShowResult.FetchDataTable(pendingSql);
            if (status == null || status.Rows.Count == 0 || !status.Columns.Contains("EarliestPending"))
                return false;

            DateTime parsed;
            if (status.Rows[0]["EarliestPending"] == DBNull.Value || !TryParseEntryDate(Convert.ToString(status.Rows[0]["EarliestPending"]), out parsed))
                return false;

            earliestPending = parsed.Date;
            return true;
        }

        private bool BlocksNewDeoDate(string selectedText)
        {
            if (!SequentialDeoEntryCheckEnabled)
            {
                if (hdnwork != null)
                    hdnwork.Value = "0";
                if (hdnDeoCutoff != null)
                    hdnDeoCutoff.Value = "";
                return false;
            }

            DateTime earliestPending;
            bool pending = HasOpenDeoEntry(out earliestPending);
            earliestPendingDeoDate = earliestPending;
            if (hdnwork != null)
                hdnwork.Value = pending ? "1" : "0";
            if (hdnDeoCutoff != null)
                hdnDeoCutoff.Value = pending ? earliestPending.ToString("dd-MMM-yyyy") : "";
            if (!pending)
                return false;

            DateTime selected;
            if (!TryParseEntryDate(selectedText, out selected))
                return false;
            return selected.Date > earliestPending.Date;
        }

        private static bool TryParseEntryDate(string text, out DateTime date)
        {
            date = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(text))
                return false;
            text = text.Trim();
            return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out date)
                || DateTime.TryParse(text, out date);
        }

        void DEODateBind()
        {
            if (Session["mRoleID"].ToString().Trim() == "1")
            {
                DataTable dtDEOEnty = Query.ShowResult.FetchDataTable("SELECT [LastUpdatedDate],[EntryDate] FROM [Tbl_DEOEntryDate] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitBy]='" + Session["EId"].ToString() + "'");
                if (dtDEOEnty != null)
                {
                    if (dtDEOEnty.Rows.Count > 0)
                    {
                        //txtDEOEntryDate.Text = Convert.ToDateTime(dtDEOEnty.Rows[0]["EntryDate"].ToString()).ToString("dd-MMM-yyyy");
                        if (string.IsNullOrWhiteSpace(txtDEOEntryDate.Text))
                        {
                            txtDEOEntryDate.Focus();
                            txtDEOEntryDate.BorderColor = System.Drawing.Color.Red;
                        }
                        else
                        {
                            txtDEOEntryDate.BorderColor = System.Drawing.Color.DimGray;
                        }

                        //if (dtDEOEnty.Rows[0]["LastUpdatedDate"].ToString().Trim() != "")
                        //    txtDEOLastEntryDate.Text = Convert.ToDateTime(dtDEOEnty.Rows[0]["LastUpdatedDate"].ToString()).ToString("dd-MMM-yyyy");
                        //else
                        //    txtDEOLastEntryDate.Text = "";
                        DataTable dtFind = Query.ShowResult.FetchDataTable("SELECT SaleDocId FROM [tbl_CStore] WHERE CompId='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitiateBy]='" + Session["EId"].ToString() + "' AND [SaleDate]='" + txtdate.Text + "'");
                        if (dtFind != null)
                        {
                            if (dtFind.Rows.Count > 0)
                            {
                                //txtdate.Enabled = false;
                                DataTable dtEnable = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_CStore] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitiateBy]='" + Session["EId"].ToString() + "' AND [SaleDate]='" + txtdate.Text + "'");
                                if (dtEnable != null)
                                {
                                    if (dtEnable.Rows.Count > 0)
                                    {
                                        Query.ShowResult.DMLanguage("UPDATE [Tbl_DEOEntryDate] SET [LastUpdatedDate]='" + dtEnable.Rows[0]["SaleDate"].ToString().Trim() + "' WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [InitiateBy]='" + Session["EId"].ToString() + "'");
                                        txtdate.Text = "";
                                        //txtdate.Enabled = true;
                                    }
                                    else
                                    {
                                        //txtdate.Enabled = false;
                                    }
                                    dtEnable.Dispose(); dtEnable.Clear(); dtEnable = null;
                                }
                                else
                                {
                                    //txtdate.Enabled = false;
                                }
                            }
                            else
                            {
                                txtdate.Text = "";
                                txtdate.Enabled = true;
                            }
                            dtFind.Dispose(); dtFind.Clear(); dtFind = null;
                        }
                        else
                        {
                            txtdate.Text = "";
                            txtdate.Enabled = true;
                        }
                        //decimal salesDocId = new CommonProvider().GetSalesDocId(Session["EId"].ToString(), _siteId, Session["VId"].ToString(), Convert.ToDateTime(txtDEOEntryDate.Text));
                        //if (salesDocId > 0M)
                        //{
                        //    //txtDEOEntryDate.Enabled = false;
                        //    // txtDEOEntryDate.Text = Convert.ToDateTime(dtDEOEnty.Rows[0]["EntryDate"].ToString()).ToString("dd-MMM-yyyy");
                        //}
                        //else
                        //    txtDEOEntryDate.Text = "";
                        if (!string.IsNullOrWhiteSpace(txtDEOEntryDate.Text))
                        {
                            decimal cStoreId = new CSStoreProvider().GetCStoreId(Convert.ToDateTime(txtDEOEntryDate.Text), Session["SId"].ToString());
                            if (cStoreId > 0)
                            {
                                txtDEOEntryDate.Enabled = true;
                                txtDEOEntryDate.Text = string.Empty;
                            }
                            else
                            {
                                Session["DEODt"] = txtDEOEntryDate.Text;
                                //txtDEOEntryDate.Enabled = false;
                            }
                        }
                    }
                    else
                    {
                        txtDEOEntryDate.Text = "";
                        txtDEOEntryDate.Enabled = true;
                    }
                    dtDEOEnty.Dispose(); dtDEOEnty.Clear(); dtDEOEnty = null;
                }
                else
                {
                    txtDEOEntryDate.Text = "";
                    txtDEOEntryDate.Enabled = true;
                }
                //Session["EODDt"] = txtDEOEntryDate.Text;
                //Session["DEODt"] = txtDEOEntryDate.Text;

            }

        }
    }
}





