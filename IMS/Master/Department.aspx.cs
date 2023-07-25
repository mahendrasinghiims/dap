using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Master
{
    public partial class Department : System.Web.UI.Page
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
            sql = "SELECT MAX(SNo)+1 AS SId FROM [tbl_Department]";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtDeptId.Text = DataReader[0].ToString();
                }
                else
                {
                    txtDeptId.Text = "1";
                }
                DataReader.Close();
            }
            else
            {
                txtDeptId.Text = "1";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }
            sql = "";
            sql = "SELECT [DepartmentId],[DepartmentName] FROM [tbl_Department] ORDER BY [DepartmentName]";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvDept.DataSource = dt;
                gvDept.DataBind();
                dt.Dispose(); dt.Clear(); dt = null;
            }
            else
            {
                gvDept.DataSource = gvDept.EmptyDataText;
                gvDept.DataBind();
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
            txtDeptNm.Text = "";
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtDeptId.Text.Trim() != "" && txtDeptNm.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [DepartmentName] FROM [tbl_Department] WHERE [DepartmentName]='" + txtDeptNm.Text.Trim() + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "Department \'" + txtDeptNm.Text.Trim() + "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Department \'" + txtDeptNm.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "INSERT INTO [tbl_Department]([DepartmentId],[DepartmentName]) VALUES('" + txtDeptId.Text + "','" + txtDeptNm.Text.Trim() + "')";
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

        protected void gvDept_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            Label lblDeptId = (Label)gvDept.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblDeptId");
            Label lblDeptNm = (Label)gvDept.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblDeptNm");
            txtDeptId.Text = lblDeptId.Text;
            txtDeptNm.Text = lblDeptNm.Text;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtDeptId.Text.Trim() != "" && txtDeptNm.Text.Trim() != "")
            {
                sql = "";
                sql = "UPDATE [tbl_Department] SET [DepartmentName]='" + txtDeptNm.Text.Trim() + "' WHERE [DepartmentId]='" + txtDeptId.Text + "'";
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
            if (txtDeptId.Text.Trim() != "" && txtDeptNm.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [DepartmentId] FROM [tbl_Designation] WHERE [DepartmentId]='" + txtDeptId.Text + "'";
                if (DataReader != null) DataReader.Close();
                DataReader = db.ExecuteReader(CommandType.Text, sql);
                if (DataReader.Read())
                {
                    lblMsg.Text = "Please Delete First Designation...!";
                    DataReader.Close();
                    return;
                }
                sql = "";
                sql = "DELETE FROM [tbl_Department] WHERE [DepartmentId]='" + txtDeptId.Text + "'";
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