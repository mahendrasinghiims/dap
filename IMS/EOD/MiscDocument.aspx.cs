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
    public partial class MiscDocument : System.Web.UI.Page
    {
        SqlDatabase db;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["SId"] != null)
                {
                    Query.FillDDNon(ddlType, "SELECT ID,Name FROM [tbl_EODType] ORDER BY [order] asc", "Name", "ID");
                    ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                    txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    FillGrid();
                }
                else
                {
                    Response.Redirect("../Default.aspx");
                }
            }
        }
        private void FillGrid()
        {
            //Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            //if (Session["EODDt"] != null)
            //{
            //    string dt = Session["EODDt"].ToString();
            //    txtDate.Text = Session["EODDt"].ToString();
            //}
            //else if (Request.QueryString["Date"] != null)
            //{
            //    txtDate.Text = Request.QueryString["Date"].ToString();
            //}
            //else if (Session["DEODt"] != null)
            //{
            //    txtDate.Text = Session["DEODt"].ToString();
            //}
            //else
            //{
            //    txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            //}
            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' and initBy='" + Session["EId"].ToString() + "' AND DocDirect IN(1,2)");
            if (srch != null && srch.Rows.Count > 0)
            {
                gvMisc.DataSource = srch;
                gvMisc.DataBind();
            }
            else
            {
                DataTable namesTable = new DataTable("Names");
                DataColumn SaleLink = new DataColumn();
                SaleLink.DataType = System.Type.GetType("System.String");
                SaleLink.ColumnName = "SaleLink";
                namesTable.Columns.Add(SaleLink);

                DataColumn EODFileID = new DataColumn();
                EODFileID.DataType = System.Type.GetType("System.String");
                EODFileID.ColumnName = "EODFileID";
                namesTable.Columns.Add(EODFileID);

                DataColumn PhysicalName = new DataColumn();
                PhysicalName.DataType = System.Type.GetType("System.String");
                PhysicalName.ColumnName = "PhysicalName";
                namesTable.Columns.Add(PhysicalName);

                DataRow row;
                row = namesTable.NewRow();
                row["SaleLink"] = "";
                row["PhysicalName"] = "";
                row["EODFileID"] = "0";
                namesTable.Rows.Add(row);

                gvMisc.DataSource = namesTable;
                gvMisc.DataBind();
            }
        }

        protected void ddlSale_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillGrid();
        }
        

        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlType.SelectedValue == "1")
            {
                pnl1.Visible = true;
                pnl2.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
            }
            else if (ddlType.SelectedValue == "2")
            {
                pnl2.Visible = true;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
            }
            else if (ddlType.SelectedValue == "3")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = true;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
            }
            else if (ddlType.SelectedValue == "4")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = true;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
            }
            else if (ddlType.SelectedValue == "5")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = true;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
            }
            else if (ddlType.SelectedValue == "6")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = true;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
            }
            else if (ddlType.SelectedValue == "7")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = true;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = false;
            }
            else if (ddlType.SelectedValue == "8")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = true;
                pnl9.Visible = false;
                pnl10.Visible = false;
            }
            else if (ddlType.SelectedValue == "9")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = true;
                pnl10.Visible = false;
            }
            else if (ddlType.SelectedValue == "10")
            {
                pnl2.Visible = false;
                pnl1.Visible = false;
                pnl3.Visible = false;
                pnl4.Visible = false;
                pnl5.Visible = false;
                pnl6.Visible = false;
                pnl7.Visible = false;
                pnl8.Visible = false;
                pnl9.Visible = false;
                pnl10.Visible = true;
            }
        }
        protected void btnSaleAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            TextBox txtDesc = (TextBox)gvMisc.FooterRow.FindControl("txtSaleDesc");
            //DropDownList ddlSale = (DropDownList)gvMisc.FooterRow.FindControl("ddlSale");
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

                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Sale'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlSale.SelectedValue == "Shift Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_EOD_Shift_Report" + Path.GetExtension(fileName);// DateTime.Now.ToString("dd-MMM-yyyy")
                                            _shift = "Shift Report";
                                        }
                                        else if (ddlSale.SelectedValue == "Merchandise Sales")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Merchandise_Sales" + Path.GetExtension(fileName);
                                            _shift = "Merchandise Sales";
                                        }
                                        else if (ddlSale.SelectedValue == "Day Sheet Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Day_Sheet_Report" + Path.GetExtension(fileName);
                                            _shift = "Day Sheet Report";
                                        }
                                        else if (ddlSale.SelectedValue == "End Of Day Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_End_Of_Day_Report" + Path.GetExtension(fileName);
                                            _shift = "End Of Day Report";
                                        }
                                        else if (ddlSale.SelectedValue == "CarWash")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_CarWash_" + Path.GetExtension(fileName);
                                            _shift = "CarWash";
                                        }
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_EOD_Shift_Report" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        if (ddlSale.SelectedValue == "Shift Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_EOD_Shift_Report" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                            _shift = "Shift Report";
                                        }
                                        else if (ddlSale.SelectedValue == "Merchandise Sales")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Merchandise_Sales" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                            _shift = "Merchandise Sales";
                                        }
                                        else if (ddlSale.SelectedValue == "Day Sheet Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Day_Sheet_Report" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                            _shift = "Day Sheet Report";
                                        }
                                        else if (ddlSale.SelectedValue == "End Of Day Report")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_End_Of_Day_Report" + Path.GetExtension(fileName);
                                            _shift = "End Of Day Report";
                                        }
                                        else if (ddlSale.SelectedValue == "CarWash")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_CarWash_" + Path.GetExtension(fileName);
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
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],DocDirect) VALUES('Sale','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + _shift + "',1)");
                                FillGrid();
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
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvFuelSale.FooterRow.FindControl("txtDesc");
            //DropDownList ddlFSale = (DropDownList)gvFuelSale.FooterRow.FindControl("ddlFSale");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Fuel'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlFSale.SelectedValue == "Veeder Root Report")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Veeder_Root_Report" + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "PDI - Fuel Tank Reading")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Fuel_Tank_Reading " + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "Fuel Delivery")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Delivery" + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "Fuel Sale Report")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Sale_Report" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        if (ddlFSale.SelectedValue == "Veeder Root Report")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Veeder_Root_Report" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "PDI - Fuel Tank Reading")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Fuel_Tank_Reading" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "Fuel Delivery")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Delivery" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        else if (ddlFSale.SelectedValue == "Fuel Sale Report")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Sale_Report" + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "FSL"+DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Fuel','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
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
        //protected void btnAttach_Click(object sender, EventArgs e)
        //{
        //    if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
        //    FileUpload fu = (FileUpload)gvFuelSale.FooterRow.FindControl("fuFuel");
        //    TextBox txtDesc = (TextBox)gvFuelSale.FooterRow.FindControl("txtDesc");
        //    DropDownList ddlFSale = (DropDownList)gvFuelSale.FooterRow.FindControl("ddlFSale");
        //    if (fu != null)
        //    {
        //        string filePath = null;
        //        string file = "";
        //        string fileName = null;
        //        if (fu.PostedFile != null)
        //        {
        //            if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
        //            {
        //                string imgType = fu.PostedFile.ContentType;
        //                string imgName = fu.PostedFile.FileName.ToString();
        //                if (imgName != "" && fu.PostedFile.FileName != null)
        //                {
        //                    if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
        //                    {
        //                        fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
        //                        DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Fuel'");
        //                        if (srchdt != null)
        //                        {
        //                            if (srchdt.Rows.Count == 0)
        //                            {
        //                                if (ddlFSale.SelectedValue == "Veeder Root Report")
        //                                    file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Veeder_Root_Report" + Path.GetExtension(fileName);
        //                                else if (ddlFSale.SelectedValue == "PDI - Fuel Tank Reading")
        //                                    file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Fuel_Tank_Reading " + Path.GetExtension(fileName);
        //                                else if (ddlFSale.SelectedValue == "Fuel Delivery")
        //                                    file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Delivery" + Path.GetExtension(fileName);
        //                                else if (ddlFSale.SelectedValue == "Fuel Sale Report")
        //                                    file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Sale_Report" + Path.GetExtension(fileName);
        //                            }
        //                            else
        //                            {
        //                                if (ddlFSale.SelectedValue == "Veeder Root Report")
        //                                    file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Veeder_Root_Report" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
        //                                else if (ddlFSale.SelectedValue == "PDI - Fuel Tank Reading")
        //                                    file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Fuel_Tank_Reading" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
        //                                else if (ddlFSale.SelectedValue == "Fuel Delivery")
        //                                    file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Delivery" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
        //                                else if (ddlFSale.SelectedValue == "Fuel Sale Report")
        //                                    file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Sale_Report" + Path.GetExtension(fileName);
        //                            }
        //                            srchdt.Dispose(); srchdt.Clear(); srchdt = null;
        //                        }
        //                        //file = "FSL"+DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
        //                        filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
        //                        if (File.Exists(filePath))
        //                            File.Delete(filePath);
        //                        fu.PostedFile.SaveAs(filePath);
        //                        Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],FuelSale,CStore) VALUES('Fuel','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + txtfuelAmt.Text + "','" + txtTotalSaleAmt.Text + "')");
        //                        DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Fuel'");
        //                        if (srch != null)
        //                        {
        //                            gvFuelSale.DataSource = srch;
        //                            gvFuelSale.DataBind();
        //                            if (srch.Rows.Count > 0)
        //                            {
        //                                ViewState["_gvFuelSale"] = "1";
        //                            }
        //                            srch.Dispose(); srch.Clear(); srch = null;
        //                        }
        //                        //lblMsg.Text = "File Attached!!";
        //                        //Session["imagename"] = file;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    else
        //    {
        //        //lblMsg.Text = "Please Browse the File...!";
        //    }
        //}
        protected void btnTAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = "DirectFile" ;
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Tobacco'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Tobacco_Sale" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Tobacco_Sale" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "TSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Tobacco','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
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
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvLotto.FooterRow.FindControl("txtLottoDesc");
            //DropDownList ddlLSale = (DropDownList)gvLotto.FooterRow.FindControl("ddlLSale");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Lotto'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_" + (ddlLSale.SelectedValue).Replace(" ", "_") + "_" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_" + (ddlLSale.SelectedValue).Replace(" ", "_") + "_" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "LTSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],SurveyShift,DocDirect) VALUES('Lotto','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + ddlLSale.SelectedValue + "',1)");
                                FillGrid();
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
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvMilk.FooterRow.FindControl("txtMilkDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Milk'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Milk_Sale" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Milk_Sale" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "MLKSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Milk','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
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
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvWWF.FooterRow.FindControl("txtWWFDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='WWF'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_WWF_Sale" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_WWF_Sale" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "WWFSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                FillGrid();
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
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvGiftCard.FooterRow.FindControl("txtGCDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Gift Card'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Gift_Card" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Gift_Card" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "GCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Gift Card','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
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
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvPhoneCard.FooterRow.FindControl("txtPCDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Phone Card'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = txtDate.Text.Trim() + "_Phone_Card" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = txtDate.Text.Trim() + "_Phone_Card" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "PCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Phone Card','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Misc'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_MISC" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_MISC" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "MISCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Misc','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Misc'");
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
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvSkipSale.FooterRow.FindControl("txtSkipSaleDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='SkipSale'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_SKIP_SALE_REPORT" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_SKIP_SALE_REPORT" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "MISCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('SkipSale','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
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
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvBullaoch.FooterRow.FindControl("txtBullaochDesc");
            //DropDownList ddlBulloachSale = (DropDownList)gvBullaoch.FooterRow.FindControl("ddlBulloachSale");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Bulloach'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        if (ddlBulloachSale.SelectedValue == "PDI - Bulloach Components")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Bulloach_Components" + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI - Bulloach Sales Summary")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Bulloach_Sales_Summary" + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI - Skip the Dishes")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Skip_the_Dishes" + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI – Calculations")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Calculations" + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI – Other")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Other" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        if (ddlBulloachSale.SelectedValue == "PDI - Bulloach Components")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Bulloach_Components" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI - Bulloach Sales Summary")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Bulloach_Sales_Summary" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI - Skip the Dishes")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Skip_the_Dishes" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI – Calculations")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Calculations" + Path.GetExtension(fileName);
                                        else if (ddlBulloachSale.SelectedValue == "PDI – Other")
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Other" + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "MISCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Bulloach','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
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
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvInv.FooterRow.FindControl("txtInvDesc");
            //TextBox txtFileGroup = (TextBox)gvInv.FooterRow.FindControl("txtFileGroup");
            //DropDownList ddlInvoiceType = (DropDownList)gvInv.FooterRow.FindControl("ddlInvoiceType");
            //CheckBoxList chkInvoiceType = (CheckBoxList)gvInv.FooterRow.FindControl("chkInvoiceType");

            //string str = "";
            //if (Session["FileGroup"] != null)
            //{
            //    if (txtFileGroup.Text != "")
            //    {
            //        if (Convert.ToInt32(Session["FileGroup"]) != Convert.ToInt32(txtFileGroup.Text))
            //        {
            //            Session["FileGroup"] = txtFileGroup.Text;
            //            Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            //        }
            //    }
            //}
            //else
            //{
            //    if (txtFileGroup.Text != null && txtFileGroup.Text != "")
            //    {
            //        Session["FileGroup"] = txtFileGroup.Text;
            //        Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            //    }
            //}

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
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Purchases_Invoices" + Path.GetExtension(fileName);
                                        }
                                        else if (ddlInvoiceType.SelectedValue == "CreditInvoice")
                                        { file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Credit_Invoice" + Path.GetExtension(fileName); }
                                        else if (ddlInvoiceType.SelectedValue == "ReturnInvoice")
                                        { file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Return_Invoice" + Path.GetExtension(fileName); }
                                        else if (ddlInvoiceType.SelectedValue == "OtherInvoice")
                                        { file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Other_Invoice" + Path.GetExtension(fileName); }
                                    }
                                    else
                                    {
                                        if (ddlInvoiceType.SelectedValue == "Purchase/Invoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Purchases_Invoices" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlInvoiceType.SelectedValue == "CreditInvoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Credit_Invoice" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlInvoiceType.SelectedValue == "ReturnInvoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Return_Invoice" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlInvoiceType.SelectedValue == "OtherInvoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Other_Invoice" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "INVSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);

                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],DocDirect) VALUES('" + ddlInvoiceType.SelectedValue + "','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + ddlInvoiceType.SelectedItem + "',1)");
                                FillGrid();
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
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvCreditInv.FooterRow.FindControl("txtInvDesc");
            //TextBox txtFileGroup = (TextBox)gvCreditInv.FooterRow.FindControl("txtFileGroup");
            //DropDownList ddlInvoiceType = (DropDownList)gvCreditInv.FooterRow.FindControl("ddlInvoiceType");
            //CheckBoxList chkInvoiceType = (CheckBoxList)gvCreditInv.FooterRow.FindControl("chkInvoiceType");

            string str = "";
            //if (Session["FileGroup"] != null)
            //{
            //    if (txtFileGroup.Text != "")
            //    {
            //        if (Convert.ToInt32(Session["FileGroup"]) != Convert.ToInt32(txtFileGroup.Text))
            //        {
            //            Session["FileGroup"] = txtFileGroup.Text;
            //            Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            //        }
            //    }
            //}
            //else
            //{
            //    if (txtFileGroup.Text != null && txtFileGroup.Text != "")
            //    {
            //        Session["FileGroup"] = txtFileGroup.Text;
            //        Session["FileGroupnumber"] = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            //    }
            //}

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
                                        if (ddlCreInvoiceType.SelectedValue == "CreditInvoice")
                                        { file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Credit_Invoice" + Path.GetExtension(fileName); }

                                    }
                                    else
                                    {
                                        if (ddlCreInvoiceType.SelectedValue == "CreditInvoice")
                                        {
                                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Credit_Invoice" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "INVSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);

                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],DocDirect) VALUES('" + ddlInvoiceType.SelectedValue + "','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + ddlInvoiceType.SelectedItem + "',1)");
                                FillGrid();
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
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvBankDrops.FooterRow.FindControl("txtBDDesc");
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
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Bank Drops'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Bank_Drops" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Bank_Drops" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "BDSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Bank Drops','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
                                FillGrid();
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
        protected void gvMisc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CMDSaleDelete")
            {

                HiddenField hiddenField = (HiddenField)gvMisc.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdneodid");
                string sql = "";
                sql = "DELETE FROM [tbl_EODFile] WHERE EODFileId='" + hiddenField.Value + "' AND DocDirect=1";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    FillGrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('You can not delete saved document');", true);
                    return;
                }
            }
        }
        protected void btnPhysiaclCounting_Click(object sender, EventArgs e)
        {
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvPhysical.FooterRow.FindControl("txtPhysiaclDesc");
            //DropDownList ddlShift = (DropDownList)gvPhysical.FooterRow.FindControl("ddlShift");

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
                                            file = txtDate.Text.Trim() + "_Purchases_Invoices" + Path.GetExtension(fileName);
                                        }
                                        else if (ddlShift.SelectedValue == "Shift1")
                                        { file = txtDate.Text.Trim() + "_Shift_1_" + Path.GetExtension(fileName); }
                                        else if (ddlShift.SelectedValue == "Shift2")
                                        { file = txtDate.Text.Trim() + "_Shift_2_" + Path.GetExtension(fileName); }
                                        else if (ddlShift.SelectedValue == "Shift3")
                                        { file = txtDate.Text.Trim() + "_Shift_3_" + Path.GetExtension(fileName); }
                                    }
                                    else
                                    {
                                        if (ddlShift.SelectedValue == "Shift1")
                                        {
                                            file = txtDate.Text.Trim() + "_Shift_1_" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlShift.SelectedValue == "Shift2")
                                        {
                                            file = txtDate.Text.Trim() + "_Shift_2_" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                        else if (ddlShift.SelectedValue == "Shift3")
                                        {
                                            file = txtDate.Text.Trim() + "_Shift_3_" + (Convert.ToInt32(srchdt.Rows[0][0].ToString()) + 1) + Path.GetExtension(fileName);
                                        }
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],DocDirect) VALUES('Physical','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + ddlShift.SelectedItem + "',1)");
                                FillGrid();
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
            Query.ShowResult.DMLanguage("UPDATE tbl_EODFile SET DocDirect=2 WHERE DocDirect=1 and Siteid='" + Session["SId"].ToString() + "' AND initDate='" + txtDate.Text + "'");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Document saved successfully');", true);
            return;
        }
    }
}