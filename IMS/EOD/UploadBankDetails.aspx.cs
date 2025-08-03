using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SqlClient;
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
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlSite.SelectedValue = Session["SId"].ToString();
                Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [BankName]", "BankName", "BankName");
                ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlType.Items.Clear();
                ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlType.Items.Insert(1, new ListItem("Bank Drop/Invoice", "1"));
                ddlType.Items.Insert(2, new ListItem("Credit Card", "2"));
                ddlType.SelectedIndex = 1;
                BindGridview();
            }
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
            }
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (ddlBank.SelectedItem.Value.Contains("ATB"))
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
                ScotiaBankImport();
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File Upload Successfully.');", true);
        }
        private void ATBBankImport()
        {
            if (FileUpload1.HasFile)
            {
                List<Transaction> csvData = new List<Transaction>();
                using (var reader = new StreamReader(FileUpload1.PostedFile.InputStream))
                {
                    // Skip header
                    string headerLine = reader.ReadLine();

                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (!string.IsNullOrEmpty(line))
                        {
                            string[] values = line.Split(',');
                            if (values.Length >= 9)
                            {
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
                                    ExtendedText = values[8],
                                    //BankReferenceNumber = values[9] // If available
                                };
                                csvData.Add(transaction);
                            }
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
                (TransactionDate, Description, VendorDesc, BDebit, BCredit, BCheque, SiteId, Bank, FromDt, ToDt, CreateDt, AccountRtn, AccountNo, TransactionType, CustomerRefNo, BankRefNo, PrincipalBalanceAmount) 
                VALUES
                ('{item.TransactionDate}', '{item.ExtendedText}', '{item.TransactionType}', {dbamount}, {cramount}, '', '{ddlSite.SelectedValue}', '{ddlBank.SelectedItem}', 
                '{Convert.ToDateTime(txtDate.Text):dd-MMM-yyyy}', '{Convert.ToDateTime(txtToDate.Text):dd-MMM-yyyy}', '{DateTime.Now:dd-MMM-yyyy}', 
                '{item.AccountRtn}', '{item.AccountNumber}', 'BDropInv', '{item.CustomerReferenceNumber}', '{item.BankReferenceNumber}', {PrincipalBalanceAmount})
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
                                        TransactionDate = values[0],
                                        ExtendedText = values[1],
                                        DebitAmount = values[2],
                                        CreditAmount = values[3]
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
                        if (!string.IsNullOrEmpty(item.CreditAmount))
                            cramount = Convert.ToDecimal(item.CreditAmount);
                        if (!string.IsNullOrEmpty(item.DebitAmount))
                            dbamount = Convert.ToDecimal(item.DebitAmount);
                        //if (!string.IsNullOrEmpty(item.PrincipalBalanceAmount))
                        //    PrincipalBalanceAmount = Convert.ToDecimal(item.PrincipalBalanceAmount);
                        Query.ShowResult.DMLanguage("INSERT INTO BankTrans (TransactionDate,Description,VendorDesc,BDebit,BCredit,BCheque,SiteId,Bank,FromDt,ToDt,CreateDt,AccountRtn,AccountNo,TransactionType,CustomerRefNo,BankRefNo,PrincipalBalanceAmount) VALUES('" + item.TransactionDate + "','" + item.ExtendedText + "','CIBC'," + dbamount + "," + cramount + ",'','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','0','NA','BDropInv','NA','NA'," + PrincipalBalanceAmount + ")");
                    }
                    BindGridview();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid File Format.');", true);
            }
        }
        private void RBCBankImport()
        {
            try
            {
                if (FileUpload1.HasFile)
                {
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
                                        ExtendedText = values[4],
                                        VendorDesc = values[5],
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
                        //if (!string.IsNullOrEmpty(item.DebitAmount))
                        //    dbamount = Convert.ToDecimal(item.DebitAmount);
                        //if (!string.IsNullOrEmpty(item.PrincipalBalanceAmount))
                        //    PrincipalBalanceAmount = Convert.ToDecimal(item.PrincipalBalanceAmount);
                        Query.ShowResult.DMLanguage("INSERT INTO BankTrans (TransactionDate,Description,VendorDesc,BDebit,BCredit,BCheque,SiteId,Bank,FromDt,ToDt,CreateDt,AccountRtn,AccountNo,TransactionType,CustomerRefNo,BankRefNo,PrincipalBalanceAmount) VALUES('" + item.TransactionDate + "','" + item.ExtendedText + "','" + item.VendorDesc + "'," + dbamount + "," + cramount + ",'" + item.ChequeNo + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','0','" + item.AccountNumber + "','" + item.TransactionType + "','NA','NA'," + PrincipalBalanceAmount + ")");
                    }
                    BindGridview();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid File Format.');", true);
            }
        }

        private void ScotiaBankImport()
        {
            try
            {
                if (FileUpload1.HasFile)
                {
                    List<Transaction> csvData = new List<Transaction>();

                    using (TextFieldParser parser = new TextFieldParser(FileUpload1.PostedFile.InputStream))
                    {
                        parser.TextFieldType = FieldType.Delimited;
                        parser.SetDelimiters(",");
                        parser.HasFieldsEnclosedInQuotes = true;

                        string[] headers = parser.ReadFields(); // Read and skip header

                        while (!parser.EndOfData)
                        {
                            string[] values = parser.ReadFields();
                            if (values.Length >= 6)
                            {
                                var transaction = new Transaction
                                {
                                    TransactionDate = values[0],
                                    ExtendedText = values[1],
                                    VendorDesc = values[2],
                                    TransactionType = values[3],
                                    Amount = values[4],
                                    PrincipalBalanceAmount = values[5]
                                };
                                csvData.Add(transaction);
                            }
                        }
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
                        (TransactionDate, Description, VendorDesc, BDebit, BCredit, BCheque, SiteId, Bank, FromDt, ToDt, CreateDt, AccountRtn, AccountNo, TransactionType, CustomerRefNo, BankRefNo, PrincipalBalanceAmount) 
                        VALUES (
                        '{item.TransactionDate}', 
                        '{item.ExtendedText?.Replace("'", "''")}', 
                        '{item.VendorDesc?.Replace("'", "''")}', 
                        {dbamount}, 
                        {cramount}, 
                        '{item.ChequeNo}', 
                        '{ddlSite.SelectedValue}', 
                        '{ddlBank.SelectedItem}', 
                        '{Convert.ToDateTime(txtDate.Text):dd-MMM-yyyy}', 
                        '{Convert.ToDateTime(txtToDate.Text):dd-MMM-yyyy}', 
                        '{DateTime.Now:dd-MMM-yyyy}', 
                        '0', 
                        '{item.AccountNumber}', 
                        '{item.TransactionType}', 
                        'NA', 
                        'NA', 
                        {PrincipalBalanceAmount})";

                        Query.ShowResult.DMLanguage(sql);
                    }

                    BindGridview();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invalid File Format.');", true);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = "";
                if (ddlBank.SelectedIndex > 0)// && ddlType.SelectedIndex>0)
                {
                    //if (ddlType.SelectedIndex == 1)
                    //{
                    if (Query.ShowResult.DMLanguage("DELETE FROM [BankTrans] WHERE [SiteId]='" + ddlSite.SelectedValue + "' AND Bank='" + ddlBank.SelectedItem + "' AND TransactionType='" + "BDropInv" + "' And TransactionDate Between '" + txtDate.Text + "' and '" + txtToDate.Text + "'"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Records Deleted Successfully.');", true);
                        BindGridview();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Records Could Not Be Deleted...!');", true);
                    }
                    //}
                    //else if (ddlType.SelectedIndex == 2)
                    //{
                    //    Query.ShowResult.DMLanguage("DELETE FROM [BankTrans] WHERE [SiteId]='" + ddlSite.SelectedValue + "' AND Bank='" + ddlBank.SelectedItem + "' AND TransactionType='" + "CreditCard" + "'");
                    //}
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
                            Query.ShowResult.DMLanguage("INSERT INTO [BankTrans]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')");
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
                                Query.ShowResult.DMLanguage("INSERT INTO [BankTrans]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt]) VALUES('" + Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')");
                            }
                        }
                        else
                        {
                            Query.ShowResult.DMLanguage("INSERT INTO [BankTrans]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt]) VALUES('" + Convert.ToDateTime(rw["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString().Replace("-", "") + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')");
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
        public void ReadCSVFileofCrCard(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[16] { new DataColumn("TransactionDate", typeof(string)),
                    new DataColumn("AccountRtn", typeof(string)),
                    new DataColumn("AccountNo", typeof(string)),
                    new DataColumn("TransactionType", typeof(string)),
                    new DataColumn("CustomerRefNo", typeof(string)),
                    new DataColumn("BDebit", typeof(double)),
                    new DataColumn("BCredit", typeof(double)),
                    new DataColumn("Description", typeof(string)),
                    new DataColumn("BankRefNo", typeof(string)),
                    new DataColumn("BCheque", typeof(string)),
        new DataColumn("VendorDesc",typeof(string)),
        new DataColumn("SiteId",typeof(string)),
        new DataColumn("Bank",typeof(string)),
        new DataColumn("FromDt",typeof(string)),
        new DataColumn("ToDt",typeof(string)),
        new DataColumn("CreateDt",typeof(string)) });
                string csvData = File.ReadAllText(fileName);

                //Execute a loop over the rows.
                int cr_card = 0;
                foreach (string row in csvData.Split('\n'))
                {
                    if (!string.IsNullOrEmpty(row))
                    {
                        dt.Rows.Add();
                        int i = 0;
                        if (cr_card != 0)
                        {
                            //Execute a loop over the columns.
                            foreach (string cell in row.Split(','))
                            {
                                try
                                {
                                    if (i == 5 || i == 6)//Convert.ToDouble(cell) > 0 &&
                                    {
                                        if (cell.Trim() == "")
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                        else
                                            dt.Rows[dt.Rows.Count - 1][i] = cell;
                                        i++;
                                        //dt.Rows[dt.Rows.Count - 1][i] = cell;
                                        //i++;
                                    }
                                    else
                                    {
                                        dt.Rows[dt.Rows.Count - 1][i] = cell;
                                        i++;
                                        //if (i != 4)
                                        //{
                                        //    dt.Rows[dt.Rows.Count - 1][i] = 0;
                                        //    i++;
                                        //}
                                    }
                                }
                                catch (Exception ex)
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    i++;
                                }
                            }
                        }
                        cr_card = 1;
                    }
                }
                string[] strDate, strDate2;
                //string dtConvert;
                cr_card = 0;
                foreach (DataRow rw in dt.Rows)
                {
                    if (cr_card != 0)
                    {
                        strDate = rw["TransactionDate"].ToString().Split('/');
                        if (strDate.Length == 3)
                        {
                            if (strDate[2].Length == 2)
                                strDate[2] = "20" + strDate[2].ToString();
                            if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")))
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + rw["AccountRtn"].ToString() + "','" + rw["AccountNo"].ToString() + "','" + "Credit Card" + "','" + rw["CustomerRefNo"].ToString() + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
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
                                    Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + rw["AccountRtn"].ToString() + "','" + rw["AccountNo"].ToString() + "','" + "Credit Card" + "','" + rw["CustomerRefNo"].ToString() + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                                }
                            }
                            else
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(rw["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString().Replace("-", "") + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + rw["AccountRtn"].ToString() + "','" + rw["AccountNo"].ToString() + "','" + "Credit Card" + "','" + rw["CustomerRefNo"].ToString() + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                            }
                        }
                    }
                    cr_card = 1;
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