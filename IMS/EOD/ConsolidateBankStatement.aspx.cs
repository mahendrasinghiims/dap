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
    public partial class ConsolidateBankStatement : System.Web.UI.Page
    {
        private SqlDatabase db;
        DataTable ConsoTable = new DataTable();
        DataTable ConsoTable2 = new DataTable();
        DataTable ConsoTableDisputed = new DataTable();
        static string DateFrom, DateTo;
        static string SIte = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["SId"] != null)
                {
                    if (Session["mRoleID"].ToString() == "10")
                    {
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                        ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                        ddlSite.Enabled = true;

                    }
                    else
                    {
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                        ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                        ddlSite.SelectedValue = Session["SId"].ToString();
                        ddlSite_SelectedIndexChanged(null, null);
                    }
                    //Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");

                    //ddlSite.SelectedValue = Session["SId"].ToString();
                    //ddlType.Items.Clear();
                    //ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                    //ddlType.Items.Insert(1, new ListItem("Bank Drop/Invoice", "1"));
                    //ddlType.Items.Insert(2, new ListItem("Credit Card", "2"));
                    BindGridview();
                }
                else { Response.Redirect("../Deafult.aspx"); }
            }
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            DateFrom = txtDate.Text;
            DateTo = txtToDate.Text;
            BindGridview();
        }
        [System.Web.Services.WebMethod]
        private void BindGridview()
        {
            if (!string.IsNullOrEmpty(txtAmount.Text))
            {
                //if (ddlType.SelectedIndex == 0)
                ConsoTable = Query.ShowResult.FetchDataTable("SELECT a.[SNo],REPLACE(CONVERT(varchar(20),a.[TransactionDate], 106), ' ', '-') AS [TransactionDate],a.[Description],a.[VendorDesc],a.[BDebit],a.[BCredit],a.[BCheque],a.[SiteId],a.[Bank],a.[FromDt],a.[ToDt],a.[CreateDt], '' AS[BankDrops], '' AS[VendorPayment],[BStatus],b.[TotalAmt] FROM [BankTrans] a LEFT OUTER JOIN [BankTranSave] b ON a.[SNo]=b.[BankTranSNo] WHERE a.[TransactionDate] BETWEEN '" + txtDate.Text + "' AND '" + txtToDate.Text + "' and a.[Bank]='" + ddlbank.SelectedValue + "' AND (b.[BStatus]=0 OR b.[BStatus] IS NULL AND (a.BDebit like '%" + txtAmount.Text + "%' OR a.BCredit like '%" + txtAmount.Text + "%')) AND a.SIteId='" + ddlSite.SelectedValue + "'");// AND a.[TransactionType]='"+ "BDropInv" + "'
                //else
                //    ConsoTable = Query.ShowResult.FetchDataTable("SELECT a.[SNo],REPLACE(CONVERT(varchar(20),a.[Date], 106), ' ', '-') AS [TransactionDate],a.[Description],a.Description [VendorDesc],a.Debits_to_your_account [BDebit],a.Credits_to_your_account[BCredit], ''[BCheque], a.[SiteId], a.[Bank], a.[FromDt], a.[ToDt], a.Date[CreateDt], '' AS[BankDrops], '' AS[VendorPayment],[BStatus], b.[TotalAmt] FROM BankTransNew a LEFT OUTER JOIN[BankTranSave] b ON a.[SNo] = b.[BankTranSNo] WHERE a.[Date] BETWEEN '" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "' AND (b.[BStatus]=0 OR b.[BStatus] IS NULL AND (a.Debits_to_your_account like '%" + txtAmount.Text + "%' OR a.Credits_to_your_account like '%" + txtAmount.Text + "%')) AND a.SIteId='" + ddlSite.SelectedValue + "' ORDER BY a.SNo ASC");// AND a.[TransactionType]='"+ "BDropInv" + "'
            }
            else
            {
                // if (ddlType.SelectedIndex == 0)
                ConsoTable = Query.ShowResult.FetchDataTable("SELECT a.[SNo],REPLACE(CONVERT(varchar(20),a.[TransactionDate], 106), ' ', '-') AS [TransactionDate],a.[Description],a.[VendorDesc],a.[BDebit],a.[BCredit],a.[BCheque],a.[SiteId],a.[Bank],a.[FromDt],a.[ToDt],a.[CreateDt], '' AS[BankDrops], '' AS[VendorPayment],[BStatus],b.[TotalAmt] FROM [BankTrans] a LEFT OUTER JOIN [BankTranSave] b ON a.[SNo]=b.[BankTranSNo] WHERE a.[TransactionDate] BETWEEN '" + txtDate.Text + "' AND '" + txtToDate.Text + "' and a.[Bank]='" + ddlbank.SelectedValue + "' AND (b.[BStatus]=0 OR b.[BStatus] IS NULL) AND a.SIteId='" + ddlSite.SelectedValue + "' ORDER BY a.SNo ASC");// AND a.[TransactionType]='"+ "BDropInv" + "'
                //else
                //    ConsoTable = Query.ShowResult.FetchDataTable("SELECT a.[SNo],REPLACE(CONVERT(varchar(20),a.[Date], 106), ' ', '-') AS [TransactionDate],a.[Description],a.Description [VendorDesc],a.Debits_to_your_account [BDebit],a.Credits_to_your_account[BCredit], ''[BCheque], a.[SiteId], a.[Bank], a.[FromDt], a.[ToDt], a.Date[CreateDt], '' AS[BankDrops], '' AS[VendorPayment],[BStatus], b.[TotalAmt] FROM BankTransNew a LEFT OUTER JOIN[BankTranSave] b ON a.[SNo] = b.[BankTranSNo] WHERE a.[Date] BETWEEN '" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "' AND (b.[BStatus]=0 OR b.[BStatus] IS NULL) AND a.SIteId='" + ddlSite.SelectedValue + "' ORDER BY a.SNo ASC");// AND a.[TransactionType]='"+ "BDropInv" + "'
            }
            if (ConsoTable != null && ConsoTable.Rows.Count > 0)
            {
                string bankName = ConsoTable.Rows[0]["Bank"].ToString(); // First row's bank name

                string sortExpression;
                if (bankName.Equals("Bank of Nova Scotia", StringComparison.OrdinalIgnoreCase))
                    sortExpression = "TransactionDate ASC";
                else if (bankName.Equals("ATB Bank", StringComparison.OrdinalIgnoreCase))
                    sortExpression = "TransactionDate ASC";
                else if (bankName.Equals("CIBC Bank", StringComparison.OrdinalIgnoreCase))
                    sortExpression = "TransactionDate ASC";
                else if (bankName.Equals("RBC Bank", StringComparison.OrdinalIgnoreCase))
                    sortExpression = "TransactionDate DESC";
                else
                    sortExpression = "SNo ASC"; // default

                // Step 3: Sort using DataView
                DataView dv = ConsoTable.DefaultView;
                dv.Sort = sortExpression;


                GridView1.DataSource = dv;
                GridView1.DataBind();
            }
            else
            {
                GridView1.DataSource = GridView1.EmptyDataText;
                GridView1.DataBind();
            }
            ConsoTable2 = Query.ShowResult.FetchDataTable("SELECT [SNo],REPLACE(CONVERT(varchar(20),[TransactionDate], 106),' ','-') AS [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[BankDropId],[TotalAmt],[Bank],[InvoiceId],[InvoiceReturnId],[CreditCardSNo],[FrBank],[ToBank],[SattlementNo],[DirConcile],SiteId FROM [BankTranSave] WHERE [TransactionDate] BETWEEN '" + txtDate.Text + "' AND '" + txtToDate.Text + "' and [Bank]='" + ddlbank.SelectedValue + "' AND [BStatus]='1' AND SIteId='" + ddlSite.SelectedValue + "' AND ISNULL([DirConcile],'') <> 'Disputed Reconciled' ORDER BY [TransactionDate]");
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

            ConsoTableDisputed = Query.ShowResult.FetchDataTable("SELECT [SNo],REPLACE(CONVERT(varchar(20),[TransactionDate], 106),' ','-') AS [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[TotalAmt],[Bank],[DirConcile],SiteId FROM [BankTranSave] WHERE [TransactionDate] BETWEEN '" + txtDate.Text + "' AND '" + txtToDate.Text + "' and [Bank]='" + ddlbank.SelectedValue + "' AND [BStatus]='1' AND SIteId='" + ddlSite.SelectedValue + "' AND [DirConcile] = 'Disputed Reconciled' ORDER BY [TransactionDate]");
            if (ConsoTableDisputed != null)
            {
                gvDisputed.DataSource = ConsoTableDisputed;
                gvDisputed.DataBind();
            }
            else
            {
                gvDisputed.DataSource = GridView1.EmptyDataText;
                gvDisputed.DataBind();
            }

            if (ConsoTable != null && ConsoTable2 != null)
            {
                if (ConsoTable.Rows.Count < 1 && (ConsoTable2.Rows.Count > 0 || (ConsoTableDisputed != null && ConsoTableDisputed.Rows.Count > 0)))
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
                strBuilder.Append("SELECT convert(varchar(15),[SaleDocDate],106) AS [SaleDocDate],[Bank],[Particular],[ActualBankDropAmount],[BankDropID],[SaleDocDate]AS SaleDate, ISNULL(ReconcileStatus, 0) as ReconcileStatus FROM [tbl_EODBankDrop] WHERE SiteID='" + _employeeId[3] + "' AND [SaleDocDate] >= DATEADD(month, -6, GETDATE()) order by SaleDate desc");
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
                    string strDate = GetDate("BankDrop", _employeeId[2].ToString());
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType] FROM [BankTrans] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [BankTranSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[BankTranSNo],[BankDropId],[BStatus],[TotalAmt],[TransactionType],DirConcile) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "--" + strDate + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + _employeeId[2].ToString() + "','" + "0" + "','" + _employeeId[1].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','Match')"))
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
        public static string GetVendorPay(string eid)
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
                strBuilder.Append(@"
                    SELECT [InvoiceNo], convert(varchar(15),[InvoiceDate],106) AS [InvoiceDate], [dbo].[udf_VendorById]([VendorID]) AS [VendorID], [InvoiceTotalAmount], [InvoiceID], InvoiceDate AS invDate, ISNULL(ReconcileStatus, 0) as ReconcileStatus 
                    FROM [tbl_Invoice] 
                    WHERE SiteID='" + _employeeId[3] + @"' AND InvoiceDate >= DATEADD(month, -6, GETDATE())
                    UNION ALL 
                    SELECT [InvoiceNo], convert(varchar(15),[InvoiceDate],106) AS [InvoiceDate], '' AS [VendorID], [TotalInvoiceAmount]*(-1) AS [InvoiceTotalAmount], [ReturnInventoryID] AS [InvoiceID], InvoiceDate AS invDate, ISNULL(ReconcileStatus, 0) as ReconcileStatus 
                    FROM [Tbl_ReturnInventory] 
                    WHERE SiteCode='" + _employeeId[3] + @"' AND InvoiceDate >= DATEADD(month, -6, GETDATE())
                    UNION ALL 
                    SELECT [InvoiceNo], convert(varchar(15),[InvoiceDate],106) AS [InvoiceDate], [dbo].[udf_VendorById]([VendorID]) AS [VendorID], InvoiceTotalAmount*(-1) AS [InvoiceTotalAmount], InvoiceID AS [InvoiceID], InvoiceDate AS invDate, ISNULL(ReconcileStatus, 0) as ReconcileStatus 
                    FROM tbl_otherinvoice 
                    WHERE Siteid='" + _employeeId[3] + @"' AND InvoiceDate >= DATEADD(month, -6, GETDATE())
                    ORDER BY invDate DESC");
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
                        Query.ShowResult.DMLanguage("UPDATE [tbl_otherinvoice] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceId] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                    }

                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Reconciled...!');", true);
                }
                else
                {
                    dt.Clear();
                    string strDate = GetDate("Invoice", _employeeId[2].ToString());
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType] FROM [BankTrans] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [BankTranSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[BankTranSNo],[InvoiceId],[BStatus],[TotalAmt],[InvoiceReturnId],[TransactionType],DirConcile) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "--" + strDate + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + _employeeId[2].ToString() + "','" + "0" + "','" + _employeeId[1].ToString() + "','" + _employeeId[3].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','Match')"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        Query.ShowResult.DMLanguage("UPDATE [tbl_Invoice] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                        Query.ShowResult.DMLanguage("UPDATE [Tbl_ReturnInventory] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceNo] IN('" + _employeeId[3].ToString().Replace(",", "','") + "')");
                        Query.ShowResult.DMLanguage("UPDATE [tbl_otherinvoice] SET [ReconcileStatus]='" + "1" + "' WHERE [InvoiceId] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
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
                strBuilder.Append(@"
                    SELECT convert(varchar(15),[TransactionDate], 106) AS [TransactionDate], [Bank], [Description], [BDebit], [SNo], ISNULL(CrStatus, 0) as ReconcileStatus 
                    FROM [CreditCard] 
                    WHERE TransactionDate >= DATEADD(month, -6, GETDATE()) 
                    ORDER BY TransactionDate DESC");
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
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[CreditCardSNo],[TotalAmt] FROM [BankTranSave] WHERE [BankTranSNo]='" + _employeeId[0].ToString() + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _msg = "This Record Already Reconciled...!";

                    if (Query.ShowResult.DMLanguage("UPDATE [BankTranSave] SET [CreditCardSNo]='" + _employeeId[2].ToString() + "',[CCSiteId]='" + _employeeId[1].ToString() + "' WHERE [SNo]='" + dt.Rows[0]["SNo"].ToString() + "'"))
                    {
                        //Query.ShowResult.DMLanguage("UPDATE [CreditCard] SET [CrStatus]='" + "1" + "' WHERE [SNo] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                    }
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Reconciled...!');", true);
                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType],CASE WHEN [BDebit]>0 THEN [BDebit] ELSE [BCredit] END AS [ReConAmt] FROM [BankTrans] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [BankTranSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[BankTranSNo],[CreditCardSNo],[CCSiteId],[BStatus],[TotalAmt],[TransactionType],DirConcile) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + _employeeId[2].ToString() + "','" + _employeeId[1].ToString() + "','" + "0" + "','" + dt.Rows[0]["ReConAmt"].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','Match')"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        //Query.ShowResult.DMLanguage("UPDATE [CreditCard] SET [CrStatus]='" + "1" + "' WHERE [SNo] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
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
        public static string DelUnRecon(string eid)
        {
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT * FROM [BankTranSave] WHERE [BankTranSNo]='" + eid + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    Query.ShowResult.DMLanguage("UPDATE [tbl_EODBankDrop] SET [ReconcileStatus]=0 WHERE [BankDropID] IN('" + dt.Rows[0]["BankDropId"].ToString().Replace(",", "','") + "')");
                    Query.ShowResult.DMLanguage("UPDATE [tbl_Invoice] SET [ReconcileStatus]=0 WHERE [InvoiceID] IN('" + dt.Rows[0]["InvoiceId"].ToString().Replace(",", "','") + "')");
                    Query.ShowResult.DMLanguage("UPDATE [Tbl_ReturnInventory] SET [ReconcileStatus]=0 WHERE [ReturnInventoryID] IN('" + dt.Rows[0]["InvoiceReturnId"].ToString().Replace(",", "','") + "')");
                    Query.ShowResult.DMLanguage("UPDATE [tbl_otherinvoice] SET [ReconcileStatus]=0 WHERE [InvoiceID] IN('" + dt.Rows[0]["InvoiceId"].ToString().Replace(",", "','") + "')");
                    Query.ShowResult.DMLanguage("DELETE FROM [BankTranSave] WHERE [BankTranSNo]='" + eid + "'");
                }
            }
            dt = Query.ShowResult.FetchDataTable("SELECT * FROM [BankTranSave] WHERE [BankTranSNo]='" + eid + "'");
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
            Query.ShowResult.DMLanguage("DELETE FROM [BankTranSave] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
            Query.ShowResult.DMLanguage("UPDATE [tbl_EODBankDrop] SET [ReconcileStatus]=0 WHERE [BankDropID] IN('" + _employeeId[1].ToString().Replace(",", "','") + "')");
            Query.ShowResult.DMLanguage("UPDATE [tbl_Invoice] SET [ReconcileStatus]=0 WHERE [InvoiceID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
            Query.ShowResult.DMLanguage("UPDATE [Tbl_ReturnInventory] SET [ReconcileStatus]=0 WHERE [ReturnInventoryID] IN('" + _employeeId[3].ToString().Replace(",", "','") + "')");
            Query.ShowResult.DMLanguage("UPDATE [TenderDetailsPark] SET [ReconcileStatus]=0 WHERE [ParkTenderID] IN('" + _employeeId[4].ToString().Replace(",", "','") + "')");
            //Query.ShowResult.DMLanguage("UPDATE [CreditCard] SET [CrStatus]=0 WHERE [SNo] IN('" + _employeeId[4].ToString().Replace(",", "','") + "')");
            Query.ShowResult.DMLanguage("UPDATE [tbl_otherinvoice] SET [ReconcileStatus]=0 WHERE [InvoiceID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT * FROM [BankTranSave] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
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
                strBuilder.Append("SELECT [InvoiceNo],convert(varchar(15),[InvoiceDate],106) AS [InvoiceDate],[dbo].[udf_Vendor]([VendorID]) AS [VendorID],[InvoiceTotalAmount],[InvoiceID] FROM [tbl_Invoice] WHERE [InvoiceID] IN('" + eid.ToString().Replace(",", "','") + "')");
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
                strBuilder.Append("SELECT convert(varchar(15),[TransactionDate],106) AS [TransactionDate],[Bank],[Description],[BDebit],[SNo] FROM [CreditCard] WHERE [SNo] IN('" + eid.Replace(",", "','") + "')");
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
            if (Query.ShowResult.DMLanguage("UPDATE [BankTranSave] SET [BStatus]='" + "1" + "' WHERE [BankTranSNo] IN('" + _sno + "')"))
            {
                BindGridview();
            }
            else
            {

            }
        }
        protected void btnCreate_Click(object sender, EventArgs e)
        {
            DataTable dtVoucher = Query.ShowResult.FetchDataTable("SELECT  CASE WHEN MAX(VSNo) IS NULL THEN 1   ELSE MAX(VSNo) + 1 END AS VSNo FROM [BankVoucher] WHERE [SiteId]='" + Session["SiteId"].ToString() + "'");
            if (dtVoucher != null)
            {
                if (dtVoucher.Rows.Count > 0)
                {
                    string strVno = "BNK" + Session["SiteId"].ToString() + "/" + dtVoucher.Rows[0]["VSNo"].ToString();
                    Query.ShowResult.DMLanguage("INSERT INTO [BankVoucher]([SiteId],[VoucherNo],[VSNo]) VALUES('" + Session["SiteId"].ToString() + "','" + strVno + "','" + dtVoucher.Rows[0]["VSNo"].ToString() + "')");
                    Query.ShowResult.DMLanguage("UPDATE [BankTranSave] SET [BankVoucherNo]='" + strVno + "' WHERE [SiteId]='" + Session["SiteId"].ToString() + "' AND [BStatus]=1 AND [BankVoucherNo] IS NULL");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Reconcile Number Created Successfully...!');", true);
                    btnCreate.Style["display"] = "none";
                }
                dtVoucher.Clear();
                dtVoucher.Dispose();
            }
        }
        protected void btnupdate_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow rw in GridView1.Rows)
            {
                Label hfSNo = (Label)rw.FindControl("hfSNo");
                TextBox txtDesc = (TextBox)rw.FindControl("txtDescript");
                if (hfSNo.Text != "")
                {
                    Query.ShowResult.DMLanguage("UPDATE [BankTrans] SET [Description]='" + txtDesc.Text + "' WHERE [sno] ='" + hfSNo.Text + "'");
                }
            }
            BindGridview();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Records Updated Successfully.');", true);
        }
        [System.Web.Services.WebMethod]
        public static string GetToBank(string eid)
        {
            string[] _employeeId = eid.Split('|');
            string siteId = _employeeId[2];
            string dateString = _employeeId[1];

            DataTable dtBanks = new DataTable();
            DataTable dtTransactions = new DataTable();

            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                con.Open();

                // Bank Details
                string sqlBanks = "SELECT [dbo].[udf_Site]([SiteId]) AS [SiteName], [BankName], [AcNo], SiteId FROM [tbl_Bank] ORDER BY [BankName]";
                using (SqlCommand command = new SqlCommand(sqlBanks, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dtBanks);
                }

                // Transaction Details
                string sqlTrans = "SELECT FORMAT(TransactionDate, 'dd-MMM-yyyy')TransactionDate, Description, TotalAmt, FrBank FROM BankTranSave WHERE TransactionDate = @TransactionDate AND FrSiteId =@FrSiteId";
                using (SqlCommand cmd = new SqlCommand(sqlTrans, con))
                {
                    cmd.Parameters.AddWithValue("@TransactionDate", DateTime.ParseExact(dateString, "dd-MMM-yyyy", null));
                    cmd.Parameters.AddWithValue("@FrSiteId", siteId);
                    SqlDataAdapter da2 = new SqlDataAdapter(cmd);
                    da2.Fill(dtTransactions);
                }
            }

            // Serialize both tables
            var result = new
            {
                Banks = dtBanks.AsEnumerable().Select(row => dtBanks.Columns.Cast<DataColumn>()
                                       .ToDictionary(col => col.ColumnName, col => row[col].ToString().Trim())).ToList(),

                Transactions = dtTransactions.AsEnumerable().Select(row => dtTransactions.Columns.Cast<DataColumn>()
                                       .ToDictionary(col => col.ColumnName, col => row[col].ToString().Trim())).ToList()
            };

            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            return jsSerializer.Serialize(result);
        }

        /*public static string GetToBank(string eid)
        {
            string[] _employeeId = eid.Split('|');
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                strBuilder.Append("SELECT [dbo].[udf_Site]([SiteId]) AS [SiteName],[BankName],[AcNo],SiteId FROM [tbl_Bank] ORDER BY [BankName]");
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
        */
        [System.Web.Services.WebMethod]
        public static string ConsoToBank(string eid)
        {
            string[] _employeeId = eid.Split('|');
            string _msg = "";
            string _BankDropId = "";
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[TotalAmt],[ToBank],[FrBank],[ToSiteId],[FrSiteId] FROM [BankTranSave] WHERE [BankTranSNo]='" + _employeeId[0].ToString() + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _msg = "This Record Already Reconciled...!";
                    //dt.Clear();
                    //dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType] FROM [BankTrans] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("UPDATE [BankTranSave] SET [ToBank]='" + _employeeId[2].ToString() + "',[ToSiteId]='" + _employeeId[1].ToString() + "' WHERE [SNo]='" + dt.Rows[0]["SNo"].ToString() + "'"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        // ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Reconciled...!');", true);
                    }

                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType],CASE WHEN [BDebit]>0 THEN [BDebit] ELSE [BCredit] END AS [ReConAmt] FROM [BankTrans] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [BankTranSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[BankTranSNo],[ToBank],[ToSiteId],[BStatus],[TotalAmt],[TransactionType],DirConcile) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + _employeeId[4].ToString() + "','" + _employeeId[3].ToString() + "','" + "0" + "','" + dt.Rows[0]["ReConAmt"].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','Match')"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        //Query.ShowResult.DMLanguage("UPDATE [tbl_EODBankDrop] SET [ReconcileStatus]='" + "1" + "' WHERE [BankDropID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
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
        public static string GetFrBank(string eid)
        {
            string[] _employeeId = eid.Split('|');
            string siteId = _employeeId[2];
            string dateString = _employeeId[1];

            DataTable dtBanks = new DataTable();
            DataTable dtTransactions = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;

            using (SqlConnection con = new SqlConnection(CS))
            {
                con.Open();

                // Get bank list
                string sqlBanks = @"
            SELECT [dbo].[udf_Site](SiteId) AS SiteName, 
                   BankName, 
                   AcNo, 
                   SiteId 
            FROM tbl_Bank 
            ORDER BY BankName";

                using (SqlCommand cmd = new SqlCommand(sqlBanks, con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dtBanks);
                }

                // Get transactions
                string sqlTrans = @"
            SELECT FORMAT(TransactionDate, 'dd-MMM-yyyy') AS TransactionDate, 
                   Description, 
                   TotalAmt, 
                   ToBank 
            FROM BankTranSave 
            WHERE TransactionDate >= DATEADD(month, -6, GETDATE()) AND ToSiteId = @FrSiteId";

                using (SqlCommand cmd = new SqlCommand(sqlTrans, con))
                {
                    cmd.Parameters.AddWithValue("@TransactionDate", DateTime.ParseExact(dateString, "dd-MMM-yyyy", null));
                    cmd.Parameters.AddWithValue("@FrSiteId", siteId);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dtTransactions);
                    }
                }
            }

            // Serialize result
            var result = new
            {
                Banks = dtBanks.AsEnumerable().Select(row => dtBanks.Columns.Cast<DataColumn>()
                                       .ToDictionary(col => col.ColumnName, col => row[col].ToString().Trim())).ToList(),
                Transactions = dtTransactions.AsEnumerable().Select(row => dtTransactions.Columns.Cast<DataColumn>()
                                       .ToDictionary(col => col.ColumnName, col => row[col].ToString().Trim())).ToList()
            };

            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            return jsSerializer.Serialize(result);
        }

        [System.Web.Services.WebMethod]
        public static string ConsoFrBank(string eid)
        {
            string[] _employeeId = eid.Split('|');
            string _msg = "";
            string _BankDropId = "";
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[TotalAmt],[ToBank],[FrBank],[ToSiteId],[FrSiteId] FROM [BankTranSave] WHERE [BankTranSNo]='" + _employeeId[0].ToString() + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _msg = "This Record Already Reconciled...!";
                    if (Query.ShowResult.DMLanguage("UPDATE [BankTranSave] SET [FrBank]='" + _employeeId[2].ToString() + "',[FrSiteId]='" + _employeeId[1].ToString() + "' WHERE [SNo]='" + dt.Rows[0]["SNo"].ToString() + "'"))
                    {
                        //Query.ShowResult.DMLanguage("UPDATE [tbl_EODBankDrop] SET [ReconcileStatus]='" + "1" + "' WHERE [BankDropID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                    }
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Reconciled...!');", true);
                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType],CASE WHEN [BDebit]>0 THEN [BDebit] ELSE [BCredit] END AS [ReConAmt] FROM [BankTrans] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [BankTranSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[BankTranSNo],[FrBank],[FrSiteId],[BStatus],[TotalAmt],[TransactionType],DirConcile) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + _employeeId[4].ToString() + "','" + _employeeId[3].ToString() + "','" + "0" + "','" + dt.Rows[0]["ReConAmt"].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','Match')"))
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
        public static string DiReconcile(string eid)
        {
            //string[] _employeeId = eid.Split('|');
            string _msg = "";
            //string _BankDropId = "";
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[TotalAmt],[ToBank],[FrBank],[ToSiteId],[FrSiteId] FROM [BankTranSave] WHERE [BankTranSNo]='" + eid + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _msg = "This Record Already Reconciled...!";

                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType],CASE WHEN [BDebit]>0 THEN [BDebit] ELSE [BCredit] END AS [ReConAmt] FROM [BankTrans] WHERE [SNo]='" + eid + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [BankTranSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[BankTranSNo],[DirConcile],[BStatus],[TotalAmt],[TransactionType]) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + eid + "','" + "Direct Reconciled" + "','" + "1" + "','" + dt.Rows[0]["ReConAmt"].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "')"))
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
        public static string DisputedTrans(string eid)
        {
            //string[] _employeeId = eid.Split('|');
            string _msg = "";
            //string _BankDropId = "";
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[TotalAmt],[ToBank],[FrBank],[ToSiteId],[FrSiteId] FROM [BankTranSave] WHERE [BankTranSNo]='" + eid + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _msg = "This Record Already Reconciled...!";

                }
                else
                {
                    dt.Clear();
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType],CASE WHEN [BDebit]>0 THEN [BDebit] ELSE [BCredit] END AS [ReConAmt] FROM [BankTrans] WHERE [SNo]='" + eid + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [BankTranSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[BankTranSNo],[DirConcile],[BStatus],[TotalAmt],[TransactionType]) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + eid + "','" + "Disputed Reconciled" + "','" + "1" + "','" + dt.Rows[0]["ReConAmt"].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "')"))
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
        public static string GetSattlement(string eid)
        {

            string[] _employeeId = eid.Split('|');

            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                con.Open();
                StringBuilder strBuilder = new StringBuilder();

                strBuilder.Append(@"
                    SELECT convert(varchar(15), TenderDetailsPark.SaleDocDate, 106) as SaleDocDate, Settlements AS FInalSettlement, tbl_Site.SiteName, TenderDetailsPark.ParkTenderID, ISNULL(ReconcileStatus, 0) as ReconcileStatus 
                    FROM TenderDetailsPark 
                    INNER JOIN tbl_site ON TenderDetailsPark.SiteCode=tbl_site.SiteCode 
                    WHERE TenderDetailsPark.SiteCode='" + _employeeId[2] + @"' AND TenderDetailsPark.SaleDocDate >= DATEADD(month, -6, GETDATE()) 
                    ORDER BY TenderDetailsPark.SaleDocDate DESC");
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
        public static string ClearDisputed(string eid)
        {
            string id = eid;
            Query.ShowResult.DMLanguage("DELETE FROM [BankTranSave] WHERE [SNo]='" +id+ "'");
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            return jsSerializer.Serialize(parentRow);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGridview();
        }

        protected void tblUpdate_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow rw in gvRecon2.Rows)
            {
                Label hfSNo = (Label)rw.FindControl("hfSNoRe");
                TextBox txtDesc = (TextBox)rw.FindControl("txtDesc");
                if (hfSNo.Text != "")
                {
                    Query.ShowResult.DMLanguage("UPDATE [BankTranSave] SET [Description]='" + txtDesc.Text + "' WHERE [sno] IN('" + hfSNo.Text + "')");
                }
            }
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Records Updated Successfully.');", true);           
            BindGridview();           
        }

        [System.Web.Services.WebMethod]
        public static string ConsoSattlement(string eid)
        {
            string[] _employeeId = eid.Split('|');
            string _msg = "";
            string _SettlementId = "";
            DataTable dt = new DataTable();
            dt = Query.ShowResult.FetchDataTable("SELECT [SNo],[SattlementNo],[TotalAmt] FROM [BankTranSave] WHERE [BankTranSNo]='" + _employeeId[0].ToString() + "'");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    _msg = "This Record Already Reconciled...!";
                    if (dt.Rows[0]["SattlementNo"].ToString().Trim() == "")
                    {
                        _SettlementId = _employeeId[2].ToString();
                    }
                    else
                    {
                        _SettlementId = dt.Rows[0]["SattlementNo"].ToString() + "," + _employeeId[2].ToString();
                    }
                    string _TotalAmt = (Convert.ToDouble(dt.Rows[0]["TotalAmt"].ToString()) + Convert.ToDouble(_employeeId[1].ToString())).ToString("0.00");
                    if (Query.ShowResult.DMLanguage("UPDATE [BankTranSave] SET [SattlementNo]='" + _SettlementId + "',[TotalAmt]='" + _TotalAmt + "' WHERE [SNo]='" + dt.Rows[0]["SNo"].ToString() + "'"))
                    {
                        Query.ShowResult.DMLanguage("UPDATE [TenderDetailsPark] SET [ReconcileStatus]='" + "1" + "' WHERE [ParkTenderID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
                    }
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Record Already Reconciled...!');", true);
                }
                else
                {
                    dt.Clear();
                    string strDate = GetDate("Tender", _employeeId[2].ToString());
                    dt = Query.ShowResult.FetchDataTable("SELECT [TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[TransactionType] FROM [BankTrans] WHERE [SNo]='" + _employeeId[0].ToString() + "'");
                    if (Query.ShowResult.DMLanguage("INSERT INTO [BankTranSave]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[BankTranSNo],[SattlementNo],[BStatus],[TotalAmt],[TransactionType],DirConcile) VALUES('" + Convert.ToDateTime(dt.Rows[0]["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["Description"].ToString() + "--" + strDate + "','" + dt.Rows[0]["VendorDesc"].ToString() + "','" + dt.Rows[0]["BDebit"].ToString() + "','" + dt.Rows[0]["BCredit"].ToString() + "','" + dt.Rows[0]["BCheque"].ToString() + "','" + dt.Rows[0]["SiteId"].ToString() + "','" + dt.Rows[0]["Bank"].ToString() + "','" + Convert.ToDateTime(dt.Rows[0]["FromDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["ToDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(dt.Rows[0]["CreateDt"].ToString()).ToString("dd-MMM-yyyy") + "','" + _employeeId[0].ToString() + "','" + _employeeId[2].ToString() + "','" + "0" + "','" + _employeeId[1].ToString() + "','" + dt.Rows[0]["TransactionType"].ToString() + "','Match')"))
                    {
                        _msg = "This Record Reconcile Successfully...!";
                        Query.ShowResult.DMLanguage("UPDATE [TenderDetailsPark] SET [ReconcileStatus]='" + "1" + "' WHERE [ParkTenderID] IN('" + _employeeId[2].ToString().Replace(",", "','") + "')");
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

        protected void gvRecon2_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Get data item
                var dataItem = e.Row.DataItem;
                string settlementNo = DataBinder.Eval(dataItem, "SattlementNo")?.ToString();
                string transactionDate = DataBinder.Eval(dataItem, "TransactionDate")?.ToString();
                string siteId = DataBinder.Eval(dataItem, "SiteId")?.ToString();

                // Find placeholder
                PlaceHolder ph = (PlaceHolder)e.Row.FindControl("phSettlementLinks");

                if (!string.IsNullOrWhiteSpace(settlementNo))
                {
                    string[] ids = settlementNo.Split(',');

                    for (int i = 0; i < ids.Length; i++)
                    {
                        string id = ids[i].Trim();
                        if (!string.IsNullOrEmpty(id))
                        {
                            HyperLink link = new HyperLink();
                            link.Text = id;
                            link.NavigateUrl = $"../EOD/TenderDetails_Park_PDI.aspx?tid={id}&dt={transactionDate}&sid={siteId}";
                            link.Target = "_blank";

                            ph.Controls.Add(link);

                            // Add comma/space between links
                            if (i < ids.Length - 1)
                                ph.Controls.Add(new LiteralControl(", "));
                        }
                    }
                }
            }
        }

        [System.Web.Services.WebMethod]
        public static string GetDate(string Type, string Id)
        {
            string Date = string.Empty;
            DataTable dt = new DataTable();
            if (Type == "BankDrop")
            {
                dt = Query.ShowResult.FetchDataTable("SELECT convert(varchar(15), SaleDocDate,106) AS SaleDocDate FROM tbl_EODBankDrop WHERE BankDropID IN('" + Id.ToString().Replace(",", "','") + "')");

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        Date += dt.Rows[i]["SaleDocDate"].ToString() + " ";
                    }

                }
            }

            if (Type == "Invoice")
            {
                dt = Query.ShowResult.FetchDataTable("SELECT convert(varchar(15), InvoiceDate,106) AS SaleDocDate FROM tbl_Invoice WHERE InvoiceID IN('" + Id.ToString().Replace(",", "','") + "')");

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        Date += dt.Rows[i]["SaleDocDate"].ToString() + " ";
                    }

                }
            }
            if (Type == "Tender")
            {
                dt = Query.ShowResult.FetchDataTable("SELECT convert(varchar(15), SaleDocDate,106) AS SaleDocDate FROM TenderDetailsPark WHERE ParkTenderID IN('" + Id.ToString().Replace(",", "','") + "')");

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        Date += dt.Rows[i]["SaleDocDate"].ToString() + " ";
                    }

                }
            }
            return Date;
        }

        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            Query.FillDDNon(ddlbank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [BankName]", "BankName", "BankId");
            ddlbank.Items.Insert(0, new ListItem("---Select---", "0"));
        }
    }
}