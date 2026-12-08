using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.VisualBasic.FileIO;


namespace IMS.EOD
{
    public partial class UploadBankDetails : System.Web.UI.Page
    {
        private SqlDatabase db;
        DataTable CSVTable = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["SId"] != null)
                {
                    if (Session["mRoleID"].ToString() == "10")
                    {
                        ddlSite.Enabled = true;
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                        Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [BankName]", "BankName", "BankId");

                    }
                    else
                    {
                        ddlSite.Enabled = false;
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                        Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [BankName]", "BankName", "BankId");
                    }

                   // Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                    ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlSite.SelectedValue = Session["SId"].ToString();
                    //Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [BankName]", "BankName", "BankId");
                    ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlType.Items.Clear();
                    ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlType.Items.Insert(1, new ListItem("Bank Drop/Invoice", "1"));
                    ddlType.Items.Insert(2, new ListItem("Credit Card", "2"));
                    ddlType.SelectedIndex = 1;
                    BindGridview();
                }
                else
                {
                    Response.Redirect("../default.aspx");
                }
            }
        }
        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [BankName]", "BankName", "BankId");
            ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
        }
        private void BindGridview()
        {
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                SqlCommand cmd;
                if (ddlType.SelectedIndex == 1)
                {
                    cmd = new SqlCommand("sp_GetBankTrans", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TYPE_NAME", SqlDbType.VarChar).Value = "BDropInv";
                    cmd.Parameters.AddWithValue("@BankName", SqlDbType.VarChar).Value = ddlBank.SelectedValue;
                    cmd.Parameters.AddWithValue("@FromDate", SqlDbType.VarChar).Value = txtDate.Text;
                    cmd.Parameters.AddWithValue("@ToDate", SqlDbType.VarChar).Value = txtToDate.Text;
                    cmd.Parameters.AddWithValue("@SiteId", SqlDbType.VarChar).Value = ddlSite.SelectedValue;
                }
                else if (ddlType.SelectedIndex == 2)
                {
                    cmd = new SqlCommand("sp_GetCreditCard", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TYPE_NAME", SqlDbType.VarChar).Value = "Credit Card";
                    cmd.Parameters.AddWithValue("@BankName", SqlDbType.VarChar).Value = ddlBank.SelectedValue;
                    cmd.Parameters.AddWithValue("@FromDate", SqlDbType.VarChar).Value = txtDate.Text;
                    cmd.Parameters.AddWithValue("@ToDate", SqlDbType.VarChar).Value = txtToDate.Text;
                    cmd.Parameters.AddWithValue("@SiteId", SqlDbType.VarChar).Value = ddlSite.SelectedValue;
                }
                else
                {
                    cmd = new SqlCommand("sp_GetBankTrans", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TYPE_NAME", SqlDbType.VarChar).Value = "B";
                    cmd.Parameters.AddWithValue("@BankName", SqlDbType.VarChar).Value = ddlBank.SelectedValue;
                    cmd.Parameters.AddWithValue("@FromDate", SqlDbType.VarChar).Value = txtDate.Text;
                    cmd.Parameters.AddWithValue("@ToDate", SqlDbType.VarChar).Value = txtToDate.Text;
                    cmd.Parameters.AddWithValue("@SiteId", SqlDbType.VarChar).Value = ddlSite.SelectedValue;
                }
                con.Open();
                GridView1.DataSource = cmd.ExecuteReader();
                GridView1.DataBind();
                con.Close();
            }
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (ddlBank.SelectedIndex > 0)
            {
                if (ddlBank.SelectedItem.Text.Contains("ATB"))
                {
                    ATBBankImport();
                }
                else if (ddlBank.SelectedItem.Text.Contains("CIBC"))
                {
                    CibcBankImport();
                }
                else if (ddlBank.SelectedItem.Text.Contains("RBC"))
                {
                    RBCBankImport();
                }
                else if (ddlBank.SelectedItem.Text.Contains("Scotia"))
                {
                    if (!ScotiaBankImport())
                        return;
                }
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File Upload Successfully.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select bank before upload file.');", true);
            }
        }
        private void ATBBankImport()
        {
            if (FileUpload1.HasFile)
            {
                List<Transaction> csvData = new List<Transaction>();
                int filetype = Convert.ToInt32(rbstatus.SelectedValue);
                using (var reader = new StreamReader(FileUpload1.PostedFile.InputStream))
                {
                    // Skip the header line
                    string headerLine = reader.ReadLine();

                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (!string.IsNullOrEmpty(line))
                        {
                            string[] values = line.Split(',');

                            // Optional: skip invalid rows
                            if (values.Length < 9)
                                continue;

                            var transaction = new Transaction
                            {
                                TransactionDate = values[0],
                                AccountRtn = values[1],
                                AccountNumber = values[2],
                                TransactionType = values[3],
                                CustomerReferenceNumber = values[4],
                                DebitAmount = values[5],
                                CreditAmount = values[6],
                                PrincipalBalanceAmount = values[7],
                                ExtendedText = values[8].Replace("'", ""),
                                // BankReferenceNumber = values[9]
                            };

                            csvData.Add(transaction);
                        }
                    }
                }


                foreach (var item in csvData)
                {
                    decimal cramount = 0M, dbamount = 0M, PrincipalBalanceAmount = 0M;
                    if (!string.IsNullOrEmpty(item.CreditAmount))
                        cramount = Convert.ToDecimal(item.CreditAmount);
                    if (!string.IsNullOrEmpty(item.DebitAmount))
                        dbamount = Convert.ToDecimal(item.DebitAmount);
                    if (!string.IsNullOrEmpty(item.PrincipalBalanceAmount))
                        PrincipalBalanceAmount = Convert.ToDecimal(item.PrincipalBalanceAmount);
                    
                    Query.ShowResult.DMLanguage($@"
                INSERT INTO BankTrans 
                (TransactionDate, Description, VendorDesc, BDebit, BCredit, BCheque, SiteId, Bank, FromDt, ToDt, CreateDt, AccountRtn, AccountNo, TransactionType, CustomerRefNo, BankRefNo, PrincipalBalanceAmount,FileType) 
                VALUES
                ('{item.TransactionDate}', '{item.ExtendedText}', '{item.TransactionType}', {dbamount}, {cramount}, '', '{ddlSite.SelectedValue}', '{ddlBank.SelectedValue}', 
                '{Convert.ToDateTime(txtDate.Text):dd-MMM-yyyy}', '{Convert.ToDateTime(txtToDate.Text):dd-MMM-yyyy}', '{DateTime.Now:dd-MMM-yyyy}', 
                '{item.AccountRtn}', '{item.AccountNumber}', 'BDropInv', '{item.CustomerReferenceNumber}', '{item.BankReferenceNumber}', {PrincipalBalanceAmount},{filetype})
            ");
                }

                BindGridview();
            }
        }

        private void CibcBankImport()
        {
            try
            {
                if (FileUpload1.HasFile)
                {
                    int filetype = Convert.ToInt32(rbstatus.SelectedValue);
                    List<Transaction> csvData = new List<Transaction>();
                    using (TextFieldParser parser = new TextFieldParser(FileUpload1.PostedFile.InputStream))
                    {
                        parser.TextFieldType = FieldType.Delimited;
                        parser.SetDelimiters(",");
                        parser.HasFieldsEnclosedInQuotes = true;
                        parser.TrimWhiteSpace = true;

                        while (!parser.EndOfData)
                        {
                            string[] values = parser.ReadFields();
                            if (values == null || values.Length < 4)
                                continue;

                            string rawDate = (values[0] ?? "").Trim().Trim('"');
                            if (rawDate.Equals("Date", StringComparison.OrdinalIgnoreCase))
                                continue;
                            if (string.IsNullOrWhiteSpace(rawDate) || !rawDate.Any(char.IsDigit))
                                continue;

                            // Quoted descriptions such as "CORE-MARK INTERNATIONAL," contain a comma.
                            // Keep the last two fields as debit and credit, and join anything between as the description.
                            string debit = values[values.Length - 2];
                            string credit = values[values.Length - 1];
                            string description = values.Length == 4
                                ? values[1]
                                : string.Join(",", values, 1, values.Length - 3);

                            csvData.Add(new Transaction
                            {
                                TransactionDate = rawDate,
                                ExtendedText = (description ?? "").Trim().Trim('"').Replace("'", "").Replace(",", ""),
                                DebitAmount = (debit ?? "").Trim().Trim('"'),
                                CreditAmount = (credit ?? "").Trim().Trim('"')
                            });
                        }
                    }

                    foreach (var item in csvData)
                    {
                        decimal.TryParse(item.CreditAmount, out decimal cramount);
                        decimal.TryParse(item.DebitAmount, out decimal dbamount);
                        decimal PrincipalBalanceAmount = 0M;
                        
                        string query = "INSERT INTO BankTrans (TransactionDate, Description, VendorDesc, BDebit, BCredit, BCheque, SiteId, Bank, FromDt, ToDt, CreateDt, AccountRtn, AccountNo, TransactionType, CustomerRefNo, BankRefNo, PrincipalBalanceAmount,FileType) " +
                                       "VALUES (@TransactionDate, @Description, 'CIBC', @BDebit, @BCredit, '', @SiteId, @Bank, @FromDt, @ToDt, @CreateDt, '0', 'NA', 'BDropInv', 'NA', 'NA', @PrincipalBalanceAmount,@FileType)";

                        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString))
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@TransactionDate", Convert.ToDateTime(item.TransactionDate));
                            cmd.Parameters.AddWithValue("@Description", item.ExtendedText ?? "");
                            cmd.Parameters.AddWithValue("@BDebit", dbamount);
                            cmd.Parameters.AddWithValue("@BCredit", cramount);
                            cmd.Parameters.AddWithValue("@SiteId", ddlSite.SelectedValue);
                            cmd.Parameters.AddWithValue("@Bank", ddlBank.SelectedValue);
                            cmd.Parameters.AddWithValue("@FromDt", Convert.ToDateTime(txtDate.Text));
                            cmd.Parameters.AddWithValue("@ToDt", Convert.ToDateTime(txtToDate.Text));
                            cmd.Parameters.AddWithValue("@CreateDt", DateTime.Now);
                            cmd.Parameters.AddWithValue("@PrincipalBalanceAmount", PrincipalBalanceAmount);
                            cmd.Parameters.AddWithValue("@FileType", filetype);
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            conn.Close();
                        }
                    }

                    BindGridview();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Import failed: " + ex.Message.Replace("'", "") + "');", true);
            }
        }

        private void RBCBankImport()
        {
            try
            {
                if (FileUpload1.HasFile)
                {
                    int filetype = Convert.ToInt32(rbstatus.SelectedValue);
                    List<Transaction> csvData = new List<Transaction>();
                    using (var reader = new StreamReader(FileUpload1.PostedFile.InputStream))
                    {
                        string headerLine = reader.ReadLine();
                        if (headerLine != null)
                        {
                            string[] headers = headerLine.Split(',');

                            while (!reader.EndOfStream)
                            {
                                string line = reader.ReadLine();
                                if (!string.IsNullOrEmpty(line))
                                {
                                    string[] values = line.Split(',');
                                    var transaction = new Transaction
                                    {
                                        TransactionType = values[0],
                                        AccountNumber = values[1],
                                        TransactionDate = values[2],
                                        ChequeNo = values[3],
                                        ExtendedText = values[4].Replace("'", ""),
                                        VendorDesc = values[5].Replace("'", ""),
                                        Amount = values[6],
                                        //CreditAmount = values[3]
                                        //AccountRtn = values[1],
                                        //AccountNumber = values[2],
                                        //TransactionType = values[3],
                                        //CustomerReferenceNumber = values[4],                                    
                                        //PrincipalBalanceAmount = values[7],                                    
                                        //BankReferenceNumber = values[9]
                                    };
                                    csvData.Add(transaction);
                                }
                            }
                        }
                    }
                    foreach (var item in csvData)
                    {
                        decimal cramount = 0M, dbamount = 0M, PrincipalBalanceAmount = 0M;
                       
                        if (!string.IsNullOrEmpty(item.Amount))
                        {
                            if (Convert.ToDecimal(item.Amount) > 0)
                            {
                                cramount = Convert.ToDecimal(item.Amount);
                            }
                            else
                            {
                                dbamount = Convert.ToDecimal(item.Amount);
                            }
                        }
                        Query.ShowResult.DMLanguage("INSERT INTO BankTrans (TransactionDate,Description,VendorDesc,BDebit,BCredit,BCheque,SiteId,Bank,FromDt,ToDt,CreateDt,AccountRtn,AccountNo,TransactionType,CustomerRefNo,BankRefNo,PrincipalBalanceAmount,filetype) VALUES('" + item.TransactionDate + "','" + item.ExtendedText + "','" + item.VendorDesc + "'," + dbamount + "," + cramount + ",'" + item.ChequeNo + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedValue + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','0','" + item.AccountNumber + "','" + item.TransactionType + "','NA','NA'," + PrincipalBalanceAmount + ","+filetype+")");
                    }
                    BindGridview();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid File Format.');", true);
            }
        }

        // Month names only. Numeric Scotia dates are parsed below so 08-12-2026
        // cannot be read as day/month.
        private static readonly string[] ScotiaNamedDateFormats = new[]
        {
            "dd-MMM-yyyy", "d-MMM-yyyy",
            "dd MMM yyyy", "d MMM yyyy",
            "MMM d, yyyy", "MMM dd, yyyy"
        };

        private static bool TryParseScotiaDate(string raw, out DateTime date)
        {
            date = default(DateTime);
            if (string.IsNullOrWhiteSpace(raw))
                return false;

            string text = raw.Trim().Trim('"').Trim('\'').Replace("\u00A0", " ").Replace("\uFEFF", "").Trim();
            int space = text.IndexOf(' ');
            if (space > 0)
                text = text.Substring(0, space).Trim();

            string[] parts = text.Split(new[] { '/', '-' }, StringSplitOptions.None);
            if (parts.Length == 3
                && int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int a)
                && int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int b)
                && int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out int c))
            {
                int year;
                int month;
                int day;
                if (parts[0].Length == 4)
                {
                    year = a;
                    month = b;
                    day = c;
                }
                else
                {
                    // Scotia CSV is month/day/year: 8/31/26 and 08-12-2026.
                    // If the first number cannot be a month, the row is day/month/year.
                    month = a;
                    day = b;
                    year = c;
                    if (month > 12 && day >= 1 && day <= 12)
                    {
                        int swap = month;
                        month = day;
                        day = swap;
                    }
                    if (year < 100)
                        year += 2000;
                }

                if (year >= 1900 && year <= 2100 && month >= 1 && month <= 12 && day >= 1 && day <= DateTime.DaysInMonth(year, month))
                {
                    date = new DateTime(year, month, day);
                    return true;
                }
                return false;
            }

            return DateTime.TryParseExact(text, ScotiaNamedDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out date);
        }

        private bool ScotiaBankImport()
        {
            try
            {
                if (!FileUpload1.HasFile)
                    return true;

                List<Transaction> csvData = new List<Transaction>();
                int filetype = Convert.ToInt32(rbstatus.SelectedValue);
                using (TextFieldParser parser = new TextFieldParser(FileUpload1.PostedFile.InputStream))
                {
                    parser.TextFieldType = FieldType.Delimited;
                    parser.SetDelimiters(",");
                    parser.HasFieldsEnclosedInQuotes = true;

                    while (!parser.EndOfData)
                    {
                        string[] values = parser.ReadFields();
                        if (values == null || values.Length < 6)
                            continue;

                        string rawDate = (values[0] ?? "").Trim().Trim('"');
                        if (rawDate.Equals("Date", StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (string.IsNullOrWhiteSpace(rawDate) || !rawDate.Any(char.IsDigit))
                            continue;

                        DateTime txnDate;
                        if (!TryParseScotiaDate(rawDate, out txnDate))
                        {
                            string shown = rawDate.Replace("'", "").Replace("\"", "").Replace("\r", " ").Replace("\n", " ");
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Unrecognized date " + shown + " in the Scotia file. Expected M/d/yy, such as 8/31/26.');", true);
                            return false;
                        }

                        csvData.Add(new Transaction
                        {
                            TransactionDate = txnDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
                            ExtendedText = values[1].Replace("'", ""),
                            VendorDesc = values[2],
                            TransactionType = values[3],
                            Amount = values[4],
                            PrincipalBalanceAmount = values[5]
                        });
                    }
                }

                if (csvData.Count == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No transactions found in the Scotia file.');", true);
                    return false;
                }

                foreach (var item in csvData)
                {
                    decimal cramount = 0M, dbamount = 0M, PrincipalBalanceAmount = 0M;

                    if (!string.IsNullOrWhiteSpace(item.Amount) && decimal.TryParse(item.Amount, out decimal amt))
                    {
                        if (amt > 0)
                            cramount = amt;
                        else
                            dbamount = amt;
                    }

                    if (!string.IsNullOrWhiteSpace(item.PrincipalBalanceAmount))
                        decimal.TryParse(item.PrincipalBalanceAmount, out PrincipalBalanceAmount);

                    string sql = $@"
                        INSERT INTO BankTrans 
                        (TransactionDate, Description, VendorDesc, BDebit, BCredit, BCheque, SiteId, Bank, FromDt, ToDt, CreateDt, AccountRtn, AccountNo, TransactionType, CustomerRefNo, BankRefNo, PrincipalBalanceAmount,FileType) 
                        VALUES (
                        CONVERT(datetime, '{item.TransactionDate}', 112), 
                        '{item.ExtendedText?.Replace("'", "''")}', 
                        '{item.VendorDesc?.Replace("'", "''")}', 
                        {Math.Abs(dbamount)}, 
                        {Math.Abs(cramount)}, 
                        '{item.ChequeNo}', 
                        '{ddlSite.SelectedValue}', 
                        '{ddlBank.SelectedValue}', 
                        '{Convert.ToDateTime(txtDate.Text):dd-MMM-yyyy}', 
                        '{Convert.ToDateTime(txtToDate.Text):dd-MMM-yyyy}', 
                        '{DateTime.Now:dd-MMM-yyyy}', 
                        '0', 
                        '{item.AccountNumber}', 
                        '{item.TransactionType}', 
                        'NA', 
                        'NA', 
                        {PrincipalBalanceAmount},{filetype})";

                    Query.ShowResult.DMLanguage(sql);
                }

                BindGridview();
                return true;
            }
            catch (Exception ex)
            {
                string detail = (ex.Message ?? "").Replace("'", "").Replace("\"", "").Replace("\r", " ").Replace("\n", " ");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid File Format. " + detail + "');", true);
                return false;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = "";
                if (ddlBank.SelectedIndex > 0)// && ddlType.SelectedIndex>0)
                {
                    if (Query.ShowResult.DMLanguage("DELETE FROM [BankTrans] WHERE [SiteId]='" + ddlSite.SelectedValue + "' AND Bank='" + ddlBank.SelectedValue + "' And TransactionDate Between '" + txtDate.Text + "' and '" + txtToDate.Text + "' AND SNO NOT IN(SELECT BankTranSNo FROM BankTransave)"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Records Deleted Successfully.');", true);
                        BindGridview();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Records Could Not Be Deleted...!');", true);
                    }

                }
                else
                {
                    lblMessage.Text = "Please Select Type And Bank...!";
                }
            }
            catch (Exception ex)
            {
                BindGridview();
            }
        }
        public void ReadCSVFile(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[11] { new DataColumn("TransactionDate", typeof(string)),
                    new DataColumn("BDebit", typeof(string)),
                    new DataColumn("BCredit", typeof(string)),
                    new DataColumn("BCheque", typeof(string)),
        new DataColumn("Description", typeof(string)),
        new DataColumn("VendorDesc",typeof(string)),
        new DataColumn("SiteId",typeof(string)),
        new DataColumn("Bank",typeof(string)),
        new DataColumn("FromDt",typeof(string)),
        new DataColumn("ToDt",typeof(string)),
        new DataColumn("CreateDt",typeof(string)) });
                string csvData = File.ReadAllText(fileName);

                //Execute a loop over the rows.
                foreach (string row in csvData.Split('\n'))
                {
                    if (!string.IsNullOrEmpty(row))
                    {
                        dt.Rows.Add();
                        int i = 1;

                        //Execute a loop over the columns.
                        foreach (string cell in row.Split(','))
                        {
                            try
                            {

                                if (i == 1)
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = 0;
                                    i++;
                                    dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    i++;
                                }
                                else
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    i++;
                                    if (i != 4)
                                    {
                                        dt.Rows[dt.Rows.Count - 1][i] = 0;
                                        i++;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                dt.Rows[dt.Rows.Count - 1][i] = cell;
                                i++;
                            }
                        }
                    }
                }
                string[] strDate, strDate2;
                //string dtConvert;
                foreach (DataRow rw in dt.Rows)
                {
                    strDate = rw["TransactionDate"].ToString().Split('/');
                    if (strDate.Length == 3)
                    {
                        if (strDate[2].Length == 2)
                            strDate[2] = "20" + strDate[2].ToString();
                        if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")))
                        {
                            Query.ShowResult.DMLanguage("INSERT INTO [BankTrans]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedValue + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')");
                        }
                    }
                    else
                    {
                        strDate2 = rw["TransactionDate"].ToString().Split('-');
                        if (strDate2.Length == 3)
                        {
                            if (strDate2[2].Length == 2)
                                strDate2[2] = "20" + strDate2[2].ToString();
                            if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")))
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [BankTrans]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt]) VALUES('" + Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedValue + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')");
                            }
                        }
                        else
                        {
                            Query.ShowResult.DMLanguage("INSERT INTO [BankTrans]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt]) VALUES('" + Convert.ToDateTime(rw["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString().Replace("-", "") + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedValue + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')");
                        }
                    }
                }
                //Bind the DataTable.
                BindGridview();
                //GridView1.DataSource = dt;
                //GridView1.DataBind();


            }
            catch (Exception ex) { }
        }
        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridview();
        }

        protected void btnUploadCsv_Click(object sender, EventArgs e)
        {

        }

        protected void ddlBank_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridview();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGridview();
        }
    }
}

public class Transaction
{
    public string TransactionDate { get; set; }
    public string AccountRtn { get; set; }
    public string AccountNumber { get; set; }
    public string TransactionType { get; set; }
    public string CustomerReferenceNumber { get; set; }
    public string DebitAmount { get; set; }
    public string CreditAmount { get; set; }
    public string PrincipalBalanceAmount { get; set; }
    public string ExtendedText { get; set; }
    public string BankReferenceNumber { get; set; }
    public string ChequeNo { get; set; }
    public string VendorDesc { get; set; }
    public string Amount { get; set; }
}
