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
    public partial class ContactInfo : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                gvbind();
            }
        }
        void gvbind()
        {
            sql = "";
            sql = "SELECT ID,[Email],[Name],MobileNo FROM [tbl_contactinfo] ORDER BY ID DESC";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvContactInfo.DataSource = dt;
                gvContactInfo.DataBind();
                dt.Dispose(); dt.Clear(); dt = null;
            }
            else
            {
                gvContactInfo.DataSource = gvContactInfo.EmptyDataText;
                gvContactInfo.DataBind();
            }

            txtEmail.Text = "";
            txtName.Text = "";
            txtPhone.Text = "";
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtPhone.Text.Trim() != "" && txtName.Text.Trim() != "" && txtEmail.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT ID,Email,MobileNo FROM [tbl_contactinfo] WHERE [MobileNo]='" + txtPhone.Text.Trim() + "' and Email='" + txtEmail.Text + "' ";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "Mobile No \'" + txtPhone.Text.Trim() + "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Mobile No \'" + txtPhone.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "INSERT INTO [tbl_contactinfo](Name,Email,MobileNo) VALUES('" + txtName.Text + "','" + txtEmail.Text.Trim() + "','" + txtPhone.Text.Trim() + "')";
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

        protected void gvContactInfo_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            HiddenField ID = (HiddenField)gvContactInfo.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfItemCat");
            Label lblName = (Label)gvContactInfo.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblName");
            Label lblEmail = (Label)gvContactInfo.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEmail");
            Label lblPhone = (Label)gvContactInfo.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPhone");
            txtName.Text = lblName.Text;
            txtEmail.Text = lblEmail.Text;
            txtPhone.Text = lblPhone.Text;
            txtId.Text = ID.Value;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtPhone.Text.Trim() != "" && txtName.Text.Trim() != "" && txtEmail.Text.Trim() != "")
            {
                sql = "";
                sql = "UPDATE [tbl_contactinfo] SET [Name]='" + txtName.Text.Trim() + "',[Email]='" + txtEmail.Text.Trim() + "',[MobileNo]='" + txtPhone.Text.Trim() + "' WHERE [ID]='" + txtId.Text + "'";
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
            if (txtPhone.Text.Trim() != "" && txtName.Text.Trim() != "" && txtEmail.Text.Trim() != "")
            {
                sql = "";
                sql = "DELETE FROM [tbl_contactinfo] WHERE [ID]='" + txtId.Text + "'";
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