using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;
using System.Data.Common;

namespace IMS.EOD
{
    public partial class ConsolidateCreditCard : System.Web.UI.Page
    {
        private SqlDatabase db;
        DataTable ConsoTable = new DataTable();
        DataTable ConsoTable2 = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["SId"] != null)
                {
                    //Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                    //ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                    //ddlSite.SelectedValue = Session["SId"].ToString();
                    Query.FillDDNon(ddlType, "SELECT CrCardNo AS CrCardNm,Particular FROM [CreditCardMaster] ORDER BY [CrCardNm]", "Particular", "CrCardNm");
                    //Query.FillDDNon(ddlType, "SELECT CrCardNm FROM [CreditCardMaster] CM INNER JOIN tbl_SiteCreditCardMapping SRM ON CM.CrCardNo=SRM.CreditCardNo WHERE SRM.[SiteId]='" + ddlSite.SelectedValue + "' AND [CardStatus]=1 ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
                    ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                    //BindGridview();
                }
            }
        }
        public void BindEODfile()
        {
            var db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            DbCommand cmd = db.GetStoredProcCommand("sp_GetCreditCardStatements");
            db.AddInParameter(cmd, "@SiteCode", DbType.String, "0");
            db.AddInParameter(cmd, "@CrCardNo", DbType.String, ddlType.SelectedValue);
            db.AddInParameter(cmd, "@StatementDate", DbType.String, ddlstatement.SelectedValue); // e.g. "01 Aug 2025|02 Oct 2025"

            DataSet ds = db.ExecuteDataSet(cmd);

            if (ds != null && ds.Tables.Count > 0)
            {
                dlImg.DataSource = ds.Tables[0];
                dlImg.DataBind();
            }
            else
            {
                dlImg.DataSource = null;
                dlImg.DataBind();
            }
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            BindEODfile();
            BindGridview();
        }
        [System.Web.Services.WebMethod]
        private void BindGridview()
        {
            //if (ddlType.SelectedIndex > 0) {
            //if(ddlType.SelectedIndex==1)
            string[] strCard = ddlType.SelectedItem.Value.Split('_');
            string[] date = ddlstatement.SelectedItem.Value.Split('|');
            strCard[0] = strCard[0].ToString().Replace("CIB", "CIBC");
            string str = txtDate.Text;
            DataSet ConsoTable = Query.ShowResult.FetchDataSet(" EXEC USP_GetCreditCardFileData '" + date[0] + "','" + date[1] + "','" + strCard[0].ToString() + "'");// AND a.[TransactionType]='"+ "BDropInv" + "'

            if (ConsoTable != null)
            {
                GridView1.DataSource = ConsoTable.Tables[0];
                GridView1.DataBind();

            }
            else
            {
                GridView1.DataSource = GridView1.EmptyDataText;
                GridView1.DataBind();
            }
            //ConsoTable2 = Query.ShowResult.FetchDataTable("SELECT a.[SNo],REPLACE(CONVERT(varchar(20),a.[TransactionDate], 106), ' ', '-') AS [TransactionDate],a.[Description],a.[VendorDesc],a.[BDebit],a.[BCredit],a.[BCheque],a.[SiteId],a.[Bank],a.[FromDt],a.[ToDt],a.[CreateDt], '' AS[BankDrops],'' AS[VendorPayment],b.[CrStatus],b.[TotalAmt],b.[CrSNo],b.[CrCardNm],b.[InvId],b.[CrCardPayId],b.BankRefNo FROM [CreditCard] a LEFT OUTER JOIN [CreditCardSave] b ON a.[SNo]=b.[CrSNo] WHERE a.[TransactionDate] BETWEEN '" + txtDate.Text + "' AND '" + txtToDate.Text + "' AND b.[CrStatus]='" + "1" + "' AND a.[TransactionType]='" + strCard[0].ToString() + "' ORDER BY a.[TransactionDate]");

            if (ConsoTable != null)
            {
                gvRecon2.DataSource = ConsoTable.Tables[1];
                gvRecon2.DataBind();
            }
            else
            {
                gvRecon2.DataSource = GridView1.EmptyDataText;
                gvRecon2.DataBind();
            }
            if (ConsoTable != null && ConsoTable2 != null)
            {
                if (ConsoTable.Tables[1].Rows.Count < 0)
                {
                    btnCreate.Style["display"] = "inline-block";
                }
                else
                {
                    btnCreate.Style["display"] = "none";
                }
            }
            else
            {
                btnCreate.Style["display"] = "none";
            }
        }
        [System.Web.Services.WebMethod]
        public static string GetCreditCard(string eid)
        {
            string[] _employeeId = eid.Split('|');
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                //strBuilder.Append("SELECT convert(varchar(15),[TransDate],106) AS [TransDate],[CrCardNm],[CrCardNo],[dbo].[udf_Vendor](Vendor) AS [Vendor],[NetAmt],[SNo] FROM [CreditCardExp] WHERE [TransDate] BETWEEN '" + _employeeId[1].ToString() + "' AND '" + _employeeId[2].ToString() + "' AND [ReconcileStatus]=0 AND [CrCardNm]='"+ _employeeId[3].ToString() + "'");
                strBuilder.Append("exec usp_GetCreditCardExp '" + _employeeId[3].ToString() + "'");
                string sqlQuery = strBuilder.ToString();
                using (SqlCommand command = new SqlCommand(sqlQuery, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dt);
                }
            }
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dt.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }

        [System.Web.Services.WebMethod]
        public static string GetInvCard(string eid)
        {
            string[] _employeeId = eid.Split('|');
            //string SiteList=GetSiteList();
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                //strBuilder.Append("SELECT convert(varchar(15),[InvoiceDate],106) AS [TransDate],'' AS [CrCardNm],[InvoiceNo] AS [CrCardNo],[dbo].[udf_VendorById](VendorID) AS [Vendor],[InvoiceTotalAmount] AS [NetAmt],InvoiceID AS [SNo] FROM [tbl_Invoice] WHERE [InvoiceDate] BETWEEN '" + _employeeId[1].ToString() + "' AND '" + _employeeId[2].ToString() + "'AND SiteId= '" + _employeeId[4].ToString() + "' AND ([ReconcileStatus]=0 OR ReconcileStatus IS NULL)");
                //strBuilder.Append("SELECT convert(varchar(15),[InvoiceDate],106) AS [TransDate],'' AS [CrCardNm],[InvoiceNo] AS [CrCardNo],[dbo].[udf_VendorById](VendorID) AS [Vendor],[InvoiceTotalAmount] AS [NetAmt],InvoiceID AS [SNo],InvoiceDate AS InvDate FROM [tbl_Invoice] WHERE SiteId= '" + _employeeId[4].ToString() + "' AND ([ReconcileStatus]=0 OR ReconcileStatus IS NULL ) Order By InvDate DESC");
                strBuilder.Append("EXEC usp_GetInvoiceListByCreditCardNo '" + _employeeId[4].ToString() + "','" + _employeeId[5].ToString() + "'");
                string sqlQuery = strBuilder.ToString();
                using (SqlCommand command = new SqlCommand(sqlQuery, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dt);
                }
            }
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dt.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }
        [System.Web.Services.WebMethod]
        public static string GetCrCardDeposit(string eid)
        {
            string[] _employeeId = eid.Split('|');
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                strBuilder.Append("exec usp_GetCreditCardPayment '" + _employeeId[3].ToString() + "'");
                string sqlQuery = strBuilder.ToString();
                using (SqlCommand command = new SqlCommand(sqlQuery, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dt);
                }
            }
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dt.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }

        [System.Web.Services.WebMethod]
        public static string ConsoCreditCard(string eid)
        {
            string[] _employeeId = eid.Split('|');
            string _msg = "";
            string _CreditCardSNo = "";
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[CrSNo],[TotalAmt] FROM [CreditCardSave] WHERE [CrSNo]='" + _employeeId[0].ToString() + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _msg = "This Record Already Reconciled...!";
                    if (dt.Rows[0]["CrSNo"].ToString().Trim() == "")
                    {
                        _CreditCardSNo = _employeeId[2].ToString();
                    }
                    else
                    {
                        _CreditCardSNo = dt.Rows[0]["CrSNo"].ToString() + "," + _employeeId[2].ToString();
                    }
                    string _TotalAmt = (Convert.ToDouble(dt.Rows[0]["TotalAmt"].ToString()) + Convert.ToDouble(_employeeId[1].ToString())).ToString("0.00");
                    if (Query.ShowResult.DMLanguage("UPDATE [CreditCardSave] SET [CrCardNm]='" + _CreditCardSNo + "',[TotalAmt]='" + _TotalAmt + "' WHERE [SNo]='" + dt.Rows[0]["SNo"].ToString() + "'"))
                    {
                        Query.ShowResult.DMLanguage("UPDATE [CreditCardExp] SET [ReconcileStatus]='" + "1" + "' WHERE [SNo] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                    }
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Reconciled...!');", true);
                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType],BankRefNo FROM [CreditCard] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[CrSNo],[CrCardNm],[CrStatus],[TotalAmt],[TransactionType],DirConcile,BankRefNo) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + _employeeId[2].ToString() + "','" + "0" + "','" + _employeeId[1].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','Match','" + dt.Rows[0]["BankRefNo"].ToString() + "')"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        Query.ShowResult.DMLanguage("UPDATE [CreditCardExp] SET [ReconcileStatus]='" + "1" + "' WHERE [SNo] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Reconcile Successfully...!');", true);
                    }
                    else
                    {
                        _msg = "Some Problem On Our End...!";
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Some Problem On Our End...!');", true);
                    }
                }
            }

            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            dt.Clear();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt] FROM [CreditCard] WHERE [SNo] NOT IN(SELECT [CrSNo] FROM [CreditCardSave])");
            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    childRow = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                    }
                    parentRow.Add(childRow);
                }
                dt.Clear();
                dt.Dispose();
            }
            return jsSerializer.Serialize(parentRow);
        }

        [System.Web.Services.WebMethod]
        public static string ConsoInvCard(string eid)
        {
            string[] _employeeId = eid.Split('|');
            string _msg = "";
            string _CreditCardSNo = "";
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[InvId] AS[CrSNo],[TotalAmt] FROM [CreditCardSave] WHERE [InvId]='" + _employeeId[0].ToString() + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _msg = "This Record Already Reconciled...!";
                    if (dt.Rows[0]["CrSNo"].ToString().Trim() == "")
                    {
                        _CreditCardSNo = _employeeId[2].ToString();
                    }
                    else
                    {
                        _CreditCardSNo = dt.Rows[0]["CrSNo"].ToString() + "," + _employeeId[2].ToString();
                    }
                    string _TotalAmt = (Convert.ToDouble(dt.Rows[0]["TotalAmt"].ToString()) + Convert.ToDouble(_employeeId[1].ToString())).ToString("0.00");
                    if (Query.ShowResult.DMLanguage("UPDATE [CreditCardSave] SET [InvId]='" + _CreditCardSNo + "',[TotalAmt]='" + _TotalAmt + "' WHERE [SNo]='" + dt.Rows[0]["SNo"].ToString() + "'"))
                    {
                        Query.ShowResult.DMLanguage("UPDATE [tbl_Invoice] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                        Query.ShowResult.DMLanguage("UPDATE [tbl_OtherInvoice] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                        Query.ShowResult.DMLanguage("UPDATE [Tbl_ReturnInventory] SET [ReconcileStatus]='" + "1" + "' WHERE [ReturnInventoryID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                    }
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Reconciled...!');", true);
                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType],BankRefNo FROM [CreditCard] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[CrSNo],[CrCardNm],[CrStatus],[TotalAmt],[TransactionType],[InvId],DirConcile,BankRefNo,MatchType) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + "" + "','" + "0" + "','" + _employeeId[1].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','" + _employeeId[2].ToString() + "','Match','" + dt.Rows[0]["BankRefNo"].ToString() + "','" + _employeeId[3].ToString() + "')"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        Query.ShowResult.DMLanguage("UPDATE [tbl_Invoice] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                        Query.ShowResult.DMLanguage("UPDATE [tbl_OtherInvoice] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                        Query.ShowResult.DMLanguage("UPDATE [Tbl_ReturnInventory] SET [ReconcileStatus]='" + "1" + "' WHERE [ReturnInventoryID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Reconcile Successfully...!');", true);
                    }
                    else
                    {
                        _msg = "Some Problem On Our End...!";
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Some Problem On Our End...!');", true);
                    }
                }
            }

            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            dt.Clear();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt] FROM [CreditCard] WHERE [SNo] NOT IN(SELECT [CrSNo] FROM [CreditCardSave])");
            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    childRow = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                    }
                    parentRow.Add(childRow);
                }
                dt.Clear();
                dt.Dispose();
            }
            return jsSerializer.Serialize(parentRow);
        }
        [System.Web.Services.WebMethod]
        public static string ConsoCrCardDeposit(string eid)
        {
            string[] _employeeId = eid.Split('|');
            string _msg = "";
            string _CreditCardSNo = "";
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[CrSNo],[TotalAmt] FROM [CreditCardSave] WHERE [CrSNo]='" + _employeeId[0].ToString() + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _msg = "This Record Already Reconciled...!";
                    if (dt.Rows[0]["CrSNo"].ToString().Trim() == "")
                    {
                        _CreditCardSNo = _employeeId[2].ToString();
                    }
                    else
                    {
                        _CreditCardSNo = dt.Rows[0]["CrSNo"].ToString() + "," + _employeeId[2].ToString();
                    }
                    string _TotalAmt = (Convert.ToDouble(dt.Rows[0]["TotalAmt"].ToString()) + Convert.ToDouble(_employeeId[1].ToString())).ToString("0.00");
                    if (Query.ShowResult.DMLanguage("UPDATE [CreditCardSave] SET [CrCardPayId]='" + _CreditCardSNo + "',[TotalAmt]='" + _TotalAmt + "' WHERE [SNo]='" + dt.Rows[0]["SNo"].ToString() + "'"))
                    {
                        Query.ShowResult.DMLanguage("UPDATE [tbl_CrCardPay] SET [ReconcileStatus]='" + "1" + "' WHERE [SNo] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                    }
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Reconciled...!');", true);
                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType],BankRefNo FROM [CreditCard] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[CrSNo],[CrCardNm],[CrStatus],[TotalAmt],[TransactionType],[CrCardPayId],DirConcile,BankRefNo) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + "" + "','" + "0" + "','" + _employeeId[1].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','" + _employeeId[2].ToString() + "','Match','" + dt.Rows[0]["BankRefNo"].ToString() + "')"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        Query.ShowResult.DMLanguage("UPDATE [tbl_CrCardPay] SET [ReconcileStatus]='" + "1" + "' WHERE [SNo] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Reconcile Successfully...!');", true);
                    }
                    else
                    {
                        _msg = "Some Problem On Our End...!";
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Some Problem On Our End...!');", true);
                    }
                }
            }

            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            dt.Clear();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt] FROM [CreditCard] WHERE [SNo] NOT IN(SELECT [CrSNo] FROM [CreditCardSave])");
            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    childRow = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                    }
                    parentRow.Add(childRow);
                }
                dt.Clear();
                dt.Dispose();
            }
            return jsSerializer.Serialize(parentRow);
        }

        [System.Web.Services.WebMethod]
        public static string DelUnRecon(string eid)
        {
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT * FROM [CreditCardSave] WHERE [CrSNo]='" + eid + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    Query.ShowResult.DMLanguage("UPDATE [CreditCardExp] SET [ReconcileStatus]=0 WHERE [SNo] IN('" + dt.Rows[0]["CrCardNm"].ToString().Replace(",", "','") + "')");
                    Query.ShowResult.DMLanguage("UPDATE [tbl_Invoice] SET [ReconcileStatus]=0 WHERE [InvoiceID] IN('" + dt.Rows[0]["InvId"].ToString().Replace(",", "','") + "')");
                    Query.ShowResult.DMLanguage("UPDATE [tbl_CrCardPay] SET [ReconcileStatus]=0 WHERE [SNo] IN('" + dt.Rows[0]["CrCardPayId"].ToString().Replace(",", "','") + "')");
                    //Query.ShowResult.DMLanguage("UPDATE [Tbl_ReturnInventory] SET [ReconcileStatus]=0 WHERE [ReturnInventoryID] IN('" + dt.Rows[0]["InvoiceReturnId"].ToString().Replace(",", "','") + "')");
                    Query.ShowResult.DMLanguage("DELETE FROM [CreditCardSave] WHERE [CrSNo]='" + eid + "'");
                    Query.ShowResult.DMLanguage("UPDATE [tbl_OtherInvoice] SET [ReconcileStatus]='" + "0" + "' WHERE [InvoiceID] IN('" + dt.Rows[0]["InvId"].ToString().Replace(",", "','") + "')");
                    Query.ShowResult.DMLanguage("UPDATE [Tbl_ReturnInventory] SET [ReconcileStatus]='" + "0" + "' WHERE [ReturnInventoryID] IN('" + dt.Rows[0]["InvId"].ToString().Replace(",", "','") + "')");
                }
            }
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dt.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }
        [System.Web.Services.WebMethod]
        public static string GetDesc(string eid)
        {
            string[] _employeeId = eid.Split('|');
            Query.ShowResult.DMLanguage("UPDATE [creditcard] SET [Description]='" + _employeeId[1].ToString() + "' WHERE [SNo]='" + _employeeId[0].ToString() + "'");
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT * FROM [creditcard] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dt.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }

        [System.Web.Services.WebMethod]
        public static string GetBDropCrCardDetail(string eid)
        {
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                strBuilder.Append("SELECT convert(varchar(15),[TransDate],106) AS [TransDate],[dbo].[udf_getcreditcardname](CrCardNo)as [CrCardNm],[CrCardNo],[dbo].[udf_Vendor](Vendor) AS [Vendor],[NetAmt],[SNo] FROM [CreditCardExp] WHERE [SNo] IN('" + eid.Replace(",", "','") + "')");
                string sqlQuery = strBuilder.ToString();
                using (SqlCommand command = new SqlCommand(sqlQuery, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dt);
                }
            }
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dt.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }

        [System.Web.Services.WebMethod]
        public static string GetInvDetail(string eid)
        {
            string[] values = eid.Split('|');
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                if (values[1].ToString() == "Return")
                {
                    strBuilder.Append("SELECT [InvoiceNo],convert(varchar(15),[InvoiceDate],106) AS [TransDate],'' AS [Vendor],TotalInvoiceAmount AS [NetAmt],ReturnInventoryID AS [SNo],'Return' AS InvoiceType,SiteCode AS SiteId FROM Tbl_ReturnInventory WHERE ReturnInventoryID IN('" + values[0].Replace(",", "','") + "')");
                }
                else if (values[1].ToString() == "Other")
                {
                    strBuilder.Append("SELECT [InvoiceNo],convert(varchar(15),[InvoiceDate],106) AS [TransDate],'' AS [Vendor],InvoiceTotalAmount AS [NetAmt],InvoiceID AS [SNo],'Other' AS InvoiceType,SiteId FROM tbl_OtherInvoice WHERE InvoiceID IN('" + values[0].Replace(",", "','") + "')");
                }
                else if (values[1].ToString() == "Purchase")
                {
                    strBuilder.Append("SELECT [InvoiceNo],convert(varchar(15),[InvoiceDate],106) AS [TransDate],[dbo].[udf_VendorById](VendorID) AS [Vendor],[InvoiceTotalAmount] AS [NetAmt],InvoiceID AS [SNo],'Purchase' AS InvoiceType,SiteId FROM [tbl_Invoice] WHERE [InvoiceID] IN('" + values[0].Replace(",", "','") + "')");
                }
                string sqlQuery = strBuilder.ToString();
                if (!string.IsNullOrEmpty(sqlQuery))
                {
                    using (SqlCommand command = new SqlCommand(sqlQuery, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(command);
                        da.Fill(dt);
                    }
                }
            }
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dt.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }
        [System.Web.Services.WebMethod]
        public static string GetCrCardDeposite(string eid)
        {
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                strBuilder.Append("SELECT convert(varchar(15),CR.VoucherDate,106) AS [TransDate],CR.CrCard,cm.Particular AS [CrCardNo],CR.Particular AS [Vendor],CR.Amount AS [NetAmt],CR.SNo,CR.SiteId FROM [tbl_CrCardPay] CR INNER JOIN CreditCardMaster CM ON CR.CrCard=cm.CrCardNO WHERE CR.SNo IN('" + eid.Replace(",", "','") + "')");
                string sqlQuery = strBuilder.ToString();
                using (SqlCommand command = new SqlCommand(sqlQuery, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dt);
                }
            }
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dt.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }

        protected void btnReconsile_Click(object sender, EventArgs e)
        {
            string _sno = "";
            foreach (GridViewRow rw in GridView1.Rows)
            {
                Label lblTrnDate = (Label)rw.FindControl("lblTrnDate");
                //HiddenField hfSNo = (HiddenField)rw.FindControl("hfSNo");
                Label hfSNo = (Label)rw.FindControl("hfSNo");
                if (_sno != "")
                {
                    _sno += "','" + hfSNo.Text;
                }
                else
                {
                    _sno += hfSNo.Text;
                }
            }
            if (Query.ShowResult.DMLanguage("UPDATE [CreditCardSave] SET [CrStatus]='" + "1" + "' WHERE [CrSNo] IN('" + _sno + "')"))
            {
                BindGridview();
            }
            else
            {

            }
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            DataTable dtVoucher = Query.ShowResult.FetchDataTable("SELECT NULL(MAX(VSNo)+1,1) AS VSNo FROM [CrVoucher] WHERE [SiteId]='" + Session["SiteId"].ToString() + "'");
            if (dtVoucher != null)
            {
                if (dtVoucher.Rows.Count > 0)
                {
                    string strVno = "CR" + Session["SiteId"].ToString() + "/" + dtVoucher.Rows[0]["VSNo"].ToString();
                    Query.ShowResult.DMLanguage("INSERT INTO [CrVoucher]([SiteId],[VoucherNo],[VSNo]) VALUES('" + Session["SiteId"].ToString() + "','" + strVno + "','" + dtVoucher.Rows[0]["VSNo"].ToString() + "')");
                    Query.ShowResult.DMLanguage("UPDATE [CreditCardSave] SET [CrVoucherNo]='" + strVno + "' WHERE [SiteId]='" + Session["SiteId"].ToString() + "' AND [CrStatus]=1 AND [CrVoucherNo] IS NULL");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Reconcile Number Created Successfully...!');", true);
                    btnCreate.Style["display"] = "none";
                }
                dtVoucher.Clear();
                dtVoucher.Dispose();
            }
        }

        [System.Web.Services.WebMethod]
        public static string DiReconcile(string eid)
        {
            string _msg = "";
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[CrSNo],[TotalAmt] FROM [CreditCardSave] WHERE [CrSNo]='" + eid + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _msg = "This Record Already Reconciled...!";

                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType],CASE WHEN [BDebit]>0 THEN [BDebit] ELSE [BCredit] END AS [ReConAmt],BankRefNo  FROM [CreditCard] WHERE [SNo]='" + eid + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[CrSNo],[CrCardNm],[CrStatus],[TotalAmt],[TransactionType],[InvId],DirConcile,BankRefNo) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + eid + "','" + "" + "','" + "0" + "','" + dt.Rows[0]["ReConAmt"].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','0','Direct','" + dt.Rows[0]["BankRefNo"].ToString() + "')"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Reconcile Successfully...!');", true);
                    }
                    else
                    {
                        _msg = "Some Problem On Our End...!";
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Some Problem On Our End...!');", true);
                    }
                }
            }

            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            dt.Clear();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt] FROM [CreditCard] WHERE [SNo] NOT IN(SELECT [CrSNo] FROM [CreditCardSave])");
            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    childRow = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                    }
                    parentRow.Add(childRow);
                }
                dt.Clear();
                dt.Dispose();
            }
            return jsSerializer.Serialize(parentRow);
        }

        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Query.FillDDNon(ddlstatement, "SELECT distinct CONCAT( CONVERT(VARCHAR(11), FromDt, 106), '|', CONVERT(VARCHAR(11), ToDt, 106))AS DateRange FROM CreditCard WHERE TransactionType='" + ddlType.SelectedValue + "' order by 1 desc", "DateRange", "DateRange");
            ddlstatement.Items.Insert(0, new ListItem("---Select---", "0"));
        }
        [System.Web.Services.WebMethod]
        public static string DelBankDrop(string eid)
        {
            string[] _employeeId = eid.Split('|');
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT * FROM [CreditCardSave] WHERE [CrSNo]='" + _employeeId[0] + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    Query.ShowResult.DMLanguage("UPDATE [CreditCardExp] SET [ReconcileStatus]=0 WHERE [SNo] IN('" + dt.Rows[0]["CrCardNm"].ToString().Replace(",", "','") + "')");
                    Query.ShowResult.DMLanguage("UPDATE [tbl_Invoice] SET [ReconcileStatus]=0 WHERE [InvoiceID] IN('" + dt.Rows[0]["InvId"].ToString().Replace(",", "','") + "')");
                    Query.ShowResult.DMLanguage("UPDATE [tbl_CrCardPay] SET [ReconcileStatus]=0 WHERE [SNo] IN('" + dt.Rows[0]["CrCardPayId"].ToString().Replace(",", "','") + "')");
                    Query.ShowResult.DMLanguage("DELETE FROM [CreditCardSave] WHERE [sno]='" + dt.Rows[0]["sno"].ToString() + "'");
                    Query.ShowResult.DMLanguage("UPDATE [tbl_OtherInvoice] SET [ReconcileStatus]='" + "0" + "' WHERE [InvoiceID] IN('" + dt.Rows[0]["InvId"].ToString().Replace(",", "','") + "')");
                    Query.ShowResult.DMLanguage("UPDATE [Tbl_ReturnInventory] SET [ReconcileStatus]='" + "0" + "' WHERE [ReturnInventoryID] IN('" + dt.Rows[0]["InvId"].ToString().Replace(",", "','") + "')");

                }
            }

            dt = Query.ShowResult.FetchDataTable("SELECT * FROM [CreditCardSave] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dt.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }
    }
}