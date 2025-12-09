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

namespace IMS.Audit
{
    public partial class AuditBankDrops : System.Web.UI.Page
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
        decimal _BankDropId = 0M;
        string _CompanyId, _SiteId, _EmployeeId = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {

            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {

                    //Query.FillDDNon(ddlThirdPartyEmp, "SELECT [EmpId],[EmpName] FROM [tbl_Employee] ORDER BY [EmpName]", "EmpName", "EmpId");
                    //ddlThirdPartyEmp.Items.Insert(0, new ListItem("---Select---", "0"));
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

                        txtTotAvailDepositeBank.Text = new BankDropProvider().GetBankDropAmountFromCashPayout(_TransactionDocDate, Session["EId"].ToString()).ToString();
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
                        _BankDropId = Convert.ToDecimal(Request.QueryString["vid"]);
                        PopulateRecordForStatus();
                        BindEODfile();
                        
                    }
                }
                else
                {
                    Response.Redirect("../default.aspx");
                }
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
        public void BindEODfile()
        {
            if (!string.IsNullOrEmpty(txtDocDate.Text))
            {
                string saleType = "Bank Drops";
                List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDocDate.Text), Session["SId"].ToString());
                dlImg.DataSource = result;
                dlImg.DataBind();
            }
        }
        public void PopulateRecord()
        {
            if (Convert.ToDecimal(Request.QueryString["vid"]) > 0M)
            {
                var result = new BankDropProvider().GetBankDropDetails(Convert.ToDecimal(Request.QueryString["vid"]), _EmployeeId, _TransactionDocDate, Session["SId"].ToString());
                ddlBank.SelectedValue = result.Bank;
                txtDocDate.Text = result.SaleDocDate.ToString("dd-MMM-yyyy");
                txtDocNo.Text = result.SaleDocId;
                txtParticular.Text = result.Particular;
                GetCurrentStatusOfTransaction(Convert.ToDecimal(Request.QueryString["vid"]), result.IsApproved);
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
                    gvCash.DataSource = dtBlank;
                    gvCash.DataBind();
                }
                //txtCashPaidToEmp.Text = result.CashPaidToEmp.ToString();
                //ddlThirdPartyEmp.SelectedValue = result.CashPaidToEmpNm;
                txtInit.Text = result.InitiateComment.Replace("'","");
                //txtApp1.Text = result.App1Comment;
                //txtApp2.Text = result.App2Comment;
                
            }
        }

        public void PopulateRecordForStatus()
        {
            if (Convert.ToDecimal(Request.QueryString["vid"]) > 0M)
            {
                var result = new BankDropProvider().GetBankDropDetailsForBankDropStatusById(Convert.ToDecimal(Request.QueryString["vid"]), Session["SId"].ToString());
                ddlBank.SelectedValue = result.Bank;
                txtDocDate.Text = result.SaleDocDate.ToString("dd-MMM-yyyy");
                txtDocNo.Text = result.SaleDocId;
                txtParticular.Text = result.Particular;
                GetCurrentStatusOfTransaction(Convert.ToDecimal(Request.QueryString["vid"]), result.IsApproved);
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
                    dtBlank.Rows.Add(1, "", "", "");
                    gvCash.DataSource = dtBlank;
                    gvCash.DataBind();
                }
                //txtCashPaidToEmp.Text = result.CashPaidToEmp.ToString();
                //ddlThirdPartyEmp.SelectedValue = result.CashPaidToEmpNm;
                txtInit.Text = result.InitiateComment.Replace("'","");
                //txtApp1.Text = result.App1Comment;
                //txtApp2.Text = result.App2Comment;
                

            }
        }
        void gvbind()
        {
            dtBlank = MakeNamesTable();
            dtBlank.Rows.Add(1, "", "", "");

            dtCBlank = MakeNamesTableC();
            dtCBlank.Rows.Add(1, "", "", "");

            gvCheque.DataSource = dtBlank;
            gvCheque.DataBind();

            gvCash.DataSource = dtCBlank;
            gvCash.DataBind();


        }
        protected void btnForward_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                UpdateBankDroup();
                //sql = "update tbl_EODBankDrop set IsReturn=0,InitiateComment='" + txtInit.Text + "', Status=4 where  BankDropID=" + _BankDropId;
                //cmd = new SqlCommand(sql, contran);
                //cmd.Transaction = tran;
                //cmd.ExecuteNonQuery();
                //InsertConversation(1, "ABD", Session["EID"].ToString()); //Update by initiator
                //tran.Commit();
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Cashpayout is saved.');", true);
                //btnApproved.Visible = false;
                //btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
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
                    sql = "update tbl_EODBankDrop set IsReturn=0,App1Comment='" + txtInit.Text + "', Status=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  BankDropID=" + Convert.ToDecimal(Request.QueryString["vid"]);
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_EODBankDrop set IsReturn=0,App2Comment='" + txtInit.Text + "', Status=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  BankDropID=" + Convert.ToDecimal(Request.QueryString["vid"]);
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ABD", Session["EID"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Cashpayout is approved.');", true);
                btnForward.Visible = false;
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;

                //sql = "";
                //sql = "EXEC [dbo].[usp_InsertLedgerTransaction] " + + "," + txtInvGSTAmt.Text + "," + InvoiceId + "," + ddlVendor.SelectedValue + ",'" + txtReceiptNo.Text + "','" + txtInvDate.Text + "','" + Session["SNo"].ToString() + "','" + System.DateTime.Now.ToString("yyyy-MM-dd") + "'";
                //bool val = Query.ShowResult.DMLanguage(sql);

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
            }
        }
        protected void btnReturn_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update tbl_EODBankDrop set IsReturn=1,App1Comment='" + txtInit.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  BankDropID='" + Convert.ToDecimal(Request.QueryString["vid"]) + "'";
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_EODBankDrop set IsReturn=1,App2Comment='" + txtInit.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  BankDropID='" + Convert.ToDecimal(Request.QueryString["vid"]) + "'";
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ABD", Session["EID"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Cashpayout is returned back to initiator.');", true);
                btnForward.Visible = false;
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;

            }
            catch
            {
                tran.Rollback();
                contran.Close();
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


        }

        protected void txtDocDate_TextChanged(object sender, EventArgs e)
        {
            gvbind();

        }

        protected void gvCheque_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            Label lblChequeNo = (Label)gvCheque.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblChequeNo");
            Label lblChequeDate = (Label)gvCheque.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblChequeDate");
            Label lblChequeAmt = (Label)gvCheque.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblChequeAmt");
            if (e.CommandName.Equals("DeleteRow"))
            {
                GridViewRow oItem = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                _ListChequeDetail = ViewState["ListChequeDetail"] as List<BankDropDetailModel>;
                int RowIndex = oItem.RowIndex;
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
                    else
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Oops, something went worng');", true);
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
                _ListCashDetail = ViewState["ListCashDetail"] as List<BankDropDetailModel>;
                int RowIndex = cashItem.RowIndex;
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

        protected void btnForwardToManagement_Click(object sender, EventArgs e)
        {
            if (ddlForwardTo.SelectedIndex > 0 && txtInit.Text != "")
            {
                string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
                contran = new SqlConnection(cmg);
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");

                try
                {

                    sql = "update tbl_EODBankDrop set IsReturn=0,App1Comment='" + txtInit.Text + "', Status=2 where  BankDropID=" + Convert.ToDecimal(Request.QueryString["vid"]);
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "ABD", Session["EID"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Cashpayout is forward nexl level.');", true);
                    btnApproved.Enabled = false;
                    btnForward.Enabled = false;
                    btnForwardToManagement.Enabled = false;
                    //btnReturn.Visible = false;

                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    contran.Close();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please select forward to and enter remark');", true);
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
        private void GetCurrentStatusOfTransaction(decimal BankDropsID,bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + BankDropsID + ",'ABD'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true;
                            btnForward.Visible = true;
                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; btnForward.Visible = false; btnForward.Visible = false; }
                    }
                    else
                    {
                        btnForward.Visible = false;
                        btnApproved.Visible = false;
                        btnForwardToManagement.Visible = false;
                    }
                }
                else if (Session["mRoleID"].ToString() == "1")
                {
                    //EndbleDisable();
                    //btnForward.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                else
                {
                    btnForward.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                if(IsApproved)
                {
                    btnForward.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {
                sql = "";
                //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                sql = "EXEC [dbo].[usp_InsertConversation]  " + Convert.ToDecimal(Request.QueryString["vid"]) + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','ABD'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ABD' AND TransactionID=" + Convert.ToDecimal(Request.QueryString["vid"]);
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
        private void EndbleDisable()
        {
            if (gvCash.Rows.Count > 0)
            {
                Button btn = (Button)(gvCash.FooterRow.FindControl("btnCashAdd"));
                btn.Visible = false;

                //foreach (GridViewRow item in gvCash.Rows)
                //{
                ((TextBox)(gvCash.FooterRow.FindControl("txtCashAmt"))).Enabled = false;
                ((TextBox)(gvCash.FooterRow.FindControl("txtUSD"))).Enabled = false;
                ((TextBox)(gvCash.FooterRow.FindControl("txtCAD"))).Enabled = false;

                // }
                foreach (GridViewRow item in gvCash.Rows)
                {
                    ((Button)(item.FindControl("btnCashDel"))).Visible = false;
                }
            }
            if (gvCheque.Rows.Count > 0)
            {
                ((Button)(gvCheque.FooterRow.FindControl("btnBankAdd"))).Visible = false;
                //foreach (GridViewRow item in gvCheque.Rows)
                //{
                ((TextBox)(gvCheque.FooterRow.FindControl("txtChequeAmt"))).Enabled = false;
                ((TextBox)(gvCheque.FooterRow.FindControl("txtChequeDate"))).Enabled = false;
                ((TextBox)(gvCheque.FooterRow.FindControl("txtChequeNo"))).Enabled = false;
                ((TextBox)(gvCheque.FooterRow.FindControl("txtChequeBankName"))).Enabled = false;
                ((DropDownList)(gvCheque.FooterRow.FindControl("ddlInvoiceNo"))).Enabled = false;

                //}
                foreach (GridViewRow item in gvCheque.Rows)
                {
                    ((Button)(item.FindControl("btnChequeDel"))).Visible = false;
                }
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
            _ListCashDetail.Add(new BankDropDetailModel
            {
                CashCAD = cad,
                CashUSD = usd,
            });

            gvCash.DataSource = _ListCashDetail;
            gvCash.DataBind();
            ViewState["ListCashDetail"] = _ListCashDetail;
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
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter bank name of cheque...!');", true);
            }
        }
        private void UpdateBankDroup()
        {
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
                decimal ActualBankDropAmount = 0M;
                //decimal.TryParse(txtCashPaidToEmp.Text.Trim(), out cashPaidToEmp);
                bankDropModel.BankDropId = Convert.ToDecimal(Request.QueryString["vid"]);
                bankDropModel.Bank = ddlBank.SelectedValue;
                bankDropModel.SaleDocId = txtDocNo.Text.Trim();
                bankDropModel.SaleDocDate = Convert.ToDateTime(txtDocDate.Text.Trim());
                bankDropModel.Particular = txtParticular.Text.Trim();
                bankDropModel.InitiateComment = txtInit.Text.Trim();
                bankDropModel.App1 = arr[0].ToString();
                bankDropModel.App1Comment = txtInit.Text.Trim();
                bankDropModel.App2 = arr[1].ToString();
                bankDropModel.App2Comment = txtInit.Text.Trim();
                bankDropModel.App3 = arr[2].ToString();
                bankDropModel.App3Comment = txtInit.Text.Trim();
                bankDropModel.InitiateComment = txtInit.Text.Trim();
                bankDropModel.Status = 0;
                bankDropModel.CompId = Session["VId"].ToString();
                bankDropModel.SiteId = Session["SId"].ToString(); 
                if (lstCashPayoutDetailModels.Count > 0)
                    bankDropModel.CashPaidToEmp = lstCashPayoutDetailModels.Sum(cc => cc.CashPaidAmount);
                bankDropModel.InitiateComment = txtInit.Text.Trim().Replace("'","");
                bankDropModel.InitiateBy = Session["EId"].ToString();
                bankDropModel.InitiateDate = DateTime.Now;
                if (Session["mRoleID"].ToString() == "3")
                    bankDropModel.IsApproved = true;
                else
                    bankDropModel.IsApproved = false;
                //bankDropModel.CashPaidToEmpNm = ddlThirdPartyEmp.SelectedValue;
                if (_ListChequeDetail != null && _ListChequeDetail.Count > 0)
                    bankDropModel.ChequeDetailList.AddRange(_ListChequeDetail);
                if (_ListCashDetail != null && _ListCashDetail.Count > 0)
                    bankDropModel.CashDetailList.AddRange(_ListCashDetail);
                if (_ListCashDetail != null)
                    ActualBankDropAmount = _ListCashDetail.Sum(cc => cc.CashCAD + cc.CashUSD);
                if (_ListChequeDetail != null)
                {
                    ActualBankDropAmount = ActualBankDropAmount + _ListChequeDetail.Sum(cc => cc.ChequeAmount);
                }
                bankDropModel.ActualBankDropAmount = ActualBankDropAmount;// _ListCashDetail.Sum(cc => cc.CashCAD + cc.CashUSD) + _ListChequeDetail.Sum(cc => cc.ChequeAmount);


                var msgCode = new BankDropProvider().SaveUpdateBankdrop(bankDropModel);

                _ListCashDetail = new List<BankDropDetailModel>();
                _ListChequeDetail = new List<BankDropDetailModel>();
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Bank drops saved successfully.');", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Bank Name...!');", true);
            }
        }
        protected void btnReturnAuditor_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_EODBankDrop set IsReturn=0,App2Comment='" + txtInit.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=4 where  BankDropID='" + Convert.ToDecimal(Request.QueryString["vid"]) + "'";
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ABD", Session["EID"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Bankdrops is returned back to auditor.');", true);
                btnForward.Visible = false;
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;

            }
            catch
            {
                tran.Rollback();
                contran.Close();
            }
        }
    }
}