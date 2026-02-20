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
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class BankDrops : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        DataTable dtBlank = null;
        DataTable dtCBlank = null;
        //DataTable dtMCBlank = null;
        SqlConnection contran; SqlCommand cmd;
        String sql; IDataReader DataReader = null; SqlDatabase db;
        DateTime _TransactionDocDate = DateTime.Now;
        DateTime initiateDate = DateTime.Now;
        List<BankDropDetailModel> _ListChequeDetail = new List<BankDropDetailModel>();
        List<BankDropDetailModel> _ListCashDetail = new List<BankDropDetailModel>();
        static decimal _BankDropId = 0M;
        static string _CompanyId, _SiteId, _EmployeeId = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {

            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                _ListCashDetail.Clear();
                if (Session["mRoleID"] != null && Session["EId"] != null)
                {
                    if (Request.QueryString["EODDt"] != null)
                    {
                        Session["EODDt"] = Request.QueryString["EODDt"].ToString();
                    }
                    if (Request.QueryString["SId"] != null)
                    {
                        Session["SId"] = Request.QueryString["SId"].ToString();
                    }
                    Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                    Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [BankName]", "BankName", "BankName");
                    ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
                    if (Request.QueryString["VId"] == null)
                    {
                        txtDocDate.Text = Session["EODDt"].ToString();//DateTime.Now.ToString("dd-MMM-yyyy");
                        if (Session["EODDt"].ToString() != string.Empty)
                            _TransactionDocDate = Convert.ToDateTime(Session["EODDt"]);

                        if (Session["SId"].ToString() != string.Empty)
                            _SiteId = Session["SId"].ToString();

                        if (Session["VId"].ToString() != string.Empty)
                            _CompanyId = Session["VId"].ToString();

                        if (Session["EId"].ToString() != string.Empty)
                            _EmployeeId = Session["EId"].ToString();

                        txtTotAvailDepositeBank.Text = new BankDropProvider().GetBankDropAmountFromCashPayout(_TransactionDocDate, Session["SId"].ToString()).ToString();
                        string str = "BD" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtDocNo.Text = new BankDropProvider().GenerateDocumentNoBySiteId(str);
                        BindEODfile();
                        gvbind();
                        //BindInvoiceDropdown();
                        BindInternalPaymentGrid();
                        _BankDropId = new BankDropProvider().GetEodBankDropId(_EmployeeId, _TransactionDocDate, Session["SId"].ToString());
                        if (_BankDropId > 0)
                            PopulateRecord();
                    }

                    if (Request.QueryString["vid"] != null)
                    {
                        ViewState["BankDropId"] = Convert.ToDecimal(Request.QueryString["vid"]);
                        PopulateRecordForStatus();
                        BindEODfile();
                    }
                    DisableEnable();
                }
                else
                {
                    Response.Redirect("../default.aspx");
                }
            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtDocDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        public void BindEODfile()
        {
            string saleType = "Bank Drops";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDocDate.Text), Session["SId"].ToString());
            dlImg.DataSource = result;
            dlImg.DataBind();
        }
        public void PopulateRecord()
        {
            if (_BankDropId > 0M)
            {
                var result = new BankDropProvider().GetBankDropDetails(_BankDropId, _EmployeeId, _TransactionDocDate, Session["SId"].ToString());
                if (result != null)
                    ddlBank.SelectedValue = result.Bank;
                else
                    ddlBank.SelectedValue = "0";
                txtDocDate.Text = result.SaleDocDate.ToString("dd-MMM-yyyy");
                txtDocNo.Text = result.SaleDocId;
                txtParticular.Text = result.Particular;

                _ListChequeDetail = result.ChequeDetailList;
                if (_ListChequeDetail.Count > 0)
                {
                    gvCheque.DataSource = _ListChequeDetail;
                    gvCheque.DataBind();
                    ViewState["ListChequeDetail"] = _ListChequeDetail;
                }
                else
                {
                    dtBlank = MakeNamesTable();
                    dtBlank.Rows.Add(1, "", "", "");
                    gvCheque.DataSource = dtBlank;
                    gvCheque.DataBind();
                    //BindInvoiceDropdown();
                }
                _ListCashDetail = result.CashDetailList;
                if (_ListCashDetail.Count > 0)
                {
                    gvCash.DataSource = _ListCashDetail;
                    gvCash.DataBind();
                    ViewState["ListCashDetail"] = _ListCashDetail;
                }
                else
                {
                    dtBlank = MakeNamesTableC();
                    dtBlank.Rows.Add(1, "", "", "", 1);
                    gvCash.DataSource = dtBlank;
                    gvCash.DataBind();
                }
                //txtCashPaidToEmp.Text = result.CashPaidToEmp.ToString();
                //ddlThirdPartyEmp.SelectedValue = result.CashPaidToEmpNm;
                txtInit.Text = result.InitiateComment;
                bool isApproved = new AuditProvider().GetStatusByCashPayoutId(_BankDropId, Session["SId"].ToString());
                if (!isApproved && Session["mRoleID"].ToString() == "3")
                {
                    btnApproved.Visible = true;
                    txtApp2.ReadOnly = false;
                    btnSubmit.Visible = false;
                }
                else
                {
                    btnSubmit.Visible = true;
                    btnSubmit.Text = "Update";
                }

            }
        }

        public void PopulateRecordForStatus()
        {
            if (Convert.ToInt32(ViewState["BankDropId"]) > 0M)
            {
                string siteCode = "";
                if (Request.QueryString["vid"] != null)
                {
                    siteCode = Request.QueryString["SId"];
                }
                else
                {
                    siteCode = Session["SId"].ToString();
                }
                var result = new BankDropProvider().GetBankDropDetailsForBankDropStatusById(Convert.ToInt32(ViewState["BankDropId"]), siteCode);
                ddlBank.SelectedValue = result.Bank;
                txtDocDate.Text = result.SaleDocDate.ToString("dd-MMM-yyyy");
                txtDocNo.Text = result.SaleDocId;
                txtParticular.Text = result.Particular;

                _ListChequeDetail = result.ChequeDetailList;
                if (_ListChequeDetail.Count > 0)
                {
                    gvCheque.DataSource = _ListChequeDetail;
                    gvCheque.DataBind();
                    //BindInvoiceDropdown();
                    ViewState["ListChequeDetail"] = _ListChequeDetail;
                }
                else
                {
                    dtBlank = MakeNamesTable();
                    dtBlank.Rows.Add(1, "", "", "");
                    gvCheque.DataSource = dtBlank;
                    gvCheque.DataBind();
                    BindInvoiceDropdown();
                }
                _ListCashDetail = result.CashDetailList;
                if (_ListCashDetail.Count > 0)
                {
                    gvCash.DataSource = _ListCashDetail;
                    gvCash.DataBind();
                    ViewState["ListCashDetail"] = _ListCashDetail;
                }
                else
                {
                    dtBlank = MakeNamesTableC();
                    gvCash.DataSource = dtBlank;
                    gvCash.DataBind();
                }
                //txtCashPaidToEmp.Text = result.CashPaidToEmp.ToString();
                //ddlThirdPartyEmp.SelectedValue = result.CashPaidToEmpNm;
                txtInit.Text = result.InitiateComment;
                bool isApproved = new AuditProvider().GetStatusByCashPayoutId(_BankDropId, Session["SId"].ToString());
                if (!isApproved && Session["mRoleID"].ToString() == "3")
                {
                    btnApproved.Visible = true;
                    txtApp2.ReadOnly = false;
                    btnSubmit.Visible = false;
                }
                else
                {
                    btnSubmit.Visible = true;
                    btnSubmit.Text = "Update";
                }
            }
        }
        public void BindInvoiceDropdown()
        {
            if (Session["SId"] != null)
            {
                var result = new BankDropProvider().GetInvoiceNoForDropdown(_TransactionDocDate, Session["SId"].ToString());

                if (gvCheque.DataSource != null)
                {
                    DropDownList ddlInvoiceNo = gvCheque.FooterRow.FindControl("ddlInvoiceNo") as DropDownList;
                    result.Insert(0, new InvoiceModel
                    {
                        InvoiceId = 0,
                        InvoiceNo = "<-Select->"
                    });
                    ddlInvoiceNo.DataSource = result;
                    ddlInvoiceNo.DataTextField = "InvoiceNo";
                    ddlInvoiceNo.DataValueField = "InvoiceId";
                    ddlInvoiceNo.SelectedIndex = 0;
                    ddlInvoiceNo.DataBind();
                }
            }
        }
        void gvbind()
        {
            //sql = "";
            //sql = "SELECT MAX(SNo)+1 AS DId FROM [tbl_EODBankDrop]";
            //if (DataReader != null) DataReader.Close();
            //DataReader = db.ExecuteReader(CommandType.Text, sql);
            dtBlank = MakeNamesTable();
            dtBlank.Rows.Add(1, "", "", "");

            dtCBlank = MakeNamesTableC();
            dtCBlank.Rows.Add(1, "", "", "");

            gvCheque.DataSource = dtBlank;
            gvCheque.DataBind();

            gvCash.DataSource = dtCBlank;
            gvCash.DataBind();

            //DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODFile] WHERE [SaleType]='Bank Drops' AND [SaleDocId] IS NULL AND [InitDate]='" + txtDocDate.Text + "'");
            //if (srch != null)
            //{
            //    gvUpload.DataSource = srch;
            //    gvUpload.DataBind();
            //    srch.Dispose(); srch.Clear(); srch = null;
            //}

        }
        protected void btnBankAdd_Click(object sender, EventArgs e)
        {
            TextBox txtChequeBankName = (TextBox)gvCheque.FooterRow.FindControl("txtChequeBankName");
            if (!string.IsNullOrWhiteSpace(txtChequeBankName.Text))
            {
                //TextBox txtChequeBankName = (TextBox)gvCheque.FooterRow.FindControl("txtChequeBankName");
                TextBox txtChequeNo = (TextBox)gvCheque.FooterRow.FindControl("txtChequeNo");
                TextBox txtChequeDate = (TextBox)gvCheque.FooterRow.FindControl("txtChequeDate");
                TextBox txtChequeAmt = (TextBox)gvCheque.FooterRow.FindControl("txtChequeAmt");
                DropDownList ddlInvoiceNo = (DropDownList)gvCheque.FooterRow.FindControl("ddlInvoiceNo");
                if (txtChequeNo.Text.Trim() != "" && txtChequeDate.Text.Trim() != "" && txtChequeAmt.Text.Trim() != "")
                {
                    if(ViewState["ListChequeDetail"]!=null)
                    {
                       _ListChequeDetail = ViewState["ListChequeDetail"] as List<BankDropDetailModel>;
                    }
                    _ListChequeDetail.Add(new BankDropDetailModel
                    {
                        BankName = txtChequeBankName.Text,
                        //InvoiceNo = ddlInvoiceNo.SelectedItem.Text,
                        ChequeNo = txtChequeNo.Text,
                        ChequeDate = Convert.ToDateTime(txtChequeDate.Text),
                        ChequeAmount = Convert.ToDecimal(txtChequeAmt.Text),
                        CreatedBy = Session["EId"].ToString(),
                        CreatedDate = Convert.ToDateTime(Session["EODDt"]),
                        StrChequeDate = txtChequeDate.Text,
                    });
                    gvCheque.DataSource = _ListChequeDetail;
                    gvCheque.DataBind();
                    ViewState["ListChequeDetail"] = _ListChequeDetail;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Cheque No , Cheque Date and Cheque Amount...!');", true);
                }
                //BindInvoiceDropdown();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter bank name of cheque...!');", true);
            }
        }
        protected void btnCashAdd_Click(object sender, EventArgs e)
        {

            TextBox txtCAD = (TextBox)gvCash.FooterRow.FindControl("txtCAD");
            TextBox txtUSD = (TextBox)gvCash.FooterRow.FindControl("txtUSD");
            TextBox txtCashAmt = (TextBox)gvCash.FooterRow.FindControl("txtCashAmt");
            decimal cad, usd = 0M;
            decimal.TryParse(txtCAD.Text, out cad);
            decimal.TryParse(txtUSD.Text, out usd);
            if (ViewState["ListCashDetail"] != null)
            {
                _ListCashDetail = ViewState["ListCashDetail"] as List<BankDropDetailModel>;
            }
            _ListCashDetail.Add(new BankDropDetailModel
            {
                CashCAD = cad,
                CashUSD = usd,
            });
            
            gvCash.DataSource = _ListCashDetail;
            gvCash.DataBind();
            ViewState["ListCashDetail"] = _ListCashDetail;
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            btnSubmit.Enabled = false;
            decimal ActualBankDropAmount = 0;
            BankDropModel bankDropModel = new BankDropModel();
            BankDropDetailModel bankDropDetailModel = new BankDropDetailModel();
            if (ViewState["ListChequeDetail"] != null)
                _ListChequeDetail = ViewState["ListChequeDetail"] as List<BankDropDetailModel>;
            if (ViewState["ListCashDetail"] != null)
                _ListCashDetail = ViewState["ListCashDetail"] as List<BankDropDetailModel>;
            List<CashPayoutDetailModel> lstCashPayoutDetailModels = new BankDropProvider().GetInterPaymentList(_EmployeeId, _TransactionDocDate);
            if (ddlBank.SelectedIndex > 0)
            {
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Bankdrop' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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

                decimal cashPaidToEmp = 0M;
                //decimal.TryParse(txtCashPaidToEmp.Text.Trim(), out cashPaidToEmp);
                bankDropModel.BankDropId = _BankDropId;
                bankDropModel.Bank = ddlBank.SelectedValue;
                bankDropModel.SaleDocId = txtDocNo.Text.Trim();
                bankDropModel.SaleDocDate = Convert.ToDateTime(txtDocDate.Text.Trim());
                bankDropModel.Particular = txtParticular.Text.Trim();
                bankDropModel.App1 = arr[0].ToString();
                bankDropModel.App1Comment = txtApp1.Text.Trim();
                bankDropModel.App2 = arr[1].ToString();
                bankDropModel.App2Comment = txtApp2.Text.Trim();
                bankDropModel.App3 = arr[2].ToString();
                bankDropModel.App3Comment = txtApp3.Text.Trim();
                bankDropModel.InitiateComment = txtInit.Text.Trim();
                bankDropModel.Status = 0;
                bankDropModel.CompId = _CompanyId;
                bankDropModel.SiteId = _SiteId;
                if (lstCashPayoutDetailModels.Count > 0)
                    bankDropModel.CashPaidToEmp = lstCashPayoutDetailModels.Sum(cc => cc.CashPaidAmount);
                bankDropModel.InitiateComment = txtInit.Text.Trim();
                bankDropModel.InitiateBy = Session["EId"].ToString();
                bankDropModel.InitiateDate = DateTime.Now;
                if (Session["mRoleID"].ToString() == "3")
                    bankDropModel.IsApproved = true;
                else
                    bankDropModel.IsApproved = false;
                //bankDropModel.CashPaidToEmpNm = ddlThirdPartyEmp.SelectedValue;
                if (_ListChequeDetail!=null && _ListChequeDetail.Count > 0)
                    bankDropModel.ChequeDetailList.AddRange(_ListChequeDetail);
                if (_ListCashDetail!=null && _ListCashDetail.Count > 0)
                    bankDropModel.CashDetailList.AddRange(_ListCashDetail);
                if (_ListCashDetail != null)
                    ActualBankDropAmount=_ListCashDetail.Sum(cc => cc.CashCAD + cc.CashUSD);
                if (_ListChequeDetail != null)
                {
                    ActualBankDropAmount = ActualBankDropAmount + _ListChequeDetail.Sum(cc => cc.ChequeAmount);
                }
                bankDropModel.ActualBankDropAmount = ActualBankDropAmount;// _ListCashDetail.Sum(cc => cc.CashCAD + cc.CashUSD) + _ListChequeDetail.Sum(cc => cc.ChequeAmount);
                
                var msgCode = new BankDropProvider().SaveUpdateBankdrop(bankDropModel);

                _ListCashDetail = new List<BankDropDetailModel>();
                _ListChequeDetail = new List<BankDropDetailModel>();
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Bank drops saved successfully.');", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !'); window.location='" + Request.ApplicationPath + "/EOD/BankDrops.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Bank Name...!');", true);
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
                    sql = "update tbl_EODBankDrop set IsReturn=1,App2Comment='" + txtApp2.Text.Trim() + "',ReturnedDate='" + DateTime.Now + "' where  BankDropID='" + _BankDropId + "'";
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

            DataTable namesTableBD = new DataTable("NamesBD");

            DataColumn SNo = new DataColumn();
            SNo.DataType = System.Type.GetType("System.Int32");
            SNo.ColumnName = "SNo";
            namesTableBD.Columns.Add(SNo);

            DataColumn BankName = new DataColumn();
            BankName.DataType = System.Type.GetType("System.String");
            BankName.ColumnName = "BankName";
            namesTableBD.Columns.Add(BankName);

            DataColumn InvoiceNo = new DataColumn();
            InvoiceNo.DataType = System.Type.GetType("System.String");
            InvoiceNo.ColumnName = "InvoiceNo";
            namesTableBD.Columns.Add(InvoiceNo);

            DataColumn ChequeNo = new DataColumn();
            ChequeNo.DataType = System.Type.GetType("System.String");
            ChequeNo.ColumnName = "ChequeNo";
            namesTableBD.Columns.Add(ChequeNo);



            DataColumn StrChequeDate = new DataColumn();
            StrChequeDate.DataType = System.Type.GetType("System.String");
            StrChequeDate.ColumnName = "StrChequeDate";
            namesTableBD.Columns.Add(StrChequeDate);
            //namesTable.Columns["BudgetHeadid"].Unique = true;

            DataColumn ChequeAmount = new DataColumn();
            ChequeAmount.DataType = System.Type.GetType("System.String");
            ChequeAmount.ColumnName = "ChequeAmount";
            namesTableBD.Columns.Add(ChequeAmount);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTableBD.Columns.Add(srno);

            return namesTableBD;
        }
        private DataTable MakeNamesTableC()
        {

            DataTable namesTableC = new DataTable("NamesC");

            DataColumn SNo = new DataColumn();
            SNo.DataType = System.Type.GetType("System.Int32");
            SNo.ColumnName = "SNo";
            namesTableC.Columns.Add(SNo);

            DataColumn CashCAD = new DataColumn();
            CashCAD.DataType = System.Type.GetType("System.String");
            CashCAD.ColumnName = "CashCAD";
            namesTableC.Columns.Add(CashCAD);

            DataColumn CashUSD = new DataColumn();
            CashUSD.DataType = System.Type.GetType("System.String");
            CashUSD.ColumnName = "CashUSD";
            namesTableC.Columns.Add(CashUSD);
            //namesTable.Columns["BudgetHeadid"].Unique = true;

            DataColumn CashAmount = new DataColumn();
            CashAmount.DataType = System.Type.GetType("System.String");
            CashAmount.ColumnName = "CashAmount";
            namesTableC.Columns.Add(CashAmount);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTableC.Columns.Add(srno);

            return namesTableC;
        }
        private DataTable MakeNamesTableMC()
        {

            DataTable namesTableMC = new DataTable("NamesMC");

            DataColumn SNo = new DataColumn();
            SNo.DataType = System.Type.GetType("System.Int32");
            SNo.ColumnName = "SNo";
            namesTableMC.Columns.Add(SNo);

            DataColumn Particular = new DataColumn();
            Particular.DataType = System.Type.GetType("System.String");
            Particular.ColumnName = "Particular";
            namesTableMC.Columns.Add(Particular);

            DataColumn Amount = new DataColumn();
            Amount.DataType = System.Type.GetType("System.String");
            Amount.ColumnName = "Amount";
            namesTableMC.Columns.Add(Amount);
            //namesTable.Columns["BudgetHeadid"].Unique = true;

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTableMC.Columns.Add(srno);

            return namesTableMC;
        }
        protected void DeleteCustomer(object sender, EventArgs e)
        {
            //LinkButton lnkRemove = (LinkButton)sender;
            //Query.ShowResult.DMLanguage("DELETE FROM [tbl_EODlink] WHERE [SaleLink]='" + lnkRemove.CommandName.ToString() + "'");

            //DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODlink] where [SaleDocId]='" + txtDocNo.Text + "'");
            //if (srch != null)
            //{
            //    gvUpload.DataSource = srch;
            //    gvUpload.DataBind();
            //    srch.Dispose(); srch.Clear(); srch = null;
            //}

        }

        protected void txtDocDate_TextChanged(object sender, EventArgs e)
        {
            gvbind();
            ////sql = "";
            ////sql = "SELECT [SaleDocId],[SaleDocDate],[ChequeNo],[ChequeDate],[ChequeAmt] FROM [tbl_EODBankDropDetailA] WHERE [SaleDocDate]='" + txtDocDate.Text + "'";
            ////DataTable dt = Query.ShowResult.FetchDataTable(sql);
            ////if (dt != null)
            ////{
            ////    gvCheque.DataSource = dt;
            ////    gvCheque.DataBind();
            ////    gvCheque.FooterRow.Visible = false;
            ////    dt.Dispose(); dt.Clear(); dt = null;
            ////}
            //sql = "";
            //sql = "SELECT [SaleDocId],[SaleDocDate],[ChequeNo],Convert(varchar,[ChequeDate],106) AS [ChequeDate],[ChequeAmt] FROM [tbl_EODBankDropDetailA] WHERE [SaleDocDate]='" + txtDocDate.Text + "'";
            //DataTable dt = Query.ShowResult.FetchDataTable(sql);
            //if (dt != null)
            //{
            //    gvCheque.DataSource = dt;
            //    gvCheque.DataBind();
            //    //gvCheque.FooterRow.Visible = false;
            //    dt.Dispose(); dt.Clear(); dt = null;
            //}
            //sql = "";
            //sql = "SELECT [SaleDocId],[SaleDocDate],[CashCAD],[CashUSD],[CashAmt] FROM [tbl_EODBankDropDetailB] WHERE [SaleDocDate]='" + txtDocDate.Text + "'";
            //dt = Query.ShowResult.FetchDataTable(sql);
            //if (dt != null)
            //{
            //    gvCash.DataSource = dt;
            //    gvCash.DataBind();
            //    //gvCash.FooterRow.Visible = false;
            //    dt.Dispose(); dt.Clear(); dt = null;
            //}
            //sql = "";
            //sql = "SELECT *,Convert(varchar,[SaleDocDate],106) AS [DocDate] FROM [tbl_EODBankDrop] WHERE [SaleDocDate]='" + txtDocDate.Text + "'";
            //if (DataReader != null) DataReader.Close();
            //DataReader = db.ExecuteReader(CommandType.Text, sql);
            //if (DataReader.Read())
            //{

            //    //if (DataReader["Status"].ToString().Trim() == "0" && DataReader["App1"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
            //    //{
            //    //    txtApp1.ReadOnly = false;
            //    //    btnSubmit.Style["display"] = "none";
            //    //    btnApproved.Style["display"] = "inline-block";
            //    //    btnReturn.Style["display"] = "inline-block";
            //    //}
            //    //else if (DataReader["Status"].ToString().Trim() == "2" && DataReader["App2"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
            //    //{
            //    //    txtApp2.ReadOnly = false;
            //    //    btnSubmit.Style["display"] = "none";
            //    //    btnApproved.Style["display"] = "inline-block";
            //    //    btnReturn.Style["display"] = "inline-block";
            //    //}
            //    //else if (DataReader["Status"].ToString().Trim() == "3" && DataReader["App3"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
            //    //{
            //    //    txtApp3.ReadOnly = false;
            //    //    btnSubmit.Style["display"] = "none";
            //    //    btnApproved.Style["display"] = "inline-block";
            //    //    btnReturn.Style["display"] = "inline-block";
            //    //}
            //    //ViewState["_Status"] = DataReader["Status"].ToString().Trim();
            //    ddlBank.SelectedValue = DataReader["Bank"].ToString();
            //    txtDocNo.Text = DataReader["SaleDocId"].ToString();
            //    //txtDate.Text = DataReader["DocDate"].ToString();
            //    //txtDocDate.Text = DataReader["DocDate"].ToString();
            //    txtParticular.Text = DataReader["Particular"].ToString();
            //    //txtCashPaid.Text = DataReader["CashPaid"].ToString();
            //    //txtPayOut.Text = DataReader["PayOut"].ToString();
            //    txtInit.Text = DataReader["InitiateComment"].ToString();
            //    //txtApp1.Text = DataReader["App1Comment"].ToString();
            //    //txtApp2.Text = DataReader["App2Comment"].ToString();
            //    //txtApp3.Text = DataReader["App3Comment"].ToString();
            //    DataReader.Close();
            //}
            //DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODFile] WHERE [SaleType]='Bank Drops' AND [SaleDocId] IS NULL AND [InitDate]='" + txtDocDate.Text + "'");
            //if (srch != null)
            //{
            //    gvUpload.DataSource = srch;
            //    gvUpload.DataBind();
            //    srch.Dispose(); srch.Clear(); srch = null;
            //}
        }

        protected void gvCheque_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("DeleteRow"))
            {
                Label lblChequeNo = (Label)gvCheque.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblChequeNo");
                Label lblChequeDate = (Label)gvCheque.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblChequeDate");
                Label lblChequeAmt = (Label)gvCheque.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblChequeAmt");

                GridViewRow oItem = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                int RowIndex = oItem.RowIndex;
                _ListChequeDetail = ViewState["ListChequeDetail"] as List<BankDropDetailModel>;
                foreach (var item in _ListChequeDetail)
                {
                    if (item.ChequeNo == lblChequeNo.Text)
                    {
                        _ListChequeDetail.Remove(item);
                        ViewState["ListChequeDetail"] = _ListChequeDetail;
                        if (_ListChequeDetail.Count > 0)
                        {
                            gvCheque.DataSource = _ListChequeDetail;
                            gvCheque.DataBind();

                        }
                        else
                        {
                            dtBlank = MakeNamesTable();
                            dtBlank.Rows.Add(1, "", "", "");
                            gvCheque.DataSource = dtBlank;
                            gvCheque.DataBind();
                            //BindInvoiceDropdown();
                        }
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record deleted successfully');", true);
                        return;
                    }
                    //else
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Oops, something went worng');", true);
                }
            }
        }

        protected void gvCash_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            Label lblCAD = (Label)gvCash.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCAD");
            Label lblUSD = (Label)gvCash.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblUSD");
            if (e.CommandName.Equals("DeleteCash"))
            {
                GridViewRow cashItem = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                int RowIndex = cashItem.RowIndex;
                //_ListCashDetail =(List<BankDropDetailModel>) ViewState["ListCashDetail"];
                _ListCashDetail = ViewState["ListCashDetail"] as List<BankDropDetailModel>;
                foreach (var item in _ListCashDetail)
                {
                    if (item.CashCAD.ToString() == lblCAD.Text)
                    {
                        _ListCashDetail.Remove(item);
                        ViewState["ListCashDetail"] = _ListCashDetail;
                        if (_ListCashDetail.Count > 0)
                        {
                            gvCash.DataSource = _ListCashDetail;
                            gvCash.DataBind();

                        }
                        else
                        {
                            dtBlank = MakeNamesTableC();
                            dtBlank.Rows.Add(1, "", "", "", 1);
                            gvCash.DataSource = dtBlank;
                            gvCash.DataBind();
                        }
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record deleted successfully');", true);
                        return;
                    }
                    else
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Oops, something went worng');", true);
                }
            }
        }

        protected void txtTotAvailDepositeBank_TextChanged(object sender, EventArgs e)
        {
            gvbind();
        }
        void BindInternalPaymentGrid()
        {
            List<CashPayoutDetailModel> lstEmp = new BankDropProvider().GetInterPaymentList(_EmployeeId, _TransactionDocDate);
            gvInternalPayment.DataSource = lstEmp;
            gvInternalPayment.DataBind();
        }
    }
}