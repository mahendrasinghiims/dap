using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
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
            
            DataTable srch = Query.ShowResult.FetchDataTable("SELECT EODFileID,SaleLink,PhysicalName FROM [tbl_EODFile] WHERE [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' and initBy='" + Session["EId"].ToString() + "' AND DocDirect IN(1,2)");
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
            FillGrid();
        }
        protected async void btnSaleAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            var fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(Session["Sid"].ToString(), Session["Eid"].ToString(), Session["VId"].ToString(), originalName, "Sale", txtDate.Text.Trim());

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Sale", this, ddlSale.SelectedValue);

                FillGrid();
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnAttach_Click(object sender, EventArgs e)
        {
            //if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            //FileUpload fu = fileupload;
            ////TextBox txtDesc = (TextBox)gvFuelSale.FooterRow.FindControl("txtDesc");
            ////DropDownList ddlFSale = (DropDownList)gvFuelSale.FooterRow.FindControl("ddlFSale");
            //if (fu != null)
            //{
            //    string filePath = null;
            //    string file = "";
            //    string fileName = null;
            //    if (fu.PostedFile != null)
            //    {
            //        if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
            //        {
            //            string imgType = fu.PostedFile.ContentType;
            //            string imgName = fu.PostedFile.FileName.ToString();
            //            if (imgName != "" && fu.PostedFile.FileName != null)
            //            {
            //                if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
            //                {
            //                    fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
            //                    DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Fuel'");
            //                    if (srchdt != null)
            //                    {
            //                        if (srchdt.Rows.Count == 0)
            //                        {
            //                            if (ddlFSale.SelectedValue == "Veeder Root Report")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Veeder_Root_Report" + Path.GetExtension(fileName);
            //                            else if (ddlFSale.SelectedValue == "PDI - Fuel Tank Reading")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Fuel_Tank_Reading " + Path.GetExtension(fileName);
            //                            else if (ddlFSale.SelectedValue == "Fuel Delivery")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Delivery" + Path.GetExtension(fileName);
            //                            else if (ddlFSale.SelectedValue == "Fuel Sale Report")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Sale_Report" + Path.GetExtension(fileName);
            //                        }
            //                        else
            //                        {
            //                            if (ddlFSale.SelectedValue == "Veeder Root Report")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Veeder_Root_Report" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                            else if (ddlFSale.SelectedValue == "PDI - Fuel Tank Reading")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Fuel_Tank_Reading" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                            else if (ddlFSale.SelectedValue == "Fuel Delivery")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Delivery" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                            else if (ddlFSale.SelectedValue == "Fuel Sale Report")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Fuel_Sale_Report" + Path.GetExtension(fileName);
            //                        }
            //                        srchdt.Dispose(); srchdt.Clear(); srchdt = null;
            //                    }
            //                    //file = "FSL"+DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
            //                    filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
            //                    if (File.Exists(filePath))
            //                        File.Delete(filePath);
            //                    fu.PostedFile.SaveAs(filePath);
            //                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Fuel','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
            //                    FillGrid();
            //                }
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    //lblMsg.Text = "Please Browse the File...!";
            //}

            if (string.IsNullOrWhiteSpace(txtDate.Text)) { /* alert */ return; }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = ddlFSale.SelectedValue.Replace(" ", "_");
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{baseName}{Path.GetExtension(originalName)}";


            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Fuel", this, ddlFSale.SelectedValue);
            FillGrid();
        }
        protected async void btnTAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = "DirectFile" ;
            //if (fu != null)
            //{
            //    string filePath = null;
            //    string file = "";
            //    string fileName = null;
            //    if (fu.PostedFile != null)
            //    {
            //        if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
            //        {
            //            string imgType = fu.PostedFile.ContentType;
            //            string imgName = fu.PostedFile.FileName.ToString();
            //            if (imgName != "" && fu.PostedFile.FileName != null)
            //            {
            //                if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
            //                {
            //                    fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
            //                    DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Tobacco'");
            //                    if (srchdt != null)
            //                    {
            //                        if (srchdt.Rows.Count == 0)
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Tobacco_Sale" + Path.GetExtension(fileName);
            //                        }
            //                        else
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Tobacco_Sale" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                        }
            //                        srchdt.Dispose(); srchdt.Clear(); srchdt = null;
            //                    }
            //                    //file = "TSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
            //                    filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
            //                    if (File.Exists(filePath))
            //                        File.Delete(filePath);
            //                    fu.PostedFile.SaveAs(filePath);
            //                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Tobacco','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
            //                    FillGrid();
            //                }
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    //lblMsg.Text = "Please Browse the File...!";
            //}
            //FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = ddlFSale.SelectedValue.Replace(" ", "_");
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{baseName}{Path.GetExtension(fu.PostedFile.FileName)}";
            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Tobacco", this, ddlFSale.SelectedValue);
            FillGrid();
        }
        protected async void btnLottoAttach_Click(object sender, EventArgs e)
        {
            //if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            //FileUpload fu = fileupload;
            ////TextBox txtDesc = (TextBox)gvLotto.FooterRow.FindControl("txtLottoDesc");
            ////DropDownList ddlLSale = (DropDownList)gvLotto.FooterRow.FindControl("ddlLSale");
            //if (fu != null)
            //{
            //    string filePath = null;
            //    string file = "";
            //    string fileName = null;
            //    if (fu.PostedFile != null)
            //    {
            //        if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
            //        {
            //            string imgType = fu.PostedFile.ContentType;
            //            string imgName = fu.PostedFile.FileName.ToString();
            //            if (imgName != "" && fu.PostedFile.FileName != null)
            //            {
            //                if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
            //                {
            //                    fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
            //                    DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Lotto'");
            //                    if (srchdt != null)
            //                    {
            //                        if (srchdt.Rows.Count == 0)
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_" + (ddlLSale.SelectedValue).Replace(" ", "_") + "_" + Path.GetExtension(fileName);
            //                        }
            //                        else
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_" + (ddlLSale.SelectedValue).Replace(" ", "_") + "_" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                        }
            //                        srchdt.Dispose(); srchdt.Clear(); srchdt = null;
            //                    }
            //                    //file = "LTSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
            //                    filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
            //                    if (File.Exists(filePath))
            //                        File.Delete(filePath);
            //                    fu.PostedFile.SaveAs(filePath);
            //                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],SurveyShift,DocDirect) VALUES('Lotto','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + ddlLSale.SelectedValue + "',1)");
            //                    FillGrid();
            //                }
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    //lblMsg.Text = "Please Browse the File...!";
            //}
            if (string.IsNullOrWhiteSpace(txtDate.Text)) { /* alert */ return; }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = ddlLSale.SelectedValue.Replace(" ", "_");
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{baseName}{Path.GetExtension(originalName)}";

            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Lotto", this, ddlLSale.SelectedValue);
            FillGrid();
        }
        protected async void btnMilkAttach_Click(object sender, EventArgs e)
        {
            //if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            //FileUpload fu = fileupload;
            ////TextBox txtDesc = (TextBox)gvMilk.FooterRow.FindControl("txtMilkDesc");
            //if (fu != null)
            //{
            //    string filePath = null;
            //    string file = "";
            //    string fileName = null;
            //    if (fu.PostedFile != null)
            //    {
            //        if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
            //        {
            //            string imgType = fu.PostedFile.ContentType;
            //            string imgName = fu.PostedFile.FileName.ToString();
            //            if (imgName != "" && fu.PostedFile.FileName != null)
            //            {
            //                if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
            //                {
            //                    fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
            //                    DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Milk'");
            //                    if (srchdt != null)
            //                    {
            //                        if (srchdt.Rows.Count == 0)
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Milk_Sale" + Path.GetExtension(fileName);
            //                        }
            //                        else
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Milk_Sale" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                        }
            //                        srchdt.Dispose(); srchdt.Clear(); srchdt = null;
            //                    }
            //                    //file = "MLKSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
            //                    filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
            //                    if (File.Exists(filePath))
            //                        File.Delete(filePath);
            //                    fu.PostedFile.SaveAs(filePath);
            //                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Milk','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
            //                    FillGrid();
            //                }
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    //lblMsg.Text = "Please Browse the File...!";
            //}

            if (string.IsNullOrWhiteSpace(txtDate.Text)) { /* alert */ return; }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = ddlLSale.SelectedValue.Replace(" ", "_");
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{baseName}{Path.GetExtension(originalName)}";

            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Milk", this, "_Milk_Sale");
            FillGrid();
        }
        protected async void btnWWFAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            ////TextBox txtDesc = (TextBox)gvWWF.FooterRow.FindControl("txtWWFDesc");
            //if (fu != null)
            //{
            //    string filePath = null;
            //    string file = "";
            //    string fileName = null;
            //    if (fu.PostedFile != null)
            //    {
            //        if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
            //        {
            //            string imgType = fu.PostedFile.ContentType;
            //            string imgName = fu.PostedFile.FileName.ToString();
            //            if (imgName != "" && fu.PostedFile.FileName != null)
            //            {
            //                if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
            //                {
            //                    fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
            //                    DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='WWF'");
            //                    if (srchdt != null)
            //                    {
            //                        if (srchdt.Rows.Count == 0)
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_WWF_Sale" + Path.GetExtension(fileName);
            //                        }
            //                        else
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_WWF_Sale" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                        }
            //                        srchdt.Dispose(); srchdt.Clear(); srchdt = null;
            //                    }
            //                    //file = "WWFSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
            //                    filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
            //                    if (File.Exists(filePath))
            //                        File.Delete(filePath);
            //                    fu.PostedFile.SaveAs(filePath);
            //                    FillGrid();
            //                }
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    //lblMsg.Text = "Please Browse the File...!";
            //}
            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = ddlLSale.SelectedValue.Replace(" ", "_");
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{baseName}{Path.GetExtension(originalName)}";

            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "WWF", this, "_WWF_Sale");
            FillGrid();
        }
        protected async void btnGCAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvGiftCard.FooterRow.FindControl("txtGCDesc");
            //if (fu != null)
            //{
            //    string filePath = null;
            //    string file = "";
            //    string fileName = null;
            //    if (fu.PostedFile != null)
            //    {
            //        if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
            //        {
            //            string imgType = fu.PostedFile.ContentType;
            //            string imgName = fu.PostedFile.FileName.ToString();
            //            if (imgName != "" && fu.PostedFile.FileName != null)
            //            {
            //                if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
            //                {
            //                    fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
            //                    DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Gift Card'");
            //                    if (srchdt != null)
            //                    {
            //                        if (srchdt.Rows.Count == 0)
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Gift_Card" + Path.GetExtension(fileName);
            //                        }
            //                        else
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_Gift_Card" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                        }
            //                        srchdt.Dispose(); srchdt.Clear(); srchdt = null;
            //                    }
            //                    //file = "GCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
            //                    filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
            //                    if (File.Exists(filePath))
            //                        File.Delete(filePath);
            //                    fu.PostedFile.SaveAs(filePath);
            //                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Gift Card','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
            //                    FillGrid();
            //                }
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    //lblMsg.Text = "Please Browse the File...!";
            //}
            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = "_Gift_Card";
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{baseName}{Path.GetExtension(originalName)}";

            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "WWF", this, "_Gift_Card");
            FillGrid();
        }
        protected async void btnPCAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            ////TextBox txtDesc = (TextBox)gvPhoneCard.FooterRow.FindControl("txtPCDesc");
            //if (fu != null)
            //{
            //    string filePath = null;
            //    string file = "";
            //    string fileName = null;
            //    if (fu.PostedFile != null)
            //    {
            //        if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
            //        {
            //            string imgType = fu.PostedFile.ContentType;
            //            string imgName = fu.PostedFile.FileName.ToString();
            //            if (imgName != "" && fu.PostedFile.FileName != null)
            //            {
            //                if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
            //                {
            //                    fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
            //                    DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Phone Card'");
            //                    if (srchdt != null)
            //                    {
            //                        if (srchdt.Rows.Count == 0)
            //                        {
            //                            file = txtDate.Text.Trim() + "_Phone_Card" + Path.GetExtension(fileName);
            //                        }
            //                        else
            //                        {
            //                            file = txtDate.Text.Trim() + "_Phone_Card" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                        }
            //                        srchdt.Dispose(); srchdt.Clear(); srchdt = null;
            //                    }
            //                    //file = "PCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
            //                    filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
            //                    if (File.Exists(filePath))
            //                        File.Delete(filePath);
            //                    fu.PostedFile.SaveAs(filePath);
            //                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Phone Card','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
            //                    FillGrid();
            //                }
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    //lblMsg.Text = "Please Browse the File...!";
            //}

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = "_Phone_Card";
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{baseName}{Path.GetExtension(originalName)}";

            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Phone Card", this, baseName);
            FillGrid();
        }
        protected async void btnMiscAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = (FileUpload)gvMisc.FooterRow.FindControl("fuMisc");
            TextBox txtDesc = (TextBox)gvMisc.FooterRow.FindControl("txtMiscDesc");
            //if (fu != null)
            //{
            //    string filePath = null;
            //    string file = "";
            //    string fileName = null;
            //    if (fu.PostedFile != null)
            //    {
            //        if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
            //        {
            //            string imgType = fu.PostedFile.ContentType;
            //            string imgName = fu.PostedFile.FileName.ToString();
            //            if (imgName != "" && fu.PostedFile.FileName != null)
            //            {
            //                if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
            //                {
            //                    fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
            //                    DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Misc'");
            //                    if (srchdt != null)
            //                    {
            //                        if (srchdt.Rows.Count == 0)
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_MISC" + Path.GetExtension(fileName);
            //                        }
            //                        else
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_MISC" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                        }
            //                        srchdt.Dispose(); srchdt.Clear(); srchdt = null;
            //                    }
            //                    //file = "MISCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
            //                    filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
            //                    if (File.Exists(filePath))
            //                        File.Delete(filePath);
            //                    fu.PostedFile.SaveAs(filePath);
            //                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Misc','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
            //                    DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Misc'");
            //                    if (srch != null)
            //                    {
            //                        gvMisc.DataSource = srch;
            //                        gvMisc.DataBind();
            //                        if (srch.Rows.Count > 0)
            //                        {
            //                            ViewState["_gvMisc"] = "1";
            //                        }
            //                        srch.Dispose(); srch.Clear(); srch = null;
            //                    }
            //                    //lblMsg.Text = "File Attached!!";
            //                    Session["imagename"] = file;
            //                }
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    //lblMsg.Text = "Please Browse the File...!";
            //}
            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = "MISC";
            //string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{baseName}{Path.GetExtension(originalName)}";
            string generatedName = OneDriveApiUploader.GenerateFileName(Session["Sid"].ToString(), Session["Eid"].ToString(), Session["VId"].ToString(), originalName, "MISC", txtDate.Text.Trim());
            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Misc", this, baseName);
            FillGrid();
        }
        protected async void btnSkipSaleAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvSkipSale.FooterRow.FindControl("txtSkipSaleDesc");
            //if (fu != null)
            //{
            //    string filePath = null;
            //    string file = "";
            //    string fileName = null;
            //    if (fu.PostedFile != null)
            //    {
            //        if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
            //        {
            //            string imgType = fu.PostedFile.ContentType;
            //            string imgName = fu.PostedFile.FileName.ToString();
            //            if (imgName != "" && fu.PostedFile.FileName != null)
            //            {
            //                if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
            //                {
            //                    fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
            //                    DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='SkipSale'");
            //                    if (srchdt != null)
            //                    {
            //                        if (srchdt.Rows.Count == 0)
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_SKIP_SALE_REPORT" + Path.GetExtension(fileName);
            //                        }
            //                        else
            //                        {
            //                            file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_SKIP_SALE_REPORT" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                        }
            //                        srchdt.Dispose(); srchdt.Clear(); srchdt = null;
            //                    }
            //                    //file = "MISCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
            //                    filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
            //                    if (File.Exists(filePath))
            //                        File.Delete(filePath);
            //                    fu.PostedFile.SaveAs(filePath);
            //                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('SkipSale','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
            //                    FillGrid();
            //                }
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    //lblMsg.Text = "Please Browse the File...!";
            //}

        }
        protected async void btnBullaochAttach_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() == "") { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Date...!');", true); return; }
            FileUpload fu = fileupload;
            //TextBox txtDesc = (TextBox)gvBullaoch.FooterRow.FindControl("txtBullaochDesc");
            //DropDownList ddlBulloachSale = (DropDownList)gvBullaoch.FooterRow.FindControl("ddlBulloachSale");
            //if (fu != null)
            //{
            //    string filePath = null;
            //    string file = "";
            //    string fileName = null;
            //    if (fu.PostedFile != null)
            //    {
            //        if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
            //        {
            //            string imgType = fu.PostedFile.ContentType;
            //            string imgName = fu.PostedFile.FileName.ToString();
            //            if (imgName != "" && fu.PostedFile.FileName != null)
            //            {
            //                if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
            //                {
            //                    fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
            //                    DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Bulloach'");
            //                    if (srchdt != null)
            //                    {
            //                        if (srchdt.Rows.Count == 0)
            //                        {
            //                            if (ddlBulloachSale.SelectedValue == "PDI - Bulloach Components")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Bulloach_Components" + Path.GetExtension(fileName);
            //                            else if (ddlBulloachSale.SelectedValue == "PDI - Bulloach Sales Summary")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Bulloach_Sales_Summary" + Path.GetExtension(fileName);
            //                            else if (ddlBulloachSale.SelectedValue == "PDI - Skip the Dishes")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Skip_the_Dishes" + Path.GetExtension(fileName);
            //                            else if (ddlBulloachSale.SelectedValue == "PDI – Calculations")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Calculations" + Path.GetExtension(fileName);
            //                            else if (ddlBulloachSale.SelectedValue == "PDI – Other")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Other" + Path.GetExtension(fileName);
            //                        }
            //                        else
            //                        {
            //                            if (ddlBulloachSale.SelectedValue == "PDI - Bulloach Components")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Bulloach_Components" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                            else if (ddlBulloachSale.SelectedValue == "PDI - Bulloach Sales Summary")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Bulloach_Sales_Summary" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                            else if (ddlBulloachSale.SelectedValue == "PDI - Skip the Dishes")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Skip_the_Dishes" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
            //                            else if (ddlBulloachSale.SelectedValue == "PDI – Calculations")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Calculations" + Path.GetExtension(fileName);
            //                            else if (ddlBulloachSale.SelectedValue == "PDI – Other")
            //                                file = Session["Sid"] + "/" + txtDate.Text.Trim() + "_PDI_Other" + Path.GetExtension(fileName);
            //                        }
            //                        srchdt.Dispose(); srchdt.Clear(); srchdt = null;
            //                    }
            //                    //file = "MISCSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
            //                    filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
            //                    if (File.Exists(filePath))
            //                        File.Delete(filePath);
            //                    fu.PostedFile.SaveAs(filePath);
            //                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],DocDirect) VALUES('Bulloach','" + file + "','" + imgName + "','DirectFile','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "',1)");
            //                    FillGrid();
            //                }
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    //lblMsg.Text = "Please Browse the File...!";
            //}
            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string baseName = ddlBulloachSale.SelectedValue;
            string generatedName = $"{Session["SId"]}/{txtDate.Text.Trim()}_{baseName}{Path.GetExtension(originalName)}";

            await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Misc", this, baseName);
            FillGrid();
        }
        protected async void btnInvAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(Session["SId"].ToString(), Session["EId"].ToString(), Session["VId"].ToString(), originalName, ddlInvoiceType.SelectedValue, txtDate.Text.Trim());

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, ddlInvoiceType.SelectedValue, this, ddlInvoiceType.SelectedValue);
                FillGrid();
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnCreditInvAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(Session["SId"].ToString(), Session["EId"].ToString(), Session["VId"].ToString(), originalName, ddlCreInvoiceType.SelectedValue, txtDate.Text.Trim());

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, ddlCreInvoiceType.SelectedValue, this, ddlCreInvoiceType.SelectedValue);
                FillGrid();
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected async void btnBDAttach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(Session["SId"].ToString(), Session["EId"].ToString(), Session["VId"].ToString(), originalName, "Bank Drops", txtDate.Text.Trim());

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Bank Drops", this, "Bank Drops");
                FillGrid();
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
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
        protected async void btnPhysiaclCounting_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                OneDriveApiUploader.Alert(this, "Please Enter Date...!");
                return;
            }

            FileUpload fu = fileupload;
            if (!fu.HasFile) return;

            string originalName = Path.GetFileName(fu.PostedFile.FileName);
            string generatedName = OneDriveApiUploader.GenerateFileName(Session["SId"].ToString(), Session["EId"].ToString(), Session["VId"].ToString(), originalName, ddlShift.SelectedValue, txtDate.Text.Trim());

            try
            {
                await OneDriveApiUploader.UploadAndSaveAsync(fu, generatedName, originalName, "Physical", this, ddlShift.SelectedValue);
                FillGrid();
            }
            catch (Exception ex)
            {
                OneDriveApiUploader.Alert(this, ex.Message);
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Query.ShowResult.DMLanguage("UPDATE tbl_EODFile SET DocDirect=2 WHERE DocDirect=1 and Siteid='" + Session["SId"].ToString() + "' AND initDate='" + txtDate.Text + "'");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Document saved successfully');", true);
            return;
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            FillGrid();
        }
    }
}