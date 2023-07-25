using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Master
{
    public partial class Designation : System.Web.UI.Page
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
                    Query.FillDDNon(ddlDeptId, "SELECT [DepartmentId],[DepartmentName] FROM [tbl_Department] ORDER BY [DepartmentName]", "DepartmentName", "DepartmentId");
                    ddlDeptId.Items.Insert(0, new ListItem("---Select---", "0"));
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
            sql = "SELECT MAX(SNo)+1 AS SId FROM [tbl_Designation]";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtDesigId.Text = DataReader[0].ToString();
                }
                else
                {
                    txtDesigId.Text = "1";
                }
                DataReader.Close();
            }
            else
            {
                txtDesigId.Text = "1";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }
            sql = "";
            sql = "SELECT [DesignationId],[DesignationName],[ShortName],[DepartmentId],[dbo].[udf_Department]([DepartmentId]) AS [DepartmentNm] FROM [tbl_Designation] ORDER BY [DesignationName]";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvDesig.DataSource = dt;
                gvDesig.DataBind();
                dt.Dispose(); dt.Clear(); dt = null;
            }
            else
            {
                gvDesig.DataSource = gvDesig.EmptyDataText;
                gvDesig.DataBind();
            }
            //if (DataReader != null) DataReader.Close();
            //DataReader = db.ExecuteReader(CommandType.Text, sql);
            //if (DataReader.Read())
            //{
            //    gvDesig.DataSource = DataReader;
            //    gvDesig.DataBind();
            //    DataReader.Close();
            //}
            //else
            //{
            //    gvDesig.DataSource = gvDesig.EmptyDataText;
            //    gvDesig.DataBind();
            //}
            //if (DataReader != null)
            //{
            //    DataReader.Close();
            //}
            txtDesigNm.Text = ""; ddlDeptId.SelectedIndex = 0;
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
            ddlDeptId.Enabled = true;
        }


        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (ddlDeptId.SelectedIndex > 0 && txtDesigId.Text.Trim() != "" && txtDesigNm.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [DesignationName] FROM [tbl_Designation] WHERE [DepartmentId]='" + ddlDeptId.SelectedValue + "' AND [DesignationName]='" + txtDesigNm.Text.Trim() + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "DesignationName \'" + txtDesigNm.Text.Trim() + "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('DesignationName \'" + txtDesigNm.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "INSERT INTO [tbl_Designation]([DesignationId],[DesignationName],[ShortName],[DepartmentId]) VALUES('" + txtDesigId.Text + "','" + txtDesigNm.Text.Trim() + "','','" + ddlDeptId.SelectedValue + "')";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Saved Successfully";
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

        protected void gvDesig_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            HiddenField hfDeptId = (HiddenField)gvDesig.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfDeptId");
            Label lblDesigId = (Label)gvDesig.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblDesigId");
            Label lblDesigNm = (Label)gvDesig.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblDesigNm");
            ddlDeptId.SelectedValue = hfDeptId.Value;
            txtDesigId.Text = lblDesigId.Text;
            txtDesigNm.Text = lblDesigNm.Text;
            ddlDeptId.Enabled = false;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (ddlDeptId.SelectedIndex > 0 && txtDesigId.Text.Trim() != "" && txtDesigNm.Text.Trim() != "")
            {
                sql = "";
                sql = "UPDATE [tbl_Designation] SET [DesignationName]='" + txtDesigNm.Text.Trim() + "' WHERE [DepartmentId]='" + ddlDeptId.SelectedValue + "' AND [DesignationId]='" + txtDesigId.Text + "'";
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
            if (ddlDeptId.SelectedIndex > 0 && txtDesigId.Text.Trim() != "" && txtDesigNm.Text.Trim() != "")
            {
                sql = "";
                sql = "DELETE FROM [tbl_Designation] WHERE [DepartmentId]='" + ddlDeptId.SelectedValue + "' AND [DesignationId]='" + txtDesigId.Text + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Deleted Successfully.";
                    gvbind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Deleted Successfully.');", true);
                }
                else
                {
                    lblMsg.Text = "Error In Deleting..!";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deleting..!');", true);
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