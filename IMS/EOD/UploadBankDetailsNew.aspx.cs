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
using OfficeOpenXml;

namespace IMS.EOD
{
    public partial class UploadBankDetailsNew : System.Web.UI.Page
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
                //BindGridview();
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
                }
                else if (ddlType.SelectedIndex == 2)
                {
                    cmd = new SqlCommand("sp_GetCreditCard", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TYPE_NAME", SqlDbType.VarChar).Value = "Credit Card";
                }
                else
                {
                    cmd = new SqlCommand("sp_GetBankTrans", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TYPE_NAME", SqlDbType.VarChar).Value = "B";
                }
                con.Open();
                GridView1.DataSource = cmd.ExecuteReader();
                GridView1.DataBind();
            }
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {

                //lblMessage.Text = "";
                //if (ddlBank.SelectedIndex > 0 && txtDate.Text.Trim() != "" && txtToDate.Text.Trim() != "")
                //{
                //    if (FileUpload1.PostedFile != null)
                //    {
                //        int flag = 0;
                //        string FileName = Path.GetFileName(FileUpload1.PostedFile.FileName);
                //        string RandomName = DateTime.Now.ToFileTime().ToString();
                //        string Extension = Path.GetExtension(FileUpload1.PostedFile.FileName);
                //        string FolderPath = "~/FileUpload/BankDetail/";

                //        string FilePath = string.Concat(Server.MapPath(FolderPath + RandomName + FileName));
                //        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                //        string[] filenames = Directory.GetFiles(Server.MapPath("~/FileUpload/BankDetail/"));
                //        ImportExcelToDataTable(FilePath);
                //        if (filenames.Length > 0)
                //        {
                //            foreach (string filename in filenames)
                //            {
                //                if (FilePath == filename)
                //                {

                //                    flag = 1;
                //                    break;
                //                }
                //            }

                //            if (flag == 0)
                //            {
                //                FileUpload1.PostedFile.SaveAs(FilePath);
                //                //if (ddlType.SelectedIndex == 1)
                //                //{
                //                ReadCSVFile(FilePath);
                //                //}
                //                //else if(ddlType.SelectedIndex == 2)
                //                //{
                //                //    ReadCSVFileofCrCard(FilePath);
                //                //}
                //            }

                //        }
                //        else
                //        {
                //            FileUpload1.PostedFile.SaveAs(FilePath);
                //            ReadCSVFile(FilePath);
                //        }
                //    }
                //    else
                //    {
                //        lblMessage.Text = "Select a File Then Try To Import...!";
                //    }
                //}
                //else
                //{
                //    lblMessage.Text = "Please Select Bank And Date Range...!";
                //}

                // Set the EPPlus license context to NonCommercial
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                if (FileUpload1.HasFile)
                {
                    try
                    {
                        string filePath = Path.Combine(Server.MapPath("~/FileUpload/BankDetail/"), FileUpload1.FileName);
                        FileUpload1.SaveAs(filePath);
                        DataTable dt = ImportExcelToDataTable(filePath);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            GridView1.DataSource = dt;
                            GridView1.DataBind();
                            lblMessage.Text = "Data imported successfully!";
                            lblMessage.ForeColor = System.Drawing.Color.Green;
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [BankTransNew] (Date,Description,Debits_to_your_account,Credits_to_your_account,Balance,SiteId,Bank,FromDt,ToDt,TransactionType)VALUES('"+Convert.ToDateTime(dt.Rows[i]["Date"]).ToString("yyyy-MM-dd")+ "','" + dt.Rows[i]["Description"] + "'," + dt.Rows[i]["Debits_to_your_account"] + "," + dt.Rows[i]["Credits_to_your_account"] + "," + dt.Rows[i]["Balance"] + ",'" + ddlSite.SelectedValue + "','" + ddlBank.SelectedValue + "','"+Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd")+"','"+Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd")+ "','BDropInv')");
                            }
                        }
                        else
                        {
                            lblMessage.Text = "No data found in the Excel file.";
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        lblMessage.Text = $"Error: {ex.Message}";
                    }
                }
                else
                {
                    lblMessage.Text = "Please upload a file.";
                }

            }
            catch (Exception ex)
            {
                throw ex;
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
                    if (Query.ShowResult.DMLanguage("DELETE FROM [BankTransNew] WHERE [SiteId]='" + ddlSite.SelectedValue + "' AND Bank='" + ddlBank.SelectedItem + "' AND TransactionType='" + "BDropInv" + "'"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Records Deleted Successfully.');", true);
                        //BindGridview();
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
                //BindGridview();
            }
        }
        public void ReadCSVFile(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[11] { new DataColumn("TransactionDate", typeof(string)),
                    new DataColumn("BDebit", typeof(double)),
                    new DataColumn("BCredit", typeof(double)),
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
                        int i = 0;

                        //Execute a loop over the columns.
                        foreach (string cell in row.Split(','))
                        {
                            try
                            {
                                if (Convert.ToDouble(cell) > 0 && i == 1)
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = 0;
                                    i++;
                                    dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    i++;
                                }
                                else
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = Convert.ToDouble(cell) * (-1);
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
                //BindGridview();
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
                //BindGridview();
                //GridView1.DataSource = dt;
                //GridView1.DataBind();


            }
            catch (Exception ex) { }
        }

        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //BindGridview();
        }
        private DataTable ImportExcelToDataTable(string filePath)
        {
            DataTable dt = new DataTable();

            using (ExcelPackage package = new ExcelPackage(new FileInfo(filePath)))
            {
                if (package.Workbook.Worksheets.Count == 0)
                {
                    throw new Exception("The Excel file contains no worksheets.");
                }

                // Access the first worksheet
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                // Validate that the worksheet has data
                if (worksheet.Dimension == null)
                {
                    throw new Exception("The selected worksheet is empty.");
                }

                int colCount = worksheet.Dimension.End.Column;
                int rowCount = worksheet.Dimension.End.Row;

                // Add columns
                for (int col = 1; col <= colCount; col++)
                {
                    dt.Columns.Add(worksheet.Cells[1, col].Text);
                }

                // Add rows
                for (int row = 2; row <= rowCount; row++)
                {
                    DataRow dr = dt.NewRow();
                    for (int col = 1; col <= colCount; col++)
                    {
                        string Data=(worksheet.Cells[row, col].Text.Replace("$", "")).Replace(",","");
                        if (Data == "") { Data = "0"; }
                        dr[col - 1] = Data;
                    }
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
    }
}


