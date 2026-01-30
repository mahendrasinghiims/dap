using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;

namespace IMS.Master
{
    public partial class SiteMaster : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                Query.FillDDNon(ddlBrand, "SELECT [CompID],[BrandName] FROM [tbl_Brand] ORDER BY [BrandName]", "BrandName", "CompID");
                Query.FillDDNon(ddlCountry, "SELECT [CountryId],[CountryName] FROM tbl_Country", "CountryName", "CountryId");
                Query.FillDDNon(ddlCompany, "SELECT SiteCompanyId AS PayrollCompanyId,SiteCompanyName AS PayrollCompanyName FROM tbl_SiteCompany", "PayrollCompanyName", "PayrollCompanyId");
                ddlCountry.Items.Insert(0, new ListItem("---Select---", "0"));
                Fillgrid();
                ddlBrand.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlCompany.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    if (ddlBrand.SelectedValue == "0")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Brand Name.');", true);
                    }
                    else
                    {
                        Query.ShowResult.DMLanguage("EXEC usp_insertSiteMaster '" + txtSiteCodeByVendor.Text + "','" + txtSiteName.Text + "','" + txtSiteAddress.Text + "'," + ddlCountry.SelectedValue + "," + ddlState.SelectedValue + ",'" + ddlCity.SelectedValue + "','" + txtPin.Text + "','" + txtContactNo.Text + "','" + txtEmailId.Text + "','" + ddlCompany.SelectedItem.Text + "',null,null,null,null,null,null,null,'" + DateTime.Parse(ddlOpenTime.SelectedValue).ToString("HH:mm") + "','" + DateTime.Parse(ddlCloseTime.SelectedValue).ToString("HH:mm") + "','" + ddlBrand.SelectedValue + "','" + txtPassword.Text + "','" + txtSiteSup1.Text + "','" + txtSiteCont1.Text + "','" + txtSiteSup2.Text + "','" + txtSiteCont2.Text + "','"+txtWorkingHours.Text+"','"+ddlstatus.SelectedValue+"'");
                        Fillgrid();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Site Details is Saveed Successfully.');", true);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    Query.ShowResult.DMLanguage("EXEC usp_UpdateSiteMaster '" + txtSiteCodeByVendor.Text + "','" + txtSiteName.Text + "','" + txtSiteAddress.Text + "'," + ddlCountry.SelectedValue + "," + ddlState.SelectedValue + ",'" + ddlCity.SelectedValue + "','" + txtPin.Text + "','" + txtContactNo.Text + "','" + txtEmailId.Text + "','" + ddlCompany.SelectedItem.Text + "',null,null,null,null,null,null,null,'" + DateTime.Parse(ddlOpenTime.SelectedValue).ToString("HH:mm").Replace(".", ":") + "','" + DateTime.Parse(ddlCloseTime.SelectedValue).ToString("HH:mm").Replace(".", ":") + "','" + ddlBrand.SelectedValue + "','" + txtPassword.Text + "','" + txtSiteSup1.Text + "','" + txtSiteCont1.Text + "','" + txtSiteSup2.Text + "','" + txtSiteCont2.Text + "','"+txtWorkingHours.Text+"','"+ddlstatus.SelectedValue+"'");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Site Details is Updated Successfully.');", true);
                    Fillgrid();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void gvSite_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Select")
                {
                    string SiteCode = e.CommandArgument.ToString();
                    DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_GetSiteMasterDetails '" + SiteCode + "'");
                    txtSiteCodeByVendor.Enabled = false;
                    if (dt.Rows.Count > 0)
                    {
                        txtSiteCodeByVendor.Text = dt.Rows[0]["SiteCode"].ToString();
                        txtSiteName.Text = dt.Rows[0]["SiteName"].ToString();
                        txtSiteAddress.Text = dt.Rows[0]["SiteAdd"].ToString();
                        txtPin.Text = dt.Rows[0]["SitePin"].ToString();
                        txtContactNo.Text = dt.Rows[0]["ContactNo"].ToString();
                        txtEmailId.Text = dt.Rows[0]["EmailId"].ToString();
                        ddlCompany.SelectedValue = dt.Rows[0]["CompanyName"].ToString();
                        txtPassword.Text = dt.Rows[0]["EmailPassword"].ToString();
                        //txtGstNumber.Text = dt.Rows[0]["GSTNumber"].ToString();
                        //txtPayrollNo.Text = dt.Rows[0]["PayrollNumber"].ToString();
                        //txtCorporateBusNo.Text = dt.Rows[0]["CorporateBusinessNumber"].ToString();
                        //txtTypeCompany.Text = dt.Rows[0]["TypeOfCompany"].ToString();
                        //txtExtraproReg.Text = dt.Rows[0]["ExtraProvincialRegistered"].ToString();
                        //txtProvinceName.Text = dt.Rows[0]["ProvinceName"].ToString();
                        //txtpstNumber.Text = dt.Rows[0]["PSTNumber"].ToString();
                        txtSiteSup1.Text = dt.Rows[0]["Supervisor1"].ToString();
                        txtSiteSup2.Text = dt.Rows[0]["Supervisor2"].ToString();
                        txtSiteCont1.Text = dt.Rows[0]["ContacntNo1"].ToString();
                        txtSiteCont2.Text = dt.Rows[0]["ContacntNo2"].ToString();
                        ddlCountry.SelectedValue = dt.Rows[0]["SiteCountry"].ToString();
                        ddlCountry_SelectedIndexChanged(null, null);
                        ddlState.SelectedValue = dt.Rows[0]["SiteState"].ToString();
                        ddlState_SelectedIndexChanged(null, null);
                        ddlCity.SelectedValue = dt.Rows[0]["SiteCity"].ToString();
                        if (!string.IsNullOrEmpty(dt.Rows[0]["OpeningTime"].ToString()))
                            ddlOpenTime.SelectedValue = dt.Rows[0]["OpeningTime"].ToString();
                        if (!string.IsNullOrEmpty(dt.Rows[0]["ClosingTime"].ToString()))
                            ddlCloseTime.SelectedValue = dt.Rows[0]["ClosingTime"].ToString();
                        BindEmployeeDoc(txtSiteCodeByVendor.Text);
                        ddlBrand.SelectedValue = dt.Rows[0]["VendorId"].ToString();
                        txtWorkingHours.Text= dt.Rows[0]["SiteWorkingHours"].ToString();
                        ddlstatus.SelectedValue= dt.Rows[0]["Active"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            Query.FillDDNon(ddlCity, "SELECT CityId,CityName FROM [tbl_City] WHERE StateId='" + ddlState.SelectedValue + "' ORDER BY CityName", "CityName", "CityId");
            ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
        }

        protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            Query.FillDDNon(ddlState, "SELECT StateId,StateName FROM [tbl_State] WHERE CountryId='" + ddlCountry.SelectedValue + "' ORDER BY StateName", "StateName", "StateId");
            ddlState.Items.Insert(0, new ListItem("---Select---", "0"));
        }
        private void Fillgrid()
        {
            try
            {
                DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_GetSiteMasterList");
                if (dt.Rows.Count > 0)
                {
                    gvSite.DataSource = dt;
                    gvSite.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void gvEmpDoc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            FileUpload fu = (FileUpload)gvEmpDoc.FooterRow.FindControl("fuTobacco");
            if (e.CommandName == "TSSaleDelete")
            {
                Label lblTFName = (Label)gvEmpDoc.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblTFName");
                string sql = "";
                sql = "DELETE FROM [tbl_SiteDoc] WHERE [SaleLink]='" + lblTFName.Text + "' AND [SiteCode]='" + txtSiteCodeByVendor.Text + "'";
                bool row = Query.ShowResult.DMLanguage(sql);
                if (row == true)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    BindEmployeeDoc(txtSiteCodeByVendor.Text);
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
        private void BindEmployeeDoc(string EmpId)
        {
            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_SiteDoc] WHERE [SiteCode]='" + txtSiteCodeByVendor.Text + "'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    gvEmpDoc.DataSource = srch;
                    gvEmpDoc.DataBind();
                }
                else
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("SiteId");
                    dt.Columns.Add("DocName");
                    dt.Columns.Add("DocPath");
                    dt.Columns.Add("SaleLink");
                    dt.Rows.Add("", "", "", "");
                    gvEmpDoc.DataSource = dt;
                    gvEmpDoc.DataBind();
                }
            }
            else
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("EmpID");
                dt.Columns.Add("DocName");
                dt.Columns.Add("DocPath");
                dt.Columns.Add("SaleLink");
                dt.Rows.Add("", "", "", "");
                gvEmpDoc.DataSource = dt;
                gvEmpDoc.DataBind();
            }
        }
        protected void btnTAttach_Click(object sender, EventArgs e)
        {

            FileUpload fu = (FileUpload)gvEmpDoc.FooterRow.FindControl("fuEmpDoc");
            TextBox txtDesc = (TextBox)gvEmpDoc.FooterRow.FindControl("txtTDesc");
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
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_SiteDoc] WHERE  [SiteCode]='" + txtSiteCodeByVendor.Text + "'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = System.DateTime.Now.ToString("yyyy-MM-dd") + "_" + txtSiteCodeByVendor.Text + "_Doc" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = System.DateTime.Now.ToString("yyyy-MM-dd") + "_" + txtSiteCodeByVendor.Text + "_Doc" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "TSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/SiteDoc/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_SiteDoc]([SiteCode],[DocName],[DocPath],[SaleLink],[CreatedDate]) VALUES('" + txtSiteCodeByVendor.Text + "','" + txtDesc.Text + "','" + imgName + "','" + file + "','" + System.DateTime.Now.ToString("yyyy-MM-dd") + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_SiteDoc] WHERE [SiteCode]='" + txtSiteCodeByVendor.Text + "'");
                                if (srch != null)
                                {
                                    gvEmpDoc.DataSource = srch;
                                    gvEmpDoc.DataBind();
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
    }
}