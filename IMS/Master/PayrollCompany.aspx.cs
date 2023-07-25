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
    public partial class PayrollCompany : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    Query.FillDDNon(ddlCity, "EXEC usp_GetCity", "CityName", "CityId");
                    ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
                    Query.FillDDNon(ddlExtraCity, "EXEC usp_GetCity", "CityName", "CityId");
                    ddlExtraCity.Items.Insert(0, new ListItem("---Select---", "0"));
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
            sql = "SELECT MAX(PayrollCompany)+1 AS SId FROM [tbl_PayrollCompany]";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtPayrollCompanyId.Text = DataReader[0].ToString();
                }
                else
                {
                    txtPayrollCompanyId.Text = "1";
                }
                DataReader.Close();
            }
            else
            {
                txtPayrollCompanyId.Text = "1";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }
            sql = "";
            sql = "EXEC usp_GetAllPayrollCompany";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvPayrollCompany.DataSource = dt;
                gvPayrollCompany.DataBind();
                dt.Dispose(); dt.Clear(); dt = null;
            }
            else
            {
                gvPayrollCompany.DataSource = gvPayrollCompany.EmptyDataText;
                gvPayrollCompany.DataBind();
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
            txtPayrollCompanyName.Text = "";
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        private void FillPayrollCompanyDetails(int PayrollCompanyId)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetAllPayrollCompanyDetails '" + PayrollCompanyId + "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt != null)
                {
                    gvCompanyDetails.DataSource = dt;
                    gvCompanyDetails.DataBind();
                    dt.Dispose(); dt.Clear(); dt = null;
                }
                else
                {
                    gvCompanyDetails.DataSource = gvCompanyDetails.EmptyDataText;
                    gvCompanyDetails.DataBind();

                    txtExtraProvinceName.Text = "";
                    txtExtraGSTNumber.Text = "";
                    txtExtraPSTNumber.Text = "";
                    txtWebAccountNumber.Text = "";
                    txtRegistrationNumber.Text = "";
                    txtExtraRegistrationDate.Text = "";
                    txtExtraAddress.Text ="";
                    ddlExtraCity.SelectedItem.Text ="";
                    txtExtraProvince.Text = "";
                    ExtraPostalCode.Text = "";
                    txtExtraRegistrOnlineUserName.Text = "";
                    txtExtraRegistrOnlinePassword.Text = "";
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtPayrollCompanyId.Text.Trim() != "" && txtPayrollCompanyName.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [PayrollCompanyName] FROM [tbl_PayrollCompany] WHERE [PayrollCompanyName]='" + txtPayrollCompanyName.Text.Trim() + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "Payroll CompanyName \'" + txtPayrollCompanyName.Text.Trim() + "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Payroll CompanyName \'" + txtPayrollCompanyName.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = " EXEC usp_InsertPayrollCompany '" + txtPayrollCompanyId.Text + "','" + txtPayrollCompanyName.Text.Trim() + "','" + txtGstNumber.Text + "','" + txtpstNumber.Text + "','" + txtAddress.Text + "','" + ddlCity.SelectedItem + "','" + txtProvinceName.Text + "','" + txtPostalCode.Text + "','" + txtPhoneNo.Text + "','" + txtEmail.Text + "','" + txtEmailPassword.Text + "','" + txtProvinceRegistredPrime.Text + "','" + txtWebAccountPrime.Text + "','" + txtRegistrOnlineUserName.Text + "','" + txtRegistrOnlinePassword.Text + "','" + txtRegistrOnlineAccount.Text + "','" + txtPayrollNo.Text + "','" + txtTypeCompany.Text + "','" + txtCorporateBusNo.Text + "','" + txtRegistrationDate.Text + "'";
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

        protected void gvPayrollCompany_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            Label lblPayrollCompanyId = (Label)gvPayrollCompany.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPayrollCompanyId");
            ViewState["CompanyID"] = lblPayrollCompanyId.Text;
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
                    txtPayrollCompanyName.Text = dt.Rows[0]["PayrollCompanyName"].ToString();
                    txtGstNumber.Text = dt.Rows[0]["GSTNumber"].ToString();
                    txtpstNumber.Text = dt.Rows[0]["PSTNumber"].ToString();
                    txtAddress.Text = dt.Rows[0]["Address"].ToString();
                    ddlCity.SelectedItem.Text = dt.Rows[0]["City"].ToString();
                    txtProvinceName.Text = dt.Rows[0]["ProvinceName"].ToString();
                    txtPostalCode.Text = dt.Rows[0]["PostalCode"].ToString();
                    txtPhoneNo.Text = dt.Rows[0]["PhoneNo"].ToString();
                    txtEmail.Text = dt.Rows[0]["EMail"].ToString();
                    txtEmailPassword.Text = dt.Rows[0]["Password"].ToString();
                    txtProvinceRegistredPrime.Text = dt.Rows[0]["ProvinceRegistredPrime"].ToString();
                    txtWebAccountPrime.Text = dt.Rows[0]["WebAccountPrime"].ToString();
                    txtExtraRegistrOnlineUserName.Text = dt.Rows[0]["RegistrOnlineUserName"].ToString();
                    txtExtraRegistrOnlinePassword.Text = dt.Rows[0]["RegistrOnlinePassword"].ToString();
                    txtRegistrOnlineAccount.Text = dt.Rows[0]["RegistrOnlineAccount"].ToString();
                    txtPayrollNo.Text = dt.Rows[0]["PayrollNumber"].ToString();
                    txtTypeCompany.Text = dt.Rows[0]["TypeOfCompany"].ToString();
                    txtCorporateBusNo.Text = dt.Rows[0]["CorporateBusinessNumber"].ToString();
                    txtRegistrationDate.Text = dt.Rows[0]["RegistrationDate"].ToString();
                    FillPayrollCompanyDetails(Convert.ToInt32(lblPayrollCompanyId.Text));
                }
            }
        }
        protected void gvCompanyDetails_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                btnExtarDelete.Style["display"] = "inline-block";
                Label lblPayrollCompanyId = (Label)gvCompanyDetails.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPayrollCompanyId");
                ViewState["lblPayrollCompanyId"] = lblPayrollCompanyId.Text;
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                sql = "EXEC usp_GetPayrollCompanyDetailsById '" + lblPayrollCompanyId.Text + "'";
                DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = new DataTable();
                    dt = ds.Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        txtExtraProvinceName.Text = dt.Rows[0]["ProvinceName"].ToString();
                        txtExtraGSTNumber.Text = dt.Rows[0]["GSTNumber"].ToString();
                        txtExtraPSTNumber.Text = dt.Rows[0]["PSTNumber"].ToString();
                        txtWebAccountNumber.Text = dt.Rows[0]["WebAccountNumber"].ToString();
                        txtRegistrationNumber.Text = dt.Rows[0]["RegistrationNumber"].ToString();
                        txtExtraRegistrationDate.Text = dt.Rows[0]["RegistrationDate"].ToString();
                        txtExtraAddress.Text = dt.Rows[0]["Address"].ToString();
                        ddlExtraCity.SelectedItem.Text = dt.Rows[0]["City"].ToString();
                        txtExtraProvince.Text = dt.Rows[0]["Province"].ToString();
                        ExtraPostalCode.Text = dt.Rows[0]["PostalCode"].ToString();
                        txtExtraRegistrOnlineUserName.Text = dt.Rows[0]["RegisterOnlineUserName"].ToString();
                        txtExtraRegistrOnlinePassword.Text = dt.Rows[0]["RegistrOnlinePassword"].ToString();
                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtPayrollCompanyId.Text.Trim() != "" && txtPayrollCompanyName.Text.Trim() != "")
            {
                sql = "";
                sql = " EXEC usp_UpdatePayrollCompany '" + txtPayrollCompanyId.Text + "','" + txtPayrollCompanyName.Text.Trim() + "','" + txtGstNumber.Text + "','" + txtpstNumber.Text + "','" + txtAddress.Text + "','" + ddlCity.SelectedItem + "','" + txtProvinceName.Text + "','" + txtPostalCode.Text + "','" + txtPhoneNo.Text + "','" + txtEmail.Text + "','" + txtEmailPassword.Text + "','" + txtProvinceRegistredPrime.Text + "','" + txtWebAccountPrime.Text + "','" + txtRegistrOnlineUserName.Text + "','" + txtRegistrOnlinePassword.Text + "','" + txtRegistrOnlineAccount.Text + "','" + txtPayrollNo.Text + "','" + txtTypeCompany.Text + "','" + txtCorporateBusNo.Text + "','" + txtRegistrationDate.Text + "'";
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

        protected void rbExtraProv_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbExtraProv.SelectedIndex == 0)
                {
                    extra.Style["display"] = "inline-block";
                }
                else
                {
                    extra.Style["display"] = "none";
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            if (txtPayrollCompanyId.Text.Trim() != "" && txtPayrollCompanyName.Text.Trim() != "")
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
                int PayrollCompanyId = 0;
                if (ViewState["lblPayrollCompanyId"] != null)
                { PayrollCompanyId = Convert.ToInt32(ViewState["lblPayrollCompanyId"]); }
                else { PayrollCompanyId = 0; }
                sql = " EXEC usp_InsertPayrollCompanydetails '" + txtPayrollCompanyId.Text + "','" + txtExtraProvinceName.Text.Trim() + "','" + txtExtraGSTNumber.Text + "','" + txtExtraPSTNumber.Text + "','" + txtWebAccountNumber.Text + "','" + txtRegistrationNumber.Text + "','" + txtExtraRegistrationDate.Text + "','" + txtExtraAddress.Text + "','" + ddlExtraCity.SelectedValue + "','" + txtExtraProvince.Text + "','" + txtPostalCode.Text + "','" + txtExtraRegistrOnlineUserName.Text + "','" + txtExtraRegistrOnlinePassword.Text + "','" + PayrollCompanyId + "'";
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
                lblMsg.Text = "Error In Saving";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                return;
            }
            finally
            {

            }
            if(ViewState["CompanyID"]!=null)
            {
                FillPayrollCompanyDetails(Convert.ToInt32(ViewState["CompanyID"]));
            }
        }

        protected void btnExtarDelete_Click(object sender, EventArgs e)
        {
            int PayrollCompanyId = 0;
            if (ViewState["lblPayrollCompanyId"] != null)
            { PayrollCompanyId = Convert.ToInt32(ViewState["lblPayrollCompanyId"]); }
            else { PayrollCompanyId = 0; }
            if (PayrollCompanyId>0)
            {

                sql = "";
                sql = "DELETE FROM tbl_PayrollCompanyDetails WHERE PayrollCompanyDetailID=" + PayrollCompanyId + "";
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
            if (ViewState["CompanyID"] != null)
            {
                FillPayrollCompanyDetails(Convert.ToInt32(ViewState["CompanyID"]));
            }
        }
    }
}