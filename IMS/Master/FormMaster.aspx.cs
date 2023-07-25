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
using IMSDataProvider;
using IMSCommon;
using IMS.Helper;

namespace IMS.Master
{
    public partial class FormMaster : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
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
            sql = "SELECT [FormId],[FormName] FROM [M_FormName] ORDER BY [FormName]";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvForm.DataSource = dt;
                gvForm.DataBind();
                dt.Dispose(); dt.Clear(); dt = null;
            }
            else
            {
                gvForm.DataSource = gvForm.EmptyDataText;
                gvForm.DataBind();
            }
            //if (DataReader != null) DataReader.Close();
            //DataReader = db.ExecuteReader(CommandType.Text, sql);
            //if (DataReader.Read())
            //{
            //    gvBrand.DataSource = DataReader;
            //    gvBrand.DataBind();
            //    DataReader.Close();
            //}
            //else
            //{
            //    gvBrand.DataSource = gvBrand.EmptyDataText;
            //    gvBrand.DataBind();
            //}
            //if (DataReader != null)
            //{
            //    DataReader.Close();
            //}
            txtFormName.Text = "";
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFormName.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [FormName] FROM [M_FormName] WHERE [FormName]='" + txtFormName.Text.Trim() + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "Form \'" + txtFormName.Text.Trim() + "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Form \'" + txtFormName.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "INSERT INTO [M_FormName]([FormName]) VALUES('" + txtFormName.Text.Trim() + "')";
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

        protected void gvForm_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            Label lblFormId = (Label)gvForm.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblFormId");
            Label lblFormName = (Label)gvForm.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblFormName");
            txtFormId.Text = lblFormId.Text;
            txtFormName.Text = lblFormName.Text;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtFormName.Text.Trim() != "")
            {
                sql = "";
                sql = "UPDATE [M_FormName] SET [FormName]='" + txtFormName.Text.Trim() + "' WHERE [FormId]='" + txtFormId.Text + "'";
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
            if (txtFormName.Text.Trim() != "")
            {
                
                sql = "";
                sql = "DELETE FROM [M_FormName] WHERE [FormId]='" + txtFormId.Text + "'";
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