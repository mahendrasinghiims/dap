using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Data_Access;
using System.Data;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace IMS.Master
{
    public partial class City : System.Web.UI.Page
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
                    Query.FillDDNon(ddlCountryId, "SELECT [CountryId],[CountryName] FROM [tbl_Country] ORDER BY [CountryName]", "CountryName", "CountryId");
                    ddlCountryId.Items.Insert(0, new ListItem("---Select---", "0"));
                    gvbind();
                }
                else
                {
                    Response.Redirect("../default.aspx");
                }
            }
        }

        void gvbind()
        {
            sql = "";
            sql = "SELECT MAX([CityId])+1 AS SId FROM [tbl_City]";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtCityId.Text = DataReader[0].ToString();
                }
                else
                {
                    txtCityId.Text = "1";
                }
                DataReader.Close();
            }
            else
            {
                txtCityId.Text = "1";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }
            if (ddlCountryId.SelectedIndex > 0 && ddlStateId.SelectedIndex > 0)
            {
                DataTable dt = Query.ShowResult.FetchDataTable("SELECT [CityId],[CityName],[StateId],[CountryId],[dbo].[udf_State]([StateId]) AS [StateNm],[dbo].[udf_Country]([CountryId]) AS [CountryNm] FROM [tbl_City] WHERE /*[CountryId]='" + ddlCountryId.SelectedValue + "' AND*/ [StateId]='" + ddlStateId.SelectedValue + "'  ORDER BY [CityName]");
                if (dt != null)
                {
                    gvCity.DataSource = dt;
                    gvCity.DataBind();
                    dt.Dispose(); dt.Clear(); dt = null;
                }
                else
                {
                    gvCity.DataSource = gvCity.EmptyDataText;
                    gvCity.DataBind();
                }

            }
            else
            {
                sql = "";
                sql = "SELECT '' [CountryId],'' [CountryNm],[StateId],[dbo].[udf_State]([StateId]) AS [StateNm],[CityId],[CityName] FROM [tbl_City] ORDER BY [StateName]";
                DataTable dtSite = Query.ShowResult.FetchDataTable(sql);
                if (dtSite != null)
                {
                    gvCity.DataSource = dtSite;
                    gvCity.DataBind();
                    dtSite.Dispose(); dtSite.Clear(); dtSite = null;
                }
                else
                {
                    gvCity.DataSource = gvCity.EmptyDataText;
                    gvCity.DataBind();
                }
            }
            //if (DataReader != null) DataReader.Close();
            //DataReader = db.ExecuteReader(CommandType.Text, sql);
            //if (DataReader.Read())
            //{
            //    gvSubSubCat.DataSource = DataReader;
            //    gvSubSubCat.DataBind();
            //    DataReader.Close();
            //}
            //else
            //{
            //    gvSubSubCat.DataSource = gvSubSubCat.EmptyDataText;
            //    gvSubSubCat.DataBind();
            //}
            //if (DataReader != null)
            //{
            //    DataReader.Close();
            //}
            txtCityNm.Text = "";
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtCityId.Text.Trim() != "" && txtCityNm.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [CityName] FROM [tbl_City] WHERE [CountryId]='" + ddlCountryId.SelectedValue + "' AND [StateId]='" + ddlStateId.SelectedValue + "' AND [CityName]='" + txtCityNm.Text.Trim() + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "City \'" + txtCityNm.Text.Trim() + "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('City \'" + txtCityNm.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "INSERT INTO [tbl_City]([CountryId],[StateId],[CityId],[CityName]) VALUES('" + ddlCountryId.SelectedValue + "','" + ddlStateId.SelectedValue + "','" + txtCityId.Text + "','" + txtCityNm.Text.Trim().Replace("'", "''") + "')";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Saved Successfully.";
                    gvbind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Saved Successfully.');", true);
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

        protected void ddlCountryId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCountryId.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlStateId, "SELECT [StateId],[StateName] FROM [tbl_State] WHERE [CountryId]='" + ddlCountryId.SelectedValue + "' ORDER BY [StateName]", "StateName", "StateId");
                ddlStateId.Items.Insert(0, new ListItem("---Select---", "0"));
                //DataTable dt = Query.ShowResult.FetchDataTable("SELECT [CityId],[CityName],[StateId],[CountryId],[dbo].[udf_State]([StateId]) AS [StateNm],[dbo].[udf_Country]([CountryId]) AS [CountryNm] FROM [tbl_City] WHERE [CountryId]='" + ddlCountryId.SelectedValue + "' ORDER BY [StateNm],[CityName]");
                //if (dt != null)
                //{
                //    gvCity.DataSource = dt;
                //    gvCity.DataBind();
                //    dt.Dispose(); dt.Clear(); dt = null;
                //}
                //else
                //{
                //    gvCity.DataSource = gvCity.EmptyDataText;
                //    gvCity.DataBind();
                //}
            }
            else
            {
                ddlStateId.Items.Clear();
                ddlStateId.Items.Insert(0, new ListItem("---Select---", "0"));
                gvCity.DataSource = gvCity.EmptyDataText;
                gvCity.DataBind();
            }
        }

        protected void gvCity_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            HiddenField hfCountId = (HiddenField)gvCity.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfCountId");
            HiddenField hfSId = (HiddenField)gvCity.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfSId");
            Label lblCId = (Label)gvCity.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCId");
            Label lblCNm = (Label)gvCity.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCNm");
            ddlCountryId.SelectedValue = hfCountId.Value;
            Query.FillDDNon(ddlStateId, "SELECT [StateId],[StateName] FROM [tbl_State] WHERE [CountryId]='" + hfCountId.Value + "' ORDER BY [StateName]", "StateName", "StateId");
            ddlStateId.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlStateId.SelectedValue = hfSId.Value;
            txtCityId.Text = lblCId.Text;
            txtCityNm.Text = lblCNm.Text;

        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtCityId.Text.Trim() != "" && txtCityNm.Text.Trim() != "")
            {
                sql = "";
                sql = "UPDATE [tbl_City] SET [CityName]='" + txtCityNm.Text.Trim().Replace("'", "''") + "' WHERE [CountryId]='" + ddlCountryId.SelectedValue + "' AND [StateId]='" + ddlStateId.SelectedValue + "' AND [CityId]='" + txtCityId.Text + "'";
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
            if (txtCityId.Text.Trim() != "" && txtCityNm.Text.Trim() != "")
            {
                sql = "";
                sql = "DELETE FROM [tbl_City] WHERE [CountryId]='" + ddlCountryId.SelectedValue + "' AND [StateId]='" + ddlStateId.SelectedValue + "' AND [CityId]='" + txtCityId.Text + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Deleted Successfully.";
                    gvbind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Deleted Successfully.');", true);
                }
                else
                {
                    lblMsg.Text = "Error In Deleting...!";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deleting...!');", true);
                    return;
                }
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }
        }

        protected void ddlStateId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCountryId.SelectedIndex > 0 && ddlStateId.SelectedIndex>0)
            {
                DataTable dt = Query.ShowResult.FetchDataTable("SELECT [CityId],[CityName],[StateId],[CountryId],[dbo].[udf_State]([StateId]) AS [StateNm],[dbo].[udf_Country]([CountryId]) AS [CountryNm] FROM [tbl_City] WHERE /*[CountryId]='" + ddlCountryId.SelectedValue + "' AND*/ [StateId]='"+ddlStateId.SelectedValue+"'  ORDER BY [CityName]");
                if (dt != null)
                {
                    gvCity.DataSource = dt;
                    gvCity.DataBind();
                    dt.Dispose(); dt.Clear(); dt = null;
                }
                else
                {
                    gvCity.DataSource = gvCity.EmptyDataText;
                    gvCity.DataBind();
                }
            }
            else
            {
                gvCity.DataSource = gvCity.EmptyDataText;
                gvCity.DataBind();
            }
        }
    }
}