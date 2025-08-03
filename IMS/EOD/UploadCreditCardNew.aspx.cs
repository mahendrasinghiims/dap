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
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OfficeOpenXml;
using System.Data.OleDb;

namespace IMS.EOD
{
    public partial class UploadCreditCardNew : System.Web.UI.Page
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
                if (Session["SId"] != null)
                {
                    Query.FillDDNon(ddlType, "SELECT [CrCardNm] FROM [CreditCardMaster] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
                    ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                else
                {
                    Query.FillDDNon(ddlType, "SELECT [CrCardNm] FROM [CreditCardMaster] ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
                    ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                BindGridview();
            }
        }

        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0 && ddlType.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlBank, "SELECT [Bank] FROM [CreditCardMaster] WHERE [SiteId]='" + Session["SId"].ToString() + "' AND [CrCardNm]='" + ddlType.SelectedValue + "' ORDER BY [Bank]", "Bank", "Bank");
                ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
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
                string[] typeCard = ddlType.SelectedItem.Text.Split('_');
                typeCard[0] = typeCard[0].ToString().Replace("CIB", "CIBC").Replace("WAL", "Wallmart");
                cmd.Parameters.AddWithValue("@TYPE_NAME", SqlDbType.VarChar).Value = typeCard[0].ToString().Trim();
                con.Open();
                GridView1.DataSource = cmd.ExecuteReader();
                GridView1.DataBind();
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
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
                        //GridView1.DataSource = dt;
                        //GridView1.DataBind();
                        lblMessage.Text = "Data imported successfully!";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        string[] strDate, strDate2;
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            //Query.ShowResult.DMLanguage("INSERT INTO [BankTransNew] (Date,Description,Debits_to_your_account,Credits_to_your_account,Balance,SiteId,Bank,FromDt,ToDt,TransactionType)VALUES('" + Convert.ToDateTime(dt.Rows[i]["Date"]).ToString("yyyy-MM-dd") + "','" + dt.Rows[i]["Description"] + "'," + dt.Rows[i]["Debits_to_your_account"] + "," + dt.Rows[i]["Credits_to_your_account"] + "," + dt.Rows[i]["Balance"] + ",'" + ddlSite.SelectedValue + "','" + ddlBank.SelectedValue + "','" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "','BDropInv')");

                            strDate = dt.Rows[i]["Date Processed"].ToString().Split(' ');
                            if (strDate.Length == 3)
                            {
                                if (strDate[2].Length == 2)
                                    strDate[2] = "20" + strDate[2].ToString();
                                if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")))
                                {
                                    string Credit = "0", Debit = "0";
                                    if(dt.Rows[i]["Amount"].ToString().Contains("-"))
                                    {
                                        Debit = dt.Rows[i]["Amount"].ToString().Replace("$", "");
                                    }
                                    else
                                    {
                                        Credit = dt.Rows[i]["Amount"].ToString().Replace("$", "");
                                    }
                                    Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + dt.Rows[i]["Description"].ToString() + "','','" +Debit+ "','" + Credit + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','','" + "AMEX" + "','" + "" + "','','" + "0" + "')");
                                }
                            }
                        }
                        BindGridview();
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

        private DataTable ImportExcelToDataTable(string filePath)
        {

            // Log file path
            Console.WriteLine($"File path: {filePath}");

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("The specified file was not found.", filePath);
            }

            DataTable dt = new DataTable();
            string connectionString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={filePath};Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1\"";
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    DataTable schemaTable = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                    if (schemaTable != null && schemaTable.Rows.Count > 0)
                    {
                        string sheetName = schemaTable.Rows[0]["TABLE_NAME"].ToString();
                        string query = $"SELECT * FROM [{sheetName}]";

                        OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection);
                        //DataTable dataTable = new DataTable();
                        adapter.Fill(dt);                        
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }

            return dt;
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = "";
                if (ddlBank.SelectedIndex > 0 && ddlType.SelectedIndex > 0)
                {
                    string[] strCC = ddlType.SelectedValue.Split('_');
                    strCC[0] = strCC[0].ToString().Trim() == "CIB" ? "CIBC" : (strCC[0].ToString().Trim() == "WAL" ? "Wallmart" : strCC[0].ToString().Trim());
                    if (Query.ShowResult.DMLanguage("DELETE FROM [CreditCard] WHERE [SiteId]='" + ddlSite.SelectedValue + "' AND [Bank]='" + ddlBank.SelectedItem + "' AND [TransactionType]='" + strCC[0].ToString() + "'"))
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
    }
}