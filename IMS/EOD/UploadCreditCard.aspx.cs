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
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class UploadCreditCard : System.Web.UI.Page
    {
        private SqlDatabase db;
        DataTable CSVTable = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_CreditCardBank]  ORDER BY [BankName]", "BankName", "BankId");
                ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
                if (Session["SId"] != null)
                {
                    Query.FillDDNon(ddlType, "SELECT CrCardNo AS CrCardNm,Particular FROM [CreditCardMaster]  WHERE [CardStatus]=1 ORDER BY [CrCardNm]", "Particular", "CrCardNm");
                    ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                else
                {
                    Query.FillDDNon(ddlType, "SELECT CrCardNm AS CrCardNm,Particular FROM [CreditCardMaster] ORDER BY [CrCardNm]", "Particular", "CrCardNm");
                    ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                BindGridview();
            }
        }
        private void BindGridview()
        {
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                SqlCommand cmd;
                cmd = new SqlCommand("sp_GetCreditCard", con);
                cmd.CommandType = CommandType.StoredProcedure;
                string[] typeCard = ddlType.SelectedValue.Split('_');
                typeCard[0] = typeCard[0].ToString().Replace("CIB", "CIBC").Replace("WAL", "Wallmart");
                cmd.Parameters.AddWithValue("@TYPE_NAME", SqlDbType.VarChar).Value = typeCard[0].ToString().Trim();
                cmd.Parameters.AddWithValue("@FromDate", SqlDbType.VarChar).Value = txtDate.Text.Trim();
                cmd.Parameters.AddWithValue("@ToDate", SqlDbType.VarChar).Value = txtToDate.Text.Trim();
                cmd.Parameters.AddWithValue("@SiteId", SqlDbType.VarChar).Value = "0";
                cmd.Parameters.AddWithValue("@CreditCardNo", SqlDbType.VarChar).Value = ddlType.SelectedValue;
                con.Open();
                GridView1.DataSource = cmd.ExecuteReader();
                GridView1.DataBind();
                con.Close();
            }
        }
        private void BindLastUplodedGridview()
        {
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                SqlCommand cmd;
                cmd = new SqlCommand("sp_GetLastuplodedCreditCardData", con);
                cmd.CommandType = CommandType.StoredProcedure;
                string[] typeCard = ddlType.SelectedValue.Split('_');
                typeCard[0] = typeCard[0].ToString().Replace("CIB", "CIBC").Replace("WAL", "Wallmart");
                cmd.Parameters.AddWithValue("@TYPE_NAME", SqlDbType.VarChar).Value = typeCard[0].ToString().Trim();
                cmd.Parameters.AddWithValue("@FromDate", SqlDbType.VarChar).Value = txtDate.Text.Trim();
                cmd.Parameters.AddWithValue("@ToDate", SqlDbType.VarChar).Value = txtToDate.Text.Trim();
                cmd.Parameters.AddWithValue("@SiteId", SqlDbType.VarChar).Value = "0";
                cmd.Parameters.AddWithValue("@CreditCardNo", SqlDbType.VarChar).Value = ddlType.SelectedValue;
                con.Open();
                gvLastUploded.DataSource = cmd.ExecuteReader();
                gvLastUploded.DataBind();
                con.Close();
            }
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = "";
                if (ddlBank.SelectedIndex > 0 && txtDate.Text.Trim() != "" && txtToDate.Text.Trim() != "" && ddlType.SelectedIndex > 0 && txtCreditBalance.Text != "")
                {
                    if (FileUpload1.PostedFile != null)
                    {
                        int flag = 0;
                        string FileName = Path.GetFileName(FileUpload1.PostedFile.FileName);
                        string RandomName = DateTime.Now.ToFileTime().ToString();
                        string Extension = Path.GetExtension(FileUpload1.PostedFile.FileName);
                        string FolderPath = "~/FileUpload/BankDetail/";

                        string FilePath = string.Concat(Server.MapPath(FolderPath + RandomName + FileName));
                        string[] filenames = Directory.GetFiles(Server.MapPath("~/FileUpload/BankDetail/"));

                        DataTable uploadfile = Query.ShowResult.FetchDataTable("SELECT isnull(uploadid,0)uploadid FROM CreditCardMaster WHERE [CrCardNo]='" + ddlType.SelectedValue + "'");
                        int fileformat = 0;
                        if (uploadfile.Rows.Count > 0)
                        {
                            fileformat = Convert.ToInt32(uploadfile.Rows[0]["uploadid"]);
                        }
                        if (filenames.Length > 0)
                        {
                            foreach (string filename in filenames)
                            {
                                if (FilePath == filename)
                                {

                                    flag = 1;
                                    break;
                                }
                            }

                            if (flag == 0)
                            {
                                FileUpload1.PostedFile.SaveAs(FilePath);
                                string typeCard = ddlType.SelectedItem.Text.ToLower();
                                if(fileformat==1) //(typeCard.Contains("atb"))//ATB
                                {
                                    CreditCardImport();

                                }
                                else if (fileformat == 2)// (typeCard.Contains("scotia"))//scotia
                                {
                                    CreditCardScotiaImport();
                                }
                                else if (fileformat == 3)//(typeCard.Contains("cibc"))//CIBC
                                {
                                    CreditCardImportCIBC();
                                }
                                else if (fileformat == 4) //(typeCard.Contains("pc") || typeCard.Contains("president choice"))//PC
                                {
                                    CreditCardImportpresident();
                                }
                                else if (fileformat == 5) //(typeCard.Contains("rbc") || typeCard.Contains("rbc dap"))//RBCC
                                {
                                    CreditCardImportRBC();
                                }
                                else if (fileformat == 6) //(typeCard.Contains("wallmart"))//Wallmart
                                {
                                    WallmartCreditCardImport();
                                }
                                else if (fileformat == 7) //(typeCard.Contains("amex"))//AMEX
                                {
                                    CreditCardImportAMEX();
                                }
                                else if (fileformat == 8) //(typeCard.ToLower().Contains("hinton"))//Hinton
                                {
                                    CreditCardImportHinton();
                                }
                                else if (typeCard.Trim() == "servus")//Servus
                                {
                                    //ReadCSVFileofCrCard8(FilePath);
                                }

                            }

                        }
                        else
                        {
                            FileUpload1.PostedFile.SaveAs(FilePath);
                            //ReadCSVFileofCrCard(FilePath);
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Select a File Then Try To Import...!";
                    }
                }
                else
                {
                    lblMessage.Text = "Please Select Bank And Date Range...!";
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        protected void btnUploadStatement_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = "";
                if (ddlBank.SelectedIndex > 0 &&
                    !string.IsNullOrWhiteSpace(txtDate.Text) &&
                    !string.IsNullOrWhiteSpace(txtToDate.Text) &&
                    ddlType.SelectedIndex > 0)
                {
                    if (fileUploadStatement.PostedFile != null && fileUploadStatement.HasFile)
                    {
                        string randomName = DateTime.Now.ToFileTime().ToString();
                        string fileName = Path.GetFileName(fileUploadStatement.PostedFile.FileName);
                        string extension = Path.GetExtension(fileName);

                        // Virtual folder path
                        string folderPath = "/FileUpload/CreditCardStatement/";

                        // Physical path where file will be saved
                        string physicalPath = Server.MapPath(folderPath + randomName + extension);

                        // Save file
                        fileUploadStatement.PostedFile.SaveAs(physicalPath);

                        // Store only relative (virtual) path in database
                        string virtualPath = folderPath + randomName + extension;

                        // Call stored procedure
                        DbCommand cmd = db.GetStoredProcCommand("sp_InsertCreditCardStatement");

                        db.AddInParameter(cmd, "@SiteCode", DbType.String, "0");
                        db.AddInParameter(cmd, "@CrCardNo", DbType.String, ddlType.SelectedValue);
                        db.AddInParameter(cmd, "@BankId", DbType.String, ddlBank.SelectedValue);
                        db.AddInParameter(cmd, "@StatementFrom", DbType.DateTime, DateTime.Parse(txtDate.Text));
                        db.AddInParameter(cmd, "@StatementTo", DbType.DateTime, DateTime.Parse(txtToDate.Text));
                        db.AddInParameter(cmd, "@FileUrl", DbType.String, virtualPath);
                        db.AddInParameter(cmd, "@FileName", DbType.String, fileName);
                        db.ExecuteScalar(cmd);

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                            "alert('File Uploaded Successfully.');", true);
                    }
                    else
                    {
                        lblMessage.Text = "Please select a file before uploading!";
                    }
                }
                else
                {
                    lblMessage.Text = "Please select bank, site, and date range!";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGridview();
            BindLastUplodedGridview();
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = "";
                if (ddlBank.SelectedIndex > 0 && ddlType.SelectedIndex > 0)
                {
                    if (Query.ShowResult.DMLanguage("DELETE FROM [CreditCard] WHERE [SiteId]='0' AND [TransactionType]='" + ddlType.SelectedValue + "'  and TransactionDate Between '" + txtDate.Text + "' and '" + txtToDate.Text + "' AND SNO NOT IN(SELECT CrSNo FROM CreditCardsave)"))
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
                    lblMessage.Text = "Please Select Credit Card And Bank...!";
                }
            }
            catch (Exception ex)
            {
                BindGridview();
            }
        }
        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlType.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlBank, "SELECT distinct CM.Bank,CB.BankName FROM [CreditCardMaster] CM INNER JOIN tbl_CreditCardBank CB ON CM.Bank = cb.BankId WHERE cm.CrCardNo = '" + ddlType.SelectedValue + "' AND[CardStatus] = 1", "BankName", "Bank");
                ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
                BindGridview();
            }
        }

        private void WallmartCreditCardImport()
        {
            if (FileUpload1.HasFile)
            {
                List<CreditCardTransaction> csvData = new List<CreditCardTransaction>();

                using (var reader = new StreamReader(FileUpload1.PostedFile.InputStream))
                {
                    string headerLine = reader.ReadLine(); // Read header
                    if (headerLine != null)
                    {
                        while (!reader.EndOfStream)
                        {
                            string line = reader.ReadLine();
                            if (!string.IsNullOrEmpty(line))
                            {
                                // Handle commas inside quotes
                                string[] values = Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");

                                var transaction = new CreditCardTransaction
                                {
                                    TransactionDate = values.Length > 0 ? values[0].Replace("\"", "") : "",
                                    AccountNo = values.Length > 5 ? values[5].Replace("\"", "") : "",
                                    TransactionType = values.Length > 3 ? values[3].Replace("\"", "") : "",
                                    BDebit = values.Length > 12 ? values[12].Replace("\"", "").Replace("$", "") : "0",
                                    Description = values.Length > 6 ? values[6].Replace("\"", "") : "",
                                    //BankRefNo = values.Length > 6 ? values[6].Replace("\"", "") : "",
                                    CustomerRefNo = values.Length > 7 ? values[7].Replace("\"", "") : "",
                                };

                                csvData.Add(transaction);
                            }
                        }
                    }
                }

                foreach (var item in csvData)
                {
                    try
                    {

                        decimal crAmount = 0M, dbAmount = 0M;
                        if (!string.IsNullOrEmpty(item.BDebit) && item.BDebit.Contains("-")) 
                            dbAmount = Convert.ToDecimal(item.BDebit);
                        else
                            crAmount = Convert.ToDecimal(item.BDebit);

                        // Insert into CreditCard table
                        Query.ShowResult.DMLanguage(
                            "INSERT INTO CreditCard " +
                            "(TransactionDate, Description, VendorDesc, BDebit, BCredit, BCheque, SiteId, Bank, FromDt, ToDt, CreateDt, AccountRtn, AccountNo, TransactionType, CustomerRefNo, BankRefNo, CrStatus,CreditBalance) " +
                            "VALUES('" +
                            item.TransactionDate + "','" +
                            item.Description.Replace("'", "") + "','" +
                            item.VendorDesc + "'," +
                            dbAmount + "," +
                            crAmount + ",'" +
                            item.BCheque + "','0','" +
                            ddlBank.SelectedValue + "','" +
                            txtDate.Text + "','" +
                            txtToDate.Text + "','" +
                            DateTime.Now + "','" +
                            item.AccountRtn + "','" +
                            item.AccountNo + "','" +
                            ddlType.SelectedValue + "','','" +
                            item.BankRefNo + "','0','" + txtCreditBalance.Text + "')");
                    }
                    catch (Exception ex)
                    {

                        throw;
                    }
                }
                BindGridview();
            }
        }

        private void CreditCardImport()
        {
            if (FileUpload1.HasFile)
            {
                List<CreditCardTransaction> csvData = new List<CreditCardTransaction>();

                using (var reader = new StreamReader(FileUpload1.PostedFile.InputStream))
                {
                    string headerLine = reader.ReadLine(); // Read header
                    if (headerLine != null)
                    {
                        while (!reader.EndOfStream)
                        {
                            string line = reader.ReadLine();
                            if (!string.IsNullOrEmpty(line))
                            {
                                // Handle commas inside quotes
                                string[] values = Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");

                                var transaction = new CreditCardTransaction
                                {
                                    TransactionDate = values.Length > 0 ? values[0].Replace("\"", "") : "",
                                    AccountRtn = values.Length > 1 ? values[1].Replace("\"", "") : "",
                                    AccountNo = values.Length > 2 ? values[2].Replace("\"", "") : "",
                                    TransactionType = values.Length > 3 ? values[3].Replace("\"", "") : "",
                                    BDebit = values.Length > 4 ? values[4].Replace("\"", "") : "0",
                                    BCredit = values.Length > 5 ? values[5].Replace("\"", "") : "0",
                                    Description = values.Length > 6 ? values[6].Replace("\"", "") : "",
                                    BankRefNo = values.Length > 6 ? values[6].Replace("\"", "") : "",
                                    //BCheque = values.Length > 8 ? values[8].Replace("\"", "") : "",
                                    //VendorDesc = values.Length > 9 ? values[9].Replace("\"", "") : ""
                                };

                                csvData.Add(transaction);
                            }
                        }
                    }
                }

                foreach (var item in csvData)
                {
                    try
                    {

                        decimal crAmount = 0M, dbAmount = 0M;
                        if (!string.IsNullOrEmpty(item.BCredit)) crAmount = Convert.ToDecimal(item.BCredit);
                        if (!string.IsNullOrEmpty(item.BDebit)) dbAmount = Convert.ToDecimal(item.BDebit);

                        //decimal crAmount = 0M, dbAmount = 0M;
                        //if (!string.IsNullOrEmpty(item.BDebit) && item.BDebit.Contains("-")) dbAmount = Convert.ToDecimal(item.BDebit);
                        //else
                        //    crAmount = Convert.ToDecimal(item.BDebit);

                        // Insert into CreditCard table
                        Query.ShowResult.DMLanguage(
                            "INSERT INTO CreditCard " +
                            "(TransactionDate, Description, VendorDesc, BDebit, BCredit, BCheque, SiteId, Bank, FromDt, ToDt, CreateDt, AccountRtn, AccountNo, TransactionType, CustomerRefNo, BankRefNo, CrStatus,CreditBalance) " +
                            "VALUES('" +
                            item.TransactionDate + "','" +
                            item.Description.Replace("'", "") + "','" +
                            item.VendorDesc + "'," +
                            Math.Abs(dbAmount) + "," +
                            Math.Abs(crAmount) + ",'" +
                            item.BCheque + "','0','" +
                            ddlBank.SelectedValue + "','" +
                            txtDate.Text + "','" +
                            txtToDate.Text + "','" +
                            DateTime.Now + "','" +
                            item.AccountRtn + "','" +
                            item.AccountNo + "','" +
                            ddlType.SelectedValue + "','','" +
                            item.BankRefNo.Replace("'", "") + "','0','" + txtCreditBalance.Text + "')");
                    }
                    catch (Exception ex)
                    {

                        throw;
                    }
                }
                BindGridview();
            }
        }
        private void CreditCardScotiaImport()
        {
            if (FileUpload1.HasFile)
            {
                List<CreditCardTransaction> csvData = new List<CreditCardTransaction>();

                using (var reader = new StreamReader(FileUpload1.PostedFile.InputStream))
                {
                    string headerLine = reader.ReadLine(); // Read header
                    if (headerLine != null)
                    {
                        while (!reader.EndOfStream)
                        {
                            string line = reader.ReadLine();
                            if (!string.IsNullOrEmpty(line))
                            {
                                // Handle commas inside quotes
                                string[] values = Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");

                                var transaction = new CreditCardTransaction
                                {
                                    TransactionDate = values.Length > 0 ? values[0].Replace("\"", "") : "",
                                    AccountRtn = values.Length > 3 ? values[3].Replace("\"", "") : "",
                                    AccountNo = values.Length > 4 ? values[4].Replace("\"", "") : "",
                                    TransactionType = values.Length > 3 ? values[3].Replace("\"", "") : "",
                                    //BDebit = values.Length > 4 ? values[4].Replace("\"", "") : "0",
                                    BDebit = values.Length > 5 ? values[5].Replace("\"", "") : "0",
                                    Description = values.Length > 1 ? values[1].Replace("\"", "") : "",
                                    BankRefNo = values.Length > 1 ? values[1].Replace("\"", "") : "",
                                    //BCheque = values.Length > 8 ? values[8].Replace("\"", "") : "",
                                    //VendorDesc = values.Length > 9 ? values[9].Replace("\"", "") : ""
                                };

                                csvData.Add(transaction);
                            }
                        }
                    }
                }

                foreach (var item in csvData)
                {
                    try
                    {

                        //decimal crAmount = 0M, dbAmount = 0M;
                        //if (!string.IsNullOrEmpty(item.BCredit)) crAmount = Convert.ToDecimal(item.BCredit);
                        //if (!string.IsNullOrEmpty(item.BDebit)) dbAmount = Convert.ToDecimal(item.BDebit);

                        decimal crAmount = 0M, dbAmount = 0M;
                        if (!string.IsNullOrEmpty(item.BDebit) && item.BDebit.Contains("-")) dbAmount = Convert.ToDecimal(item.BDebit);
                        else
                            crAmount = Convert.ToDecimal(item.BDebit);

                        // Insert into CreditCard table
                        Query.ShowResult.DMLanguage(
                            "INSERT INTO CreditCard " +
                            "(TransactionDate, Description, VendorDesc, BDebit, BCredit, BCheque, SiteId, Bank, FromDt, ToDt, CreateDt, AccountRtn, AccountNo, TransactionType, CustomerRefNo, BankRefNo, CrStatus,CreditBalance) " +
                            "VALUES('" +
                            item.TransactionDate + "','" +
                            item.Description.Replace("'", "") + "','" +
                            item.VendorDesc + "'," +
                            Math.Abs(dbAmount) + "," +
                            Math.Abs(crAmount) + ",'" +
                            item.BCheque + "','0','" +
                            ddlBank.SelectedValue + "','" +
                            txtDate.Text + "','" +
                            txtToDate.Text + "','" +
                            DateTime.Now + "','" +
                            item.AccountRtn + "','" +
                            item.AccountNo + "','" +
                            ddlType.SelectedValue + "','','" +
                            item.BankRefNo.Replace("'", "") + "','0','" + txtCreditBalance.Text + "')");
                    }
                    catch (Exception ex)
                    {

                        throw;
                    }
                }
                BindGridview();
            }
        }
        private void CreditCardImportAMEX()
        {
            if (FileUpload1.HasFile)
            {
                List<CreditCardTransaction> csvData = new List<CreditCardTransaction>();

                using (var reader = new StreamReader(FileUpload1.PostedFile.InputStream))
                {
                    string headerLine = reader.ReadLine(); // Read header
                    if (headerLine != null)
                    {
                        while (!reader.EndOfStream)
                        {
                            string line = reader.ReadLine();
                            if (!string.IsNullOrEmpty(line))
                            {
                                // Handle commas inside quotes
                                string[] values = Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");

                                var transaction = new CreditCardTransaction
                                {
                                    TransactionDate = values.Length > 1 ? values[1].Replace("\"", "") : "",
                                    //AccountRtn = values.Length > 1 ? values[0].Replace("\"", "") : "",
                                    //AccountNo = values.Length > 2 ? values[1].Replace("\"", "") : "",
                                    Description = values.Length > 2 ? values[2].Replace("\"", "") : "",
                                    //TransactionType = values.Length > 3 ? values[3].Replace("\"", "") : "",
                                    BDebit = values.Length > 3 ? values[3].Replace("\"", "") : "0",
                                    //BCredit = values.Length > 5 ? values[6].Replace("\"", "") : "0",
                                    //BankRefNo = values.Length > 4 ? values[4].Replace("\"", "") : "",
                                    //BCheque = values.Length > 8 ? values[8].Replace("\"", "") : "",
                                    //VendorDesc = values.Length > 9 ? values[9].Replace("\"", "") : ""
                                };

                                csvData.Add(transaction);
                            }
                        }
                    }
                }

                foreach (var item in csvData)
                {
                    try
                    {

                        decimal crAmount = 0M, dbAmount = 0M;
                        if (!string.IsNullOrEmpty(item.BDebit) && item.BDebit.Contains("-")) dbAmount = Convert.ToDecimal(item.BDebit);
                        else
                            crAmount = Convert.ToDecimal(item.BDebit);

                        // Insert into CreditCard table
                        Query.ShowResult.DMLanguage(
                            "INSERT INTO CreditCard " +
                            "(TransactionDate, Description, VendorDesc, BDebit, BCredit, BCheque, SiteId, Bank, FromDt, ToDt, CreateDt, AccountRtn, AccountNo, TransactionType, CustomerRefNo, BankRefNo, CrStatus,CreditBalance) " +
                            "VALUES('" +
                            item.TransactionDate + "','" +
                            item.Description.Replace("'", "") + "',''," +
                            Math.Abs(dbAmount) + "," +
                            Math.Abs(crAmount) + ",'','0','" +
                            ddlBank.SelectedValue + "','" +
                            txtDate.Text + "','" +
                            txtToDate.Text + "','" +
                            DateTime.Now + "','" +
                            item.AccountRtn + "','" +
                            item.AccountNo + "','" +
                            ddlType.SelectedValue + "','','" +
                            item.BankRefNo + "','0','" + txtCreditBalance.Text + "')");
                    }
                    catch (Exception ex)
                    {

                        throw;
                    }
                }
                BindGridview();
            }
        }
        private void CreditCardImportRBC()
        {
            if (FileUpload1.HasFile)
            {
                List<CreditCardTransaction> csvData = new List<CreditCardTransaction>();

                using (var reader = new StreamReader(FileUpload1.PostedFile.InputStream))
                {
                    string headerLine = reader.ReadLine(); // skip header

                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        string[] values = Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");

                        //string rawDate = values.Length > 2 ? values[2].Replace("\"", "") : "";

                        //DateTime transactionDate;
                        //// List of expected formats
                        //string[] dateFormats = { "d/M/yyyy", "dd/MM/yyyy", "d/M/yy", "dd/MM/yy","yyyy/dd/MM", "d-M-yyyy", "dd-MM-yyyy", "d-M-yy", "dd-MM-yy", "yyyy-dd-MM" };

                        //bool parsed = DateTime.TryParseExact(rawDate, dateFormats, CultureInfo.InvariantCulture,
                        //                                     DateTimeStyles.None, out transactionDate);


                        var transaction = new CreditCardTransaction
                        {
                            TransactionDate = values.Length > 2 ? values[2].Replace("\"", "") : "",
                            AccountRtn = values.Length > 0 ? values[0].Replace("\"", "") : "",
                            AccountNo = values.Length > 1 ? values[1].Replace("\"", "") : "",
                            Description = values.Length > 4 ? values[4].Replace("\"", "") : "",
                            BDebit = values.Length > 6 ? values[6].Replace("\"", "") : "0",
                            BankRefNo = values.Length > 4 ? values[4].Replace("\"", "") : "",
                            USDReceive = values.Length > 7 ? values[7].Replace("\"", "") : "0"
                        };

                        csvData.Add(transaction);
                    }
                }

                // INSERT ALL CSV ROWS USING SP
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString))
                {
                    con.Open();

                    foreach (var item in csvData)
                    {
                        try
                        {
                            decimal dbAmount = 0, crAmount = 0;

                            if (!string.IsNullOrEmpty(item.BDebit) && item.BDebit.Contains("-"))
                                dbAmount = Math.Abs(Convert.ToDecimal(item.BDebit));
                            else
                                crAmount = Math.Abs(Convert.ToDecimal(item.BDebit));

                            if (string.IsNullOrEmpty(item.USDReceive))
                                item.USDReceive = "0";

                            SqlCommand cmd = new SqlCommand("sp_InsertCreditCard", con);
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@TransactionDate",item.TransactionDate);
                            cmd.Parameters.AddWithValue("@Description", item.Description ?? "");
                            cmd.Parameters.AddWithValue("@VendorDesc", DBNull.Value);
                            cmd.Parameters.AddWithValue("@BDebit", dbAmount);
                            cmd.Parameters.AddWithValue("@BCredit", crAmount);
                            cmd.Parameters.AddWithValue("@BCheque", "");
                            cmd.Parameters.AddWithValue("@SiteId", "0");
                            cmd.Parameters.AddWithValue("@Bank", ddlBank.SelectedValue);
                            cmd.Parameters.AddWithValue("@FromDt", Convert.ToDateTime(txtDate.Text));
                            cmd.Parameters.AddWithValue("@ToDt", Convert.ToDateTime(txtToDate.Text));
                            cmd.Parameters.AddWithValue("@CreateDt", DateTime.Now);
                            cmd.Parameters.AddWithValue("@AccountRtn", item.AccountRtn ?? "");
                            cmd.Parameters.AddWithValue("@AccountNo", item.AccountNo ?? "");
                            cmd.Parameters.AddWithValue("@TransactionType", ddlType.SelectedValue);
                            cmd.Parameters.AddWithValue("@CustomerRefNo", "");
                            cmd.Parameters.AddWithValue("@BankRefNo", item.BankRefNo ?? "");
                            cmd.Parameters.AddWithValue("@CrStatus", 0);
                            cmd.Parameters.AddWithValue("@CreditBalance", Convert.ToDecimal(txtCreditBalance.Text));
                            cmd.Parameters.AddWithValue("@USDReceive", Convert.ToDecimal(item.USDReceive));

                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {
                            // Log error for specific row
                            throw;
                        }
                    }
                }

                BindGridview();
            }

        }
        private void CreditCardImportHinton()
        {
            if (FileUpload1.HasFile)
            {
                List<CreditCardTransaction> csvData = new List<CreditCardTransaction>();

                using (var reader = new StreamReader(FileUpload1.PostedFile.InputStream))
                {
                    string headerLine = reader.ReadLine(); // Read header
                    if (headerLine != null)
                    {
                        while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (!string.IsNullOrEmpty(line))
                        {
                            // Handle commas inside quotes
                            string[] values = Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");

                            var transaction = new CreditCardTransaction
                            {
                                TransactionDate = values.Length > 2 ? values[2].Replace("\"", "") : "",
                                Description = values.Length > 4 ? values[4].Replace("\"", "") : "",
                                TransactionType = values.Length > 0 ? values[0].Replace("\"", "") : "",
                                //BCredit = values.Length > 2 ? values[2].Replace("\"", "0") : "0",
                                BDebit = values.Length > 6 ? values[6].Replace("\"", "0") : "0",
                                BankRefNo = values.Length > 1 ? values[1].Replace("\"", "") : "",
                                //BCheque = values.Length > 8 ? values[8].Replace("\"", "") : "",
                                //VendorDesc = values.Length > 9 ? values[9].Replace("\"", "") : ""
                            };

                            csvData.Add(transaction);
                        }
                    }
                   }
                }

                foreach (var item in csvData)
                {
                    try
                    {


                        // Insert into CreditCard table

                        decimal crAmount = 0M, dbAmount = 0M;
                        if (!string.IsNullOrEmpty(item.BDebit) && item.BDebit.Contains("-")) dbAmount = Convert.ToDecimal(item.BDebit);
                        else
                            crAmount = Convert.ToDecimal(item.BDebit);

                        Query.ShowResult.DMLanguage(
                            "INSERT INTO CreditCard " +
                            "(TransactionDate, Description, VendorDesc, BDebit, BCredit, BCheque, SiteId, Bank, FromDt, ToDt, CreateDt, AccountRtn, AccountNo, TransactionType, CustomerRefNo, BankRefNo, CrStatus,CreditBalance) " +
                            "VALUES('" +
                            item.TransactionDate + "','" + item.Description.Replace("'", "") + "',''," + crAmount + "," + dbAmount + ",'','0','" +
                            ddlBank.SelectedValue + "','" +
                            txtDate.Text + "','" +
                            txtToDate.Text + "','" +
                            DateTime.Now + "','" +
                            item.AccountRtn + "','" +
                            item.AccountNo + "','" +
                            ddlType.SelectedValue + "','','" +
                            item.BankRefNo.Replace("'", "") + "','0','" + txtCreditBalance.Text + "')");
                    }
                    catch (Exception ex)
                    {

                        throw;
                    }
                }
                BindGridview();
            }
        }
        private void CreditCardImportCIBC()
        {
            if (FileUpload1.HasFile)
            {
                List<CreditCardTransaction> csvData = new List<CreditCardTransaction>();

                using (var reader = new StreamReader(FileUpload1.PostedFile.InputStream))
                {
                    //string headerLine = reader.ReadLine(); // Read header
                    //if (headerLine != null)
                    //{
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (!string.IsNullOrEmpty(line))
                        {
                            // Handle commas inside quotes
                            string[] values = Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");

                            var transaction = new CreditCardTransaction
                            {
                                TransactionDate = values.Length > 0 ? values[0].Replace("\"", "") : "",
                                Description = values.Length > 1 ? values[1].Replace("\"", "") : "",
                                //TransactionType = values.Length > 3 ? values[3].Replace("\"", "") : "",
                                BCredit = values.Length > 2 ? values[2].Replace("\"", "0") : "0",
                                BDebit = values.Length > 3 ? values[3].Replace("\"", "0") : "0",
                                BankRefNo = values.Length > 4 ? values[4].Replace("\"", "0") : "",
                                //BCheque = values.Length > 8 ? values[8].Replace("\"", "") : "",
                                //VendorDesc = values.Length > 9 ? values[9].Replace("\"", "") : ""
                            };

                            csvData.Add(transaction);
                        }
                    }
                    //}
                }

                foreach (var item in csvData)
                {
                    try
                    {


                        // Insert into CreditCard table
                        if (string.IsNullOrEmpty(item.BCredit)) { item.BCredit = "0"; }
                        if (string.IsNullOrEmpty(item.BDebit)) { item.BDebit = "0"; }
                        Query.ShowResult.DMLanguage(
                            "INSERT INTO CreditCard " +
                            "(TransactionDate, Description, VendorDesc, BDebit, BCredit, BCheque, SiteId, Bank, FromDt, ToDt, CreateDt, AccountRtn, AccountNo, TransactionType, CustomerRefNo, BankRefNo, CrStatus,CreditBalance) " +
                            "VALUES('" +
                            item.TransactionDate + "','" + item.Description.Replace("'", "") + "',''," + item.BCredit + "," + item.BDebit + ",'','0','" +
                            ddlBank.SelectedValue + "','" +
                            txtDate.Text + "','" +
                            txtToDate.Text + "','" +
                            DateTime.Now + "','" +
                            item.AccountRtn + "','" +
                            item.AccountNo + "','" +
                            ddlType.SelectedValue + "','','" +
                            item.BankRefNo.Replace("'", "") + "','0','" + txtCreditBalance.Text + "')");
                    }
                    catch (Exception ex)
                    {

                        throw;
                    }
                }
                BindGridview();
            }
        }

        private void CreditCardImportpresident()
        {
            if (FileUpload1.HasFile)
            {
                List<CreditCardTransaction> csvData = new List<CreditCardTransaction>();

                using (var reader = new StreamReader(FileUpload1.PostedFile.InputStream))
                {
                    string headerLine = reader.ReadLine(); // Read header
                    if (headerLine != null)
                    {
                        while (!reader.EndOfStream)
                        {
                            string line = reader.ReadLine();
                            if (!string.IsNullOrEmpty(line))
                            {
                                // Handle commas inside quotes
                                string[] values = Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");

                                var transaction = new CreditCardTransaction
                                {
                                    TransactionDate = values.Length > 3 ? values[3].Replace("\"", "") : "",
                                    //AccountRtn = values.Length > 1 ? values[0].Replace("\"", "") : "",
                                    //AccountNo = values.Length > 2 ? values[1].Replace("\"", "") : "",
                                    Description = values.Length > 0 ? values[0].Replace("\"", "") : "",
                                    //TransactionType = values.Length > 3 ? values[3].Replace("\"", "") : "",
                                    BDebit = values.Length > 5 ? values[5].Replace("\"", "") : "0",
                                    //BCredit = values.Length > 5 ? values[6].Replace("\"", "") : "0",
                                    BankRefNo = values.Length > 0 ? values[0].Replace("\"", "") : "",
                                    //BCheque = values.Length > 8 ? values[8].Replace("\"", "") : "",
                                    //VendorDesc = values.Length > 9 ? values[9].Replace("\"", "") : ""
                                };

                                csvData.Add(transaction);
                            }
                        }
                    }
                }

                foreach (var item in csvData)
                {
                    try
                    {

                        decimal crAmount = 0M, dbAmount = 0M;
                        if (!string.IsNullOrEmpty(item.BDebit) && item.BDebit.Contains("-")) dbAmount = Convert.ToDecimal(item.BDebit);
                        else
                            crAmount = Convert.ToDecimal(item.BDebit);

                        // Insert into CreditCard table
                        Query.ShowResult.DMLanguage(
                            "INSERT INTO CreditCard " +
                            "(TransactionDate, Description, VendorDesc, BDebit, BCredit, BCheque, SiteId, Bank, FromDt, ToDt, CreateDt, AccountRtn, AccountNo, TransactionType, CustomerRefNo, BankRefNo, CrStatus,CreditBalance) " +
                            "VALUES('" +
                            item.TransactionDate + "','" +
                            item.Description.Replace("'", "") + "',''," +
                            Math.Abs(dbAmount) + "," +
                            Math.Abs(crAmount) + ",'','0','" +
                            ddlBank.SelectedValue + "','" +
                            txtDate.Text + "','" +
                            txtToDate.Text + "','" +
                            DateTime.Now + "','" +
                            item.AccountRtn + "','" +
                            item.AccountNo + "','" +
                            ddlType.SelectedValue + "','','" +
                            item.BankRefNo.Replace("'", "") + "','0','" + txtCreditBalance.Text + "')");
                    }
                    catch (Exception ex)
                    {

                        throw;
                    }
                }
                BindGridview();
            }
        }
        // Model class
        public class CreditCardTransaction
        {
            public string TransactionDate { get; set; }
            public string AccountRtn { get; set; }
            public string AccountNo { get; set; }
            public string TransactionType { get; set; }
            public string BDebit { get; set; } = "0";
            public string BCredit { get; set; } = "0";
            public string Description { get; set; }
            public string BankRefNo { get; set; }
            public string BCheque { get; set; }
            public string VendorDesc { get; set; }
            public string CustomerRefNo { get; set; }
            public string USDReceive { get; set; } = "0";
        }

    }
}