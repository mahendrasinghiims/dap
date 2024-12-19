using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class ChatDoc : System.Web.UI.Page
    {
        SqlDatabase db;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["EODDt"] != null)
                {
                    string dt = Session["EODDt"].ToString();
                    txtDate.Text = Session["EODDt"].ToString();
                }
                else if (Request.QueryString["Date"] != null)
                {
                    txtDate.Text = Request.QueryString["Date"].ToString();
                }
                else if (Session["DEODt"] != null)
                {
                    txtDate.Text = Session["DEODt"].ToString();
                }
                else
                {
                    txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                }
                gvbind(); 
            
            }

        }
        private DataTable MakeNamesTable()
        {
            DataTable namesTable = new DataTable("Names");

            DataColumn SaleLink = new DataColumn();
            SaleLink.DataType = System.Type.GetType("System.String");
            SaleLink.ColumnName = "SaleLink";
            namesTable.Columns.Add(SaleLink);

            DataColumn PhysicalName = new DataColumn();
            PhysicalName.DataType = System.Type.GetType("System.String");
            PhysicalName.ColumnName = "PhysicalName";
            namesTable.Columns.Add(PhysicalName);

            DataColumn Description = new DataColumn();
            Description.DataType = System.Type.GetType("System.String");
            Description.ColumnName = "Description";
            namesTable.Columns.Add(Description);
            //namesTable.Columns["BudgetHeadid"].Unique = true;


            DataColumn SaleType = new DataColumn();
            SaleType.DataType = System.Type.GetType("System.String");
            SaleType.ColumnName = "SaleType";
            namesTable.Columns.Add(SaleType);

            DataColumn SurveyShift = new DataColumn();
            SurveyShift.DataType = System.Type.GetType("System.String");
            SurveyShift.ColumnName = "SurveyShift";
            namesTable.Columns.Add(SurveyShift);

            DataColumn FileGroup = new DataColumn();
            FileGroup.DataType = System.Type.GetType("System.String");
            FileGroup.ColumnName = "FileGroup";
            namesTable.Columns.Add(FileGroup);

            DataColumn EODFileID = new DataColumn();
            EODFileID.DataType = System.Type.GetType("System.Int32");
            EODFileID.ColumnName = "EODFileID";
            namesTable.Columns.Add(EODFileID);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTable.Columns.Add(srno);

            DataColumn InvoiceType = new DataColumn();
            InvoiceType.DataType = System.Type.GetType("System.String");
            InvoiceType.ColumnName = "InvoiceType";
            namesTable.Columns.Add(InvoiceType);

            //DataColumn Child = new DataColumn();
            //Child.DataType = System.Type.GetType("System.Int32");
            //Child.ColumnName = "Child";
            //namesTable.Columns.Add(Child);

            return namesTable;
        }
        private void gvbind()
        {
            DataTable table;
            table = MakeNamesTable();
            DataRow row;
            row = table.NewRow();
            row["SaleLink"] = "";
            row["PhysicalName"] = "";
            row["Description"] = "";
            row["SaleType"] = "";
            row["FileGroup"] = "";
            row["SurveyShift"] = "";
            row["EODFileID"] = 0;
            table.Rows.Add(row);
            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE  [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Chat'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvMisc"] = "1";
                    gvMisc.DataSource = srch;
                    gvMisc.DataBind();
                }
                else
                {
                    ViewState["_gvMisc"] = "0";
                    gvMisc.DataSource = table;
                    gvMisc.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }

        protected void gvMisc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvMisc.FooterRow.FindControl("fuMisc");
            if (e.CommandName == "MSaleDelete")
            {
                Label lblMiscFName = (Label)gvMisc.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblMiscFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Chat' AND [SaleLink]='" + lblMiscFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    gvbind();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void btnMiscAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvMisc.FooterRow.FindControl("fuMisc");
            TextBox txtDesc = (TextBox)gvMisc.FooterRow.FindControl("txtMiscDesc");
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Chat'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_CHAT" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_CHAT" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "MISCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate]) VALUES('Chat','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE  [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Chat'");
                                if (srch != null)
                                {
                                    gvMisc.DataSource = srch;
                                    gvMisc.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvMisc"] = "1";
                                    }
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                                //lblMsg.Text = "File Attached!!";
                                Session["imagename"] = file;
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }
    }
}