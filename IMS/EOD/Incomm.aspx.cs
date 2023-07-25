using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class Incomm : System.Web.UI.Page
    {
        private SqlDatabase db;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                BindGridview();
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.SelectedValue = Session["SId"].ToString();
                ddlSite_SelectedIndexChanged(null,null);
            }
        }
        private void BindGridview()
        {
            //string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            //using (SqlConnection con = new SqlConnection(CS))
            //{
            //    SqlCommand cmd = new SqlCommand("sp_GetAllIncommInvoice '" + ddlSite.SelectedValue + "'", con);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    con.Open();
            //    GridView1.DataSource = cmd.ExecuteReader();
            //    GridView1.DataBind();
            //}
            DataTable dt = Query.ShowResult.FetchDataTable(" EXEC sp_GetAllIncommInvoice '" + ddlSite.SelectedValue + "'");
            if (dt.Rows.Count > 0)
            {
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (FileUpload1.PostedFile != null)
            {
                try
                {
                    string path = string.Concat(Server.MapPath("~/FileUpload/Incomm/" + FileUpload1.FileName));
                    FileUpload1.SaveAs(path);
                    // Connection String to Excel Workbook  
                    string excelCS = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=Excel 8.0", path);
                    using (OleDbConnection con = new OleDbConnection(excelCS))
                    {
                        con.Open();
                        DataTable srch = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        OleDbCommand cmd = new OleDbCommand("select * from [" + srch.Rows[0]["TABLE_NAME"].ToString() + "] WHERE [Serial Number] IS NOT NULL", con);//[INV005S_CAN_InvoiceTransactionD$]

                        DataTable dt = new DataTable();
                        DataTable dt2 = new DataTable();
                        string _sno = "";
                        //DataSet ds = new DataSet();
                        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                        try
                        {
                            da.Fill(dt);
                            int i = 0;
                            string dtDate = DateTime.Now.ToString("dd-MMM-yyyy");
                            foreach (DataRow rw in dt.Rows)
                            {
                                dt2 = Query.ShowResult.FetchDataTable("SELECT [SerialNumber] FROM Tbl_IncommInvoice WHERE [SerialNumber]='" + rw["Serial Number"].ToString() + "'");
                                if (dt2 != null)
                                {
                                    i++;
                                    if (dt2.Rows.Count > 0)
                                    {
                                        if (i % 8 == 0)
                                            _sno += "\n";
                                        _sno += "," + dt2.Rows[0]["SerialNumber"].ToString();
                                    }
                                    else
                                    {
                                        Query.ShowResult.DMLanguage("INSERT INTO [Tbl_IncommInvoice]([InvouceNum],[Location],[Province],[Terminal],[ProductionDescription],[UPC],[SerialNumber],[VAN16],[TransDate],[TransTime],[PostDate],[STAN],[IncomeRefNum],[TransType],[TransCount],[CardValue],[ConsumerActivationFee],[GrossCollection],[CardCost],[MerchantActivationFee],[OtherFee],[GST/HST],[PST/QST],[GST/HSTCredit],[TotalDue],[CurrentDate],SiteCode) VALUES('" + rw["InvoiceNum"].ToString() + "','" + rw["Location"].ToString() + "','" + rw["Province"].ToString() + "','" + rw["Terminal"].ToString() + "','" + rw["Product Description"].ToString() + "','" + rw["UPC"].ToString() + "','" + rw["Serial Number"].ToString() + "','" + rw["VAN16"].ToString() + "','" + rw["Trans Date"].ToString() + "','" + rw["Trans Time"].ToString() + "','" + rw["Post Date"].ToString() + "','" + rw["STAN"].ToString() + "','" + rw["Incomm Ref Num"].ToString() + "','" + rw["Trans Type"].ToString() + "','" + rw["Trans Count"].ToString() + "','" + rw["Card Value"].ToString() + "','" + rw["Consumer Activation Fee"].ToString() + "','" + rw["Gross_Collected"].ToString() + "','" + rw["Card Cost"].ToString() + "','" + rw["Merchant Activation Fee"].ToString() + "','" + rw["Other Fee"].ToString() + "','" + rw["GST/HST"].ToString() + "','" + rw["PST/QST"].ToString() + "','" + rw["GST/HST Credit"].ToString() + "','" + rw["Total Due"].ToString() + "','" + dtDate + "','" + Session["SId"].ToString() + "')");
                                    }
                                }
                            }
                            //InsertItemPosition INTO Tbl_IncommInvoice
                            //    SELECT FROM 
                        }
                        catch (Exception ex)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('error in uploading.!');", true);
                            return;
                        }
                        //// Create DbDataReader to Data Worksheet  
                        //DbDataReader dr = cmd.ExecuteReader();
                        //// SQL Server Connection String  
                        //string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
                        //// Bulk Copy to SQL Server   
                        //SqlBulkCopy bulkInsert = new SqlBulkCopy(CS);
                        //bulkInsert.DestinationTableName = "Tbl_IncommInvoice";
                        //bulkInsert.WriteToServer(dr);
                        BindGridview();
                        if (_sno.Trim() != "")
                            lblMessage.Text = "Serial Number " + _sno + " are found in records. \n and remaining parts are uploaded successfully";
                        else
                        {
                            lblMessage.Text = "Excel file upload successfully";
                        }
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        con.Close();
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Your file not uploaded";
                    lblMessage.ForeColor = System.Drawing.Color.Red;

                }
            }
        }

        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridview();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow rw in GridView1.Rows)
            {
                CheckBox chk = (CheckBox)rw.FindControl("chkDelete");
                if (chk.Checked == true)
                {
                    int IncommInvoiceID = Convert.ToInt32(rw.Cells[0].Text);
                    Query.ShowResult.DMLanguage("EXEC usp_Delete_incomm " + IncommInvoiceID + "");
                }
            }
            BindGridview();
            lblMessage.Text = "Record Delete successfully";
            lblMessage.ForeColor = System.Drawing.Color.Red;
        }
    }
}