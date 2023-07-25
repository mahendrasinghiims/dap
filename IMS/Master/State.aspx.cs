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
    public partial class State : System.Web.UI.Page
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
            sql = "SELECT MAX([StateId])+1 AS SId FROM [tbl_State]";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtStateId.Text = DataReader[0].ToString();
                }
                else
                {
                    txtStateId.Text = "1";
                }
                DataReader.Close();
            }
            else
            {
                txtStateId.Text = "1";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }
            if (ddlCountryId.SelectedIndex > 0)
            {
                DataTable dt = Query.ShowResult.FetchDataTable("SELECT [StateId],[StateName],[CountryId],[dbo].[udf_Country]([CountryId]) AS [CountryNm] FROM [tbl_State] WHERE [CountryId]='" + ddlCountryId.SelectedValue + "' ORDER BY [StateName]");
                if (dt != null)
                {
                    gvState.DataSource = dt;
                    gvState.DataBind();
                    dt.Dispose(); dt.Clear(); dt = null;
                }
                else
                {
                    gvState.DataSource = gvState.EmptyDataText;
                    gvState.DataBind();
                }
            }
            else
            {
                sql = "";
                sql = "SELECT [CountryId],[dbo].[udf_Country]([CountryId]) AS [CountryNm],[StateId],[StateName] FROM [tbl_State] ORDER BY [StateName]";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt != null)
                {
                    gvState.DataSource = dt;
                    gvState.DataBind();
                    dt.Dispose(); dt.Clear(); dt = null;
                }
                else
                {
                    gvState.DataSource = gvState.EmptyDataText;
                    gvState.DataBind();
                }
            }
            //if (DataReader != null) DataReader.Close();
            //DataReader = db.ExecuteReader(CommandType.Text, sql);
            //if (DataReader.Read())
            //{
            //    gvState.DataSource = DataReader;
            //    gvState.DataBind();
            //    DataReader.Close();
            //}
            //else
            //{
            //    gvState.DataSource = gvState.EmptyDataText;
            //    gvState.DataBind();
            //}
            //if (DataReader != null)
            //{
            //    DataReader.Close();
            //}
            txtStateNm.Text = ""; ddlCountryId.SelectedIndex = 0;
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (ddlCountryId.SelectedIndex > 0 && txtStateId.Text.Trim() != "" && txtStateNm.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [StateName] FROM [tbl_State] WHERE [CountryId]='" + ddlCountryId.SelectedValue + "' AND [StateName]='" + txtStateNm.Text.Trim() + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "State \'" + txtStateNm.Text.Trim() + "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('State \'" + txtStateNm.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "INSERT INTO [tbl_State]([CountryId],[StateId],[StateName]) VALUES('" + ddlCountryId.SelectedValue + "','" + txtStateId.Text + "','" + txtStateNm.Text.Trim().Replace("'", "''") + "')";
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

        protected void gvState_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            HiddenField hfCountId = (HiddenField)gvState.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfCountId");
            Label lblStId = (Label)gvState.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblStId");
            Label lblStNm = (Label)gvState.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblStNm");
            ddlCountryId.SelectedValue = hfCountId.Value;
            txtStateId.Text = lblStId.Text;
            txtStateNm.Text = lblStNm.Text;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (ddlCountryId.SelectedIndex > 0 && txtStateId.Text.Trim() != "" && txtStateNm.Text.Trim() != "")
            {
                sql = "";
                sql = "UPDATE [tbl_State] SET [StateName]='" + txtStateNm.Text.Trim().Replace("'", "''") + "' WHERE [CountryId]='" + ddlCountryId.SelectedValue + "' AND [StateId]='" + txtStateId.Text + "'";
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
            if (ddlCountryId.SelectedIndex > 0 && txtStateId.Text.Trim() != "" && txtStateNm.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [CityId] FROM [tbl_City] WHERE [StateId]='" + txtStateId.Text + "'";
                if (DataReader != null) DataReader.Close();
                DataReader = db.ExecuteReader(CommandType.Text, sql);
                if (DataReader.Read())
                {
                    lblMsg.Text = "Please Delete City First...!";
                    DataReader.Close();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Delete City First...!');", true);
                    return;
                }
                sql = "";
                sql = "DELETE FROM [tbl_State] WHERE [CountryId]='" + ddlCountryId.SelectedValue + "' AND [StateId]='" + txtStateId.Text + "'";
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

        protected void ddlCountryId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCountryId.SelectedIndex > 0)
            {
                DataTable dt = Query.ShowResult.FetchDataTable("SELECT [StateId],[StateName],[CountryId],[dbo].[udf_Country]([CountryId]) AS [CountryNm] FROM [tbl_State] WHERE [CountryId]='" + ddlCountryId.SelectedValue + "' ORDER BY [StateName]");
                if (dt != null)
                {
                    gvState.DataSource = dt;
                    gvState.DataBind();
                    dt.Dispose(); dt.Clear(); dt = null;
                }
                else
                {
                    gvState.DataSource = gvState.EmptyDataText;
                    gvState.DataBind();
                }
            }
            else
            {
                gvState.DataSource = gvState.EmptyDataText;
                gvState.DataBind();
            }
        }
    }
}