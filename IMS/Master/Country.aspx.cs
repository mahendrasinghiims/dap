using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using Data_Access;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace IMS.Master
{
    public partial class Country : System.Web.UI.Page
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
            sql = "SELECT MAX([CountryId])+1 AS SId FROM [tbl_Country]";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtCountryId.Text = DataReader[0].ToString();
                }
                else
                {
                    txtCountryId.Text = "1";
                }
                DataReader.Close();
            }
            else
            {
                txtCountryId.Text = "1";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }
            sql = "";
            sql = "SELECT [CountryId],[CountryName] FROM [tbl_Country] ORDER BY [CountryName]";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvCountry.DataSource = dt;
                gvCountry.DataBind();
                dt.Dispose(); dt.Clear(); dt = null;
            }
            else
            {
                gvCountry.DataSource = gvCountry.EmptyDataText;
                gvCountry.DataBind();
            }
            //if (DataReader != null) DataReader.Close();
            //DataReader = db.ExecuteReader(CommandType.Text, sql);
            //if (DataReader.Read())
            //{
            //    gvCountry.DataSource = DataReader;
            //    gvCountry.DataBind();
            //    DataReader.Close();
            //}
            //else
            //{
            //    gvCountry.DataSource = gvCountry.EmptyDataText;
            //    gvCountry.DataBind();
            //}
            //if (DataReader != null)
            //{
            //    DataReader.Close();
            //}
            txtCountryNm.Text = "";
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtCountryId.Text.Trim() != "" && txtCountryNm.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [CountryName] FROM [tbl_Country] WHERE [CountryName]='" + txtCountryNm.Text.Trim() + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "Country \'" + txtCountryNm.Text.Trim() + "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Country \'" + txtCountryNm.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "INSERT INTO [tbl_Country]([CountryId],[CountryName]) VALUES('" + txtCountryId.Text + "','" + txtCountryNm.Text.Trim().Replace("'","''") + "')";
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

        protected void gvCountry_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            Label lblCountId = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCountId");
            Label lblCountNm = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCountNm");
            txtCountryId.Text = lblCountId.Text;
            txtCountryNm.Text = lblCountNm.Text;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtCountryId.Text.Trim() != "" && txtCountryNm.Text.Trim() != "")
            {
                sql = "";
                sql = "UPDATE [tbl_Country] SET [CountryName]='" + txtCountryNm.Text.Trim().Replace("'", "''") + "' WHERE [CountryId]='" + txtCountryId.Text + "'";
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
            if (txtCountryId.Text.Trim() != "" && txtCountryNm.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [StateId] FROM [tbl_State] WHERE [CountryId]='" + txtCountryId.Text + "'";
                if (DataReader != null) DataReader.Close();
                DataReader = db.ExecuteReader(CommandType.Text, sql);
                if (DataReader.Read())
                {
                    lblMsg.Text = "Please Delete State First...!";
                    DataReader.Close();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Delete State First...!');", true);
                    return;
                }
                sql = "";
                sql = "DELETE FROM [tbl_Country] WHERE [CountryId]='" + txtCountryId.Text + "'";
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
    }
}