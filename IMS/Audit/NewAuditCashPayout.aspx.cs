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
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using PayrollDataAccess;
namespace IMS.Audit
{
    public partial class NewAuditCashPayout : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        DataTable dtBlank = null; SqlConnection contran; SqlCommand cmd;
        String sql; IDataReader DataReader = null; SqlDatabase db;
        private static string _loginId = string.Empty;
        private static string _initiatedBy = string.Empty;
        private static DateTime _sessionEntryDate = DateTime.Now;
        static string _file = "";
        static string _imgName = "";
        static string _CompanyId, _SiteId = string.Empty;
        static decimal _CashPayoutId = 0M;
        static string _EmployeeId = string.Empty;
        static List<EODFileModel> _lstCashPayoutInvoice = new List<EODFileModel>();
        static List<EODFileModel> _lstInternalCashPayoutInvoice = new List<EODFileModel>();
        //static List<CashPayoutDetailModel> _lstCashPayoutDetail = new List<CashPayoutDetailModel>();
        static List<InvoiceModel> _lstVendorItems = new List<InvoiceModel>();
        public List<CashPayoutDetailModel> _lstCashPayoutDetail
        {
            get
            {
                if (ViewState["CashPayoutDetailViewState"] == null)
                {
                    return new List<CashPayoutDetailModel>();
                }
                return ViewState["CashPayoutDetailViewState"] as List<CashPayoutDetailModel>;
            }
            set
            {
                ViewState["CashPayoutDetailViewState"] = value;
            }
        }
        // static List<CashPayoutDetailModel> lstEmp = new List<CashPayoutDetailModel>();
        public List<CashPayoutDetailModel> lstEmp
        {
            get
            {
                if (ViewState["EmpViewState"] == null)
                {
                    return new List<CashPayoutDetailModel>();
                }
                return ViewState["EmpViewState"] as List<CashPayoutDetailModel>;
            }
            set
            {
                ViewState["EmpViewState"] = value;
            }
        }
        public List<CashPayoutDetailModel> lstManagementEmp
        {
            get
            {
                if (ViewState["ManagementEmp"] == null)
                {
                    return new List<CashPayoutDetailModel>();
                }
                return ViewState["ManagementEmp"] as List<CashPayoutDetailModel>;
            }
            set
            {
                ViewState["ManagementEmp"] = value;
            }
        }
        public List<CashPayoutDetailModel> lstEmpReceived
        {
            get
            {
                if (ViewState["EmpCashReceived"] == null)
                {
                    return new List<CashPayoutDetailModel>();
                }
                return ViewState["EmpCashReceived"] as List<CashPayoutDetailModel>;
            }
            set
            {
                ViewState["EmpCashReceived"] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                    //PayrollQuery.FillDDNon(ddlThirdPartyEmp, "SELECT [EmpId],[EmpName] FROM [RetailERP_Park].dbo.[tbl_Employee] WHERE [DesignationId]!='4' AND SiteId='" + Session["SId"].ToString() + "'  ORDER BY [EmpName]", "EmpName", "EmpId");
                    PayrollQuery.FillDDNon(ddlThirdPartyEmp, "EXEC usp_GetEmployeeSiteAccess '" + Session["SId"].ToString() + "'", "EmpName", "EmpId");
                    ddlThirdPartyEmp.Items.Insert(0, new ListItem("---Select---", "0"));
                    //Query.FillDDNon(ddlEmployee, "SELECT [EmpId],[EmpName] FROM [tbl_Employee] ORDER BY [EmpName]", "EmpName", "EmpId");
                    //ddlEmployee.Items.Insert(0, new ListItem("---Select---", "0"));

                    //PayrollQuery.FillDDNon(ddlCashreceived, "SELECT [EmpId],[EmpName] FROM [RetailERP_Park].dbo.[tbl_Employee] WHERE [DesignationId]='4' ORDER BY [EmpName]", "EmpName", "EmpId");
                    PayrollQuery.FillDDNon(ddlCashreceived, "EXEC usp_GetEmployeeSiteAccess '" + Session["SId"].ToString() + "'", "EmpName", "EmpId");
                    ddlCashreceived.Items.Insert(1, new ListItem("ThirdPary", "Th0001"));
                    ddlToManagement.Items.Insert(0, new ListItem("---Select---", "0"));

                    DataTable dt = ERPDAL.ShowResult.FetchDataTable("SELECT ID,PaymentType FROM tbl_PaymentType");
                    ddlpaymenttype.DataSource = dt;
                    ddlpaymenttype.DataValueField = "ID";
                    ddlpaymenttype.DataTextField = "PaymentType";
                    ddlpaymenttype.DataBind();

                    string str = "CP" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                    txtDocNo.Text = new CashPayOutProvider().GenerateDocumentNoBySiteId(str);
                    if (Request.QueryString["VId"] == null)
                    {
                        gvbind();
                        BindblankInvoiceGrid();
                        if (Session["EODDt"].ToString() != "")
                            txtDate.Text = Session["EODDt"].ToString();// DateTime.Now.ToString("dd-MMM-yyyy"); txtActualBankDeposite
                        else
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        txtInit.ReadOnly = false;
                        if (Session["EId"] != null)
                            _loginId = Session["EId"].ToString();
                        if (Session["EODDt"].ToString() != string.Empty)
                            DateTime.TryParse(Session["EODDt"].ToString(), out _sessionEntryDate);
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter entry date...!');", true); return;
                        }
                        if (Session["SId"] != null)
                            _SiteId = Session["SId"].ToString();
                        if (Session["VId"] != null)
                            _CompanyId = Session["VId"].ToString();
                        if (Session["EId"] != null)
                            _EmployeeId = Session["EId"].ToString();
                        BindVendorItemsGrid();
                        BindReconcileifiles();
                        decimal bankDropId = new BankDropProvider().GetEodBankDropId(_EmployeeId, _sessionEntryDate, Session["SId"].ToString());
                        if (bankDropId > 0M)
                        {
                            decimal actualBankDepositAmount = new BankDropProvider().GetActualBankDepositByBankdropId(bankDropId);
                            txtActualBankDeposite.Text = actualBankDepositAmount.ToString();
                        }
                        _CashPayoutId = new CashPayOutProvider().GetEodCashPayoutId(_EmployeeId, _sessionEntryDate, Session["SId"].ToString());
                        if (_CashPayoutId > 0)
                            PopulateRecord();

                    }
                    if (Request.QueryString["vid"] != null)
                    {
                        if (Session["SId"] != null)
                            _SiteId = Session["SId"].ToString();
                        if (Session["VId"] != null)
                            _CompanyId = Session["VId"].ToString();
                        if (Session["EId"] != null)
                            _EmployeeId = Session["EId"].ToString();

                        _CashPayoutId = Convert.ToDecimal(Request.QueryString["vid"]);
                        _sessionEntryDate = Convert.ToDateTime(Request.QueryString["Date"]);
                        //if (_CashPayoutId > 0)

                        PopulateRecordForStatus();
                        //PopulateRecord();
                        BindVendorItemsGrid();
                        
                    }
                    if (txtCashReceived.Text != "" && txtCashInHand.Text != "")
                    {
                        //txtDifference.Text = (Convert.ToDecimal(txtCashInHand.Text) - (Convert.ToDecimal(txtCashReceived.Text) + Convert.ToDecimal(txtPayOut.Text))).ToString();
                        txtDifference.Text = (Convert.ToDecimal(txtCashInHand.Text) - Convert.ToDecimal(txtTotAvailDepositeBank.Text)).ToString();
                    }
                    TotPayOut();
                    TotCashpaid();
                }
                else { Response.Redirect("../default.aspx"); }
                FillConversation();
                fillForwardTo();
            }
        }
        private void fillForwardTo()
        {
            DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_getforwardto '" + Session["EId"].ToString() + "','" + Session["SId"].ToString() + "'");
            if (dt.Rows.Count > 0)
            {

                ddlForwardTo.Items.Clear();
                ddlForwardTo.DataSource = dt;
                ddlForwardTo.DataTextField = "EmpName";
                ddlForwardTo.DataValueField = "ForwardedTo";
                ddlForwardTo.DataBind();
                ddlForwardTo.Items.Insert(0, "<-Select->");
            }
        }
        void BindReconcileifiles()
        {
            List<EODFileModel> fileResult = new CashPayOutProvider().GetReconcileFilesForCashPayout(_EmployeeId, _sessionEntryDate, Session["EId"].ToString());
            dlImg.DataSource = fileResult;
            dlImg.DataBind();
            string saleType = "Purchase/invoice";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(_sessionEntryDate), Session["SId"].ToString());
            gvInv.DataSource = result;
            gvInv.DataBind();
        }
        public void PopulateRecord()
        {
            if (_CashPayoutId > 0M)
            {
                var result = new CashPayOutProvider().GetCashPayoutForGrid(_CashPayoutId, _EmployeeId, _sessionEntryDate, Session["SId"].ToString());
                txtCashReceived.Text = result.CashRecieved.ToString();
                //txtTotCPGross.Text = (Convert.ToDecimal(result.GrandTotalCashPaid.ToString()) - Convert.ToDecimal(txtPaidFromSafe.Text)).ToString();
                txtTotAvailDepositeBank.Text = result.AvailableCashToDepositInBank.ToString();
                txtDate.Text = result.TransactionDocDate.ToString("dd-MMM-yyyy");
                txtDocNo.Text = result.TransactionDocId;
                txtDocDate.Text = result.InitiateDate.ToString("dd-MMM-yyyy");
                _lstCashPayoutDetail = result.CashPayoutModelList.ToList();
                foreach (var item in _lstCashPayoutDetail)
                {
                    _lstVendorItems.Add(new InvoiceModel
                    {
                        InvoiceId = item.InvoiceId,
                        Vendor = item.Vendor,
                        InvoiceAmount = item.InvoiceAmount,
                        InvoiceGstAmount = item.InvoiceGST,
                        InvoiceTotalAmount = item.InvoiceTotalAmount,
                        InvoiceNo = item.InvoiceNo,
                    });
                }
                //gvVendorItem.DataSource = _lstVendorItems;
                //gvVendorItem.DataBind();
                if (_lstVendorItems.Count == 0)
                {
                    BindblankVendorItensGrid();
                }
                //txtCashPayOutTill.Text = result.CashPayOutFromTill.ToString();//MS 2-Aug-21
                txtCashLottoPayoutTill.Text = result.CashLottoPayOutFromTill.ToString();
                txtPayOut.Text = result.TotalPayout.ToString();
                _lstCashPayoutInvoice = result.EODFileModelList.Where(cc => cc.SaleType == "CashPayout").Select(cc => cc).ToList();
                //gvCashPayout.DataSource = _lstCashPayoutInvoice;
                //gvCashPayout.DataBind();
                txtCashPaidToSP.Text = result.CashPaidToStorePurchase.ToString();
                txtCashPaidToEmp.Text = result.CashPaidToEmployee.ToString();
                ddlThirdPartyEmp.SelectedValue = result.CashPaidToEmmployeeName.ToString();
                txtCashPaidToMgt.Text = result.CashPaidToManagement.ToString();
                ddlToManagement.SelectedValue = result.CashPaidToManagementName.ToString();
                txtCashShort.Text = result.CashShortAddedChange.ToString();
                txtGiftCerti.Text = result.GiftCertificateUSDollar.ToString();
                txtTotCashPaid.Text = result.GrandTotalCashPaid.ToString();
                txtCashPaid.Text = result.TotalInternalCashPaid.ToString();
                txtusdreceived.Text = result.USDReceived.ToString();
                var lstInternal = result.EODFileModelList.Where(cc => cc.SaleType == "Purchase/invoice").Select(cc => cc).ToList();
                foreach (var item in lstInternal)
                {
                    _lstInternalCashPayoutInvoice.Add(new EODFileModel
                    {
                        SaleLink = item.SaleLink,
                        PhysicalName = item.PhysicalName,
                        Description = item.Description,
                        SaleType = "Purchase/invoice",
                    });
                }
                gvInv.DataSource = _lstInternalCashPayoutInvoice;
                gvInv.DataBind();
                if (_lstInternalCashPayoutInvoice.Count == 0)
                {
                    BindblankInvoiceGrid();
                }
                lstEmp = result.CashPayoutEmployeeList;
                gvInternalPayment.DataSource = lstEmp;
                gvInternalPayment.DataBind();
                lstManagementEmp = result.CashPayoutManagementEmployeeList;
                grdCashPaidtoManagement.DataSource = lstManagementEmp;
                grdCashPaidtoManagement.DataBind();

                lstEmpReceived = result.CashPayoutReceivedList;
                gvCashReceived.DataSource = lstEmpReceived;
                gvCashReceived.DataBind();

                txtPayBy.Text = result.PaymentBy;
                txtInit.Text = result.InitiateComment.Replace("'","");
                txtSafeDrop.Text = result.ToSafeDrop.ToString();
                txtCashInHand.Text = result.CashInHand.ToString();
                txtDifference.Text = result.Difference.ToString();
                txtCashOnHand.Text = result.CashOnHand.ToString();
                txtCashReceivedRent.Text = result.CashReceivedRentOther.ToString();
                txtCarWash.Text = result.CarWash.ToString();
                Session["TotalAvailDepositeBank"] = result.AvailableCashToDepositInBank.ToString();
                
            }
        }

        public void PopulateRecordForStatus()
        {
            if (_CashPayoutId > 0M)
            {
                var result = new CashPayOutProvider().GetCashPayoutDetailsForCashpayoutStatusById(_CashPayoutId, Session["SId"].ToString());
                //List<EODFileModel> fileResult = result.EODFileModelList.ToList();
                List<EODFileModel> fileResult = new CashPayOutProvider().GetReconcileFilesForCashPayoutStatus(result.TransactionDocDate, Session["SId"].ToString());
                dlImg.DataSource = fileResult;
                dlImg.DataBind();
                txtCashReceived.Text = result.CashRecieved.ToString();
                GetCurrentStatusOfTransaction(_CashPayoutId, result.IsApproved);
                //txtTotCPGross.Text = (Convert.ToDecimal(result.GrandTotalCashPaid.ToString()) - Convert.ToDecimal(txtPaidFromSafe.Text)).ToString();
                txtTotAvailDepositeBank.Text = result.AvailableCashToDepositInBank.ToString();
                txtDate.Text = result.TransactionDocDate.ToString("dd-MMM-yyyy");
                txtDocNo.Text = result.TransactionDocId;
                txtDocDate.Text = result.InitiateDate.ToString("dd-MMM-yyyy");
                _lstCashPayoutDetail = result.CashPayoutModelList.ToList();
                foreach (var item in _lstCashPayoutDetail)
                {
                    _lstVendorItems.Add(new InvoiceModel
                    {
                        InvoiceId = item.InvoiceId,
                        Vendor = item.Vendor,
                        InvoiceAmount = item.InvoiceAmount,
                        InvoiceGstAmount = item.InvoiceGST,
                        InvoiceTotalAmount = item.InvoiceTotalAmount,
                        InvoiceNo = item.InvoiceNo,
                    });
                }
                //gvVendorItem.DataSource = _lstVendorItems;
                //gvVendorItem.DataBind();
                if (_lstVendorItems.Count == 0)
                {
                    BindblankVendorItensGrid();
                }
                //txtCashPayOutTill.Text = result.CashPayOutFromTill.ToString();//MS 2-Aug-21
                txtCashLottoPayoutTill.Text = result.CashLottoPayOutFromTill.ToString();
                txtPayOut.Text = result.TotalPayout.ToString();
                _lstCashPayoutInvoice = result.EODFileModelList.Where(cc => cc.SaleType == "CashPayout").Select(cc => cc).ToList();
                //gvCashPayout.DataSource = _lstCashPayoutInvoice;
                //gvCashPayout.DataBind();
                txtCashPaidToSP.Text = result.CashPaidToStorePurchase.ToString();
                txtCashPaidToEmp.Text = result.CashPaidToEmployee.ToString();
                ddlThirdPartyEmp.SelectedValue = result.CashPaidToEmmployeeName.ToString();
                txtCashPaidToMgt.Text = result.CashPaidToManagement.ToString();
                ddlToManagement.SelectedValue = result.CashPaidToManagementName.ToString();
                txtCashShort.Text = result.CashShortAddedChange.ToString();
                txtGiftCerti.Text = result.GiftCertificateUSDollar.ToString();
                txtTotCashPaid.Text = result.GrandTotalCashPaid.ToString();
                txtCashPaid.Text = result.TotalInternalCashPaid.ToString();
                txtusdreceived.Text = result.USDReceived.ToString();
                var lstInternal = result.EODFileModelList.Where(cc => cc.SaleType == "Purchase/invoice").Select(cc => cc).ToList();
                foreach (var item in lstInternal)
                {
                    _lstInternalCashPayoutInvoice.Add(new EODFileModel
                    {
                        SaleLink = item.SaleLink,
                        PhysicalName = item.PhysicalName,
                        Description = item.Description,
                        SaleType = "Purchase/invoice",
                    });
                }
                gvInv.DataSource = _lstInternalCashPayoutInvoice;
                gvInv.DataBind();
                if (_lstInternalCashPayoutInvoice.Count == 0)
                {
                    BindblankInvoiceGrid();
                }
                lstEmp = result.CashPayoutEmployeeList;
                gvInternalPayment.DataSource = lstEmp;
                gvInternalPayment.DataBind();
                lstManagementEmp = result.CashPayoutManagementEmployeeList;
                grdCashPaidtoManagement.DataSource = lstManagementEmp;
                grdCashPaidtoManagement.DataBind();

                lstEmpReceived = result.CashPayoutReceivedList;
                gvCashReceived.DataSource = lstEmpReceived;
                gvCashReceived.DataBind();

                txtPayBy.Text = result.PaymentBy;
                txtInit.Text = result.InitiateComment.Replace("'","");
                txtSafeDrop.Text = result.ToSafeDrop.ToString();
                txtCashInHand.Text = result.CashInHand.ToString();
                txtDifference.Text = result.Difference.ToString();
                txtCashOnHand.Text = result.CashOnHand.ToString();
                txtCashReceivedRent.Text = result.CashReceivedRentOther.ToString();
                txtCarWash.Text = result.CarWash.ToString();
                Session["TotalAvailDepositeBank"] = result.AvailableCashToDepositInBank.ToString();
                txtCashOnHand.Text = result.CashOnHand.ToString();
            }
        }
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update tbl_EODCashOut set IsReturn=0,App1Comment='" + txtInit.Text + "', Status=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  EODCashPayoutID=" + _CashPayoutId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_EODCashOut set IsReturn=0,App2Comment='" + txtInit.Text + "', Status=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  EODCashPayoutID=" + _CashPayoutId;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();

                //sql = "EXEC [dbo].[usp_InsertCashPayoutLedgerTransaction] " + txtCashPaidToEmp.Text + "," + txtCashPaidToMgt.Text + "," + txtGiftCerti.Text + "," + txtCashLottoPayoutTill.Text + ",'" + txtCashReceived.Text + "','" + txtDocNo.Text + "','" + txtDate.Text + "','" + Session["UserId"].ToString() + "','" + System.DateTime.Now.ToString("yyyy-MM-dd") + "','CashPayOut',10";
                //cmd = new SqlCommand(sql, contran);
                //cmd.Transaction = tran;
                //cmd.ExecuteNonQuery();

                InsertConversation(77, "CRP", Session["EID"].ToString()); //Forward to management

                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Cashpayout is approved.');", true);
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;
                btnUpdate.Visible = false;

            }
            catch (Exception ex)
            {

            }
        }
        protected void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
                contran = new SqlConnection(cmg);
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update tbl_EODCashOut set IsReturn=1,App1Comment='" + txtInit.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  EODCashPayoutID='" + _CashPayoutId + "'";
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_EODCashOut set IsReturn=1,App2Comment='" + txtInit.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  EODCashPayoutID='" + _CashPayoutId + "'";
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "CRP", Session["EID"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Cashpayout is returned back to initiator.');", true);
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;
                btnUpdate.Visible = false;

            }
            catch
            {

            }
        }

        protected void txtCashLottoPayoutTill_TextChanged(object sender, EventArgs e)
        {
            TotPayOut();
            TotCashpaid();
            FillDiff();
            //txtCashPaidToLotto.Text = txtCashLottoPayoutTill.Text;
        }
        protected void txtCashPayOutTill_TextChanged(object sender, EventArgs e)
        {
            TotPayOut();
            TotCashpaid();
            FillDiff();
        }
        void TotPayOut()
        {
            //txtPayOut.Text = (Convert.ToDouble(txtCashPayOutTill.Text.Trim() != "" ? txtCashPayOutTill.Text : "0.000") +
            //    Convert.ToDouble(txtCashLottoPayoutTill.Text.Trim() != "" ? txtCashLottoPayoutTill.Text : "0.000")).ToString("0.000");
            txtPayOut.Text = (Convert.ToDouble(txtCashPayOutTill.Text.Trim() != "" ? txtCashPayOutTill.Text : "0.000")
                             //+ Convert.ToDouble(txtGiftCerti.Text.Trim() != "" ? txtGiftCerti.Text : "0.000")
                             //+ Convert.ToDouble(txtCashShort.Text.Trim() != "" ? txtCashShort.Text : "0.000")
                             //+ Convert.ToDouble(txtCashPaidToEmp.Text.Trim() != "" ? txtCashPaidToEmp.Text : "0.000")
                             //+ Convert.ToDouble(txtCashPaidToMgt.Text.Trim() != "" ? txtCashPaidToMgt.Text : "0.000")
                             + Convert.ToDouble(txtCashLottoPayoutTill.Text.Trim() != "" ? txtCashLottoPayoutTill.Text : "0.000")
                             //+ Convert.ToDouble(txtCashPayOutTill.Text.Trim() != "" ? txtCashPayOutTill.Text : "0.00")
                             ).ToString("0.000");
            txtInternalPayOut.Text = (Convert.ToDouble(txtGiftCerti.Text.Trim() != "" ? txtGiftCerti.Text : "0.000")
                             + Convert.ToDouble(txtCashShort.Text.Trim() != "" ? txtCashShort.Text : "0.000")
                             + Convert.ToDouble(txtCashPaidToEmp.Text.Trim() != "" ? txtCashPaidToEmp.Text : "0.000")
                             + Convert.ToDouble(txtCashPaidToMgt.Text.Trim() != "" ? txtCashPaidToMgt.Text : "0.000")
                             //+ Convert.ToDouble(txtCashLottoPayoutTill.Text.Trim() != "" ? txtCashLottoPayoutTill.Text : "0.000")
                             + Convert.ToDouble(txtPaidFromSafe.Text.Trim() != "" ? txtPaidFromSafe.Text : "0.00")
                             ).ToString("0.000");
            txtTotCPGross.Text = txtInternalPayOut.Text;
            //txtCashPaidToSP.Text = txtPayOut.Text;

        }
        protected void txtCashPaidToMgt_TextChanged(object sender, EventArgs e)
        {
            TotPayOut();
            TotCashpaid();
            FillDiff();
        }
        protected void txtCashPaidToEmp_TextChanged(object sender, EventArgs e)
        {
            TotPayOut();
            TotCashpaid();
            FillDiff();
        }
        protected void txtCashPaidToSP_TextChanged(object sender, EventArgs e)
        {
            TotPayOut();
            TotCashpaid();
            FillDiff();
        }
        protected void txtCashShort_TextChanged(object sender, EventArgs e)
        {
            TotPayOut();
            TotCashpaid();
            FillDiff();
        }
        protected void txtGiftCerti_TextChanged(object sender, EventArgs e)
        {
            TotPayOut();
            TotCashpaid();
            FillDiff();
        }
        void TotCashpaid()
        {
            txtCashPaid.Text = (Convert.ToDouble(txtCashPaidToSP.Text.Trim() != "" ? txtCashPaidToSP.Text : "0.000") + Convert.ToDouble(txtCashPaidToEmp.Text.Trim() != "" ? txtCashPaidToEmp.Text : "0.000") + Convert.ToDouble(txtCashPaidToMgt.Text.Trim() != "" ? txtCashPaidToMgt.Text : "0.000") + Convert.ToDouble(txtCashShort.Text.Trim() != "" ? txtCashShort.Text : "0.000") + Convert.ToDouble(txtGiftCerti.Text.Trim() != "" ? txtGiftCerti.Text : "0.000")).ToString("0.000");
            txtTotCashPaid.Text = (Convert.ToDouble(txtPayOut.Text.Trim() != "" ? txtPayOut.Text : "0.000") - Convert.ToDouble(txtPaidFromSafe.Text)).ToString("0.00");
            //txtTotCPGross.Text = txtTotCashPaid.Text;
            double CashReceived = 0;
            if (lstEmpReceived.Count > 0)
            {
                CashReceived = Convert.ToDouble(lstEmpReceived.Sum(cc => cc.CashPaidAmount));
            }
            if (!string.IsNullOrWhiteSpace(txtCashReceived.Text))
            {
                //txtTotAvailDepositeBank.Text = (Convert.ToDouble(txtCashInHand.Text.Trim() != "" ? txtCashInHand.Text : "0.000") - (Convert.ToDouble(txtTotCPGross.Text.Trim() != "" ? txtTotCPGross.Text : "0.000"))).ToString("0.00");
                txtTotAvailDepositeBank.Text = (Convert.ToDouble(txtCashReceived.Text) + CashReceived + Convert.ToDouble(txtCashReceivedRent.Text) - (Convert.ToDouble(txtInternalPayOut.Text) + Convert.ToDouble(txtusdreceived.Text))).ToString();
            }
            else
            {
                txtTotAvailDepositeBank.Text = "0.00";
            }
            Session["TotalAvailDepositeBank"] = txtTotAvailDepositeBank.Text;
        }

        protected void btnInvAttach_Click(object sender, EventArgs e)
        {
            FileUpload fu = (FileUpload)gvInv.FooterRow.FindControl("fuInv");
            TextBox txtDesc = (TextBox)gvInv.FooterRow.FindControl("txtInvDesc");
            if (fu != null)
            {
                string filePath = null;
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        _imgName = fu.PostedFile.FileName.ToString();
                        if (_imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                _file = txtDate.Text.Trim() + "_Purchases_Invoices" + "_" + Guid.NewGuid().ToString("N") + Path.GetExtension(fileName);

                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), _file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                _lstInternalCashPayoutInvoice.Add(new EODFileModel
                                {
                                    SaleLink = _file,
                                    PhysicalName = _imgName,
                                    Description = txtDesc.Text.Trim(),
                                    SaleType = "Purchase/invoice",
                                });

                                fu.PostedFile.SaveAs(filePath);
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File attached successfully!!');", true);
                                gvInv.DataSource = _lstInternalCashPayoutInvoice;
                                gvInv.DataBind();
                                //lblMsg.Text = "File Attached!!";
                                // _file = _imgName = "";
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }
        void gvbind()
        {
            DataTable srch = null;
            DataTable table;
            table = MakeNamesTableAttach();
            DataRow row;
            row = table.NewRow();
            row["SaleLink"] = "";
            row["PhysicalName"] = "";
            row["Description"] = "";
            row["SaleType"] = "";
            table.Rows.Add(row);

            //gvCashPayout.DataSource = table;
            //gvCashPayout.DataBind();

        }
        void BindblankInvoiceGrid()
        {
            DataTable srch = null;
            DataTable table;
            table = MakeNamesTableAttach();
            DataRow row;
            row = table.NewRow();
            row["SaleLink"] = "";
            row["PhysicalName"] = "";
            row["Description"] = "";
            row["SaleType"] = "";
            table.Rows.Add(row);

            gvInv.DataSource = table;
            gvInv.DataBind();
        }
        void BindblankVendorItensGrid()
        {
            DataTable srch = null;
            DataTable table;
            table = MakeNamesTableAttachForVendorItems();
            DataRow row;
            row = table.NewRow();
            row["Vendor"] = "";
            row["InvoiceFileName"] = "";
            row["InvoiceNo"] = "";
            row["InvoiceAmount"] = "";
            row["InvoiceGstAmount"] = "";
            row["InvoiceTotalAmount"] = "";
            row["AmountPaidByDrawer"] = "";
            row["AmountPaidBySafe"] = "";
            row["StorePurchPO"] = "";
            table.Rows.Add(row);

            gvVendorItem.DataSource = table;
            gvVendorItem.DataBind();
        }
        private DataTable MakeNamesTableAttach()
        {
            DataTable namesTable = new DataTable("Names");

            DataColumn SaleLink = new DataColumn();
            SaleLink.DataType = System.Type.GetType("System.String");
            SaleLink.ColumnName = "SaleLink";
            namesTable.Columns.Add(SaleLink);

            DataColumn PhysicalName = new DataColumn();
            PhysicalName.DataType = System.Type.GetType("System.String");
            PhysicalName.ColumnName = "PhysicalName";
            namesTable.Columns.Add(PhysicalName);

            DataColumn Description = new DataColumn();
            Description.DataType = System.Type.GetType("System.String");
            Description.ColumnName = "Description";
            namesTable.Columns.Add(Description);
            //namesTable.Columns["BudgetHeadid"].Unique = true;


            DataColumn SaleType = new DataColumn();
            SaleType.DataType = System.Type.GetType("System.String");
            SaleType.ColumnName = "SaleType";
            namesTable.Columns.Add(SaleType);

            DataColumn SurveyShift = new DataColumn();
            SurveyShift.DataType = System.Type.GetType("System.String");
            SurveyShift.ColumnName = "SurveyShift";
            namesTable.Columns.Add(SurveyShift);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTable.Columns.Add(srno);


            return namesTable;
        }

        private DataTable MakeNamesTableAttachForVendorItems()
        {
            DataTable namesTable = new DataTable("Names");

            DataColumn Vendor = new DataColumn();
            Vendor.DataType = System.Type.GetType("System.String");
            Vendor.ColumnName = "Vendor";
            namesTable.Columns.Add(Vendor);

            DataColumn InvoiceFileName = new DataColumn();
            InvoiceFileName.DataType = System.Type.GetType("System.String");
            InvoiceFileName.ColumnName = "InvoiceFileName";
            namesTable.Columns.Add(InvoiceFileName);

            DataColumn InvoiceNo = new DataColumn();
            InvoiceNo.DataType = System.Type.GetType("System.String");
            InvoiceNo.ColumnName = "InvoiceNo";
            namesTable.Columns.Add(InvoiceNo);

            DataColumn InvoiceAmount = new DataColumn();
            InvoiceAmount.DataType = System.Type.GetType("System.String");
            InvoiceAmount.ColumnName = "InvoiceAmount";
            namesTable.Columns.Add(InvoiceAmount);
            //namesTable.Columns["BudgetHeadid"].Unique = true;


            DataColumn InvoiceGstAmount = new DataColumn();
            InvoiceGstAmount.DataType = System.Type.GetType("System.String");
            InvoiceGstAmount.ColumnName = "InvoiceGstAmount";
            namesTable.Columns.Add(InvoiceGstAmount);

            DataColumn InvoiceTotalAmount = new DataColumn();
            InvoiceTotalAmount.DataType = System.Type.GetType("System.String");
            InvoiceTotalAmount.ColumnName = "InvoiceTotalAmount";
            namesTable.Columns.Add(InvoiceTotalAmount);

            DataColumn AmountPaidByDrawer = new DataColumn();
            AmountPaidByDrawer.DataType = System.Type.GetType("System.String");
            AmountPaidByDrawer.ColumnName = "AmountPaidByDrawer";
            namesTable.Columns.Add(AmountPaidByDrawer);

            DataColumn AmountPaidBySafe = new DataColumn();
            AmountPaidBySafe.DataType = System.Type.GetType("System.String");
            AmountPaidBySafe.ColumnName = "AmountPaidBySafe";
            namesTable.Columns.Add(AmountPaidBySafe);

            DataColumn StorePurchPO = new DataColumn();
            StorePurchPO.DataType = System.Type.GetType("System.String");
            StorePurchPO.ColumnName = "StorePurchPO";
            namesTable.Columns.Add(StorePurchPO);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTable.Columns.Add(srno);


            return namesTable;
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            gvbind();
            sql = "";
            sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[Item],[Qty],[Amount],[GST],[TotalAmt],[InvNo] FROM [tbl_EODCashPayoutdetail] WHERE [SaleDocDate]='" + txtDate.Text + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvVendorItem.DataSource = dt;
                gvVendorItem.DataBind();
                //gvVendorItem.FooterRow.Visible = false;
                dt.Dispose(); dt.Clear(); dt = null;
            }
            sql = "";
            sql = "SELECT *,Convert(varchar,[SaleDocDate],106) AS [DocDate],Convert(varchar,[InvDate],106) AS [InvDate] FROM [tbl_EODCashOut] WHERE [SaleDocDate]='" + txtDate.Text + "'";
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                //ViewState["_Status"] = DataReader["Status"].ToString().Trim();
                //  ddlVendor.SelectedValue = DataReader["Vendor"].ToString();
                txtDocNo.Text = DataReader["SaleDocId"].ToString();
                txtDate.Text = DataReader["DocDate"].ToString();
                txtDocDate.Text = DataReader["InvDate"].ToString();
                txtPayBy.Text = DataReader["PayBy"].ToString();
                txtCashPaid.Text = DataReader["CashPaid"].ToString();
                txtPayOut.Text = DataReader["PayOut"].ToString();
                //txtTotCPGross.Text = txtPayOut.Text;
                txtCashPaidToSP.Text = txtPayOut.Text;
                txtInit.Text = DataReader["InitiateComment"].ToString().Replace("'","");
                DataReader.Close();
            }
        }
        protected void gvCashPayout_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }
        protected void btnCPAttach_Click(object sender, EventArgs e)
        {

        }
        protected void txtTotAvailDepositeBank_TextChanged(object sender, EventArgs e)
        {
            if (txtTotAvailDepositeBank.Text != null)
                Session["TotalAvailDepositeBank"] = txtTotAvailDepositeBank.Text;
        }

        protected void txtCashReceived_TextChanged(object sender, EventArgs e)
        {
            if (txtCashReceived.Text != null)
            {
                TotPayOut();
                TotCashpaid();
                FillDiff();
            }
            if (txtCashReceived.Text != "" && txtSafeDrop.Text != "")
            {
                txtCashOnHand.Text = (Convert.ToDecimal(txtCashReceived.Text) - Convert.ToDecimal(txtSafeDrop.Text)).ToString();
            }
        }

        protected void gvInternalPayment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteRow"))
                {
                    GridViewRow oItem = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                    int RowIndex = oItem.RowIndex;
                    string employeeName = gvInternalPayment.Rows[RowIndex].Cells[1].Text;
                    decimal employeeAmount = Convert.ToDecimal(gvInternalPayment.Rows[RowIndex].Cells[2].Text);
                    foreach (var item in lstEmp)
                    {
                        if (item.EmployeeName == employeeName && item.CashPaidAmount == employeeAmount)
                        {
                            lstEmp.Remove(item);
                            gvInternalPayment.DataSource = lstEmp;
                            gvInternalPayment.DataBind();
                            txtCashPaidToEmp.Text = lstEmp.Sum(cc => cc.CashPaidAmount).ToString();
                            txtCashPaidToEmp_TextChanged(null, null);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", ex.Message, true);
            }
        }

        protected void grdCashPaidtoManagement_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteManagementRow"))
                {
                    GridViewRow oItem = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                    int RowIndex = oItem.RowIndex;
                    string mgmtEmployeeName = grdCashPaidtoManagement.Rows[RowIndex].Cells[1].Text;
                    decimal mgmtEmployeeAmount = Convert.ToDecimal(grdCashPaidtoManagement.Rows[RowIndex].Cells[2].Text);
                    foreach (var item in lstManagementEmp)
                    {
                        if (item.ManagementEmpName == mgmtEmployeeName && item.ManagementEmpAmount == mgmtEmployeeAmount)
                        {
                            lstManagementEmp.Remove(item);
                            grdCashPaidtoManagement.DataSource = lstManagementEmp;
                            grdCashPaidtoManagement.DataBind();
                            txtCashPaidToMgt.Text = lstManagementEmp.Sum(cc => cc.ManagementEmpAmount).ToString();
                            if (!string.IsNullOrWhiteSpace(txtCashPaidToManagement.Text))
                            {
                                txtCashPaidToMgt_TextChanged(null, null);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", ex.Message, true);
            }
        }

        public void BindVendorItemsGrid()
        {
            List<CashPayoutDetailModel> CashPayoutDetail = new List<CashPayoutDetailModel>();
            CashPayoutDetail = _lstCashPayoutDetail;
            string sessionDate = txtDate.Text.Trim();
            List<InvoiceModel> result = new CashPayOutProvider().GetVendorItemsList(_initiatedBy, sessionDate, Session["SId"].ToString());
            gvVendorItem.DataSource = result;
            foreach (var item in result)
            {
                CashPayoutDetail.Add(new CashPayoutDetailModel
                {
                    InvoiceId = item.InvoiceId,
                    Vendor = item.Vendor,
                    InvoiceFileName = item.InvoiceFileName,
                    InvoiceAmount = item.InvoiceAmount,
                    InvoiceGST = item.InvoiceGstAmount,
                    InvoiceTotalAmount = item.InvoiceTotalAmount,
                    InvoiceNo = item.InvoiceNo,
                    AmountPaidByDrawer = item.AmountPaidByDrawer,
                    AmountPaidBySafe = item.AmountPaidBySafe,
                    StorePurchPO = item.AmountPaidByDrawer + item.AmountPaidBySafe,
                });
                _lstCashPayoutDetail = CashPayoutDetail;
            }
            txtCashPayOutTill.Text = _lstCashPayoutDetail.Sum(cc => cc.AmountPaidByDrawer).ToString();
            txtPaidFromSafe.Text = _lstCashPayoutDetail.Sum(cc => cc.AmountPaidBySafe).ToString();
            txtCashPaidToSP.Text = _lstCashPayoutDetail.Sum(cc => cc.StorePurchPO).ToString();
            txtPaidFromSafe.Text = _lstCashPayoutDetail.Sum(cc => cc.AmountPaidBySafe).ToString();
            if (!string.IsNullOrWhiteSpace(txtCashPayOutTill.Text))
            {
                //txtCashReceived_TextChanged(null, null);
                txtCashPayOutTill_TextChanged(null, null);

            }
            gvVendorItem.DataBind();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateCashPayOut();
                //string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
                //contran = new SqlConnection(cmg);
                //contran.Open();
                //SqlTransaction tran = contran.BeginTransaction("mytran");
                //sql = "update tbl_EODCashOut set IsReturn=0,InitiateComment='" + txtInit.Text + "', Status=2 where  EODCashPayoutID=" + _CashPayoutId;
                //cmd = new SqlCommand(sql, contran);
                //cmd.Transaction = tran;
                //cmd.ExecuteNonQuery();
                //InsertConversation(2, "CRP", Session["EID"].ToString()); //Update by initiator
                //tran.Commit();
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Cashpayout is forward to next level.');", true);
                //btnApproved.Visible = false;
                ////btnReturn.Visible = false;
                //btnForwardToManagement.Visible = false;
            }
            catch (Exception ex)
            {

            }
        }
        private void UpdateCashPayOut()
        {
            //try
            //{
            //    CashPayoutModel model = new CashPayoutModel();
            //    CashPayoutDetailModel cashPayoutDetailModel = new CashPayoutDetailModel();
            //    EODFileModel eodFileModel = new EODFileModel();
            //    decimal cashRecieved, grandTotalCashPaid, availableCashToDepositInBank, actualBankDeposit, cashPayOutFromTill, cashLottoPayOutFromTill = 0M;
            //    decimal totalPayout, cashPaidToStorePurchase, cashPaidToEmployee, cashPaidToManagement, cashShortAddedChange,
            //        giftCertificateUSDollar, totalInternalCashPaid, ToSafeDrop, CashInHand, Difference, cashPaidFromSafe = 0M;
            //    if (!string.IsNullOrWhiteSpace(txtCashReceived.Text))
            //    {
            //        db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            //        sql = "";
            //        sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Cashpayout' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
            //        DataReader = db.ExecuteReader(CommandType.Text, sql);
            //        if (DataReader.Read())
            //        {
            //            arr.Add(DataReader.GetValue(5).ToString().Trim());
            //            arr.Add(DataReader.GetValue(6).ToString().Trim());
            //            arr.Add(DataReader.GetValue(7).ToString().Trim());
            //            arr.Add(DataReader.GetValue(8).ToString().Trim());
            //            arr.Add(DataReader.GetValue(9).ToString().Trim());
            //            arr.Add(DataReader.GetValue(10).ToString().Trim());
            //            arr.Add(DataReader.GetValue(14).ToString().Trim());
            //            arr.Add(DataReader.GetValue(15).ToString().Trim());

            //        }
            //        else
            //        {
            //            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Approval authority details not filled. Contact Administrator.');", true);
            //            return;
            //        }
            //        DataReader.Close();

            //        DateTime initiateDate, transactionDocDate = DateTime.MinValue;
            //        decimal.TryParse(txtCashReceived.Text.Trim(), out cashRecieved);
            //        decimal.TryParse(txtTotCPGross.Text.Trim(), out grandTotalCashPaid);
            //        decimal.TryParse(txtTotAvailDepositeBank.Text.Trim(), out availableCashToDepositInBank);
            //        decimal.TryParse(txtActualBankDeposite.Text.Trim(), out actualBankDeposit);
            //        decimal.TryParse(txtCashPayOutTill.Text.Trim(), out cashPayOutFromTill);
            //        decimal.TryParse(txtCashLottoPayoutTill.Text.Trim(), out cashLottoPayOutFromTill);
            //        decimal.TryParse(txtPaidFromSafe.Text.Trim(), out cashPaidFromSafe);
            //        decimal.TryParse(txtPayOut.Text.Trim(), out totalPayout);
            //        decimal.TryParse(txtCashPaidToSP.Text.Trim(), out cashPaidToStorePurchase);
            //        decimal.TryParse(txtCashPaidToEmp.Text.Trim(), out cashPaidToEmployee);
            //        decimal.TryParse(txtCashPaidToMgt.Text.Trim(), out cashPaidToManagement);
            //        decimal.TryParse(txtCashShort.Text.Trim(), out cashShortAddedChange);
            //        decimal.TryParse(txtGiftCerti.Text.Trim(), out giftCertificateUSDollar);
            //        decimal.TryParse(txtCashPaid.Text.Trim(), out totalInternalCashPaid);
            //        decimal.TryParse(txtTotCashPaid.Text.Trim(), out totalInternalCashPaid);
            //        decimal.TryParse(txtSafeDrop.Text.Trim(), out ToSafeDrop);
            //        decimal.TryParse(txtCashInHand.Text.Trim(), out CashInHand);
            //        decimal.TryParse(txtDifference.Text.Trim(), out Difference);

            //        DateTime.TryParse(txtDate.Text.Trim(), out initiateDate);
            //        model.EODCashpayoutId = _CashPayoutId;
            //        model.CompId = _CompanyId;
            //        model.SiteId = _SiteId;
            //        model.CashRecieved = cashRecieved;
            //        model.GrandTotalCashPaid = grandTotalCashPaid;
            //        model.AvailableCashToDepositInBank = availableCashToDepositInBank;
            //        model.ActualBankDeposit = actualBankDeposit;
            //        model.InitiateDate = initiateDate;
            //        model.TransactionDocId = txtDocNo.Text.Trim();
            //        model.TransactionDocDate = _sessionEntryDate;
            //        if (_lstCashPayoutDetail.Count > 0)
            //            model.CashPayoutModelList.AddRange(_lstCashPayoutDetail);
            //        model.CashPayOutFromTill = cashPayOutFromTill;
            //        model.CashLottoPayOutFromTill = cashLottoPayOutFromTill;
            //        model.CashPayoutFromDrawer = cashPaidFromSafe;
            //        model.TotalPayout = totalPayout;
            //        if (_lstCashPayoutInvoice.Count > 0)
            //        {
            //            foreach (var itemCashPayout in _lstCashPayoutInvoice)
            //            {
            //                eodFileModel.SaleLink = itemCashPayout.SaleLink;
            //                eodFileModel.PhysicalName = itemCashPayout.PhysicalName;
            //                eodFileModel.Description = itemCashPayout.Description;
            //                model.EODFileModelList.Add(itemCashPayout);
            //            }
            //        }
            //        if (_lstInternalCashPayoutInvoice.Count > 0)
            //        {
            //            foreach (var itemInternalCashPayout in _lstInternalCashPayoutInvoice)
            //            {
            //                eodFileModel.SaleLink = itemInternalCashPayout.SaleLink;
            //                eodFileModel.PhysicalName = itemInternalCashPayout.PhysicalName;
            //                eodFileModel.Description = itemInternalCashPayout.Description;
            //                model.EODFileModelList.Add(itemInternalCashPayout);
            //            }
            //        }
            //        if (lstEmp.Count > 0)
            //        {
            //            foreach (var employee in lstEmp)
            //            {
            //                model.CashPayoutEmployeeList.Add(employee);
            //            }
            //        }
            //        if (lstManagementEmp.Count > 0)
            //        {
            //            foreach (var mgmtEmployee in lstManagementEmp)
            //            {
            //                model.CashPayoutManagementEmployeeList.Add(mgmtEmployee);
            //            }
            //        }
            //        model.CashPaidToStorePurchase = cashPaidToStorePurchase;
            //        model.CashPaidToEmployee = cashPaidToEmployee;
            //        model.CashPaidToEmmployeeName = ddlThirdPartyEmp.SelectedValue.ToString();
            //        model.CashPaidToManagement = cashPaidToManagement;
            //        model.CashPaidToManagementName = ddlToManagement.SelectedValue.ToString();
            //        model.CashShortAddedChange = cashShortAddedChange;
            //        model.GiftCertificateUSDollar = giftCertificateUSDollar;
            //        model.TotalInternalCashPaid = totalInternalCashPaid;
            //        model.PaymentBy = txtPayBy.Text.Trim();
            //        model.InitiateComment = txtInit.Text.Trim();
            //        model.InitiateBy = Session["EId"].ToString();
            //        model.InitiateDate = DateTime.Now;
            //        model.App1 = arr[0].ToString();
            //        model.App1Comment = null;
            //        model.App2 = arr[1].ToString();
            //        model.App2Comment = null;
            //        model.App3 = arr[2].ToString();
            //        model.App3Comment = null;
            //        if (Session["mRoleID"].ToString() == "3")
            //            model.IsApproved = true;
            //        else
            //            model.IsApproved = false;
            //        model.ToSafeDrop = ToSafeDrop;
            //        model.CashInHand = CashInHand;
            //        model.Difference = Difference;
            //        var msgCode = new CashPayOutProvider().SaveUpdateCashPayout(model);
            //        _lstCashPayoutDetail = new List<CashPayoutDetailModel>();
            //        _lstCashPayoutInvoice = new List<EODFileModel>();
            //        _lstInternalCashPayoutInvoice = new List<EODFileModel>();
            //        lstEmp = new List<CashPayoutDetailModel>();
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !');", true);
            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter cash recieved!');", true);
            //    }
            //}
            //catch (Exception)
            //{

            //    throw;
            //}
            try
            {
                CashPayoutModel model = new CashPayoutModel();
                CashPayoutDetailModel cashPayoutDetailModel = new CashPayoutDetailModel();
                EODFileModel eodFileModel = new EODFileModel();
                decimal cashRecieved, grandTotalCashPaid, availableCashToDepositInBank, actualBankDeposit, cashPayOutFromTill, cashLottoPayOutFromTill = 0M;
                decimal totalPayout, cashPaidToStorePurchase, cashPaidToEmployee, cashPaidToManagement, cashShortAddedChange,
                    giftCertificateUSDollar, totalInternalCashPaid, ToSafeDrop, CashInHand, Difference, cashPaidFromSafe = 0M;
                if (!string.IsNullOrWhiteSpace(txtCashReceived.Text))
                {
                    db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                    sql = "";
                    sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Cashpayout' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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

                    DateTime initiateDate, transactionDocDate = DateTime.MinValue;
                    decimal.TryParse(txtCashReceived.Text.Trim(), out cashRecieved);
                    decimal.TryParse(txtTotCPGross.Text.Trim(), out grandTotalCashPaid);
                    decimal.TryParse(txtTotAvailDepositeBank.Text.Trim(), out availableCashToDepositInBank);
                    decimal.TryParse(txtActualBankDeposite.Text.Trim(), out actualBankDeposit);
                    decimal.TryParse(txtCashPayOutTill.Text.Trim(), out cashPayOutFromTill);
                    decimal.TryParse(txtCashLottoPayoutTill.Text.Trim(), out cashLottoPayOutFromTill);
                    decimal.TryParse(txtPaidFromSafe.Text.Trim(), out cashPaidFromSafe);
                    decimal.TryParse(txtPayOut.Text.Trim(), out totalPayout);
                    decimal.TryParse(txtCashPaidToSP.Text.Trim(), out cashPaidToStorePurchase);
                    decimal.TryParse(txtCashPaidToEmp.Text.Trim(), out cashPaidToEmployee);
                    decimal.TryParse(txtCashPaidToMgt.Text.Trim(), out cashPaidToManagement);
                    decimal.TryParse(txtCashShort.Text.Trim(), out cashShortAddedChange);
                    decimal.TryParse(txtGiftCerti.Text.Trim(), out giftCertificateUSDollar);
                    decimal.TryParse(txtCashPaid.Text.Trim(), out totalInternalCashPaid);
                    decimal.TryParse(txtTotCashPaid.Text.Trim(), out totalInternalCashPaid);
                    decimal.TryParse(txtSafeDrop.Text.Trim(), out ToSafeDrop);
                    decimal.TryParse(txtCashInHand.Text.Trim(), out CashInHand);
                    decimal.TryParse(txtDifference.Text.Trim(), out Difference);

                    DateTime.TryParse(txtDate.Text.Trim(), out initiateDate);
                    model.EODCashpayoutId = _CashPayoutId;
                    model.CompId = _CompanyId;
                    model.SiteId = _SiteId;
                    model.CashRecieved = cashRecieved;
                    model.GrandTotalCashPaid = grandTotalCashPaid;
                    model.AvailableCashToDepositInBank = availableCashToDepositInBank;
                    model.ActualBankDeposit = actualBankDeposit;
                    model.InitiateDate = initiateDate;
                    model.TransactionDocId = txtDocNo.Text.Trim();
                    model.TransactionDocDate = initiateDate;
                    if (_lstCashPayoutDetail.Count > 0)
                        model.CashPayoutModelList.AddRange(_lstCashPayoutDetail);
                    model.CashPayOutFromTill = cashPayOutFromTill;
                    model.CashLottoPayOutFromTill = cashLottoPayOutFromTill;
                    model.CashPayoutFromDrawer = cashPaidFromSafe;
                    model.TotalPayout = totalPayout;
                    if (_lstCashPayoutInvoice.Count > 0)
                    {
                        foreach (var itemCashPayout in _lstCashPayoutInvoice)
                        {
                            eodFileModel.SaleLink = itemCashPayout.SaleLink;
                            eodFileModel.PhysicalName = itemCashPayout.PhysicalName;
                            eodFileModel.Description = itemCashPayout.Description;
                            model.EODFileModelList.Add(itemCashPayout);
                        }
                    }
                    if (_lstInternalCashPayoutInvoice.Count > 0)
                    {
                        foreach (var itemInternalCashPayout in _lstInternalCashPayoutInvoice)
                        {
                            eodFileModel.SaleLink = itemInternalCashPayout.SaleLink;
                            eodFileModel.PhysicalName = itemInternalCashPayout.PhysicalName;
                            eodFileModel.Description = itemInternalCashPayout.Description;
                            model.EODFileModelList.Add(itemInternalCashPayout);
                        }
                    }
                    if (lstEmp.Count > 0)
                    {
                        foreach (var employee in lstEmp)
                        {
                            model.CashPayoutEmployeeList.Add(employee);
                        }
                    }
                    if (lstManagementEmp.Count > 0)
                    {
                        foreach (var mgmtEmployee in lstManagementEmp)
                        {
                            model.CashPayoutManagementEmployeeList.Add(mgmtEmployee);
                        }
                    }
                    if (lstEmpReceived.Count > 0)
                    {
                        foreach (var employee in lstEmpReceived)
                        {
                            model.CashPayoutReceivedList.Add(employee);
                        }
                    }
                    model.CashPaidToStorePurchase = cashPaidToStorePurchase;
                    model.CashPaidToEmployee = cashPaidToEmployee;
                    model.CashPaidToEmmployeeName = ddlThirdPartyEmp.SelectedValue.ToString();
                    model.CashPaidToManagement = cashPaidToManagement;
                    model.CashPaidToManagementName = ddlToManagement.SelectedValue.ToString();
                    model.CashShortAddedChange = cashShortAddedChange;
                    model.GiftCertificateUSDollar = giftCertificateUSDollar;
                    model.TotalInternalCashPaid = totalInternalCashPaid;
                    model.PaymentBy = txtPayBy.Text.Trim();
                    model.InitiateComment = txtInit.Text.Trim();
                    model.InitiateBy = Session["EId"].ToString();
                    model.InitiateDate = DateTime.Now;
                    model.App1 = arr[0].ToString();
                    model.App1Comment = null;
                    model.App2 = arr[1].ToString();
                    model.App2Comment = null;
                    model.App3 = arr[2].ToString();
                    model.App3Comment = null;
                    if (Session["mRoleID"].ToString() == "3")
                        model.IsApproved = true;
                    else
                        model.IsApproved = false;
                    model.ToSafeDrop = ToSafeDrop;
                    model.CashInHand = CashInHand;
                    model.Difference = Difference;
                    model.CashOnHand = Convert.ToDecimal(txtCashOnHand.Text);
                    model.CarWash = Convert.ToDecimal(txtCarWash.Text);
                    //model.PaymentTypeId = Convert.ToInt32(ddlpaymenttype.SelectedValue);
                    model.CashReceivedRentOther = Convert.ToDecimal(txtCashReceivedRent.Text);
                    var msgCode = new CashPayOutProvider().SaveUpdateCashPayout(model);
                    _lstCashPayoutDetail = new List<CashPayoutDetailModel>();
                    _lstCashPayoutInvoice = new List<EODFileModel>();
                    _lstInternalCashPayoutInvoice = new List<EODFileModel>();
                    lstEmp = new List<CashPayoutDetailModel>();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter cash recieved!');", true);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        protected void btnForwardToManagement_Click(object sender, EventArgs e)
        {
            if (ddlForwardTo.SelectedIndex > 0 && txtInit.Text != "")
            {
                try
                {
                    string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
                    contran = new SqlConnection(cmg);
                    contran.Open();
                    SqlTransaction tran = contran.BeginTransaction("mytran");
                    sql = "update tbl_EODCashOut set IsReturn=0,App1Comment='" + txtInit.Text + "', Status=2 where  EODCashPayoutID=" + _CashPayoutId;
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "CRP", Session["EID"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Cashpayout is forward to next level.');", true);
                    btnApproved.Enabled = false;
                    btnUpdate.Enabled = false;
                    btnForwardToManagement.Enabled = false;
                }
                catch (Exception ex)
                {

                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please select forward to and enter remark');", true);
            }
        }

        private void EnableDisable()
        {
            btnAddCashToManagement.Visible = false;
            btnAddEmployee.Visible = false;
            foreach (GridViewRow item in gvInternalPayment.Rows)
            {
                ((Button)item.FindControl("btnDelete")).Visible = false;
            }
            foreach (GridViewRow item in grdCashPaidtoManagement.Rows)
            {
                ((Button)item.FindControl("btnDelete")).Visible = false;
            }
            txtCashPaidToManagement.ReadOnly = true;
            ddlToManagement.Enabled = false;
            txtGiftCerti.ReadOnly = true;
            txtCashLottoPayoutTill.ReadOnly = true;
            txtCashShort.ReadOnly = true;
            txtPayBy.Enabled = false;
        }
        private void GetCurrentStatusOfTransaction(decimal EODCashpayoutID,bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + _CashPayoutId + ",'CRP'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true; btnUpdate.Visible = true;
                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; btnUpdate.Visible = false; }
                    }
                    else
                    {
                        btnApproved.Visible = false;
                        btnForwardToManagement.Visible = false;
                        btnUpdate.Visible = false;
                        EnableDisable();
                    }
                    //EnableDisable();

                }
                else if (Session["mRoleID"].ToString() == "1")
                {
                    //EnableDisable();
                    //btnUpdate.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                else
                {
                    btnUpdate.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                if(IsApproved)
                {
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;
                    btnUpdate.Visible = false;
                    EnableDisable();
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        protected void btnAddEmployee_Click(object sender, EventArgs e)
        {
            List<CashPayoutDetailModel> lstEmployee = new List<CashPayoutDetailModel>();
            lstEmployee = lstEmp;
            decimal cashPaidtoEmployee = 0M;
            decimal.TryParse(txtPaidtoEmployee.Text, out cashPaidtoEmployee);
            lstEmployee.Add(new CashPayoutDetailModel
            {
                EmployeeName = ddlThirdPartyEmp.SelectedItem.Text.Trim(),
                CashPaidAmount = cashPaidtoEmployee,
                EmployeeCode = ddlThirdPartyEmp.SelectedValue.ToString(),
                CreatedBy = Session["EId"].ToString(),
                SessionEntryDate = Convert.ToDateTime(txtDate.Text),
                PaymentType = ddlpaymenttype.SelectedItem.ToString(),
                PaymentTypeId = Convert.ToInt32(ddlpaymenttype.SelectedValue),
            });
            lstEmp = lstEmployee;
            gvInternalPayment.DataSource = lstEmp;
            gvInternalPayment.DataBind();
            txtCashPaidToEmp.Text = lstEmp.Sum(cc => cc.CashPaidAmount).ToString();
            ddlThirdPartyEmp.SelectedIndex = 0;
            if (!string.IsNullOrWhiteSpace(txtCashPaidToEmp.Text))
            {
                txtCashPaidToEmp_TextChanged(null, null);
            }
            txtPaidtoEmployee.Text = string.Empty;
        }
        protected void btnAddCashToManagement_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCashPaidToManagement.Text))
            {
                List<CashPayoutDetailModel> lstManagementEmployee = new List<CashPayoutDetailModel>();
                lstManagementEmployee = lstManagementEmp;
                decimal managementEmpAmount = 0M;
                decimal.TryParse(txtCashPaidToManagement.Text, out managementEmpAmount);
                lstManagementEmployee.Add(new CashPayoutDetailModel
                {
                    ManagementEmpName = ddlToManagement.SelectedItem.Text.Trim(),
                    ManagementEmpAmount = managementEmpAmount,
                    ManagementEmpCode = ddlToManagement.SelectedValue.ToString(),
                    CreatedBy = Session["EId"].ToString(),
                    SessionEntryDate = Convert.ToDateTime(txtDate.Text),
                });
                lstManagementEmp = lstManagementEmployee;
                grdCashPaidtoManagement.DataSource = lstManagementEmp;
                grdCashPaidtoManagement.DataBind();
                txtCashPaidToMgt.Text = lstManagementEmp.Sum(cc => cc.ManagementEmpAmount).ToString();
                ddlToManagement.SelectedIndex = 0;
                if (!string.IsNullOrWhiteSpace(txtCashPaidToManagement.Text))
                {
                    txtCashPaidToMgt_TextChanged(null, null);
                }
                txtCashPaidToManagement.Text = string.Empty;
            }
        }
        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {
                sql = "";
                //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                sql = "EXEC [dbo].[usp_InsertConversation]  " + _CashPayoutId + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','CRP'";
                bool val = Query.ShowResult.DMLanguage(sql);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private void FillConversation()
        {
            try
            {
                sql = "";
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='CRP' AND TransactionID=" + _CashPayoutId;
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    gvConversation.DataSource = dt;
                    gvConversation.DataBind();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        protected void txtCashInHand_TextChanged(object sender, EventArgs e)
        {
            try
            {
                TotCashpaid();
                //txtDifference.Text = ((Convert.ToDecimal(txtCashInHand.Text) + Convert.ToDecimal(txtCashPayOutTill.Text)) - (Convert.ToDecimal(txtCashReceived.Text))).ToString();
                //txtDifference.Text = (Convert.ToDecimal(txtCashInHand.Text) - (Convert.ToDecimal(txtCashReceived.Text) + Convert.ToDecimal(txtPayOut.Text))).ToString();
                //txtDifference.Text = (Convert.ToDecimal(txtCashInHand.Text) - Convert.ToDecimal(txtTotAvailDepositeBank.Text)).ToString();
                FillDiff();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void FillDiff()
        {

            if (txtCashInHand.Text != "" && txtTotAvailDepositeBank.Text != "")
                //txtDifference.Text = (Convert.ToDecimal(txtCashInHand.Text) + Convert.ToDecimal(txtCarWash.Text) - Convert.ToDecimal(txtTotAvailDepositeBank.Text)).ToString();
            txtDifference.Text = (Convert.ToDecimal(txtCashInHand.Text) - Convert.ToDecimal(txtTotAvailDepositeBank.Text)).ToString();

        }
        protected void txtCashReceivedRent_TextChanged(object sender, EventArgs e)
        {
            TotCashpaid();
            CalculateCashInHand();
            FillDiff();
        }
        protected void txtCashOnHand_TextChanged(object sender, EventArgs e)
        {
            CalculateCashInHand();
            TotCashpaid();
            FillDiff();
        }
        private void CalculateCashInHand()
        {
            try
            {
                txtCashInHand.Text = (Convert.ToDecimal(txtCashReceived.Text) + Convert.ToDecimal(txtCashOnHand.Text) + Convert.ToDecimal(txtCashReceivedRent.Text) - Convert.ToDecimal(txtInternalPayOut.Text)).ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void txtCarWash_TextChanged(object sender, EventArgs e)
        {
            try
            {
                FillDiff();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnCashReceived_Click(object sender, EventArgs e)
        {
            List<CashPayoutDetailModel> lstCashReceived = new List<CashPayoutDetailModel>();
            lstCashReceived = lstEmpReceived;
            decimal CashReceived = 0M;
            decimal.TryParse(txtEmpCashreceived.Text, out CashReceived);
            lstCashReceived.Add(new CashPayoutDetailModel
            {
                EmployeeName = ddlCashreceived.SelectedItem.Text.Trim(),
                CashPaidAmount = CashReceived,
                EmployeeCode = ddlCashreceived.SelectedValue.ToString(),
                CreatedBy = Session["EId"].ToString(),
                SessionEntryDate = Convert.ToDateTime(txtDate.Text),
                PaymentType = ddlCashReceivedType.SelectedItem.ToString(),
                PaymentTypeId = Convert.ToInt32(ddlCashReceivedType.SelectedValue),
            });
            lstEmpReceived = lstCashReceived;
            gvCashReceived.DataSource = lstEmpReceived;
            gvCashReceived.DataBind();
            //txtCashReceived.Text = lstEmpReceived.Sum(cc => cc.CashPaidAmount).ToString();
            ddlCashreceived.SelectedIndex = 0;
            txtEmpCashreceived.Text = string.Empty;
        }
        
        protected void gvCashReceived_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteRow"))
                {
                    GridViewRow oItem = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                    int RowIndex = oItem.RowIndex;
                    string employeeName = gvCashReceived.Rows[RowIndex].Cells[1].Text;
                    decimal employeeAmount = Convert.ToDecimal(gvCashReceived.Rows[RowIndex].Cells[2].Text);

                    // Create a list of items to remove
                    List<CashPayoutDetailModel> itemsToRemove = new List<CashPayoutDetailModel>();

                    foreach (var item in lstEmpReceived)
                    {
                        if (item.EmployeeName == employeeName && item.CashPaidAmount == employeeAmount)
                        {
                            itemsToRemove.Add(item);
                        }
                    }

                    // Remove the items from the list
                    foreach (var item in itemsToRemove)
                    {
                        lstEmpReceived.Remove(item);
                    }

                    gvCashReceived.DataSource = lstEmpReceived;
                    gvCashReceived.DataBind();
                    //txtCashPaidToEmp.Text = lstEmpReceived.Sum(cc => cc.CashPaidAmount).ToString();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", ex.Message, true);
            }
        }       
        protected void txtSafeDrop_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtCashReceived.Text != "" && txtSafeDrop.Text != "")
                {
                    txtCashOnHand.Text = (Convert.ToDecimal(txtCashReceived.Text) - Convert.ToDecimal(txtSafeDrop.Text)).ToString();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        protected void txtusdreceived_TextChanged(object sender, EventArgs e)
        {
            TotCashpaid();
        }
    }
}