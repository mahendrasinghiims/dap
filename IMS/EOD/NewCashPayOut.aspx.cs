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
namespace IMS.EOD
{
    public partial class NewCashPayOut : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();

        DataTable dtBlank = null; SqlConnection contran; SqlCommand cmd;
        String sql; IDataReader DataReader = null; SqlDatabase db;
        private static string _loginId = string.Empty;
        private static DateTime _sessionEntryDate = DateTime.Now;
        static string _file = "";
        static string _imgName = "";
        static string _CompanyId, _SiteId = string.Empty;
        static decimal _CashPayoutId = 0M;
        static string _EmployeeId = string.Empty;
        static List<EODFileModel> _lstCashPayoutInvoice = new List<EODFileModel>();
        static List<EODFileModel> _lstInternalCashPayoutInvoice = new List<EODFileModel>();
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
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["dt"] != null && Request.QueryString["sid"] != null)
                    {
                        string param1Value = Request.QueryString["dt"];
                        string param2Value = Request.QueryString["sid"];
                        Session["SId"] = param2Value;
                        string param3Value = Request.QueryString["id"];
                        string param4Value = Request.QueryString["loginid"];//InitiateBy
                        Session["EId"] = param4Value;
                        _sessionEntryDate =Convert.ToDateTime(param1Value);
                        _CashPayoutId = Convert.ToDecimal(param3Value);
                        if (_CashPayoutId > 0)
                            PopulateRecordForStatus();

<<<<<<< .mine
                    PayrollQuery.FillDDNon(ddlToManagement, "SELECT [EmpId],[EmpName] FROM [RetailERP_Park].dbo.[tbl_Employee] WHERE [DesignationId]='4' ORDER BY [EmpName]", "EmpName", "EmpId");
                    ddlToManagement.Items.Insert(0, new ListItem("---Select---", "0"));

                    PayrollQuery.FillDDNon(ddlCashreceived, "SELECT [EmpId],[EmpName] FROM [RetailERP_Park].dbo.[tbl_Employee] WHERE [DesignationId]!='4' AND SiteId='" + Session["SId"].ToString() + "'  ORDER BY [EmpName]", "EmpName", "EmpId");
                    ddlCashreceived.Items.Insert(1, new ListItem("ThirdPary", "Th0001"));                  
                    ddlCashreceived.Items.Insert(0, new ListItem("---Select---", "0"));

                    DataTable dt=ERPDAL.ShowResult.FetchDataTable("SELECT ID,PaymentType FROM tbl_PaymentType");
                    ddlpaymenttype.DataSource = dt;                    
                    ddlpaymenttype.DataValueField = "ID";
                    ddlpaymenttype.DataTextField = "PaymentType";
                    ddlpaymenttype.DataBind();

                    DataTable dtreceive = ERPDAL.ShowResult.FetchDataTable("SELECT ID,PaymentType FROM tbl_ReceivePaymentType");
                    ddlCashReceivedType.DataSource = dtreceive;
                    ddlCashReceivedType.DataValueField = "ID";
                    ddlCashReceivedType.DataTextField = "PaymentType";
                    ddlCashReceivedType.DataBind();

                    string str = "CP" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                    txtDocNo.Text = new CashPayOutProvider().GenerateDocumentNoBySiteId(str);
                    if (Request.QueryString["VId"] == null)
                    {
                        gvbind();
                        BindblankInvoiceGrid();
                        if (Session["EODDt"]!=null)
                        {
                            txtDate.Text = Session["EODDt"].ToString();// DateTime.Now.ToString("dd-MMM-yyyy"); txtActualBankDeposite
                            txtDocDate.Text = Session["EODDt"].ToString();
                        }
                        else
                        {
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                            txtDocDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        }
                        txtInit.ReadOnly = false;
                        if (Session["EId"] != null)
                            _loginId = Session["EId"].ToString();
                        if (Session["EODDt"].ToString() != string.Empty)
                            DateTime.TryParse(Session["EODDt"].ToString(), out _sessionEntryDate);
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter entry date...!');", true); return;
                        }
=======












































>>>>>>> .theirs
                        if (Session["SId"] != null)
                            _SiteId = Session["SId"].ToString();
                        if (Session["EId"] != null)
                            _EmployeeId= _loginId = Session["EId"].ToString();
                        BindVendorItemsGrid();
                        BindReconcileifiles();
                        decimal bankDropId = new BankDropProvider().GetEodBankDropId(_EmployeeId, _sessionEntryDate, Session["SId"].ToString());
                        if (bankDropId > 0M)
                        {
                            decimal actualBankDepositAmount = new BankDropProvider().GetActualBankDepositByBankdropId(bankDropId);
                            txtActualBankDeposite.Text = actualBankDepositAmount.ToString();
                        }
                        if (_CashPayoutId > 0)
                            PopulateRecord();
                        TotPayOut();
                        TotCashpaid();
                        if (txtCashReceived.Text != "" && txtCashInHand.Text != "")
                        {
                            //txtDifference.Text = (Convert.ToDecimal(txtCashInHand.Text) - (Convert.ToDecimal(txtCashReceived.Text) + Convert.ToDecimal(txtPayOut.Text))).ToString();
                            txtDifference.Text = (Convert.ToDecimal(txtCashInHand.Text) - Convert.ToDecimal(txtTotAvailDepositeBank.Text)).ToString();
                            //FillDiff();
                        }
                        btnSubmit.Visible = false;
                        db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                        PayrollQuery.FillDDNon(ddlThirdPartyEmp, "SELECT [EmpId],[EmpName] FROM [RetailERP_Park].dbo.[tbl_Employee] WHERE [DesignationId]!='4' AND SiteId='" + Session["SId"].ToString() + "'  ORDER BY [EmpName]", "EmpName", "EmpId");
                        ddlThirdPartyEmp.Items.Insert(0, new ListItem("---Select---", "0"));

                        PayrollQuery.FillDDNon(ddlToManagement, "SELECT [EmpId],[EmpName] FROM [RetailERP_Park].dbo.[tbl_Employee] WHERE [DesignationId]='4' ORDER BY [EmpName]", "EmpName", "EmpId");
                        ddlToManagement.Items.Insert(0, new ListItem("---Select---", "0"));

                        PayrollQuery.FillDDNon(ddlCashreceived, "SELECT [EmpId],[EmpName] FROM [RetailERP_Park].dbo.[tbl_Employee] WHERE [DesignationId]!='4' AND SiteId='" + Session["SId"].ToString() + "'  ORDER BY [EmpName]", "EmpName", "EmpId");
                        ddlCashreceived.Items.Insert(1, new ListItem("ThirdPary", "Th0001"));
                        ddlCashreceived.Items.Insert(0, new ListItem("---Select---", "0"));

                        DataTable dt = ERPDAL.ShowResult.FetchDataTable("SELECT ID,PaymentType FROM tbl_PaymentType");
                        ddlpaymenttype.DataSource = dt;
                        ddlpaymenttype.DataValueField = "ID";
                        ddlpaymenttype.DataTextField = "PaymentType";
                        ddlpaymenttype.DataBind();

                    }
                    else
                    {
                        btnSubmit.Visible = true;
                        db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                        PayrollQuery.FillDDNon(ddlThirdPartyEmp, "SELECT [EmpId],[EmpName] FROM [RetailERP_Park].dbo.[tbl_Employee] WHERE [DesignationId]!='4' AND SiteId='" + Session["SId"].ToString() + "'  ORDER BY [EmpName]", "EmpName", "EmpId");
                        ddlThirdPartyEmp.Items.Insert(0, new ListItem("---Select---", "0"));

                        PayrollQuery.FillDDNon(ddlToManagement, "SELECT [EmpId],[EmpName] FROM [RetailERP_Park].dbo.[tbl_Employee] WHERE [DesignationId]='4' ORDER BY [EmpName]", "EmpName", "EmpId");
                        ddlToManagement.Items.Insert(0, new ListItem("---Select---", "0"));

                        PayrollQuery.FillDDNon(ddlCashreceived, "SELECT [EmpId],[EmpName] FROM [RetailERP_Park].dbo.[tbl_Employee] WHERE [DesignationId]!='4' AND SiteId='" + Session["SId"].ToString() + "'  ORDER BY [EmpName]", "EmpName", "EmpId");
                        ddlCashreceived.Items.Insert(1, new ListItem("ThirdPary", "Th0001"));
                        ddlCashreceived.Items.Insert(0, new ListItem("---Select---", "0"));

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
                            if (Session["EODDt"] != null)
                            {
                                txtDate.Text = Session["EODDt"].ToString();// DateTime.Now.ToString("dd-MMM-yyyy"); txtActualBankDeposite
                                txtDocDate.Text = Session["EODDt"].ToString();
                            }
                            else
                            {
                                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                                txtDocDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                            }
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
                            else
                                btnSubmit.Text = "Save";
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
                            if (_CashPayoutId > 0)
                                PopulateRecordForStatus();
                        }
                        TotPayOut();
                        TotCashpaid();
                        if (txtCashReceived.Text != "" && txtCashInHand.Text != "")
                        {
                            //txtDifference.Text = (Convert.ToDecimal(txtCashInHand.Text) - (Convert.ToDecimal(txtCashReceived.Text) + Convert.ToDecimal(txtPayOut.Text))).ToString();
                            txtDifference.Text = (Convert.ToDecimal(txtCashInHand.Text) - Convert.ToDecimal(txtTotAvailDepositeBank.Text)).ToString();
                            //FillDiff();
                        }
                    }
                }
                else { Response.Redirect("../default.aspx"); }
                DisableEnable();
            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        void BindReconcileifiles()
        {
            List<EODFileModel> fileResult = new CashPayOutProvider().GetReconcileFilesForCashPayout(_EmployeeId, _sessionEntryDate, Session["SId"].ToString());

            List<EODFileModel> fileResultBank = new CashPayOutProvider().GetReconcileFilesForCashPayoutNew(_EmployeeId, _sessionEntryDate, Session["SId"].ToString(), "Bank Drops");
            var finalList = fileResult.Concat(fileResultBank);

            dlImg.DataSource = finalList;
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
                txtInit.Text = result.InitiateComment;
                txtSafeDrop.Text = result.ToSafeDrop.ToString();
                txtCashInHand.Text = result.CashInHand.ToString();
                txtDifference.Text = result.Difference.ToString();
                txtCashOnHand.Text = result.CashOnHand.ToString();
                txtCashReceivedRent.Text = result.CashReceivedRentOther.ToString();
                txtCarWash.Text = result.CarWash.ToString();
                Session["TotalAvailDepositeBank"] = result.AvailableCashToDepositInBank.ToString();
                btnSubmit.Text = "Update";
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
                gvVendorItem.DataSource = _lstVendorItems;
                gvVendorItem.DataBind();
                txtCashPayOutTill.Text = result.CashPayOutFromTill.ToString();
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
                txtDifference.Text = result.Difference.ToString();
                txtCashOnHand.Text = result.CashOnHand.ToString();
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
                txtPayBy.Text = result.PaymentBy;
                txtInit.Text = result.InitiateComment;
                bool isApproved = new AuditProvider().GetStatusByCashPayoutId(_CashPayoutId, Session["SId"].ToString());
                if (!isApproved && Session["mRoleID"].ToString() == "3")
                {
                    btnApproved.Visible = true;
                    //txtApp2.ReadOnly = false;
                    btnSubmit.Visible = false;
                    btnReturn.Visible = true;
                }
                else
                {
                    btnSubmit.Visible = true;
                    btnSubmit.Text = "Update";
                    txtInit.ReadOnly = false;
                }

            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                CashPayoutModel model = new CashPayoutModel();
                CashPayoutDetailModel cashPayoutDetailModel = new CashPayoutDetailModel();
                EODFileModel eodFileModel = new EODFileModel();
                decimal cashRecieved, grandTotalCashPaid, availableCashToDepositInBank, actualBankDeposit, cashPayOutFromTill, cashLottoPayOutFromTill = 0M;
                decimal totalPayout, cashPaidToStorePurchase, cashPaidToEmployee, cashPaidToManagement, cashShortAddedChange,
                    giftCertificateUSDollar, totalInternalCashPaid, ToSafeDrop, CashInHand, Difference, cashPaidFromSafe = 0M,USDReceived=0M;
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
                    decimal.TryParse(txtusdreceived.Text.Trim(), out USDReceived);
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
                    model.TransactionDocDate = _sessionEntryDate;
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
                    if (lstEmpReceived.Count > 0)
                    {
                        foreach (var employee in lstEmpReceived)
                        {
                            model.CashPayoutReceivedList.Add(employee);
                        }
                    }
                    if (lstManagementEmp.Count > 0)
                    {
                        foreach (var mgmtEmployee in lstManagementEmp)
                        {
                            model.CashPayoutManagementEmployeeList.Add(mgmtEmployee);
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
                    model.CashReceivedRentOther = Convert.ToDecimal(txtCashReceivedRent.Text);
                    model.PaymentTypeId = Convert.ToInt32(ddlpaymenttype.SelectedValue);
                    model.USDReceived = USDReceived;

                    var msgCode = new CashPayOutProvider().SaveUpdateCashPayout(model);
                    _lstCashPayoutDetail = new List<CashPayoutDetailModel>();
                    _lstCashPayoutInvoice = new List<EODFileModel>();
                    _lstInternalCashPayoutInvoice = new List<EODFileModel>();
                    lstEmp = new List<CashPayoutDetailModel>();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !'); window.location='" + Request.ApplicationPath + "/EOD/NewCashPayOut.aspx';", true);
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
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            if (Session["mRoleID"].ToString() == "3")
            {

                btnSubmit_Click(null, null);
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
                if (Session["mRoleID"].ToString() == "3")
                {
                    sql = "update tbl_EODCashOut set IsReturn=1,App2Comment='" + txtInit.Text.Trim() + "' where  EODCashPayoutID='" + _CashPayoutId + "'";
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Cashpayout is returned back to initiator.');", true);
                    btnApproved.Visible = false;
                    btnReturn.Visible = false;
                }
            }
            catch
            {

            }
        }

        private DataTable MakeNamesTable()
        {

            DataTable namesTable = new DataTable("Names");

            DataColumn SNo = new DataColumn();
            SNo.DataType = System.Type.GetType("System.Int32");
            SNo.ColumnName = "SNo";
            namesTable.Columns.Add(SNo);

            DataColumn InvNo = new DataColumn();
            InvNo.DataType = System.Type.GetType("System.String");
            InvNo.ColumnName = "InvNo";
            namesTable.Columns.Add(InvNo);

            DataColumn Item = new DataColumn();
            Item.DataType = System.Type.GetType("System.String");
            Item.ColumnName = "Item";
            namesTable.Columns.Add(Item);

            DataColumn Qty = new DataColumn();
            Qty.DataType = System.Type.GetType("System.String");
            Qty.ColumnName = "Qty";
            namesTable.Columns.Add(Qty);
            //namesTable.Columns["BudgetHeadid"].Unique = true;

            DataColumn Amount = new DataColumn();
            Amount.DataType = System.Type.GetType("System.String");
            Amount.ColumnName = "Amount";
            namesTable.Columns.Add(Amount);

            DataColumn GST = new DataColumn();
            GST.DataType = System.Type.GetType("System.String");
            GST.ColumnName = "GST";
            namesTable.Columns.Add(GST);

            DataColumn Total = new DataColumn();
            Total.DataType = System.Type.GetType("System.String");
            Total.ColumnName = "TotalAmt";
            namesTable.Columns.Add(Total);

            DataColumn CashPO = new DataColumn();
            CashPO.DataType = System.Type.GetType("System.String");
            CashPO.ColumnName = "CashPO";
            namesTable.Columns.Add(CashPO);

            DataColumn Vendor = new DataColumn();
            Vendor.DataType = System.Type.GetType("System.String");
            Vendor.ColumnName = "Vendor";
            namesTable.Columns.Add(Vendor);

            DataColumn SaleType = new DataColumn();
            SaleType.DataType = System.Type.GetType("System.String");
            SaleType.ColumnName = "SaleType";
            namesTable.Columns.Add(SaleType);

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
        //protected void ddlVendor_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (ddlVendor.SelectedIndex > 0)
        //    {
        //        DataTable dtAdd = Query.ShowResult.FetchDataTable("SELECT [VendorAdd] FROM [tbl_Vendor] WHERE [VendorId]='" + ddlVendor.SelectedValue + "'");
        //        if (dtAdd != null)
        //        {
        //            if (dtAdd.Rows.Count > 0)
        //            {
        //                txtaddress.Text = dtAdd.Rows[0]["VendorAdd"].ToString();
        //            }
        //            dtAdd.Dispose(); dtAdd.Clear(); dtAdd = null;
        //        }
        //    }
        //    else
        //    {
        //        txtaddress.Text = "";
        //    }
        //}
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
            txtTotCashPaid.Text = (Convert.ToDouble(txtPayOut.Text.Trim() != "" ? txtPayOut.Text : "0.000") - Convert.ToDouble(txtPaidFromSafe.Text.Trim()!=""? txtPaidFromSafe.Text:"0.000")).ToString("0.00");
            //txtTotCPGross.Text = txtTotCashPaid.Text;
            double CashReceived = 0;
            if (lstEmpReceived.Count > 0)
            {
                CashReceived = Convert.ToDouble(lstEmpReceived.Sum(cc => cc.CashPaidAmount));
            }
            if (!string.IsNullOrWhiteSpace(txtCashReceived.Text))
            {
                //txtTotAvailDepositeBank.Text = (Convert.ToDouble(txtCashInHand.Text.Trim() != "" ? txtCashInHand.Text : "0.000") - (Convert.ToDouble(txtTotCPGross.Text.Trim() != "" ? txtTotCPGross.Text : "0.000"))).ToString("0.00");
                txtTotAvailDepositeBank.Text = (Convert.ToDouble(txtCashReceived.Text)+ CashReceived + Convert.ToDouble(txtCashReceivedRent.Text) - (Convert.ToDouble(txtInternalPayOut.Text)+Convert.ToDouble(txtusdreceived.Text))).ToString();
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
                txtInit.Text = DataReader["InitiateComment"].ToString();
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
                txtDrop_TextChanged(null,null);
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
                PaymentType=ddlpaymenttype.SelectedItem.ToString(),
                PaymentTypeId=Convert.ToInt32(ddlpaymenttype.SelectedValue),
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
            List<InvoiceModel> result = new CashPayOutProvider().GetVendorItemsList(_loginId, sessionDate, Session["SId"].ToString());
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

        protected void txtCashOnHand_TextChanged(object sender, EventArgs e)
        {
            CalculateCashInHand();
            TotCashpaid();
            FillDiff();
        }
        protected void txtCashReceivedRent_TextChanged(object sender, EventArgs e)
        {
            TotCashpaid();
            CalculateCashInHand();
            FillDiff();
        }
        private void CalculateCashInHand()
        {
            try
            {
                //txtCashInHand.Text = (Convert.ToDecimal(txtCashReceived.Text) + Convert.ToDecimal(txtCashOnHand.Text) + Convert.ToDecimal(txtCashReceivedRent.Text) - Convert.ToDecimal(txtInternalPayOut.Text)).ToString();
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
            TotCashpaid();
            //txtTotAvailDepositeBank.Text=(Convert.ToDecimal(txtTotAvailDepositeBank.Text)+ Convert.ToDecimal(txtCashReceived.Text)).ToString();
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
                    TotCashpaid();
                    //txtTotAvailDepositeBank.Text = (Convert.ToDecimal(txtTotAvailDepositeBank.Text) - employeeAmount).ToString();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", ex.Message, true);
            }
        }

        protected void txtDrop_TextChanged(object sender, EventArgs e)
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
        protected   void txtusdreceived_TextChanged(object sender, EventArgs e)
        {
            TotCashpaid();
        }
    }
}