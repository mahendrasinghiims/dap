using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Data_Access;
using System.Data;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace IMS.EOD
{
    public partial class DepositAndLevies : System.Web.UI.Page
    {
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Request.QueryString["VId"] == null)
                {
                    if (Session["mRoleID"].ToString().Trim() == "1") txtApp1.ReadOnly = false;
                    btnSubmit.Style["display"] = "inline-block";
                    btnApproved.Style["display"] = "none";
                    btnReturn.Style["display"] = "none";
                    lblMsg.Text = "";
                    txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    if (Session["mDesig"].ToString().Trim() == "1")
                    {
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [DEO]='" + Session["EId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                    }
                    else
                    {
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + Session["SId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                    }
                    //Edit Sale
                    sql = "";
                    //sql = "SELECT *,Convert(varchar,[SaleDocDate],106) AS [DocDate] FROM [tbl_EODDeposite] WHERE [SaleType]='Sale' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                    sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[Discount],[Tax],[ContainerDeposite] FROM [tbl_EODDeposite]  WHERE [SaleDocDate]='" + txtDate.Text + "' AND [InitiateBy]='" + Session["EId"].ToString() + "' AND Status IS NULL";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            txtDis.Text = dt.Rows[0]["Discount"].ToString();
                            txtTax.Text = dt.Rows[0]["Tax"].ToString();
                            txtContainer.Text = dt.Rows[0]["ContainerDeposite"].ToString();

                            txtDocNo.Text = dt.Rows[0]["SaleDocId"].ToString();
                            btnSubmit.Style["display"] = "none";
                            btnUpdate.Style["display"] = "inline-block";
                        }
                        else
                        {
                            gvbind();
                            btnSubmit.Style["display"] = "inline-block";
                            btnUpdate.Style["display"] = "none";
                        }
                        dt.Dispose(); dt.Clear(); dt = null;
                    }
                    //End

                    //gvbind();
                    DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODFile] WHERE [SaleType]='Sale' AND [SaleDocId] IS NULL AND [InitDate]='" + txtDate.Text + "'");//='" + Request.QueryString["VId"].ToString() + "'");
                    if (srch != null)
                    {
                        gvUpload.DataSource = srch;
                        gvUpload.DataBind();
                        srch.Dispose(); srch.Clear(); srch = null;
                    }
                }
                else
                {
                    sql = "";
                    sql = "SELECT *,Convert(varchar,[SaleDocDate],106) AS [DocDate] FROM [tbl_EODDeposite] WHERE [SaleType]='Sale' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                    if (DataReader != null) DataReader.Close();
                    DataReader = db.ExecuteReader(CommandType.Text, sql);
                    if (DataReader.Read())
                    {
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + DataReader["SiteId"].ToString().Trim() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                        if (DataReader["Status"].ToString().Trim() == "0" && DataReader["App1"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                        {
                            txtApp1.ReadOnly = false;
                            btnSubmit.Style["display"] = "none";
                            btnApproved.Style["display"] = "inline-block";
                            btnReturn.Style["display"] = "inline-block";
                        }
                        else if (DataReader["Status"].ToString().Trim() == "2" && DataReader["App2"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                        {
                            txtApp2.ReadOnly = false;
                            btnSubmit.Style["display"] = "none";
                            btnApproved.Style["display"] = "inline-block";
                            btnReturn.Style["display"] = "inline-block";
                        }
                        else if (DataReader["Status"].ToString().Trim() == "3" && DataReader["App3"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                        {
                            txtApp3.ReadOnly = false;
                            btnSubmit.Style["display"] = "none";
                            btnApproved.Style["display"] = "inline-block";
                            btnReturn.Style["display"] = "inline-block";
                        }
                        ViewState["_Status"] = DataReader["Status"].ToString().Trim();
                        txtDocNo.Text = Request.QueryString["VId"].ToString();
                        txtDate.Text = DataReader["DocDate"].ToString();
                        txtInit.Text = DataReader["InitiateComment"].ToString();
                        txtApp1.Text = DataReader["App1Comment"].ToString();
                        txtApp2.Text = DataReader["App2Comment"].ToString();
                        txtApp3.Text = DataReader["App3Comment"].ToString();
                        txtDis.Text = DataReader["Discount"].ToString();
                        txtTax.Text = DataReader["Tax"].ToString();
                        txtContainer.Text = DataReader["ContainerDeposite"].ToString();
                        DataReader.Close();
                    }
                    DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODFile] WHERE [SaleType]='Sale' AND [SaleDocId] IS NULL AND [InitDate]='" + txtDate.Text + "'");//='" + Request.QueryString["VId"].ToString() + "'");
                    //DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODlink] where [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'");
                    if (srch != null)
                    {
                        gvUpload.DataSource = srch;
                        gvUpload.DataBind();
                        srch.Dispose(); srch.Clear(); srch = null;
                    }
                    //dvApp.Style["display"] = "inline-block";
                    //btnSubmit.Style["display"] = "none";
                    //btnApproved.Style["display"] = "inline-block";
                    //btnReturn.Style["display"] = "inline-block";
                }
            }
        }
        void gvbind()
        {
            sql = "";
            sql = "SELECT MAX(SNo)+1 AS DId FROM [tbl_EODDeposite]";
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtDocNo.Text = "DNL" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + DataReader[0].ToString();
                }
                else
                {
                    txtDocNo.Text = "DNL" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
                }
                DataReader.Close();
            }
            else
            {
                txtDocNo.Text = "DNL" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }
            txtDis.Text = ""; txtTax.Text = ""; txtContainer.Text = "";
            //sql = "";
            //sql = "SELECT *,'' [SoldQty],'' [SoldAmt],'' [ItemRedn],'' [Refund],'' [NetSale] FROM [tblFuelEOD] WHERE [Category]='Milk'";
            //DataTable dt = Query.ShowResult.FetchDataTable(sql);
            //if (dt != null)
            //{
            //    gvMilk.DataSource = dt;
            //    gvMilk.DataBind();
            //    dt.Dispose(); dt.Clear(); dt = null;
            //}
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtApp1.Text.Trim() == "")
            {
                lblMsg.Text = "Please Enter Comment...!";
                return;
            }
            contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                if (txtDis.Text.Trim() == "") txtDis.Text = "0.000";
                if (txtTax.Text.Trim() == "") txtTax.Text = "0.000";
                if (txtContainer.Text.Trim() == "") txtContainer.Text = "0.000";
                sql = "";
                sql = "INSERT INTO tbl_EODDeposite([SaleDocId],[SaleDocDate],[SaleType],[InitiateBy],[InitiateDate],[InitiateComment],[App1],[App2],[App3],[App4],[App5],[App1Comment],[Discount],[Tax],[ContainerDeposite],[CompId],[SiteId]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text.Trim() + "','DNS','" + Session["EId"].ToString() + "','" + DateTime.Now + "','','2','3','0','0','0','" + txtApp1.Text.Trim().Replace("'", "''") + "','" + txtDis.Text + "','" + txtTax.Text + "','" + txtContainer.Text + "','" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "')";
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();                
                foreach (GridViewRow rw2 in gvUpload.Rows)
                {
                    HiddenField hfUpload = (HiddenField)rw2.FindControl("hfUpload");
                    sql = "";
                    sql = "UPDATE [tbl_EODFile] SET [SaleDocId]='" + txtDocNo.Text + "',[SaleDocDate]='" + txtDate.Text + "' WHERE [SaleLink]='" + hfUpload.Value + "' AND [SaleType]='Sale'";
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                }
                tran.Commit();
                contran.Close();
                lblMsg.Text = "Successfully Saved";
            }
            catch
            {
                tran.Rollback();
                lblMsg.Text = "Error In Saving...!";
            }

        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (flUploadImage != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (flUploadImage.PostedFile != null)
                {
                    if (flUploadImage.PostedFile.FileName != "" && flUploadImage.PostedFile.FileName != null)
                    {
                        string imgType = flUploadImage.PostedFile.ContentType;
                        string imgName = flUploadImage.PostedFile.FileName.ToString();
                        if (imgName != "" && flUploadImage.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = flUploadImage.PostedFile.FileName.ToString().Substring(flUploadImage.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

                                file = (txtDocNo.Text).Replace("/", " ") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                flUploadImage.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text + "','Milk','" + file + "','" + imgName + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODlink] WHERE [SaleDocId]='" + txtDocNo.Text + "'");
                                if (srch != null)
                                {
                                    gvUpload.DataSource = srch;
                                    gvUpload.DataBind();
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                                lblMsg.Text = "File Attached!!";
                                Session["imagename"] = file;
                            }
                        }
                    }
                }
            }
            else
            {
                lblMsg.Text = "Please Browse the File...!";
            }
        }

        protected void DeleteCustomer(object sender, EventArgs e)
        {
            LinkButton lnkRemove = (LinkButton)sender;
            Query.ShowResult.DMLanguage("DELETE FROM [tbl_EODlink] WHERE [SaleLink]='" + lnkRemove.CommandName.ToString() + "'");

            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODlink] where [SaleDocId]='" + txtDocNo.Text + "'");
            if (srch != null)
            {
                gvUpload.DataSource = srch;
                gvUpload.DataBind();
                srch.Dispose(); srch.Clear(); srch = null;
            }

        }
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            if (ViewState["_Status"].ToString() == "2")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODDeposite] SET [Status]='3',App2Comment='" + txtApp2.Text.Trim().Replace("'", "''") + "',App2Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "3")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODDeposite] SET [Status]='7',App3Comment='" + txtApp3.Text.Trim().Replace("'", "''") + "',App3Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "4")
            {
                // Query.ShowResult.DMLanguage("UPDATE [tbl_EOD] SET [Status]='5',App4Comment='" + txtApp4.Text.Trim().Replace("'", "''") + "',App4Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'");
            }
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            if (ViewState["_Status"].ToString() == "12")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODDeposite] SET [Status]='12',App2Comment='" + txtApp2.Text.Trim().Replace("'", "''") + "',App2Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "13")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODDeposite] SET [Status]='13',App3Comment='" + txtApp3.Text.Trim().Replace("'", "''") + "',App3Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "14")
            {
                // Query.ShowResult.DMLanguage("UPDATE [tbl_EOD] SET [Status]='5',App4Comment='" + txtApp4.Text.Trim().Replace("'", "''") + "',App4Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'");
            }
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() != "" && txtDocNo.Text.Trim() != "")
            {
                sql = "";
                //sql = "SELECT *,Convert(varchar,[SaleDocDate],106) AS [DocDate] FROM [tbl_EODDeposite] WHERE [SaleType]='Sale' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[Discount],[Tax],[ContainerDeposite] FROM [tbl_EODDeposite]  WHERE [SaleDocDate]='" + txtDate.Text + "' AND [InitiateBy]='" + Session["EId"].ToString() + "' AND Status IS NULL";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtDis.Text = dt.Rows[0]["Discount"].ToString();
                        txtTax.Text = dt.Rows[0]["Tax"].ToString();
                        txtContainer.Text = dt.Rows[0]["ContainerDeposite"].ToString();

                        txtDocNo.Text = dt.Rows[0]["SaleDocId"].ToString();
                        btnSubmit.Style["display"] = "none";
                        btnUpdate.Style["display"] = "inline-block";
                    }
                    else
                    {
                        gvbind();
                        btnSubmit.Style["display"] = "inline-block";
                        btnUpdate.Style["display"] = "none";
                    }
                    dt.Dispose(); dt.Clear(); dt = null;
                }
            }
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtDocNo.Text.Trim() != "" && txtDate.Text.Trim() != "")
            {
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {
                    if (txtDis.Text.Trim() == "") txtDis.Text = "0.000";
                    if (txtTax.Text.Trim() == "") txtTax.Text = "0.000";
                    if (txtContainer.Text.Trim() == "") txtContainer.Text = "0.000";
                    sql = "";
                    sql = "UPDATE [tbl_EODDeposite] SET [Discount]='" + txtDis.Text + "',[Tax]='" + txtTax.Text + "',[ContainerDeposite]='" + txtContainer.Text + "' WHERE [SaleDocId]='" + txtDocNo.Text + "' AND [InitiateBy]='" + Session["EId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'";
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();

                    tran.Commit();
                    contran.Close();
                    lblMsg.Text = "Successfully Updated";
                }
                catch
                {
                    tran.Rollback();
                    lblMsg.Text = "Error In Updating...!";
                }
            }
            else
            {
                lblMsg.Text = "Please Enter Date and Sales Doc No...!";
            }
        }
    }
}