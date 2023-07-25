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
    public partial class Bank : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                    ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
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
            sql = "SELECT MAX(SNo)+1 AS SId FROM [tbl_Bank]";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtBankId.Text = "BNK00" + DataReader[0].ToString();
                }
                else
                {
                    txtBankId.Text = "BNK001";
                }
                DataReader.Close();
            }
            else
            {
                txtBankId.Text = "BNK001";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }
            sql = "";
            sql = "SELECT [SiteId],[BankId],[BankName],[AcNo],[TransitNo],[BranchNumber],[Branch],[Address] FROM [tbl_Bank] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [BankName]";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvBank.DataSource = dt;
                gvBank.DataBind();
                dt.Dispose(); dt.Clear(); dt = null;
            }
            else
            {
                gvBank.DataSource = gvBank.EmptyDataText;
                gvBank.DataBind();
            }
            txtBankNm.Text = ""; txtBranch.Text = "";
            txtAddress.Text = ""; txtAccountNo.Text = "";
            txtTransitNo.Text = txtBranchNumber.Text = "";
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvbind();
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtBankId.Text.Trim() != "" && txtBankNm.Text.Trim() != "" && ddlSite.SelectedIndex > 0)
            {
                sql = "";
                sql = "SELECT [BankName] FROM [tbl_Bank] WHERE [BankName]='" + txtBankNm.Text.Trim() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "Bank \'" + txtBankNm.Text.Trim() + "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Category \'" + txtBankNm.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "INSERT INTO [tbl_Bank]([VendorId],[SiteId],[BankId],[BankName],[AcNo],[TransitNo],[BranchNumber],[Branch],[Address]) VALUES('" + Session["VId"].ToString() +
                    "','" + ddlSite.SelectedValue + "','" + txtBankId.Text + "','" + txtBranchNumber.Text.Trim() + "','" + txtBankNm.Text.Trim() + "','" + txtAccountNo.Text.Trim() + "','" +
                    txtTransitNo.Text.Trim() + "','" + txtBranch.Text.Trim().Replace("'", "''") + "','" + txtAddress.Text.Trim().Replace("'", "''") + "')";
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

        protected void gvBank_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            Label lblBankId = (Label)gvBank.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblBankId");
            Label lblBankNm = (Label)gvBank.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblBankNm");
            Label lblBranch = (Label)gvBank.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblBranch");
            Label lblBranchNo = (Label)gvBank.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblBranchNo");
            Label lblAddress = (Label)gvBank.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblAddress");
            Label lblAccountNo = (Label)gvBank.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblAccountNo");
            Label lblTransitNo = (Label)gvBank.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblTransitNo");
            HiddenField hfSiteId = (HiddenField)gvBank.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfSiteId");
            txtBankId.Text = lblBankId.Text;
            txtBankNm.Text = lblBankNm.Text;
            txtBranch.Text = lblBranch.Text;
            txtAddress.Text = lblAddress.Text;
            txtAccountNo.Text = lblAccountNo.Text;
            txtTransitNo.Text = lblTransitNo.Text;
            txtBranchNumber.Text = lblBranchNo.Text;
            ddlSite.SelectedValue = hfSiteId.Value;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtBankId.Text.Trim() != "" && txtBankNm.Text.Trim() != "" && ddlSite.SelectedIndex > 0)
            {
                sql = "";
                sql = "UPDATE [tbl_Bank] SET [BankName]='" + txtBankNm.Text.Trim() + "',[AcNo]='" + txtAccountNo.Text.Trim() +
                    "',[TransitNo]='" + txtTransitNo.Text.Trim() + "',[BranchNumber]='" + txtBranchNumber.Text.Trim().Replace("'", "''") + "',[Branch]='" + txtBranch.Text.Trim().Replace("'", "''") + "',[Address]='" + txtAddress.Text.Trim().Replace("'", "''") +
                    "' WHERE [BankId]='" + txtBankId.Text + "' AND [SiteId]='" + ddlSite.SelectedValue + "'";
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
            if (txtBankId.Text.Trim() != "" && txtBankNm.Text.Trim() != "")
            {
                //sql = "";
                //sql = "SELECT [BankId] FROM [tbl_Bank] WHERE [CategoryId]='" + txtCategoryId.Text + "'";
                //if (DataReader != null) DataReader.Close();
                //DataReader = db.ExecuteReader(CommandType.Text, sql);
                //if (DataReader.Read())
                //{
                //    lblMsg.Text = "Please Delete SubCategory First...!";
                //    DataReader.Close();
                //    return;
                //}
                //sql = "";
                //sql = "SELECT [Category] FROM [tbl_Item] WHERE [Category]='" + txtCategoryId.Text + "'";
                //if (DataReader != null) DataReader.Close();
                //DataReader = db.ExecuteReader(CommandType.Text, sql);
                //if (DataReader.Read())
                //{
                //    lblMsg.Text = "Please Delete Item First...!";
                //    DataReader.Close();
                //    return;
                //}
                sql = "";
                sql = "DELETE FROM [tbl_Bank] WHERE [BankId]='" + txtBankId.Text + "'";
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