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
    public partial class Role : System.Web.UI.Page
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
            sql = "SELECT MAX(SNo)+1 AS SId FROM [tbl_Role]";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtRoleId.Text = DataReader[0].ToString();
                }
                else
                {
                    txtRoleId.Text = "1";
                }
                DataReader.Close();
            }
            else
            {
                txtRoleId.Text = "1";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }
            sql = "";
            sql = "SELECT [RoleId],[RoleName] FROM [tbl_Role] ORDER BY [RoleName]";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvRole.DataSource = dt;
                gvRole.DataBind();
                dt.Dispose(); dt.Clear(); dt = null;
            }
            else
            {
                gvRole.DataSource = gvRole.EmptyDataText;
                gvRole.DataBind();
            }
            //if (DataReader != null) DataReader.Close();
            //DataReader = db.ExecuteReader(CommandType.Text, sql);
            //if (DataReader.Read())
            //{
            //    gvDept.DataSource = DataReader;
            //    gvDept.DataBind();
            //    DataReader.Close();
            //}
            //else
            //{
            //    gvDept.DataSource = gvDept.EmptyDataText;
            //    gvDept.DataBind();
            //}
            //if (DataReader != null)
            //{
            //    DataReader.Close();
            //}
            txtRoleNm.Text = "";
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtRoleId.Text.Trim() != "" && txtRoleNm.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [RoleName] FROM [tbl_Role] WHERE [RoleName]='" + txtRoleNm.Text.Trim() + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "Role \'" + txtRoleNm.Text.Trim() + "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Role \'" + txtRoleNm.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "INSERT INTO [tbl_Role]([RoleId],[RoleName]) VALUES('" + txtRoleId.Text + "','" + txtRoleNm.Text.Trim() + "')";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Saved Successfully.";
                    gvbind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Saved Successfully.');", true);
                }
                else
                {
                    lblMsg.Text = "Error In Saving";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                    return;
                }
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }

        }

        protected void gvRole_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            Label lblRoleId = (Label)gvRole.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblRoleId");
            Label lblRoleNm = (Label)gvRole.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblRoleNm");
            txtRoleId.Text = lblRoleId.Text;
            txtRoleNm.Text = lblRoleNm.Text;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtRoleId.Text.Trim() != "" && txtRoleNm.Text.Trim() != "")
            {
                sql = "";
                sql = "UPDATE [tbl_Role] SET [RoleName]='" + txtRoleNm.Text.Trim() + "' WHERE [RoleId]='" + txtRoleId.Text + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Updated Successfully.";
                    gvbind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Updated Successfully.');", true);
                }
                else
                {
                    lblMsg.Text = "Error In Updating";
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
            if (txtRoleId.Text.Trim() != "" && txtRoleNm.Text.Trim() != "")
            {
                sql = "DELETE FROM [tbl_Role] WHERE [RoleId]='" + txtRoleId.Text + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Deleted Successfully.";
                    gvbind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Deleted Successfully.');", true);
                }
                else
                {
                    lblMsg.Text = "Error In Deleting";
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