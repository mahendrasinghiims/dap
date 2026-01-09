using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD.Park
{
    public partial class EODPreperation_Park : System.Web.UI.Page
    {
        SqlDatabase db;
        static ArrayList arr = new ArrayList();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    txtDatePark.Text = Session["EODDt"].ToString(); //DateTime.Now.ToString("dd-MMM-yyyy");               
                    gvbind();
                    //DisableEnable();
                    rbclaim_SelectedIndexChanged(null, null);
                }
                else { Response.Redirect("../default.aspx"); }
                DisableEnable();
            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtDatePark.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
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
        protected void btnSaleAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvSale.FooterRow.FindControl("fuSale");
            TextBox txtDesc = (TextBox)gvSale.FooterRow.FindControl("txtSaleDesc");
            DropDownList ddlSale = (DropDownList)gvSale.FooterRow.FindControl("ddlSale");
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                string _shift = "";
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

                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Sale'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlSale.SelectedValue == "Shift Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_EOD_Shift_Report" + Path.GetExtension(fileName);// DateTime.Now.ToString("dd-MMM-yyyy")
                                            _shift = "Shift Report";
                                        }
                                        else if (ddlSale.SelectedValue == "Merchandise Sales")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Merchandise_Sales" + Path.GetExtension(fileName);
                                            _shift = "Merchandise Sales";
                                        }
                                        else if (ddlSale.SelectedValue == "Day Sheet Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Day_Sheet_Report" + Path.GetExtension(fileName);
                                            _shift = "Day Sheet Report";
                                        }
                                        else if (ddlSale.SelectedValue == "End Of Day Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_End_Of_Day_Report" + Path.GetExtension(fileName);
                                            _shift = "End Of Day Report";
                                        }
                                        else if (ddlSale.SelectedValue == "CarWash")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_CarWash_" + Path.GetExtension(fileName);
                                            _shift = "CarWash";
                                        }
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_EOD_Shift_Report" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        if (ddlSale.SelectedValue == "Shift Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_EOD_Shift_Report" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                            _shift = "Shift Report";
                                        }
                                        else if (ddlSale.SelectedValue == "Merchandise Sales")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Merchandise_Sales" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                            _shift = "Merchandise Sales";
                                        }
                                        else if (ddlSale.SelectedValue == "Day Sheet Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Day_Sheet_Report" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                            _shift = "Day Sheet Report";
                                        }
                                        else if (ddlSale.SelectedValue == "End Of Day Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_End_Of_Day_Report" + Path.GetExtension(fileName);
                                            _shift = "End Of Day Report";
                                        }
                                        else if (ddlSale.SelectedValue == "CarWash")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_CarWash_" + Path.GetExtension(fileName);
                                            _shift = "CarWash";
                                        }
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "SLHSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],FuelSale,CStore) VALUES('Sale','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + _shift + "','"+txtfuelAmt.Text+"','"+ txtTotalSaleAmt.Text+ "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Sale'");
                                if (srch != null)
                                {
                                    gvSale.DataSource = srch;
                                    gvSale.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvSale"] = "1";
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
        protected void btnAttachSurvey_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvFuelSurvey.FooterRow.FindControl("fuFuel");
            TextBox txtDesc = (TextBox)gvFuelSurvey.FooterRow.FindControl("txtSDesc");
            DropDownList ddlSurvey = (DropDownList)gvFuelSurvey.FooterRow.FindControl("ddlSurvey");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Fuel Survey'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Fuel_Survey" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Fuel_Survey" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "FSL"+DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],GeneralComment,FuelSale,CStore) VALUES('Fuel Survey','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + ddlSurvey.SelectedValue + "','" + txtGeneralComment.Text + "','"+txtfuelAmt.Text+"','"+txtTotalSaleAmt.Text+"')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Fuel Survey'");
                                if (srch != null)
                                {
                                    gvFuelSurvey.DataSource = srch;
                                    gvFuelSurvey.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvFuelSurvey"] = "1";
                                    }
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                                //lblMsg.Text = "File Attached!!";
                                //Session["imagename"] = file;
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
        protected void btnAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvFuelSale.FooterRow.FindControl("fuFuel");
            TextBox txtDesc = (TextBox)gvFuelSale.FooterRow.FindControl("txtDesc");
            DropDownList ddlFSale = (DropDownList)gvFuelSale.FooterRow.FindControl("ddlFSale");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Fuel'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlFSale.SelectedValue == "Veeder Root Report")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Veeder_Root_Report" + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "PDI - Fuel Tank Reading")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_PDI_Fuel_Tank_Reading " + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "Fuel Delivery")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Fuel_Delivery" + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "Fuel Sale Report")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Fuel_Sale_Report" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        if (ddlFSale.SelectedValue == "Veeder Root Report")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Veeder_Root_Report" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "PDI - Fuel Tank Reading")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_PDI_Fuel_Tank_Reading" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "Fuel Delivery")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Fuel_Delivery" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "Fuel Sale Report")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Fuel_Sale_Report" + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "FSL"+DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],FuelSale,CStore) VALUES('Fuel','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Fuel'");
                                if (srch != null)
                                {
                                    gvFuelSale.DataSource = srch;
                                    gvFuelSale.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvFuelSale"] = "1";
                                    }
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                                //lblMsg.Text = "File Attached!!";
                                //Session["imagename"] = file;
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
        protected void btnTAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvTobacco.FooterRow.FindControl("fuTobacco");
            TextBox txtDesc = (TextBox)gvTobacco.FooterRow.FindControl("txtTDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Tobacco'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Tobacco_Sale" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Tobacco_Sale" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "TSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],FuelSale,CStore) VALUES('Tobacco','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Tobacco'");
                                if (srch != null)
                                {
                                    gvTobacco.DataSource = srch;
                                    gvTobacco.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvTobacco"] = "1";
                                    }
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                                //lblMsg.Text = "File Attached!!";
                                //Session["imagename"] = file;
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
        protected void btnLottoAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvLotto.FooterRow.FindControl("fuLotto");
            TextBox txtDesc = (TextBox)gvLotto.FooterRow.FindControl("txtLottoDesc");
            DropDownList ddlLSale = (DropDownList)gvLotto.FooterRow.FindControl("ddlLSale");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Lotto'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_" + (ddlLSale.SelectedValue).Replace(" ", "_") + "_" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_" + (ddlLSale.SelectedValue).Replace(" ", "_") + "_" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "LTSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],SurveyShift,FuelSale,CStore) VALUES('Lotto','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + ddlLSale.SelectedValue + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Lotto'");
                                if (srch != null)
                                {
                                    gvLotto.DataSource = srch;
                                    gvLotto.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvLotto"] = "1";
                                    }
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                                //lblMsg.Text = "File Attached!!";
                                //Session["imagename"] = file;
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
        protected void btnMilkAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvMilk.FooterRow.FindControl("fuMilk");
            TextBox txtDesc = (TextBox)gvMilk.FooterRow.FindControl("txtMilkDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Milk'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Milk_Sale" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Milk_Sale" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "MLKSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],FuelSale,CStore) VALUES('Milk','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Milk'");
                                if (srch != null)
                                {
                                    gvMilk.DataSource = srch;
                                    gvMilk.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvMilk"] = "1";
                                    }
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                                //lblMsg.Text = "File Attached!!";
                                //Session["imagename"] = file;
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
        protected void btnWWFAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvWWF.FooterRow.FindControl("fuWWF");
            TextBox txtDesc = (TextBox)gvWWF.FooterRow.FindControl("txtWWFDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='WWF'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_WWF_Sale" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_WWF_Sale" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "WWFSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='WWF'");
                                if (srch != null)
                                {
                                    gvWWF.DataSource = srch;
                                    gvWWF.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvWWF"] = "1";
                                    }
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                                //lblMsg.Text = "File Attached!!";
                                //Session["imagename"] = file;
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
        protected void btnGCAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvGiftCard.FooterRow.FindControl("fuGC");
            TextBox txtDesc = (TextBox)gvGiftCard.FooterRow.FindControl("txtGCDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Gift Card'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Gift_Card" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Gift_Card" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "GCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],FuelSale,CStore) VALUES('Gift Card','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Gift Card'");
                                if (srch != null)
                                {
                                    gvGiftCard.DataSource = srch;
                                    gvGiftCard.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvGiftCard"] = "1";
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
        protected void btnPCAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvPhoneCard.FooterRow.FindControl("fuPC");
            TextBox txtDesc = (TextBox)gvPhoneCard.FooterRow.FindControl("txtPCDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Phone Card'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = txtDatePark.Text.Trim() + "_Phone_Card" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = txtDatePark.Text.Trim() + "_Phone_Card" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "PCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],FuelSale,CStore) VALUES('Phone Card','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Phone Card'");
                                if (srch != null)
                                {
                                    gvPhoneCard.DataSource = srch;
                                    gvPhoneCard.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvPhoneCard"] = "1";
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
        protected void btnMiscAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Misc'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_MISC" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_MISC" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "MISCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],FuelSale,CStore) VALUES('Misc','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Misc'");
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
        protected void btnSkipSaleAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvSkipSale.FooterRow.FindControl("fuSkipSale");
            TextBox txtDesc = (TextBox)gvSkipSale.FooterRow.FindControl("txtSkipSaleDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='SkipSale'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_SKIP_SALE_REPORT" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_SKIP_SALE_REPORT" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "MISCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],FuelSale,CStore) VALUES('SkipSale','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='SkipSale'");
                                if (srch != null)
                                {
                                    gvSkipSale.DataSource = srch;
                                    gvSkipSale.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvSkipSale"] = "1";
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
        protected void btnBullaochAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvBullaoch.FooterRow.FindControl("fuBullaoch");
            TextBox txtDesc = (TextBox)gvBullaoch.FooterRow.FindControl("txtBullaochDesc");
            DropDownList ddlBulloachSale = (DropDownList)gvBullaoch.FooterRow.FindControl("ddlBulloachSale");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Bulloach'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlBulloachSale.SelectedValue == "PDI - Bulloach Components")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_PDI_Bulloach_Components" + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI - Bulloach Sales Summary")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_PDI_Bulloach_Sales_Summary" + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI - Skip the Dishes")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_PDI_Skip_the_Dishes" + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI – Calculations")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_PDI_Calculations" + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI – Other")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_PDI_Other" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        if (ddlBulloachSale.SelectedValue == "PDI - Bulloach Components")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_PDI_Bulloach_Components" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI - Bulloach Sales Summary")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_PDI_Bulloach_Sales_Summary" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI - Skip the Dishes")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_PDI_Skip_the_Dishes" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI – Calculations")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_PDI_Calculations" + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI – Other")
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_PDI_Other" + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "MISCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],FuelSale,CStore) VALUES('Bulloach','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Bulloach'");
                                if (srch != null)
                                {
                                    gvBullaoch.DataSource = srch;
                                    gvBullaoch.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvBullaoch"] = "1";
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
        protected void btnInvAttach_Click(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvInv.FooterRow.FindControl("fuInv");
            TextBox txtDesc = (TextBox)gvInv.FooterRow.FindControl("txtInvDesc");
            TextBox txtFileGroup = (TextBox)gvInv.FooterRow.FindControl("txtFileGroup");
            DropDownList ddlInvoiceType = (DropDownList)gvInv.FooterRow.FindControl("ddlInvoiceType");
            CheckBoxList chkInvoiceType = (CheckBoxList)gvInv.FooterRow.FindControl("chkInvoiceType");

            string str = "";
            if (Session["FileGroup"] != null)
            {
                if (txtFileGroup.Text != "")
                {
                    if (Convert.ToInt32(Session["FileGroup"]) != Convert.ToInt32(txtFileGroup.Text))
                    {
                        Session["FileGroup"] = txtFileGroup.Text;
                        Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    }
                }
            }
            else
            {
                if (txtFileGroup.Text != null && txtFileGroup.Text != "")
                {
                    Session["FileGroup"] = txtFileGroup.Text;
                    Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                }
            }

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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlInvoiceType.SelectedValue == "Purchase/Invoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Purchases_Invoices" + Path.GetExtension(fileName);
                                        }
                                        else if (ddlInvoiceType.SelectedValue == "CreditInvoice")
                                        { file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Credit_Invoice" + Path.GetExtension(fileName); }
                                        else if (ddlInvoiceType.SelectedValue == "ReturnInvoice")
                                        { file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Return_Invoice" + Path.GetExtension(fileName); }
                                        else if (ddlInvoiceType.SelectedValue == "OtherInvoice")
                                        { file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Other_Invoice" + Path.GetExtension(fileName); }
                                    }
                                    else
                                    {
                                        if (ddlInvoiceType.SelectedValue == "Purchase/Invoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Purchases_Invoices" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlInvoiceType.SelectedValue == "CreditInvoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Credit_Invoice" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlInvoiceType.SelectedValue == "ReturnInvoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Return_Invoice" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlInvoiceType.SelectedValue == "OtherInvoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Other_Invoice" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "INVSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                if (Session["FileGroupnumber"] != null && txtFileGroup.Text != "")
                                {

                                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[FileGroup],[FileGroupNumber],[SurveyShift],FuelSale,CStore) VALUES('" + ddlInvoiceType.SelectedValue + "','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "'," + txtFileGroup.Text + ",'" + Session["FileGroupnumber"].ToString() + "','" + ddlInvoiceType.SelectedItem + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");


                                }
                                else
                                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],FuelSale,CStore) VALUES('" + ddlInvoiceType.SelectedValue + "','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + ddlInvoiceType.SelectedItem + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType] IN('Purchase/Invoice','ReturnInvoice','OtherInvoice')");
                                if (srch != null)
                                {
                                    gvInv.DataSource = srch;
                                    gvInv.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvInv"] = "1";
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
        protected void btnCreditInvAttach_Click(object sender, EventArgs e)
        {
            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvCreditInv.FooterRow.FindControl("fuCreInv");
            TextBox txtDesc = (TextBox)gvCreditInv.FooterRow.FindControl("txtInvDesc");
            TextBox txtFileGroup = (TextBox)gvCreditInv.FooterRow.FindControl("txtFileGroup");
            DropDownList ddlInvoiceType = (DropDownList)gvCreditInv.FooterRow.FindControl("ddlInvoiceType");
            CheckBoxList chkInvoiceType = (CheckBoxList)gvCreditInv.FooterRow.FindControl("chkInvoiceType");

            string str = "";
            if (Session["FileGroup"] != null)
            {
                if (txtFileGroup.Text != "")
                {
                    if (Convert.ToInt32(Session["FileGroup"]) != Convert.ToInt32(txtFileGroup.Text))
                    {
                        Session["FileGroup"] = txtFileGroup.Text;
                        Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    }
                }
            }
            else
            {
                if (txtFileGroup.Text != null && txtFileGroup.Text != "")
                {
                    Session["FileGroup"] = txtFileGroup.Text;
                    Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                }
            }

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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlInvoiceType.SelectedValue == "CreditInvoice")
                                        { file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Credit_Invoice" + Path.GetExtension(fileName); }

                                    }
                                    else
                                    {
                                        if (ddlInvoiceType.SelectedValue == "CreditInvoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Credit_Invoice" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "INVSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                if (Session["FileGroupnumber"] != null && txtFileGroup.Text != "")
                                {

                                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[FileGroup],[FileGroupNumber],[SurveyShift],FuelSale,CStore) VALUES('" + ddlInvoiceType.SelectedValue + "','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "'," + txtFileGroup.Text + ",'" + Session["FileGroupnumber"].ToString() + "','" + ddlInvoiceType.SelectedItem + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");


                                }
                                else
                                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],FuelSale,CStore) VALUES('" + ddlInvoiceType.SelectedValue + "','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + ddlInvoiceType.SelectedItem + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType] IN('CreditInvoice')");
                                if (srch != null)
                                {
                                    gvCreditInv.DataSource = srch;
                                    gvCreditInv.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvCreditInv"] = "1";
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
        protected void btnBDAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvBankDrops.FooterRow.FindControl("fuBD");
            TextBox txtDesc = (TextBox)gvBankDrops.FooterRow.FindControl("txtBDDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Bank Drops'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Bank_Drops" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_Bank_Drops" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "BDSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],FuelSale,CStore) VALUES('Bank Drops','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Bank Drops'");
                                if (srch != null)
                                {
                                    gvBankDrops.DataSource = srch;
                                    gvBankDrops.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvBankDrops"] = "1";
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
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            if (txtTotalSaleAmt.Text.Trim() == "" || txtfuelAmt.Text.Trim() == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Merchandise Amount and Fuel Sale Amount...!');", true);
                return;
            }
            if (!cbRemarks.Checked)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Sorry : You did not declare that all relevant documents have been scanned and placed on cloud for Data Entry...!');", true);
                return;
            }
            string _cbRemark = "0", _cbStruck = "0";
            if (cbRemarks.Checked)
            {
                _cbRemark = "1";
            }
            if (cbStuck.Checked)
            {
                _cbStruck = "1";
            }
            //if (!cbStuck.Checked)
            //{
            if (!cbNoSaleEOD.Checked)
            {
                if (ViewState["_gvSale"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of EOD Reconciliation/Item level Sales/price Override Report');", true);
                    return;
                }
            }
            //if (!cbFSurvey.Checked)
            //{
            //    if (ViewState["_gvFuelSurvey"].ToString().Trim() == "0")
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Fuel Survey');", true);
            //        return;
            //    }
            //}
            if (!cbFuel.Checked)
            {
                if (ViewState["_gvFuelSale"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Fuel Sale/Tank Variance/Delivery');", true);
                    return;
                }
            }
            if (!cbTSale.Checked)
            {
                if (ViewState["_gvTobacco"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Tobacco Sale');", true);
                    return;
                }
            }
            if (!cbLottoSale.Checked)
            {
                if (ViewState["_gvLotto"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Lotto Sale');", true);
                    return;
                }
            }
            if (!cbMilkSale.Checked)
            {
                if (ViewState["_gvMilk"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Milk Sale');", true);
                    return;
                }
            }
            if (!cbWWF.Checked)
            {
                if (ViewState["_gvWWF"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of WWF');", true);
                    return;
                }
            }
            if (!cbGCard.Checked)
            {
                if (ViewState["_gvGiftCard"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Gift Card');", true);
                    return;
                }
            }
            if (!cbPCard.Checked)
            {
                if (ViewState["_gvPhoneCard"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Phone Card');", true);
                    return;
                }
            }
            //if (!cbPurchInv.Checked)
            //{
            //    if (ViewState["_gvInv"].ToString().Trim() == "0")
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of ');", true);
            //        return;
            //    }
            //}
            if (!cbBankDrop.Checked)
            {
                if (ViewState["_gvBankDrops"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Bank Drops');", true);
                    return;
                }
            }
            if (!cbMisc.Checked)
            {
                if (ViewState["_gvMisc"].ToString().Trim() == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Misc');", true);
                    return;
                }
            }
            //if (!cbSkipSale.Checked)
            //{
            //    if (ViewState["_gvSkipSale"].ToString().Trim() == "0")
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please attach the file of Misc');", true);
            //        return;
            //    }
            //}
            //}
            if (Query.ShowResult.DMLanguage("EXEC usp_InsertUpdateEOD '" + txtfuelAmt.Text.Trim() + "','" + txtTotalSaleAmt.Text.Trim() + "','" + _cbRemark + "','" + _cbStruck + "','" + txtGeneralComment.Text + "','" + Convert.ToDateTime(txtDatePark.Text).ToString("yyyy-MM-dd") + "','" + Session["EId"].ToString() + "'"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('File Saved.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
            }
        }
        void gvbind()
        {
            DataTable srch = null;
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
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Sale'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvSale"] = "1";
                    gvSale.DataSource = srch;
                    gvSale.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                    txtGeneralComment.Text = srch.Rows[0]["GeneralComment"].ToString();
                }
                else
                {
                    ViewState["_gvSale"] = "0";
                    gvSale.DataSource = table;
                    gvSale.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }

            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Fuel Survey'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvFuelSurvey"] = "1";
                    gvFuelSurvey.DataSource = srch;
                    gvFuelSurvey.DataBind();
                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvFuelSurvey"] = "0";
                    gvFuelSurvey.DataSource = table;
                    gvFuelSurvey.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }

            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Fuel'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvFuelSale"] = "1";
                    gvFuelSale.DataSource = srch;
                    gvFuelSale.DataBind();
                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvFuelSale"] = "0";
                    gvFuelSale.DataSource = table;
                    gvFuelSale.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Tobacco'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvTobacco"] = "1";
                    gvTobacco.DataSource = srch;
                    gvTobacco.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvTobacco"] = "0";
                    gvTobacco.DataSource = table;
                    gvTobacco.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Lotto'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvLotto"] = "1";
                    gvLotto.DataSource = srch;
                    gvLotto.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvLotto"] = "0";
                    gvLotto.DataSource = table;
                    gvLotto.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Milk'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvMilk"] = "1";
                    gvMilk.DataSource = srch;
                    gvMilk.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvMilk"] = "0";
                    gvMilk.DataSource = table;
                    gvMilk.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='WWF'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvWWF"] = "1";
                    gvWWF.DataSource = srch;
                    gvWWF.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvWWF"] = "0";
                    gvWWF.DataSource = table;
                    gvWWF.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }

            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Gift Card'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvGiftCard"] = "1";
                    gvGiftCard.DataSource = srch;
                    gvGiftCard.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvGiftCard"] = "0";
                    gvGiftCard.DataSource = table;
                    gvGiftCard.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Phone Card'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvPhoneCard"] = "1";
                    gvPhoneCard.DataSource = srch;
                    gvPhoneCard.DataBind();

                    txtfuelAmt.Text = srch.Rows[0]["FuelSale"].ToString();
                    txtTotalSaleAmt.Text = srch.Rows[0]["CStore"].ToString();
                }
                else
                {
                    ViewState["_gvPhoneCard"] = "0";
                    gvPhoneCard.DataSource = table;
                    gvPhoneCard.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Misc'");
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
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='EFT'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gveft"] = "1";
                    gvEFT.DataSource = srch;
                    gvEFT.DataBind();
                }
                else
                {
                    ViewState["_gveft"] = "0";
                    gvEFT.DataSource = table;
                    gvEFT.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='SkipSale'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvSkipSale"] = "1";
                    gvSkipSale.DataSource = srch;
                    gvSkipSale.DataBind();
                }
                else
                {
                    ViewState["_gvSkipSale"] = "0";
                    gvSkipSale.DataSource = table;
                    gvSkipSale.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Bulloach'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvBullaoch"] = "1";
                    gvBullaoch.DataSource = srch;
                    gvBullaoch.DataBind();
                }
                else
                {
                    ViewState["_gvBullaoch"] = "0";
                    gvBullaoch.DataSource = table;
                    gvBullaoch.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType] IN('Purchase/Invoice','ReturnInvoice','OtherInvoice')");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvInv"] = "1";
                    gvInv.DataSource = srch;
                    gvInv.DataBind();
                }
                else
                {
                    ViewState["_gvInv"] = "0";
                    gvInv.DataSource = table;
                    gvInv.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType] IN('CreditInvoice')");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvCreditInv"] = "1";
                    gvCreditInv.DataSource = srch;
                    gvCreditInv.DataBind();
                }
                else
                {
                    ViewState["_gvCreditInv"] = "0";
                    gvCreditInv.DataSource = table;
                    gvCreditInv.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Bank Drops'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvBankDrops"] = "1";
                    gvBankDrops.DataSource = srch;
                    gvBankDrops.DataBind();
                }
                else
                {
                    ViewState["_gvBankDrops"] = "0";
                    gvBankDrops.DataSource = table;
                    gvBankDrops.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='Physical'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvPhysical"] = "1";
                    gvPhysical.DataSource = srch;
                    gvPhysical.DataBind();
                }
                else
                {
                    ViewState["_gvPhysical"] = "0";
                    gvPhysical.DataSource = table;
                    gvPhysical.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }
        protected void txtDatePark_TextChanged(object sender, EventArgs e)
        {
            gvbind();
        }
        protected void gvMisc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvMisc.FooterRow.FindControl("fuMisc");
            if (e.CommandName == "MSaleDelete")
            {
                Label lblMiscFName = (Label)gvMisc.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblMiscFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Misc' AND [SaleLink]='" + lblMiscFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        protected void gvSkipSale_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvSkipSale.FooterRow.FindControl("fuSkipSale");
            if (e.CommandName == "MSaleDelete")
            {
                Label lblMiscFName = (Label)gvSkipSale.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblSkipSaleFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='SkipSale' AND [SaleLink]='" + lblMiscFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        protected void gvBullaoch_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvBullaoch.FooterRow.FindControl("fuBullaoch");
            if (e.CommandName == "MSaleDelete")
            {
                Label lblBullaochFName = (Label)gvBullaoch.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblBullaochFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Bulloach' AND [SaleLink]='" + lblBullaochFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        protected void gvBankDrops_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvBankDrops.FooterRow.FindControl("fuBD");
            if (e.CommandName == "BDSaleDelete")
            {
                Label lblBDFName = (Label)gvBankDrops.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblBDFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Bank Drops' AND [SaleLink]='" + lblBDFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        protected void gvInv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvInv.FooterRow.FindControl("fuInv");
            if (e.CommandName == "PISaleDelete")
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                Label lblInvFName = (Label)gvInv.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblInvFName");
                Label lblEodfile = (Label)gvInv.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEodfile");
                string sql = "";
                sql = "SELECT * FROM tbl_Invoice WHERE EODFileID='" + lblEodfile.Text + "' AND SiteId='" + Session["SId"].ToString() + "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                /////////////----------------
                sql = "SELECT * FROM Tbl_ReturnInventory WHERE EODFileID='" + lblEodfile.Text + "' AND SiteCode='" + Session["SId"].ToString() + "'";
                DataTable dtReturnInvoice = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Invoice Submitted,Please delete invoice frist.');", true);
                    return;
                }
                else if (dtReturnInvoice.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Invoice Submitted,Please delete invoice frist.');", true);
                    return;
                }
                else
                {
                    sql = "DELETE FROM [tbl_EODFile] WHERE [EODFileID]=" + lblEodfile.Text;
                    if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                        gvbind();
                        Session["FileGroupnumber"] = null;
                        Session["FileGroup"] = null;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                        return;
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvCreditInv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvCreditInv.FooterRow.FindControl("fuCreInv");
            if (e.CommandName == "CPISaleDelete")
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                Label lblInvFName = (Label)gvCreditInv.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblInvFName");
                Label lblEodfile = (Label)gvCreditInv.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEodfile");
                string sql = "";
                sql = "SELECT * FROM tbl_Invoice WHERE EODFileID='" + lblEodfile.Text + "' AND SiteId='" + Session["SId"].ToString() + "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);

                sql = "SELECT * FROM Tbl_InvoiceShortageSettlement WHERE EODFileID='" + lblEodfile.Text + "' AND SiteCode='" + Session["SId"].ToString() + "'";
                DataTable dtCreditInvoice = Query.ShowResult.FetchDataTable(sql);

                if (dt.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Invoice Submitted,Please delete invoice frist.');", true);
                    return;
                }
                else if (dtCreditInvoice.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This Invoice Submitted,Please delete invoice frist.');", true);
                    return;
                }
                else
                {
                    sql = "DELETE FROM [tbl_EODFile] WHERE [EODFileID]=" + lblEodfile.Text;
                    if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                        gvbind();
                        Session["FileGroupnumber"] = null;
                        Session["FileGroup"] = null;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                        return;
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file!');", true);
            }
        }
        protected void gvPhoneCard_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvPhoneCard.FooterRow.FindControl("fuSale");
            if (e.CommandName == "PCSaleDelete")
            {
                Label lblPCFName = (Label)gvPhoneCard.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPCFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Phone Card' AND [SaleLink]='" + lblPCFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        protected void gvGiftCard_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvGiftCard.FooterRow.FindControl("fuGC");
            if (e.CommandName == "GCSaleDelete")
            {
                Label lblGCFName = (Label)gvGiftCard.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblGCFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Gift Card' AND [SaleLink]='" + lblGCFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        protected void gvWWF_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvWWF.FooterRow.FindControl("fuWWF");
            if (e.CommandName == "WWFSaleDelete")
            {
                Label lblWWFFName = (Label)gvWWF.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblWWFFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='WWF' AND [SaleLink]='" + lblWWFFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        protected void gvMilk_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvMilk.FooterRow.FindControl("fuMilk");
            if (e.CommandName == "MSSaleDelete")
            {
                Label lblMilkFName = (Label)gvMilk.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblMilkFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Milk' AND [SaleLink]='" + lblMilkFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        protected void gvLotto_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvLotto.FooterRow.FindControl("fuLotto");
            if (e.CommandName == "LSSaleDelete")
            {
                Label lblLotoFName = (Label)gvLotto.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblLotoFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Lotto' AND [SaleLink]='" + lblLotoFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        protected void gvTobacco_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvTobacco.FooterRow.FindControl("fuTobacco");
            if (e.CommandName == "TSSaleDelete")
            {
                Label lblTFName = (Label)gvTobacco.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblTFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Tobacco' AND [SaleLink]='" + lblTFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        protected void gvFuelSale_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvFuelSale.FooterRow.FindControl("fuFuel");
            if (e.CommandName == "FTDSaleDelete")
            {
                Label lblFuelFName = (Label)gvFuelSale.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblFuelFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Fuel' AND [SaleLink]='" + lblFuelFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        protected void gvFuelSurvey_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CMDAttachSurvey")
            {
                FileUpload fu = (FileUpload)gvFuelSurvey.FooterRow.FindControl("fuFuel");
                if (fu.FileName.ToString() != "")
                {

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file');", true);
                    return;
                }
            }
            if (e.CommandName == "CMDSurveyDelete")
            {
                Label lblFuelSFName = (Label)gvFuelSurvey.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblFuelSFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Fuel Survey' AND [SaleLink]='" + lblFuelSFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        }
        protected void gvSale_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvSale.FooterRow.FindControl("fuSale");
            if (e.CommandName == "CMDSaleAttach")
            {
                if (fu.FileName.ToString() != "")
                {

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please upload file');", true);
                    return;
                }
            }
            if (e.CommandName == "CMDSaleDelete")
            {
                Label lblSaleFName = (Label)gvSale.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblSaleFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Sale' AND [SaleLink]='" + lblSaleFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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
        }
        protected void rbclaim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rbclaim.SelectedValue == "2")
            {
                invoice.Style["pointer-events"] = "none";
            }
            else
            { invoice.Style["pointer-events"] = "pointer"; }
        }
        protected void gvPhysical_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "PhyDelete")
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                Label lblEodfile = (Label)gvPhysical.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPhyEodfile");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [EODFileID]=" + lblEodfile.Text;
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
        protected void btnPhysiaclCounting_Click(object sender, EventArgs e)
        {
            FileUpload fu = (FileUpload)gvPhysical.FooterRow.FindControl("fuPhysical");
            TextBox txtDesc = (TextBox)gvPhysical.FooterRow.FindControl("txtPhysiaclDesc");
            DropDownList ddlShift = (DropDownList)gvPhysical.FooterRow.FindControl("ddlShift");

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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT TOP(1) [EODFileID] FROM [tbl_EODFile] ORDER BY EODFileID DESC");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlShift.SelectedValue == "Purchase/Invoice")
                                        {
                                            file = txtDatePark.Text.Trim() + "_Purchases_Invoices" + Path.GetExtension(fileName);
                                        }
                                        else if (ddlShift.SelectedValue == "Shift1")
                                        { file = txtDatePark.Text.Trim() + "_Shift_1_" + Path.GetExtension(fileName); }
                                        else if (ddlShift.SelectedValue == "Shift2")
                                        { file = txtDatePark.Text.Trim() + "_Shift_2_" + Path.GetExtension(fileName); }
                                        else if (ddlShift.SelectedValue == "Shift3")
                                        { file = txtDatePark.Text.Trim() + "_Shift_3_" + Path.GetExtension(fileName); }
                                    }
                                    else
                                    {
                                        if (ddlShift.SelectedValue == "Shift1")
                                        {
                                            file = txtDatePark.Text.Trim() + "_Shift_1_" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlShift.SelectedValue == "Shift2")
                                        {
                                            file = txtDatePark.Text.Trim() + "_Shift_2_" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlShift.SelectedValue == "Shift3")
                                        {
                                            file = txtDatePark.Text.Trim() + "_Shift_3_" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],FuelSale,CStore) VALUES('Physical','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + ddlShift.SelectedItem + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType] IN('Physical')");
                                if (srch != null)
                                {
                                    gvPhysical.DataSource = srch;
                                    gvPhysical.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gvInv"] = "1";
                                    }
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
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

        protected void gveft_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvEFT.FooterRow.FindControl("fueft");
            if (e.CommandName == "MeftDelete")
            {
                Label lbleftFName = (Label)gvEFT.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lbleftFName");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='EFT' AND [SaleLink]='" + lbleftFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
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

        protected void btneftAttach_Click(object sender, EventArgs e)
        {
            if (txtDatePark.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvEFT.FooterRow.FindControl("fueft");
            TextBox txtDesc = (TextBox)gvEFT.FooterRow.FindControl("txteftDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='EFT'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_EFT" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDatePark.Text.Trim() + "_EFT" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "MISCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],FuelSale,CStore) VALUES('EFT','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDatePark.Text + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDatePark.Text + "' AND [SaleType]='EFT'");
                                if (srch != null)
                                {
                                    gvEFT.DataSource = srch;
                                    gvEFT.DataBind();
                                    if (srch.Rows.Count > 0)
                                    {
                                        ViewState["_gveft"] = "1";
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