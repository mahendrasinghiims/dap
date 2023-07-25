using System;
using System.Collections.Generic;
using System.Linq;
using Data_Access;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace IMS.Master
{
    public partial class SiteCenter : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["EId"] != null)
                {
                    //Query.FillDDNon(ddlVendorId, "SELECT [VendorId],[VendorName] FROM [tbl_Vendor] ORDER BY [VendorName]", "VendorName", "VendorId");
                    Query.FillDDNon(ddlVendorId, "SELECT [BrandId],[BrandName] FROM [tbl_Brand] ORDER BY [BrandName]", "BrandName", "BrandId");
                    Query.FillDDNon(ddlCountry, "SELECT [CountryId],[CountryName] FROM [tbl_Country] ORDER BY [CountryName]", "CountryName", "CountryId");
                    Query.FillDDNon(ddlSiteSSVR, "SELECT [EmpId],[EmpName] FROM [tbl_Employee] WHERE [RoleId]='2' ORDER BY [EmpName]", "EmpName", "EmpId");
                    Query.FillDDNon(ddlSiteDEO, "SELECT [EmpId],[EmpName] FROM [tbl_Employee] WHERE [RoleId]='1' ORDER BY [EmpName]", "EmpName", "EmpId");
                    ddlVendorId.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlCountry.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlSiteSSVR.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlSiteDEO.Items.Insert(0, new ListItem("---Select---", "0"));
                    gvbind();
                }
                else
                {
                    Response.Redirect("../default.aspx");
                }
            }
        }

        protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCountry.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlState, "SELECT [StateId],[StateName] FROM [tbl_State] WHERE [CountryId]='" + ddlCountry.SelectedValue + "' ORDER BY [StateName]", "StateName", "StateId");
                ddlState.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                ddlState.Items.Clear();
                ddlCity.Items.Clear();
            }

        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlState.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlCity, "SELECT [CityId],[CityName] FROM [tbl_City] WHERE [StateId]='" + ddlState.SelectedValue + "' ORDER BY [CityName]", "CityName", "CityId");
                ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                ddlCity.Items.Clear();
            }
        }
        void gvbind()
        {
            sql = "";
            sql = "SELECT MAX(SNo)+1 AS SId FROM [tbl_Site]";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtSiteId.Text = "S00" + DataReader[0].ToString();
                }
                else
                {
                    txtSiteId.Text = "S001";
                }
                DataReader.Close();
            }
            else
            {
                txtSiteId.Text = "S001";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }
            sql = "";
            sql = "SELECT [dbo].[udf_Brand]([VendorId]) AS [VendorNm],[VendorId],[SiteId],[SiteCode],[SiteName],[SiteAdd],[dbo].[udf_Country]([SiteCountry]) AS [CountryNm],[SiteCountry],[dbo].[udf_State]([SiteState]) AS [StateNm],[SiteState],[dbo].[udf_City]([SiteCity]) AS [CityNm],[SiteCity],[SitePin],[ContactNo],[EmailId],[dbo].[udf_Emp]([SSVR]) AS [SSVRNm],[SSVR],[dbo].[udf_Emp]([DEO]) AS [DEONm],[DEO] FROM [tbl_Site] WHERE [VendorId]='"+ddlVendorId.SelectedValue+"' ORDER BY [SiteName]";
            DataTable dtSite = Query.ShowResult.FetchDataTable(sql);
            if (dtSite != null)
            {
                gvSite.DataSource = dtSite;
                gvSite.DataBind();
                dtSite.Dispose(); dtSite.Clear(); dtSite = null;
            }
            else
            {
                gvSite.DataSource = gvSite.EmptyDataText;
                gvSite.DataBind();
            }
            txtSiteCode.Text = "";
            txtsiteName.Text = ""; txtAddress.Text = ""; txtPin.Text = ""; txtContactNo.Text = ""; txtEmail.Text = "";
            ddlCountry.SelectedIndex = 0; ddlState.Items.Clear(); ddlCity.Items.Clear();//ddlVendorId.SelectedIndex = 0;
            ddlState.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlSiteSSVR.SelectedIndex = 0; ddlSiteDEO.SelectedIndex = 0;
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtSiteCode.Text.Trim()!="" && txtsiteName.Text.Trim() != "" && ddlCountry.SelectedIndex > 0 && ddlVendorId.SelectedIndex>0)
            {
                sql = "";
                sql = "SELECT [SiteCode] FROM [tbl_Site] WHERE [SiteCode]='" + txtSiteCode.Text.Trim() + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "Site \'" + txtSiteCode.Text.Trim()+"("+txtsiteName.Text.Trim()+")"+ "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Site \'" + txtSiteCode.Text.Trim() + "(" + txtsiteName.Text.Trim() + ")" + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "INSERT INTO [tbl_Site]([VendorId],[SiteId],[SiteCode],[SiteName],[SiteAdd],[SiteCountry],[SiteState],[SiteCity],[SitePin],[ContactNo],[EmailId],[SSVR],[DEO]) VALUES('" + ddlVendorId.SelectedValue + "','" + txtSiteId.Text + "','" + txtSiteCode.Text.Trim() + "','" + txtsiteName.Text.Trim() + "','" + txtAddress.Text.Trim().Replace("'", "''") + "','" + ddlCountry.SelectedValue + "','" + ddlState.SelectedValue + "','" + ddlCity.SelectedValue + "','" + txtPin.Text.Trim() + "','" + txtContactNo.Text.Trim() + "','" + txtEmail.Text.Trim() + "','"+ddlSiteSSVR.SelectedValue+"','"+ddlSiteDEO.SelectedValue+"')";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Saved Successfully.";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Saved Successfully.');", true);
                    gvbind();
                }
                else
                {
                    lblMsg.Text = "Error In Saving...!";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                    return;
                }
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }
        }

        protected void gvSite_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            HiddenField hfVendorId = (HiddenField)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfVendorId");
            HiddenField hfCountry = (HiddenField)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfCountry");
            HiddenField hfState = (HiddenField)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfState");
            HiddenField hfCity = (HiddenField)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfCity");
            HiddenField hfSiteSSVR = (HiddenField)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfSiteSSVR");
            HiddenField hfSiteDeo = (HiddenField)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfSiteDeo");
            Label lblVendorNm = (Label)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblVendorNm");
            Label lblSiteId = (Label)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblSiteId");
            Label lblSiteCode = (Label)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblSiteCode");
            Label lblSiteName = (Label)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblSiteName");
            Label lblAddress = (Label)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblAddress");
            Label lblContact = (Label)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblContact");
            Label lblEmailId = (Label)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEmailId");
            Label lblPin = (Label)gvSite.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPin");
            ddlVendorId.SelectedValue = hfVendorId.Value;
            txtSiteId.Text = lblSiteId.Text;
            txtSiteCode.Text = lblSiteCode.Text;
            txtsiteName.Text = lblSiteName.Text;
            txtAddress.Text = lblAddress.Text;
            txtPin.Text = lblPin.Text;
            txtContactNo.Text = lblContact.Text;
            txtEmail.Text = lblEmailId.Text;
            ddlCountry.SelectedValue = hfCountry.Value;
            Query.FillDDNon(ddlState, "SELECT [StateId],[StateName] FROM [tbl_State] WHERE [CountryId]='" + ddlCountry.SelectedValue + "' ORDER BY [StateName]", "StateName", "StateId");
            ddlState.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlState.SelectedValue = hfState.Value;
            Query.FillDDNon(ddlCity, "SELECT [CityId],[CityName] FROM [tbl_City] WHERE [StateId]='" + ddlState.SelectedValue + "' ORDER BY [CityName]", "CityName", "CityId");
            ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlCity.SelectedValue = hfCity.Value;
            ddlSiteSSVR.SelectedValue = hfSiteSSVR.Value;
            ddlSiteDEO.SelectedValue = hfSiteDeo.Value;

        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtSiteCode.Text.Trim() != "" && txtsiteName.Text.Trim() != "" && ddlCountry.SelectedIndex > 0 && ddlVendorId.SelectedIndex > 0)
            {
                sql = "";
                sql = "UPDATE [tbl_Site] SET [SiteCode]='"+txtSiteCode.Text.Trim()+"',[SiteName]='"+txtsiteName.Text.Trim()+"',[SiteAdd]='" + txtAddress.Text.Trim().Replace("'", "''") + "',[SiteCountry]='" + ddlCountry.SelectedValue + "',[SiteState]='" + ddlState.SelectedValue + "',[SiteCity]='" + ddlCity.SelectedValue + "',[SitePin]='" + txtPin.Text.Trim() + "',[ContactNo]='" + txtContactNo.Text.Trim() + "',[EmailId]='" + txtEmail.Text.Trim() + "',[SSVR]='"+ddlSiteSSVR.SelectedValue+"',[DEO]='"+ddlSiteDEO.SelectedValue+"' WHERE [VendorId]='"+ddlVendorId.SelectedValue+"' AND [SiteId]='"+txtSiteId.Text+"'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Updated Successfully.";
                    gvbind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Updated Successfully.');", true);
                }
                else
                {
                    lblMsg.Text = "Error In Updating...!";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Updating...!');", true);
                    return;
                }
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }
        }
        protected void btnDel_Click(object sender, EventArgs e)
        {
            if (ddlVendorId.SelectedIndex > 0 && txtSiteId.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [EmpName] FROM [tbl_Employee] WHERE [SiteId]='" + txtSiteCode.Text.Trim() + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "Please Delete Employee First...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Delete Employee First...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "DELETE FROM [tbl_Site] WHERE [VendorId]='" + ddlVendorId.SelectedValue + "' AND [SiteId]='" + txtSiteId.Text + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Deleted Successfully.";
                    gvbind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Deleted Successfully.');", true);
                }
                else
                {
                    lblMsg.Text = "Error In Deletion...!";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Updating...!');", true);
                    return;
                }
            }
        }

        protected void ddlVendorId_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvbind();
        }

    }
}