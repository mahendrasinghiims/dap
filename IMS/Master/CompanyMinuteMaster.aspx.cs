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
    public partial class CompanyMinuteMaster : System.Web.UI.Page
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
                    Query.FillDDNon(ddlCity, "EXEC usp_GetCity", "CityName", "CityId");
                    ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
                    Query.FillDDNon(ddlSahreCity, "EXEC usp_GetCity", "CityName", "CityId");
                    ddlSahreCity.Items.Insert(0, new ListItem("---Select---", "0"));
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
            sql = "EXEC usp_GetCompanyBookList";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvCompanyBook.DataSource = dt;
                gvCompanyBook.DataBind();
                dt.Dispose(); dt.Clear(); dt = null;
            }
            else
            {
                gvCompanyBook.DataSource = gvCompanyBook.EmptyDataText;
                gvCompanyBook.DataBind();
            }
            
            //btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        private void FillPayrollCompanyDetails()
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetAllPayrollCompanyDetails";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt != null)
                {
                    gvShareHoldingList.DataSource = dt;
                    gvShareHoldingList.DataBind();
                    dt.Dispose(); dt.Clear(); dt = null;
                }
                else
                {
                    gvShareHoldingList.DataSource = gvShareHoldingList.EmptyDataText;
                    gvShareHoldingList.DataBind();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void gvCompanyBook_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            Label lblPayrollCompanyId = (Label)gvCompanyBook.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPayrollCompanyId");
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            sql = "EXEC usp_GetPayrollCompany '" + lblPayrollCompanyId.Text + "'";
            DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                dt = ds.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    txtPayrollCompanyId.Text = dt.Rows[0]["PayrollCompanyId"].ToString();
                    //txtPayrollCompanyName.Text = dt.Rows[0]["PayrollCompanyName"].ToString();
                    //txtGstNumber.Text = dt.Rows[0]["GSTNumber"].ToString();
                    txtAddress.Text = dt.Rows[0]["Address"].ToString();
                    ddlCity.SelectedValue = dt.Rows[0]["City"].ToString();
                    txtProvinceName.Text = dt.Rows[0]["ProvinceName"].ToString();
                    txtPostalCode.Text = dt.Rows[0]["PostalCode"].ToString();
                    txtPhoneNo.Text = dt.Rows[0]["PhoneNo"].ToString();
                    txtEmail.Text = dt.Rows[0]["EMail"].ToString();
                    //txtEmailPassword.Text = dt.Rows[0]["Password"].ToString();
                    //txtProvinceRegistredPrime.Text = dt.Rows[0]["ProvinceRegistredPrime"].ToString();
                    //txtWebAccountPrime.Text = dt.Rows[0]["WebAccountPrime"].ToString();
                    //txtExtraRegistrOnlineUserName.Text = dt.Rows[0]["RegistrOnlineUserName"].ToString();
                    //txtExtraRegistrOnlinePassword.Text = dt.Rows[0]["RegistrOnlinePassword"].ToString();
                    //txtRegistrOnlineAccount.Text = dt.Rows[0]["RegistrOnlineAccount"].ToString();
                    //txtPayrollNo.Text = dt.Rows[0]["PayrollNumber"].ToString();
                    //txtTypeCompany.Text = dt.Rows[0]["TypeOfCompany"].ToString();
                    //txtCorporateBusNo.Text = dt.Rows[0]["CorporateBusinessNumber"].ToString();
                    //txtRegistrationDate.Text = dt.Rows[0]["RegistrationDate"].ToString();
                    FillPayrollCompanyDetails();
                }
            }
        }
        protected void gvShareHoldingList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {

                Label lblPayrollCompanyId = (Label)gvShareHoldingList.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPayrollCompanyId");
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                sql = "EXEC usp_GetPayrollCompanyDetailsById '" + lblPayrollCompanyId.Text + "'";
                DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = new DataTable();
                    dt = ds.Tables[0];
                    if (dt.Rows.Count > 0)
                    {

                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            //if (txtPayrollCompanyId.Text.Trim() != "" && txtPayrollCompanyName.Text.Trim() != "")
            //{
            //    sql = "";
            //    sql = " EXEC usp_UpdatePayrollCompany '" + txtPayrollCompanyId.Text + "','" + txtPayrollCompanyName.Text.Trim() + "','" + txtGstNumber.Text + "','" + txtpstNumber.Text + "','" + txtAddress.Text + "','" + ddlCity.SelectedItem + "','" + txtProvinceName.Text + "','" + txtPostalCode.Text + "','" + txtPhoneNo.Text + "','" + txtEmail.Text + "','" + txtEmailPassword.Text + "','" + txtProvinceRegistredPrime.Text + "','" + txtWebAccountPrime.Text + "','" + txtRegistrOnlineUserName.Text + "','" + txtRegistrOnlinePassword.Text + "','" + txtRegistrOnlineAccount.Text + "','" + txtPayrollNo.Text + "','" + txtTypeCompany.Text + "','" + txtCorporateBusNo.Text + "','" + txtRegistrationDate.Text + "'";
            //    db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            //    if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
            //    {
            //        lblMsg.Text = "Updated Successfully.";
            //        gvbind();
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Updated Successfully.');", true);
            //    }
            //    else
            //    {
            //        lblMsg.Text = "Error In Updating";
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Updating...!');", true);
            //        return;
            //    }
            //}
            //else
            //{
            //    lblMsg.Text = "Enter Mandatory Fields...!";
            //}
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            if (txtPayrollCompanyId.Text.Trim() != "")
            {

                sql = "";
                sql = "DELETE FROM [tbl_PayrollCompany] WHERE [PayrollCompanyId]='" + txtPayrollCompanyId.Text + "'";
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

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                sql = "";
                sql = " EXEC usp_InsertCompanyShareholding '" + txtFristName.Text + "','" + txtLastName.Text.Trim() + "','" + txtAddress.Text + "','" + ddlCity.SelectedValue + "','" + txtProvinceName.Text + "','" + txtPostalCode.Text + "','" + txtEmail.Text + "','" + txtDatebecomedirector.Text + "','" + txtDateregindirector.Text + "','" + txtStatus.Text + "'";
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
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void tblSaveCompanyBook_Click(object sender, EventArgs e)
        {
            try
            {
                sql = "";
                sql = " EXEC usp_InsertCompanyBook '" + txtFristName.Text + "','" + txtLastName.Text.Trim() + "','" + txtAddress.Text + "','" + ddlCity.SelectedValue + "','" + txtProvinceName.Text + "','" + txtPostalCode.Text + "','" + txtEmail.Text + "','" + txtDatebecomedirector.Text + "','" + txtDateregindirector.Text + "','" + txtStatus.Text + "')";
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
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}