using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using PayrollDataAccess;
namespace IMS.EOD
{
    public partial class ConsolidateFile : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        static List<CashPayoutModel> _lstCashPayoutDetail = new List<CashPayoutModel>();
        private DateTime _sessionEntryDate = DateTime.Now;
        private string _sessionDt = "";
        static string _EmployeeId = string.Empty;
        decimal _CashPayoutId, _BankDropId, _ConsolidateFileId = 0M;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["VId"] == null)
                    {
                        txtDate.Text = Session["EODDt"].ToString();//DateTime.Now.ToString("dd-MMM-yyyy");
                        if (Session["mDesig"].ToString().Trim() == "1")
                        {
                            Data_Access.Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [DEO]='" + Session["EId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                        }
                        else
                        {
                            Data_Access.Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + Session["SId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                        }
                        if (Session["EId"].ToString() != string.Empty)
                            _EmployeeId = Session["EId"].ToString();
                        if (Session["EODDt"].ToString() != string.Empty)
                            _sessionEntryDate = Convert.ToDateTime(Session["EODDt"].ToString());
                        if (Session["EODDt"].ToString() != string.Empty)
                            _sessionDt = Session["EODDt"].ToString();

                        //_ConsolidateFileId = new ConsolidateProvider().GetConsolidateFileId(_EmployeeId, _sessionDt);


                        if (_ConsolidateFileId > 0M)
                        {
                            BindConsolidateRecordById();
                            DataTable dtNew = new DataTable();
                            DataColumn DocNm = new DataColumn("DocNm", typeof(string));
                            DocNm.ColumnName = "DocNm";
                            dtNew.Columns.Add(DocNm);
                            DataColumn DocFile = new DataColumn("DocFile", typeof(string));
                            DocFile.ColumnName = "DocFile";
                            dtNew.Columns.Add(DocFile);
                            dtNew.Rows.Add("EOD Reconsolidation", "Sale");
                            dtNew.Rows.Add("Fuel Sale", "Fuel");
                            //dtNew.Rows.Add("Tobacco Sale", "Tobacco");
                            dtNew.Rows.Add("Lotto Sale", "Lotto");
                            //dtNew.Rows.Add("Milk Sale", "Milk");
                            //dtNew.Rows.Add("WWF", "WWF");
                            dtNew.Rows.Add("Gift Card", "Gift Card");
                            //dtNew.Rows.Add("Phone Card", "Phone Card");
                            dtNew.Rows.Add("Purchase/Invoice", "Purchase/invoice");
                            dtNew.Rows.Add("Bank Drops", "Bank Drops");
                            dtNew.Rows.Add("Misc", "Misc");
                            dtNew.Rows.Add("Tobacco Front", "Tobacco Front");
                            dtNew.Rows.Add("Tobacco Back", "Tobacco Back");
                            dtNew.Rows.Add("E-CigBack", "E-CigBack");
                            dtNew.Rows.Add("E-Cig Front", "E-Cig Front");
                            dtNew.Rows.Add("Milk Physical", "Milk Physical");
                            dtNew.Rows.Add("WWF Inventory", "WWF Inventory");
                            dtNew.Rows.Add("Lotto Back", "Lotto Back");
                            dtNew.Rows.Add("Lotto Front", "Lotto Front");
                            gvCS1.DataSource = dtNew;
                            gvCS1.DataBind();
                            gvbind();
                            EODFileModel model = new EODFileModel();
                            model = new ConsolidateProvider().GetFuelandMerchandiseAmount(_EmployeeId, _sessionEntryDate, Session["SId"].ToString());
                            if (model != null)
                            {
                                lblFuelSaleAmount.Text = model.FuelSale.ToString("#.##");
                                lblMerchandise.Text = model.CStore.ToString("#.##");
                            }
                        }
                        else
                        {
                            _ConsolidateFileId = new ConsolidateProvider().GetConsolidateFileIdBYDate(_sessionDt, Session["SId"].ToString());
                            ViewState["_ConsolidateFileId"] = _ConsolidateFileId;
                            _CashPayoutId = new CashPayOutProvider().GetEodCashPayoutId(_EmployeeId, _sessionEntryDate, Session["SId"].ToString());
                            _BankDropId = new BankDropProvider().GetEodBankDropId(_EmployeeId, _sessionEntryDate, Session["SId"].ToString());
                            //if (_CashPayoutId > 0)
                            BindCashPayoutGrid();
                            string str = "CF" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                            txtDocNo.Text = new ConsolidateProvider().GenerateDocumentNoBySiteId(str);
                            DataTable dtNew = new DataTable();
                            DataColumn DocNm = new DataColumn("DocNm", typeof(string));
                            DocNm.ColumnName = "DocNm";
                            dtNew.Columns.Add(DocNm);
                            DataColumn DocFile = new DataColumn("DocFile", typeof(string));
                            DocFile.ColumnName = "DocFile";
                            dtNew.Columns.Add(DocFile);
                            dtNew.Rows.Add("EOD Reconsolidation", "Sale");
                            dtNew.Rows.Add("Fuel Sale", "Fuel");
                            //dtNew.Rows.Add("Tobacco Sale", "Tobacco");
                            dtNew.Rows.Add("Lotto Sale", "Lotto");
                            //dtNew.Rows.Add("Milk Sale", "Milk");
                            //dtNew.Rows.Add("WWF", "WWF");
                            dtNew.Rows.Add("Gift Card", "Gift Card");
                            //dtNew.Rows.Add("Phone Card", "Phone Card");
                            dtNew.Rows.Add("Purchase/Invoice", "Purchase/Invoice");
                            dtNew.Rows.Add("Bank Drops", "Bank Drops");
                            dtNew.Rows.Add("Misc", "Misc");
                            dtNew.Rows.Add("Tobacco Front", "Tobacco Front");
                            dtNew.Rows.Add("Tobacco Back", "Tobacco Back");
                            dtNew.Rows.Add("E-CigBack", "E-CigBack");
                            dtNew.Rows.Add("E-Cig Front", "E-Cig Front");
                            dtNew.Rows.Add("Milk Physical", "Milk Physical");
                            dtNew.Rows.Add("WWF Inventory", "WWF Inventory");
                            dtNew.Rows.Add("Lotto Back", "Lotto Back");
                            dtNew.Rows.Add("Lotto Front", "Lotto Front");
                            gvCS1.DataSource = dtNew;
                            gvCS1.DataBind();
                            EODFileModel model = new EODFileModel();
                            model = new ConsolidateProvider().GetFuelandMerchandiseAmount(_EmployeeId, _sessionEntryDate, Session["SId"].ToString());
                            if (model != null)
                            {
                                lblFuelSaleAmount.Text = model.FuelSale.ToString("#.##");
                                lblMerchandise.Text = model.CStore.ToString("#.##");
                            }
                            gvbind();
                        }
                    }

                    else
                    {
                        decimal id = 0M;
                        decimal.TryParse(Request.QueryString["VId"], out id);
                        _ConsolidateFileId = id;
                        BindConsolidateRecordById();
                        DataTable dtNew = new DataTable();
                        DataColumn DocNm = new DataColumn("DocNm", typeof(string));
                        DocNm.ColumnName = "DocNm";
                        dtNew.Columns.Add(DocNm);
                        DataColumn DocFile = new DataColumn("DocFile", typeof(string));
                        DocFile.ColumnName = "DocFile";
                        dtNew.Columns.Add(DocFile);
                        dtNew.Rows.Add("EOD Reconsolidation", "Sale");
                        dtNew.Rows.Add("Fuel Sale", "Fuel");
                        //dtNew.Rows.Add("Tobacco Sale", "Tobacco");
                        dtNew.Rows.Add("Lotto Sale", "Lotto");
                        //dtNew.Rows.Add("Milk Sale", "Milk");
                        //dtNew.Rows.Add("WWF", "WWF");
                        dtNew.Rows.Add("Gift Card", "Gift Card");
                        //dtNew.Rows.Add("Phone Card", "Phone Card");
                        dtNew.Rows.Add("Purchase/Invoice", "Purchase/Invoice");
                        dtNew.Rows.Add("Bank Drops", "Bank Drops");
                        dtNew.Rows.Add("Misc", "Misc");
                        dtNew.Rows.Add("Tobacco Front", "Tobacco Front");
                        dtNew.Rows.Add("Tobacco Back", "Tobacco Back");
                        dtNew.Rows.Add("E-CigBack", "E-CigBack");
                        dtNew.Rows.Add("E-Cig Front", "E-Cig Front");
                        dtNew.Rows.Add("Milk Physical", "Milk Physical");
                        dtNew.Rows.Add("WWF Inventory", "WWF Inventory");
                        dtNew.Rows.Add("Lotto Back", "Lotto Back");
                        dtNew.Rows.Add("Lotto Front", "Lotto Front");
                        gvCS1.DataSource = dtNew;
                        gvCS1.DataBind();
                        gvbind();
                    }
                    FillAttendanceStatus();
                    decimal totalCashPaid = 0;
                    foreach (GridViewRow rwgv in gvCS3.Rows)
                    {
                        Label lblDocNm3 = (Label)rwgv.FindControl("lblDocNm3");
                        Label lblDocFile3 = (Label)rwgv.FindControl("lblDocFile3");
                        if (lblDocNm3.Text.Trim() == "Total Cash Paid")
                        {
                            lblDocFile3.Text = totalCashPaid.ToString();
                        }
                        else
                        {
                            totalCashPaid += Convert.ToDecimal(lblDocFile3.Text);
                        }
                    }
                    //BindPendingInvoices();
                }

                else { Response.Redirect("../default.aspx"); }
            }
        }
        private string PhysicalInventoryStatus()
        {
            string str = "";
            DataTable srchdt = Data_Access.Query.ShowResult.FetchDataTable("EXEC usp_GetPhysicalInventoryStatus '" + Session["SId"].ToString() + "','" + txtDate.Text + "'");
            if (srchdt.Rows.Count > 0)
            {
                string[] itemsToCheck = { "CigBack", "CigFront", "LottoBack", "LottoFront", "Tobacco_Backoff", "Tobacco_FontOffice", "Milk", "WWF" };
                foreach (string item in itemsToCheck)
                {
                    bool itemFound = srchdt.AsEnumerable()
                                              .Any(row => row.Field<string>("Status") == item);
                    if (!itemFound)
                    {
                        str=" Please Save Physical Inventory Of " + item;
                        return str;
                    }
                }
            }
            else { str = "Please Save Physical Inventory Data"; }
            return str;
        }
        //void BindPendingInvoices()
        //{
        //    sql = "";
        //    sql = "EXEC [dbo].[usp_GetDEOInvoiceList] '" + txtDate.Text + "'";
        //    DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
        //    if (dt.Rows.Count > 0)
        //    {
        //        grdPendingInvoices.DataSource = dt;
        //        grdPendingInvoices.DataBind();

        //    }
        //}
        public void FillAttendanceStatus()
        {
            try
            {

                sql = "EXEC usp_GetAttendanceStatus '" + Session["SId"].ToString() + "','" + Session["EODDt"].ToString() + "'";
                DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    gvCS4.DataSource = dt;
                    gvCS4.DataBind();
                }
                foreach (GridViewRow rwgv in gvCS4.Rows)
                {
                    HtmlGenericControl dvattendance = (HtmlGenericControl)rwgv.FindControl("dvattendance");
                    HtmlGenericControl dvattendancew = (HtmlGenericControl)rwgv.FindControl("dvattendancew");
                    HiddenField hfEmpId = (HiddenField)rwgv.FindControl("hfEmpId");
                    if (!string.IsNullOrEmpty(hfEmpId.Value))
                    {
                        dvattendance.Style["display"] = "inline-block";
                    }
                    else
                    { dvattendancew.Style["display"] = "inline-block"; }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public void BindCashPayoutGrid()
        {
            decimal actualBankDrops = 0M, cashCADBankDrop = 0M, totalCashChequeBankDrops = 0M, chequeAmount = 0M;
            var result = new ConsolidateProvider().GetCashPayoutForGridById(_CashPayoutId, _EmployeeId, _sessionEntryDate, Session["SId"].ToString());
            var bankdropResult = new ConsolidateProvider().GetBankDropDetails(_BankDropId, _EmployeeId, _sessionEntryDate, Session["SId"].ToString());
            if (bankdropResult != null)
            {
                actualBankDrops = bankdropResult.ActualBankDropAmount;
            }

            DataTable dtNewCash = new DataTable();
            DataColumn DocNmCash = new DataColumn("DocNmCash", typeof(string));
            DocNmCash.ColumnName = "DocNmCash";
            dtNewCash.Columns.Add(DocNmCash);
            DataColumn DocFileCash = new DataColumn("DocFileCash", typeof(string));
            DocFileCash.ColumnName = "DocFileCash";
            dtNewCash.Columns.Add(DocFileCash);
            if (result != null)
            {
                if (result.CashPayOutFromTill > 0M)
                    dtNewCash.Rows.Add("Cash Payout(Drawer)", result.CashPayOutFromTill);
                else
                    dtNewCash.Rows.Add("Cash Payout(Drawer)", "0.00");
                if (result.CashPayoutFromDrawer > 0M)
                    dtNewCash.Rows.Add("Safe Payout", result.CashPayoutFromDrawer);
                else
                    dtNewCash.Rows.Add("Safe Payout", "0.00");
                if (result.CashLottoPayOutFromTill > 0M)
                    dtNewCash.Rows.Add("Lotto Payout", result.CashLottoPayOutFromTill);
                else
                    dtNewCash.Rows.Add("Lotto Payout", "0.00");
                if (result.CashPaidToEmployee > 0M)
                    dtNewCash.Rows.Add("Third parties/employee Payout", result.CashPaidToEmployee);
                else
                    dtNewCash.Rows.Add("Third parties/employee Payout", "0.00");
                if (result.CashPaidToManagement > 0M)
                    dtNewCash.Rows.Add("Management Payout", result.CashPaidToManagement);
                else
                    dtNewCash.Rows.Add("Management Payout", "0.00");
                if (result.GiftCertificateUSDollar > 0M)
                    dtNewCash.Rows.Add("Gift Certificate", result.GiftCertificateUSDollar);
                else
                    dtNewCash.Rows.Add("Gift Certificate", "0.00");
                if (result.CashShortAddedChange > 0M)
                    dtNewCash.Rows.Add("Cash Short/Added", result.CashShortAddedChange);
                else
                    dtNewCash.Rows.Add("Cash Short/Added", "0.00");
                if (result.GrandTotalCashPaid > 0M)
                    dtNewCash.Rows.Add("Total Cash Paid", result.GrandTotalCashPaid);
                else
                    dtNewCash.Rows.Add("Total Cash Paid", "0.00");

                gvCS3.DataSource = dtNewCash;
                gvCS3.DataBind();
            }

            DataTable dtNewSD = new DataTable();
            DataColumn DocNmSD = new DataColumn("DocNmSD", typeof(string));
            DocNmSD.ColumnName = "DocNmSD";
            dtNewSD.Columns.Add(DocNmSD);
            DataColumn DocFileSD = new DataColumn("DocFileSD", typeof(string));
            DocFileSD.ColumnName = "DocFileSD";
            dtNewSD.Columns.Add(DocFileSD);
            if (result != null)
            {
                if (result.CashRecieved > 0M)
                    dtNewSD.Rows.Add("Cash Received", result.CashRecieved);
                else
                    dtNewSD.Rows.Add("Cash Received", "0.00");
                if (result.AvailableCashToDepositInBank > 0M)
                    dtNewSD.Rows.Add("Available Bank Drops", result.AvailableCashToDepositInBank);
                else
                    dtNewSD.Rows.Add("Available Bank Drops", "0.00");
            }
            if (bankdropResult != null)
            {
                actualBankDrops = bankdropResult.CashDetailList.Sum(cc => cc.CashCAD) + bankdropResult.ChequeDetailList.Sum(cc => cc.ChequeAmount);
                cashCADBankDrop = bankdropResult.CashDetailList.Sum(cc => cc.CashCAD);
                totalCashChequeBankDrops = actualBankDrops;// + bankdropResult.ChequeDetailList.Sum(cc => cc.ChequeAmount);
                chequeAmount = bankdropResult.ChequeDetailList.Sum(cc => cc.ChequeAmount);
                if (bankdropResult.ActualBankDropAmount > 0M)
                    dtNewSD.Rows.Add("Actual Bank Drop", bankdropResult.ActualBankDropAmount);
                else
                    dtNewSD.Rows.Add("Actual Bank Drop", "0.00");
                if (chequeAmount > 0M)
                    dtNewSD.Rows.Add("Cheque BankDrops", chequeAmount);
                else
                    dtNewSD.Rows.Add("Cheque BankDrops", "0.00");
                if (cashCADBankDrop > 0M)
                    dtNewSD.Rows.Add("Cash BankDrops", cashCADBankDrop);
                else
                    dtNewSD.Rows.Add("Cash BankDrops", "0.00");
                if (totalCashChequeBankDrops > 0M)
                    dtNewSD.Rows.Add("Total Cash/Cheque BankDrops", totalCashChequeBankDrops);
                else
                    dtNewSD.Rows.Add("Total Cash/Cheque BankDrops", "0.00");
                gvCS2.DataSource = dtNewSD;
                gvCS2.DataBind();
            }

        }

        public void BindConsolidateRecordById()
        {
            decimal actualBankDrops, totalCashChequeBankDrops = 0M;
            var result = new ConsolidateProvider().GetConsolidateRecordById(_ConsolidateFileId, Session["SId"].ToString());
            actualBankDrops = result.ActualBankDrop;
            txtDate.Text = result.SaleDate;
            //if(result.SaleDate!="")
            //txtDate_TextChanged(null, null);
            ddlSite.SelectedValue = result.SiteId;
            Data_Access.Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + result.SiteId + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
            lblFuelSaleAmount.Text = result.FuelSaleAmount.ToString("#.##");
            lblMerchandise.Text = result.MerchandiseAmount.ToString("#.##");
            txtDocNo.Text = result.SaleDocId;
            DataTable dtNewCash = new DataTable();
            DataColumn DocNmCash = new DataColumn("DocNmCash", typeof(string));
            DocNmCash.ColumnName = "DocNmCash";
            dtNewCash.Columns.Add(DocNmCash);
            DataColumn DocFileCash = new DataColumn("DocFileCash", typeof(string));
            DocFileCash.ColumnName = "DocFileCash";
            dtNewCash.Columns.Add(DocFileCash);

            DataTable dtNewSD = new DataTable();
            DataColumn DocNmSD = new DataColumn("DocNmSD", typeof(string));
            DocNmSD.ColumnName = "DocNmSD";
            dtNewSD.Columns.Add(DocNmSD);
            DataColumn DocFileSD = new DataColumn("DocFileSD", typeof(string));
            DocFileSD.ColumnName = "DocFileSD";
            dtNewSD.Columns.Add(DocFileSD);
            if (result != null)
            {
                if (result.CashPaid > 0M)
                    dtNewCash.Rows.Add("Cash Payout", result.CashPaid);
                else
                    dtNewCash.Rows.Add("Cash Payout", "0.00");

                if (result.CashPayoutFromDrawer > 0M)
                    dtNewCash.Rows.Add("Safe Payout", result.CashPayoutFromDrawer);
                else
                    dtNewCash.Rows.Add("Safe Payout", "0.00");

                if (result.LottoPayout > 0M)
                    dtNewCash.Rows.Add("Lotto Payout", result.LottoPayout);
                else
                    dtNewCash.Rows.Add("Lotto Payout", "0.00");

                if (result.ThirdPartyEmpPO > 0M)
                    dtNewCash.Rows.Add("Third parties/employee Payout", result.ThirdPartyEmpPO);
                else
                    dtNewCash.Rows.Add("Third parties/employee Payout", "0.00");

                if (result.MgtPO > 0M)
                    dtNewCash.Rows.Add("Management Payout", result.MgtPO);
                else
                    dtNewCash.Rows.Add("Management Payout", "0.00");
                if (result.GiftCertificateUSDollar > 0M)
                    dtNewCash.Rows.Add("Gift Certificate", result.GiftCertificateUSDollar);
                else
                    dtNewCash.Rows.Add("Gift Certificate", "0.00");
                if (result.CashShortAddedChange > 0M)
                    dtNewCash.Rows.Add("Cash Short/Added", result.CashShortAddedChange);
                else
                    dtNewCash.Rows.Add("Cash Short/Added", "0.00");
                if (result.CashPaid > 0M)
                    dtNewCash.Rows.Add("Total Cash Paid", result.CashPaid);
                else
                    dtNewCash.Rows.Add("Total Cash Paid", "0.00");

                gvCS3.DataSource = dtNewCash;
                gvCS3.DataBind();

                if (result.CashReceived > 0M)
                    dtNewSD.Rows.Add("Cash Received", result.CashReceived);
                else
                    dtNewSD.Rows.Add("Cash Received", "0.00");

                if (result.AvailBankDrop > 0M)
                    dtNewSD.Rows.Add("Available Bank Drop", result.AvailBankDrop);
                else
                    dtNewSD.Rows.Add("Available Bank Drop", "0.00");

                totalCashChequeBankDrops = actualBankDrops;

                if (result.ActualBankDrop > 0M)
                    dtNewSD.Rows.Add("Actual Bank Drop", result.ActualBankDrop);
                else
                    dtNewSD.Rows.Add("Actual Bank Drop", "0.00");
                dtNewSD.Rows.Add("Total Cash/Cheque BankDrops", totalCashChequeBankDrops);

                gvCS2.DataSource = dtNewSD;
                gvCS2.DataBind();
                btnSubmit.Visible = false;
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //if (ViewState["maketable"] != null)
            //{
            DataTable dt = new DataTable();
            dt = Data_Access.Query.ShowResult.FetchDataTable("EXEC Get_CheckUSDReceive '" + Session["SId"].ToString() + "','" + Convert.ToDateTime(txtDate.Text) + "'");
            if(dt.Rows.Count==0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please save usd receive before consolidate');", true);
                return;
            }
            string str = PhysicalInventoryStatus();
            if (str != "")
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('" + str + "');", true);
                return;
            }
            if(gvCS3.Rows.Count==0)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please Save Cashpayout Details');", true);
                return;
            }
            if (gvCS2.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please Save BankDrop Details');", true);
                return;
            }
            ConsolidateModel consolidateModel = new ConsolidateModel();
            if (txtDate.Text.Trim() != "")
            {
                if (gvCS4.Rows.Count > 0)
                {
                    sql = "";
                    sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='ConsolidateFile' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
                    DataReader = db.ExecuteReader(CommandType.Text, sql);
                    if (DataReader.Read())
                    {
                        arr.Add(DataReader.GetValue(5).ToString().Trim());
                        arr.Add(DataReader.GetValue(6).ToString().Trim());
                        arr.Add(DataReader.GetValue(7).ToString().Trim());
                        arr.Add(DataReader.GetValue(8).ToString().Trim());
                        arr.Add(DataReader.GetValue(9).ToString().Trim());
                        arr.Add(DataReader.GetValue(10).ToString().Trim());
                        arr.Add(DataReader.GetValue(14).ToString().Trim());
                        arr.Add(DataReader.GetValue(15).ToString().Trim());

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Approval authority details not filled. Contact Administrator.');", true);
                        return;
                    }                    
                    DataReader.Close();
                    if (ViewState["_ConsolidateFileId"] != null)
                    {
                        consolidateModel.ConsolidateFileId = Convert.ToInt32(ViewState["_ConsolidateFileId"]);
                    }
                    else { consolidateModel.ConsolidateFileId = _ConsolidateFileId; }
                    contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                    contran.Open();
                    SqlTransaction tran = contran.BeginTransaction("mytran");

                    string EODRecon = "", FuelS = "", TobaccoS = "", LottoS = "", MilkS = "", WWF = "", GiftC = "", PhoneC = "", Purchases = "", BankD = "", MiscS = "", TobaccoF = "", TobaccoB = "", ECigBack = "", ECigFront = "", MilkPhy = "", WWFIn = "", LottoF = "", LottoB = "";
                    foreach (GridViewRow rw in gvCS1.Rows)
                    {
                        HiddenField hfOk = (HiddenField)rw.FindControl("hfOk");
                        HtmlGenericControl dvOk = (HtmlGenericControl)rw.FindControl("dvOk");
                        if (dvOk.Style["display"] == "inline-block")
                        {
                            if (hfOk.Value.Trim() == "Sale")
                            {
                                EODRecon = hfOk.Value;
                                consolidateModel.EODReconsolidation = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Fuel")
                            {
                                FuelS = hfOk.Value;
                                consolidateModel.FuelSale = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Tobacco")
                            {
                                TobaccoS = hfOk.Value;
                                consolidateModel.TobaccoSale = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Lotto")
                            {
                                LottoS = hfOk.Value;
                                consolidateModel.LottoSale = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Milk")
                            {
                                MilkS = hfOk.Value;
                                consolidateModel.MilkSale = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "WWF")
                            {
                                WWF = hfOk.Value;
                                consolidateModel.WWFSale = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Gift Card")
                            {
                                GiftC = hfOk.Value;
                                consolidateModel.GiftSale = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Phone Card")
                            {
                                PhoneC = hfOk.Value;
                                consolidateModel.PhoneSale = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Purchase/invoice")
                            {
                                Purchases = hfOk.Value;
                                consolidateModel.PurchaseSale = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Bank Drops")
                            {
                                BankD = hfOk.Value;
                                consolidateModel.BankSale = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Misc")
                            {
                                MiscS = hfOk.Value;
                                consolidateModel.MiscSale = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Tobacco Front")
                            {
                                TobaccoF = hfOk.Value;
                                consolidateModel.TobbacoF = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Tobacco Back")
                            {
                                TobaccoB = hfOk.Value;
                                consolidateModel.TobbacoB = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "E-CigBack")
                            {
                                ECigBack = hfOk.Value;
                                consolidateModel.E_CigBack = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "E-Cig Front")
                            {
                                ECigFront = hfOk.Value;
                                consolidateModel.E_CigFront = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Milk Physical")
                            {
                                MilkPhy = hfOk.Value;
                                consolidateModel.MilkPhy = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "WWF Inventory")
                            {
                                WWFIn = hfOk.Value;
                                consolidateModel.WWFInv = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Lotto Back")
                            {
                                LottoB = hfOk.Value;
                                consolidateModel.LottoBack = hfOk.Value;
                            }
                            else if (hfOk.Value.Trim() == "Lotto Front")
                            {
                                LottoF = hfOk.Value;
                                consolidateModel.LottoFront = hfOk.Value;
                            }
                        }
                    }

                    string VPO = "0", LPO = "0", CP = "0", SPO = "0", TPPO = "0", MPO = "0", shortage = "0", gift = "0";
                    decimal vendorPayout, cashPayoutFromDrawer, storePurchasePO, lottoPayout, thirdPartyEmpPO, mgtPO, cashPaid = 0M, giftCertificate = 0M, shortAddedAMount = 0M;
                    foreach (GridViewRow rw2 in gvCS3.Rows)
                    {
                        Label lblDocNm3 = (Label)rw2.FindControl("lblDocNm3");
                        Label lblDocFile3 = (Label)rw2.FindControl("lblDocFile3");
                        if (lblDocNm3.Text.Trim() == "Cash Payout")
                        {
                            VPO = lblDocFile3.Text;
                            decimal.TryParse(lblDocFile3.Text, out vendorPayout);
                            consolidateModel.VendorPayout = vendorPayout;
                        }
                        else if (lblDocNm3.Text.Trim() == "Safe Payout")
                        {
                            SPO = lblDocFile3.Text;
                            decimal.TryParse(lblDocFile3.Text, out cashPayoutFromDrawer);
                            consolidateModel.CashPayoutFromDrawer = cashPayoutFromDrawer;
                        }
                        else if (lblDocNm3.Text.Trim() == "Lotto Payout")
                        {
                            LPO = lblDocFile3.Text;
                            decimal.TryParse(lblDocFile3.Text, out lottoPayout);
                            consolidateModel.LottoPayout = lottoPayout;
                        }
                        else if (lblDocNm3.Text.Trim() == "Third parties/employee Payout")
                        {
                            TPPO = lblDocFile3.Text;
                            decimal.TryParse(lblDocFile3.Text, out thirdPartyEmpPO);
                            consolidateModel.ThirdPartyEmpPO = thirdPartyEmpPO;
                        }
                        else if (lblDocNm3.Text.Trim() == "Management Payout")
                        {
                            MPO = lblDocFile3.Text;
                            decimal.TryParse(lblDocFile3.Text, out mgtPO);
                            consolidateModel.MgtPO = mgtPO;
                        }
                        else if (lblDocNm3.Text.Trim() == "Total Cash Paid")
                        {
                            CP = lblDocFile3.Text;
                            decimal.TryParse(lblDocFile3.Text, out cashPaid);
                            consolidateModel.CashPaid = cashPaid;
                        }
                        else if (lblDocNm3.Text.Trim() == "Gift Certificate")
                        {

                            gift = lblDocFile3.Text;
                            decimal.TryParse(lblDocFile3.Text, out giftCertificate);
                            consolidateModel.GiftCertificateUSDollar = giftCertificate;
                        }
                        else if (lblDocNm3.Text.Trim() == "Cash Short/Added")
                        {
                            shortage = lblDocFile3.Text;
                            decimal.TryParse(lblDocFile3.Text, out shortAddedAMount);
                            consolidateModel.CashShortAddedChange = shortAddedAMount;
                        }

                    }
                    string CR = "0", ABD = "0", ActBD, grandTotal = "0";
                    decimal cashReceived, availBankDrop, actualBankDrop, grandTotalBankDrops = 0M;
                    foreach (GridViewRow rw in gvCS2.Rows)
                    {
                        Label lblDocNm2 = (Label)rw.FindControl("lblDocNm2");
                        Label lblDocFile2 = (Label)rw.FindControl("lblDocFile2");
                        if (lblDocNm2.Text.Trim() == "Cash Received")
                        {
                            CR = lblDocFile2.Text.Trim() != "" ? lblDocFile2.Text : "0";
                            decimal.TryParse(lblDocFile2.Text, out cashReceived);
                            consolidateModel.CashReceived = cashReceived;
                        }
                        else if (lblDocNm2.Text.Trim() == "Available Bank Drops")
                        {
                            ABD = lblDocFile2.Text.Trim() != "" ? lblDocFile2.Text : "0";
                            decimal.TryParse(lblDocFile2.Text, out availBankDrop);
                            consolidateModel.AvailBankDrop = availBankDrop;
                        }
                        else if (lblDocNm2.Text.Trim() == "Actual Bank Drop")
                        {
                            ActBD = lblDocFile2.Text.Trim() != "" ? lblDocFile2.Text : "0";
                            decimal.TryParse(lblDocFile2.Text, out actualBankDrop);
                            consolidateModel.ActualBankDrop = actualBankDrop;
                        }
                        else if (lblDocNm2.Text.Trim() == "Total Cash/Cheque BankDrops")
                        {
                            grandTotal = lblDocFile2.Text.Trim() != "" ? lblDocFile2.Text : "0";
                            decimal.TryParse(lblDocFile2.Text, out grandTotalBankDrops);
                        }
                    }
                    decimal fuelSaleAmount, merchandise = 0M;
                    consolidateModel.InitiateDate = DateTime.Now;
                    consolidateModel.InitiateBy = Session["EId"].ToString();
                    consolidateModel.CompId = Session["VId"].ToString();
                    consolidateModel.SiteId = Session["SId"].ToString();
                    consolidateModel.SaleDocId = txtDocNo.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(txtDate.Text))
                    {
                        consolidateModel.SaleDate = txtDate.Text.Trim();
                        consolidateModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
                    }

                    consolidateModel.Status = 2;
                    decimal.TryParse(lblFuelSaleAmount.Text, out fuelSaleAmount);
                    decimal.TryParse(lblMerchandise.Text, out merchandise);
                    consolidateModel.FuelSaleAmount = fuelSaleAmount;
                    consolidateModel.MerchandiseAmount = merchandise;
                    consolidateModel.App1 = arr[0].ToString();
                    consolidateModel.App2 = arr[1].ToString();
                    consolidateModel.App3 = arr[2].ToString();
                    var msgCode =  new ConsolidateProvider().SaveUpdateConsolidateFile(consolidateModel);
                    UpdateLastEntry();
                    Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + " & forwarded to next level!!" + "')</script>");
                    btnSubmit.Style["display"] = "none";
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please save attendance before consolidate');", true);
                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true);
            }
            //}
        }
        private  void UpdateLastEntry()
        {
            Query.ShowResult.DMLanguage("INSERT INTO [tbl_EntryDate]([CompId],[SiteId],[InitDate],[InitBy]) VALUES('" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + Session["EId"].ToString() + "')");
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            gvbind();
        }

        void gvbind()
        {
            DataTable srchdt = null;
            if (Session["VId"] != null && Session["SId"] != null)
            {
                srchdt = Data_Access.Query.ShowResult.FetchDataTable("SELECT COUNT(1) FROM [tbl_ConsolidateFile] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [SaleDate]='" + txtDate.Text + "'");
                if (srchdt != null)
                {
                    if (Convert.ToInt32(srchdt.Rows[0][0]) > 0)
                    {
                        btnSubmit.Style["display"] = "none";
                    }
                    else
                    {
                        btnSubmit.Style["display"] = "inline-block";
                    }
                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                }
            }
            else
            {
                return;
            }
            foreach (GridViewRow rwgv in gvCS1.Rows)
            {
                HtmlGenericControl dvOk = (HtmlGenericControl)rwgv.FindControl("dvOk");
                dvOk.Style["display"] = "none";
            }
            srchdt = Data_Access.Query.ShowResult.FetchDataTable("SELECT [CashPayOutFromTill],[CashLottoPayOutFromTill],[TotalPayout],[CashRecieved],[CashPaidToStorePurchase],[CashPaidToEmployee],[CashPaidToManagement] FROM [tbl_EODCashOut] WHERE [InitiateBy]='" + Session["EId"].ToString() + "' and SiteId='"+ Session["SId"].ToString() + "' AND [TransactionDocDate]='" + txtDate.Text + "'");
            if (srchdt != null)
            {
                if (srchdt.Rows.Count > 0)
                {
                    double totCashSum = 0.00;
                    foreach (GridViewRow rwgv in gvCS3.Rows)
                    {
                        Label lblDocNm3 = (Label)rwgv.FindControl("lblDocNm3");
                        Label lblDocFile3 = (Label)rwgv.FindControl("lblDocFile3");
                        if (lblDocNm3.Text.Trim() == "Cash Payout")
                        {
                            lblDocFile3.Text = srchdt.Rows[0]["CashPayOutFromTill"].ToString().Trim();
                            totCashSum = totCashSum + Convert.ToDouble(srchdt.Rows[0]["CashPayOutFromTill"].ToString().Trim() != "" ? srchdt.Rows[0]["CashPayOutFromTill"].ToString() : "0.000");
                        }
                        else if (lblDocNm3.Text.Trim() == "Store Purchase Payout")
                        {
                            lblDocFile3.Text = srchdt.Rows[0]["CashPaidToStorePurchase"].ToString().Trim();
                            totCashSum = totCashSum + Convert.ToDouble(srchdt.Rows[0]["CashPaidToStorePurchase"].ToString().Trim() != "" ? srchdt.Rows[0]["CashPaidToStorePurchase"].ToString() : "0.000");
                        }
                        else if (lblDocNm3.Text.Trim() == "Lotto Payout")
                        {
                            lblDocFile3.Text = srchdt.Rows[0]["CashLottoPayOutFromTill"].ToString().Trim();
                            totCashSum = totCashSum + Convert.ToDouble(srchdt.Rows[0]["CashLottoPayOutFromTill"].ToString().Trim() != "" ? srchdt.Rows[0]["CashLottoPayOutFromTill"].ToString() : "0.000");
                        }
                        else if (lblDocNm3.Text.Trim() == "Third parties/employee Payout")
                        {
                            lblDocFile3.Text = srchdt.Rows[0]["CashPaidToEmployee"].ToString().Trim();
                            totCashSum = totCashSum + Convert.ToDouble(srchdt.Rows[0]["CashPaidToEmployee"].ToString().Trim() != "" ? srchdt.Rows[0]["CashPaidToEmployee"].ToString() : "0.000");
                        }
                        else if (lblDocNm3.Text.Trim() == "Management Payout")
                        {
                            lblDocFile3.Text = srchdt.Rows[0]["CashPaidToManagement"].ToString().Trim();
                            totCashSum = totCashSum + Convert.ToDouble(srchdt.Rows[0]["CashPaidToManagement"].ToString().Trim() != "" ? srchdt.Rows[0]["CashPaidToManagement"].ToString() : "0.000");
                        }
                        else if (lblDocNm3.Text.Trim() == "Total Cash Paid")
                        {
                            lblDocFile3.Text = srchdt.Rows[0]["TotalPayout"].ToString().Trim();
                            totCashSum = totCashSum + Convert.ToDouble(srchdt.Rows[0]["TotalPayout"].ToString().Trim() != "" ? srchdt.Rows[0]["TotalPayout"].ToString() : "0.000");
                            ViewState["_totCashSum"] = srchdt.Rows[0]["TotalPayout"].ToString().Trim();
                            //lblDocFile3.Text = Convert.ToDecimal(srchdt.Rows[0]["CashPaidToManagement"]) + Convert.ToDecimal(srchdt.Rows[0]["TotalPayout"]) + Convert.ToDecimal(srchdt.Rows[0]["CashPaidToEmployee"]) + Convert.ToDecimal(srchdt.Rows[0]["CashLottoPayOutFromTill"]) + Convert.ToDecimal(srchdt.Rows[0]["CashPaidToStorePurchase"]) + Convert.ToDecimal(srchdt.Rows[0]["CashPayOutFromTill"]).ToString();
                        }

                    }
                    foreach (GridViewRow rw in gvCS2.Rows)
                    {
                        Label lblDocNm2 = (Label)rw.FindControl("lblDocNm2");
                        Label lblDocFile2 = (Label)rw.FindControl("lblDocFile2");
                        if (lblDocNm2.Text.Trim() == "Cash Receipt")
                        {
                            lblDocFile2.Text = srchdt.Rows[0]["CashReceived"].ToString().Trim();
                            ViewState["_CashReceived"] = srchdt.Rows[0]["CashReceived"].ToString().Trim();
                        }
                        //else if (lblDocNm2.Text.Trim() == "Available Bank Drops")
                        //{
                        //    if (ViewState["_totCashSum"] != null && ViewState["_CashReceived"] != null)
                        //    {
                        //        lblDocFile2.Text = (Convert.ToDouble(ViewState["_CashReceived"].ToString().Trim() != "" ? ViewState["_CashReceived"].ToString() : "0.00") - Convert.ToDouble(ViewState["_totCashSum"].ToString().Trim() != "" ? ViewState["_totCashSum"].ToString() : "0.00")).ToString("0.00");
                        //    }
                        //    else
                        //    {
                        //        lblDocFile2.Text = "0.00";
                        //    }
                        //    //lblDocFile2.Text = (totCashSum - Convert.ToDouble(ViewState["_CashReceived"].ToString().Trim() != "" ? ViewState["_CashReceived"].ToString() : "0.000")).ToString("0.000");
                        //}
                    }

                }
                else
                {
                    foreach (GridViewRow rwgv in gvCS3.Rows)
                    {
                        Label lblDocFile3 = (Label)rwgv.FindControl("lblDocFile3");
                        lblDocFile3.Text = "";
                    }
                }
                srchdt.Dispose(); srchdt.Clear(); srchdt = null;
            }
            //srchdt = Query.ShowResult.FetchDataTable("SELECT [CashCAD]+[CashUSD] AS [CashCAD] FROM [tbl_EODBankDropDetailB] WHERE  [SaleDocDate]='" + txtDate.Text + "'");//[InitiateBy]='" + Session["EId"].ToString() + "' AND
            srchdt = Data_Access.Query.ShowResult.FetchDataTable("SELECT SUM([CashCAD]) AS [CashCAD] FROM(SELECT [CashCAD]+[CashUSD] AS [CashCAD] FROM [tbl_EODBankDropDetailB] WHERE  [SaleDocDate]='" + txtDate.Text + "'  UNION ALL  SELECT SUM([ChequeAmt]) AS [CashCAD] FROM [tbl_EODBankDropDetailA] WHERE  [SaleDocDate]='" + txtDate.Text + "') b");
            if (srchdt != null)
            {
                if (srchdt.Rows.Count > 0)
                {
                    foreach (GridViewRow rw in gvCS2.Rows)
                    {
                        Label lblDocNm2 = (Label)rw.FindControl("lblDocNm2");
                        Label lblDocFile2 = (Label)rw.FindControl("lblDocFile2");
                        if (lblDocNm2.Text.Trim() == "Actual Bank Drops")
                        {
                            lblDocFile2.Text = srchdt.Rows[0]["CashCAD"].ToString();
                        }
                    }
                }
                else
                {
                    foreach (GridViewRow rw in gvCS2.Rows)
                    {
                        Label lblDocNm2 = (Label)rw.FindControl("lblDocNm2");
                        Label lblDocFile2 = (Label)rw.FindControl("lblDocFile2");
                        if (lblDocNm2.Text.Trim() == "Actual Bank Drops")
                        {
                            lblDocFile2.Text = "";
                        }
                    }
                }
            }
            if (Request.QueryString["VId"] == null)
            {
                srchdt = Data_Access.Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "'");
                if (srchdt != null)
                {
                    foreach (DataRow rw in srchdt.Rows)
                    {
                        foreach (GridViewRow rwgv in gvCS1.Rows)
                        {
                            HtmlGenericControl dvOk = (HtmlGenericControl)rwgv.FindControl("dvOk");
                            HiddenField hfOk = (HiddenField)rwgv.FindControl("hfOk");
                            if (hfOk.Value.Trim() == rw["SaleType"].ToString().Trim())
                            {
                                dvOk.Style["display"] = "inline-block";
                            }
                        }
                    }
                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                }
            }
            else
            {
                srchdt = Data_Access.Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "'");
                if (srchdt != null)
                {
                    foreach (DataRow rw in srchdt.Rows)
                    {
                        foreach (GridViewRow rwgv in gvCS1.Rows)
                        {
                            HtmlGenericControl dvOk = (HtmlGenericControl)rwgv.FindControl("dvOk");
                            HiddenField hfOk = (HiddenField)rwgv.FindControl("hfOk");
                            if (hfOk.Value.Trim() == rw["SaleType"].ToString().Trim())
                            {
                                dvOk.Style["display"] = "inline-block";
                            }
                        }
                    }
                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                }
            }

            srchdt = Data_Access.Query.ShowResult.FetchDataTable("EXEC usp_GetPhysicalInventoryStatus '" + Session["SId"].ToString() + "','" + txtDate.Text + "'");
            if (srchdt != null)
            {
                //if (srchdt.Rows.Count < 8) { btnSubmit.Visible = false; }
                //else
                //{ btnSubmit.Visible = true; }
                foreach (GridViewRow rwgv in gvCS1.Rows)
                {
                    Label lblDocNm = (Label)rwgv.FindControl("lblDocNm");
                    HtmlGenericControl dvOk = (HtmlGenericControl)rwgv.FindControl("dvOk");

                    if (lblDocNm.Text == "E-CigBack")
                    {
                        for (int i = 0; i < srchdt.Rows.Count; i++)
                        {
                            if (srchdt.Rows[i]["Status"].ToString() == "CigBack")
                            { dvOk.Style["display"] = "inline-block"; }
                        }

                    }
                    else if (lblDocNm.Text == "E-Cig Front")
                    {
                        for (int i = 0; i < srchdt.Rows.Count; i++)
                        {
                            if (srchdt.Rows[i]["Status"].ToString() == "CigFront")
                            { dvOk.Style["display"] = "inline-block"; }
                        }

                        //dvOk.Style["display"] = "inline-block"; row++;
                    }
                    //else if (srchdt.Rows[row]["Status"].ToString() == "CigFront" && lblDocNm.Text == "E-Cig Front")
                    //{
                    //    for (int i = 0; i < srchdt.Rows.Count; i++)
                    //    {
                    //        if (srchdt.Rows[i]["Status"].ToString() == "CigFront")
                    //        { dvOk.Style["display"] = "inline-block"; }
                    //    }

                    //    dvOk.Style["display"] = "inline-block"; row++;
                    //}
                    else if (lblDocNm.Text == "Lotto Back")
                    {
                        for (int i = 0; i < srchdt.Rows.Count; i++)
                        {
                            if (srchdt.Rows[i]["Status"].ToString() == "LottoBack")
                            { dvOk.Style["display"] = "inline-block"; }
                        }
                        //dvOk.Style["display"] = "inline-block"; row++;
                    }
                    else if (lblDocNm.Text == "Lotto Front")
                    {
                        for (int i = 0; i < srchdt.Rows.Count; i++)
                        {
                            if (srchdt.Rows[i]["Status"].ToString() == "LottoFront")
                            { dvOk.Style["display"] = "inline-block"; }
                        }
                        //dvOk.Style["display"] = "inline-block"; row++;
                    }
                    else if (lblDocNm.Text == "Milk Physical")
                    {
                        for (int i = 0; i < srchdt.Rows.Count; i++)
                        {
                            if (srchdt.Rows[i]["Status"].ToString() == "Milk")
                            { dvOk.Style["display"] = "inline-block"; }
                        }
                        //dvOk.Style["display"] = "inline-block";
                        //row++;
                    }
                    else if (lblDocNm.Text == "Tobacco Back")
                    {
                        for (int i = 0; i < srchdt.Rows.Count; i++)
                        {
                            if (srchdt.Rows[i]["Status"].ToString() == "Tobacco_Backoff")
                            { dvOk.Style["display"] = "inline-block"; }
                        }
                        //dvOk.Style["display"] = "inline-block";
                        //row++;
                    }
                    else if (lblDocNm.Text == "Tobacco Front")
                    {
                        for (int i = 0; i < srchdt.Rows.Count; i++)
                        {
                            if (srchdt.Rows[i]["Status"].ToString() == "Tobacco_FontOffice")
                            { dvOk.Style["display"] = "inline-block"; }
                        }
                        //dvOk.Style["display"] = "inline-block";
                        //row++;
                    }
                    else if (lblDocNm.Text == "WWF Inventory")
                    {
                        for (int i = 0; i < srchdt.Rows.Count; i++)
                        {
                            if (srchdt.Rows[i]["Status"].ToString() == "WWF")
                            { dvOk.Style["display"] = "inline-block"; }
                        }
                        //dvOk.Style["display"] = "inline-block";
                        //row++;
                    }
                    //dvOk.Style["display"] = "none";

                }
            }
        }
    }
}