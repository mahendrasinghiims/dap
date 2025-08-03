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
                    Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                    ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlSite.SelectedValue = Session["SId"].ToString();
                    Query.FillDDNon(ddlType, "SELECT [CrCardNm] FROM [CreditCardMaster] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
                    ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                    //ddlType.Items.Clear();
                    //ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                    //ddlType.Items.Insert(1, new ListItem("Bank Drop/Invoice", "1"));
                    //ddlType.Items.Insert(2, new ListItem("Credit Card", "2"));
                    BindGridview();
                }
            }
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            BindGridview();
        }
        [System.Web.Services.WebMethod]
        private void BindGridview()
        {
            //if (ddlType.SelectedIndex > 0) {
            //if(ddlType.SelectedIndex==1)
            string[] strCard = ddlType.SelectedItem.Text.Split('_');
            strCard[0] = strCard[0].ToString().Replace("CIB","CIBC");
            ConsoTable = Query.ShowResult.FetchDataTable("SELECT a.[SNo],REPLACE(CONVERT(varchar(20),a.[TransactionDate], 106), ' ', '-') AS [TransactionDate],a.[Description],a.[VendorDesc],a.[BDebit],a.[BCredit],a.[BCheque],a.[SiteId],a.[Bank],a.[FromDt],a.[ToDt],a.[CreateDt], '' AS[BankDrops],'' AS[VendorPayment],b.[CrStatus],b.[TotalAmt] FROM [CreditCard] a LEFT OUTER JOIN [CreditCardSave] b ON a.[SNo]=b.[CrSNo] WHERE a.[TransactionDate] BETWEEN '" + txtDate.Text + "' AND '" + txtToDate.Text + "' AND (b.[CrStatus]=0 OR b.[CrStatus] IS NULL) AND a.[TransactionType]='" + strCard[0].ToString()+ "' ORDER BY a.[TransactionDate]");// AND a.[TransactionType]='"+ "BDropInv" + "'
              
            if (ConsoTable != null)
            {
                GridView1.DataSource = ConsoTable;
                GridView1.DataBind();
                
            }
            else
            {
                GridView1.DataSource = GridView1.EmptyDataText;
                GridView1.DataBind();
            }
            ConsoTable2 = Query.ShowResult.FetchDataTable("SELECT a.[SNo],REPLACE(CONVERT(varchar(20),a.[TransactionDate], 106), ' ', '-') AS [TransactionDate],a.[Description],a.[VendorDesc],a.[BDebit],a.[BCredit],a.[BCheque],a.[SiteId],a.[Bank],a.[FromDt],a.[ToDt],a.[CreateDt], '' AS[BankDrops],'' AS[VendorPayment],b.[CrStatus],b.[TotalAmt],b.[CrSNo],b.[CrCardNm],b.[InvId],b.[CrCardPayId] FROM [CreditCard] a LEFT OUTER JOIN [CreditCardSave] b ON a.[SNo]=b.[CrSNo] WHERE a.[TransactionDate] BETWEEN '" + txtDate.Text + "' AND '" + txtToDate.Text + "' AND b.[CrStatus]='" + "1" + "' AND a.[TransactionType]='" + strCard[0].ToString() + "' ORDER BY a.[TransactionDate]");
            
            if (ConsoTable2 != null)
            {
                gvRecon2.DataSource = ConsoTable2;
                gvRecon2.DataBind();
            }
            else
            {
                gvRecon2.DataSource = GridView1.EmptyDataText;
                gvRecon2.DataBind();
            }
            if(ConsoTable!=null && ConsoTable2 != null)
            {
                if(ConsoTable.Rows.Count<1 && ConsoTable2.Rows.Count > 0)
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
        public static string GetBankDrop(string eid)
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
                strBuilder.Append("SELECT convert(varchar(15),[SaleDocDate],106) AS [SaleDocDate],[Bank],[Particular],[ActualBankDropAmount],[BankDropID] FROM [tbl_EODBankDrop] WHERE [SaleDocDate] BETWEEN '" + _employeeId[1].ToString() + "' AND '" + _employeeId[2].ToString() + "' AND ([ReconcileStatus] IS NULL OR [ReconcileStatus]=0)");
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
        public static string ConsoBankDrop(string eid)
        {
            string[] _employeeId = eid.Split('|');
            string _msg = "";
            string _BankDropId = "";
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[BankDropId],[TotalAmt] FROM [BankTranSave] WHERE [BankTranSNo]='" + _employeeId[0].ToString() + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _msg = "This Record Already Reconciled...!";
                    if (dt.Rows[0]["BankDropId"].ToString().Trim() == "")
                    {
                        _BankDropId = _employeeId[2].ToString();
                    }
                    else
                    {
                        _BankDropId = dt.Rows[0]["BankDropId"].ToString() + "," + _employeeId[2].ToString();
                    }
                    string _TotalAmt = (Convert.ToDouble(dt.Rows[0]["TotalAmt"].ToString()) + Convert.ToDouble(_employeeId[1].ToString())).ToString("0.00");
                    if (Query.ShowResult.DMLanguage("UPDATE [BankTranSave] SET [BankDropId]='" + _BankDropId + "',[TotalAmt]='" + _TotalAmt + "' WHERE [SNo]='" + dt.Rows[0]["SNo"].ToString() + "'"))
                    {
                        Query.ShowResult.DMLanguage("UPDATE [tbl_EODBankDrop] SET [ReconcileStatus]='" + "1" + "' WHERE [BankDropID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                    }
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Reconciled...!');", true);
                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType] FROM [BankTrans] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [BankTranSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[BankTranSNo],[BankDropId],[BStatus],[TotalAmt],[TransactionType]) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + _employeeId[2].ToString() + "','" + "0" + "','" + _employeeId[1].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "')"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        Query.ShowResult.DMLanguage("UPDATE [tbl_EODBankDrop] SET [ReconcileStatus]='" + "1" + "' WHERE [BankDropID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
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
            dt = Query.ShowResult.FetchDataTable("SELECT[SNo],[TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt] FROM [BankTrans] WHERE [SNo] NOT IN(SELECT [BankTranSNo] FROM [BankTranSave])");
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
        public static string GetVendorPayment(string eid)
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
                //strBuilder.Append("SELECT convert(varchar(15),[VoucherDate],106) AS[TransDate],[dbo].[udf_VendorById](Vendor)Vendor,Particular,Amount,[ChequeNo],ChequeDate,SNO FROM [tbl_VendorPayment]WHERE [VoucherDate] BETWEEN '" + _employeeId[1].ToString() + "' AND '" + _employeeId[2].ToString() + "' AND ([ReconcileStatus] IS NULL OR [ReconcileStatus]=0)");
                strBuilder.Append("SELECT convert(varchar(15),[VoucherDate],106) AS[TransDate],[dbo].[udf_VendorById](Vendor)Vendor,Particular,NetAmount AS Amount,[ChequeNo],ChequeDate,SNO FROM [tbl_VendorPayment]WHERE ([ReconcileStatus] IS NULL OR [ReconcileStatus]=0)");
                //strBuilder.Append("SELECT convert(varchar(15),[SaleDocDate],106) AS [SaleDocDate],[Bank],[Particular],[ActualBankDropAmount],[BankDropID] FROM [tbl_EODBankDrop] WHERE [SaleDocDate] BETWEEN '" + _employeeId[1].ToString() + "' AND '" + _employeeId[2].ToString() + "'");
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
        public static string ConsoVendorPay(string eid)
        {
            string[] _employeeId = eid.Split('|');
            string _msg = "";
            string _BankDropId = "";
            string _RetBankDropId = "";
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[BankDropId],[TotalAmt],[InvoiceId],[InvoiceReturnId] FROM [BankTranSave] WHERE [BankTranSNo]='" + _employeeId[0].ToString() + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _msg = "This Record Already Reconciled...!";
                    if (dt.Rows[0]["InvoiceId"].ToString().Trim() == "")
                    {
                        _BankDropId = _employeeId[2].ToString();
                    }
                    else
                    {
                        _BankDropId = dt.Rows[0]["InvoiceId"].ToString() + "," + _employeeId[2].ToString();
                    }
                    if (dt.Rows[0]["InvoiceReturnId"].ToString().Trim() == "")
                    {
                        _RetBankDropId = _employeeId[3].ToString();
                    }
                    else
                    {
                        _RetBankDropId = dt.Rows[0]["InvoiceReturnId"].ToString() + "," + _employeeId[3].ToString();
                    }
                    string _TotalAmt = (Convert.ToDouble(dt.Rows[0]["TotalAmt"].ToString()) + Convert.ToDouble(_employeeId[1].ToString())).ToString("0.00");
                    if (Query.ShowResult.DMLanguage("UPDATE [BankTranSave] SET [InvoiceId]='" + _BankDropId + "',[TotalAmt]='" + _TotalAmt + "',[InvoiceReturnId]='" + _RetBankDropId + "' WHERE [SNo]='" + dt.Rows[0]["SNo"].ToString() + "'"))
                    {
                        Query.ShowResult.DMLanguage("UPDATE [tbl_Invoice] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                        Query.ShowResult.DMLanguage("UPDATE [Tbl_ReturnInventory] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceNo] IN('" + _employeeId[3].ToString().Replace(",", "','") + "')");
                    }

                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Reconciled...!');", true);
                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType] FROM [BankTrans] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [BankTranSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[BankTranSNo],[InvoiceId],[BStatus],[TotalAmt],[InvoiceReturnId],[TransactionType]) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + _employeeId[2].ToString() + "','" + "0" + "','" + _employeeId[1].ToString() + "','" + _employeeId[3].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "')"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        Query.ShowResult.DMLanguage("UPDATE [tbl_Invoice] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                        Query.ShowResult.DMLanguage("UPDATE [Tbl_ReturnInventory] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceNo] IN('" + _employeeId[3].ToString().Replace(",", "','") + "')");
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
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt] FROM [BankTrans] WHERE [SNo] NOT IN(SELECT [BankTranSNo] FROM [BankTranSave])");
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
                strBuilder.Append("SELECT convert(varchar(15),[TransDate],106) AS [TransDate],[CrCardNm],[CrCardNo],[dbo].[udf_Vendor](Vendor) AS [Vendor],[NetAmt],[SNo] FROM [CreditCardExp] WHERE [ReconcileStatus]=0 AND [CrCardNm]='" + _employeeId[3].ToString() + "'");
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
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                //strBuilder.Append("SELECT convert(varchar(15),[InvoiceDate],106) AS [TransDate],'' AS [CrCardNm],[InvoiceNo] AS [CrCardNo],[dbo].[udf_VendorById](VendorID) AS [Vendor],[InvoiceTotalAmount] AS [NetAmt],InvoiceID AS [SNo] FROM [tbl_Invoice] WHERE [InvoiceDate] BETWEEN '" + _employeeId[1].ToString() + "' AND '" + _employeeId[2].ToString() + "'AND SiteId= '" + _employeeId[4].ToString() + "' AND ([ReconcileStatus]=0 OR ReconcileStatus IS NULL)");
                strBuilder.Append("SELECT convert(varchar(15),[InvoiceDate],106) AS [TransDate],'' AS [CrCardNm],[InvoiceNo] AS [CrCardNo],[dbo].[udf_VendorById](VendorID) AS [Vendor],[InvoiceTotalAmount] AS [NetAmt],InvoiceID AS [SNo] FROM [tbl_Invoice] WHERE SiteId= '" + _employeeId[4].ToString() + "' AND ([ReconcileStatus]=0 OR ReconcileStatus IS NULL)");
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
                strBuilder.Append("SELECT convert(varchar(15),[VoucherDate],106) AS [TransDate],[CrCard],'' AS [CrCardNo],[Particular],[Amount] [NetAmt],[SNo] FROM [tbl_CrCardPay] WHERE [VoucherDate] BETWEEN '" + _employeeId[1].ToString() + "' AND '" + _employeeId[2].ToString() + "' AND [ReconcileStatus]=0 AND [CrCard]='" + _employeeId[3].ToString() + "'");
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
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType] FROM [CreditCard] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[CrSNo],[CrCardNm],[CrStatus],[TotalAmt],[TransactionType]) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + _employeeId[2].ToString() + "','" + "0" + "','" + _employeeId[1].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "')"))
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
                    }
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Reconciled...!');", true);
                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType] FROM [CreditCard] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[CrSNo],[CrCardNm],[CrStatus],[TotalAmt],[TransactionType],[InvId]) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + "" + "','" + "0" + "','" + _employeeId[1].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','" + _employeeId[2].ToString() + "')"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        Query.ShowResult.DMLanguage("UPDATE [tbl_Invoice] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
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
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType] FROM [CreditCard] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[CrSNo],[CrCardNm],[CrStatus],[TotalAmt],[TransactionType],[CrCardPayId]) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + "" + "','" + "0" + "','" + _employeeId[1].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','"+ _employeeId[2].ToString() + "')"))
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
        public static string ConsoVendorPayment(string eid)
        {
            string[] _employeeId = eid.Split('|');
            string _msg = "";
            string _CreditCardSNo = "";
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[CrSNo],[TotalAmt] FROM [CreditCardSave] WHERE [CrSNo]='" + _employeeId[2].ToString() + "'");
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
                        Query.ShowResult.DMLanguage("UPDATE [tbl_VendorPayment] SET [ReconcileStatus]='" + "1" + "' WHERE [SNo] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                    }
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Reconciled...!');", true);
                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType] FROM [CreditCard] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[CrSNo],[CrCardNm],[CrStatus],[TotalAmt],[TransactionType],[InvId]) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + "" + "','" + "0" + "','" + _employeeId[1].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','" + _employeeId[2].ToString() + "')"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        Query.ShowResult.DMLanguage("UPDATE [tbl_VendorPayment] SET [ReconcileStatus]='" + "1" + "' WHERE [SNo] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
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
            dt = Query.ShowResult.FetchDataTable("SELECT VoucherDate,[dbo].[udf_VendorById](Vendor)VendorName,Particular,Amount,[ChequeNo],ChequeDate,[SiteId],[Bank],[CreateDt],EXPLink,InvNo  FROM [tbl_VendorPayment] WHERE [SNo] NOT IN(SELECT [CrSNo] FROM [CreditCardSave])");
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
        public static string DelBankDrop(string eid)
        {
            string[] _employeeId = eid.Split('|');
            Query.ShowResult.DMLanguage("DELETE FROM [CreditCardSave] WHERE [CrSNo]='" + _employeeId[0].ToString() + "'");
            //Query.ShowResult.DMLanguage("UPDATE [tbl_EODBankDrop] SET [ReconcileStatus]=0 WHERE [BankDropID] IN('" + _employeeId[1].ToString().Replace(",", "','") + "')");
            Query.ShowResult.DMLanguage("UPDATE [tbl_Invoice] SET [ReconcileStatus]=0 WHERE [InvoiceID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
            Query.ShowResult.DMLanguage("UPDATE [tbl_CrCardPay] SET [ReconcileStatus]=0 WHERE [SNO] IN('" + _employeeId[3].ToString().Replace(",", "','") + "')");
            Query.ShowResult.DMLanguage("UPDATE [CreditCardExp] SET [ReconcileStatus]=0 WHERE [SNo] IN('" + _employeeId[1].ToString().Replace(",", "','") + "')");
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT * FROM [CreditCardSave] WHERE [CrSNo]='" + _employeeId[0].ToString() + "'");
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
            Query.ShowResult.DMLanguage("UPDATE [BankTrans] SET [Description]='" + _employeeId[1].ToString() + "' WHERE [SNo]='" + _employeeId[0].ToString() + "'");
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT * FROM [BankTrans] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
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
        public static string GetBDropDetail(string eid)
        {
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                strBuilder.Append("SELECT convert(varchar(15),[SaleDocDate],106) AS [SaleDocDate],[Bank],[Particular],[ActualBankDropAmount],[BankDropID] FROM [tbl_EODBankDrop] WHERE [BankDropID] IN('" + eid.Replace(",", "','") + "')");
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
        public static string GetBDropInvDetail(string eid)
        {
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                strBuilder.Append("SELECT [InvoiceNo],convert(varchar(15),[InvoiceDate],106) AS [InvoiceDate],[dbo].[udf_VendorById]([VendorID]) AS [VendorID],[InvoiceTotalAmount],[InvoiceID] FROM [tbl_Invoice] WHERE [InvoiceID] IN('" + eid.ToString().Replace(",", "','") + "')");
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
        public static string GetBDropInvRetDetail(string eid)
        {
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                strBuilder.Append("SELECT [InvoiceNo],convert(varchar(15),[InvoiceDate],106) AS [InvoiceDate],'' AS[VendorID],[TotalInvoiceAmount]*(-1) AS[InvoiceTotalAmount],[ReturnInventoryID] AS[InvoiceID] FROM [Tbl_ReturnInventory] WHERE [ReturnInventoryID] IN('" + eid.ToString().Replace(",", "','") + "')");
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
                strBuilder.Append("SELECT convert(varchar(15),[TransDate],106) AS [TransDate],[CrCardNm],[CrCardNo],[dbo].[udf_Vendor](Vendor) AS [Vendor],[NetAmt],[SNo] FROM [CreditCardExp] WHERE [SNo] IN('" + eid.Replace(",", "','") + "')");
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
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                strBuilder.Append("SELECT convert(varchar(15),[InvoiceDate],106) AS [TransDate],'' AS [CrCardNm],[InvoiceNo] AS [CrCardNo],[dbo].[udf_VendorById](VendorID) AS [Vendor],[InvoiceTotalAmount] AS [NetAmt],InvoiceID AS [SNo] FROM [tbl_Invoice] WHERE [InvId] IN('" + eid.Replace(",", "','") + "')");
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
                strBuilder.Append("SELECT convert(varchar(15),[VoucherDate],106) AS [TransDate],[CrCard],'' AS [CrCardNo],[Particular] AS [Vendor],[Amount] AS [NetAmt],[SNo] FROM [tbl_CrCardPay] WHERE [SNo] IN('" + eid.Replace(",", "','") + "')");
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
            DataTable dtVoucher = Query.ShowResult.FetchDataTable("SELECT NULL(MAX(VSNo)+1,1) AS VSNo FROM [CrVoucher] WHERE [SiteId]='"+Session["SiteId"].ToString()+"'");
            if (dtVoucher != null)
            {
                if (dtVoucher.Rows.Count > 0)
                {
                    string strVno = "CR" + Session["SiteId"].ToString() + "/" + dtVoucher.Rows[0]["VSNo"].ToString();
                    Query.ShowResult.DMLanguage("INSERT INTO [CrVoucher]([SiteId],[VoucherNo],[VSNo]) VALUES('"+ Session["SiteId"].ToString() + "','"+ strVno + "','"+ dtVoucher.Rows[0]["VSNo"].ToString() + "')");
                    Query.ShowResult.DMLanguage("UPDATE [CreditCardSave] SET [CrVoucherNo]='"+ strVno + "' WHERE [SiteId]='"+ Session["SiteId"].ToString() + "' AND [CrStatus]=1 AND [CrVoucherNo] IS NULL");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Reconcile Number Created Successfully...!');", true);
                    btnCreate.Style["display"] = "none";
                }
                dtVoucher.Clear();
                dtVoucher.Dispose();
            }
        }

    }
}