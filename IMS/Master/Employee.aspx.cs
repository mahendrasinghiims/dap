using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Master
{
    public partial class Employee : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["EId"] != null)
                {
                    Query.FillDDNon(ddlDepartment, "SELECT [DepartmentId],[DepartmentName] FROM [tbl_Department] ORDER BY DepartmentName", "DepartmentName", "DepartmentId");
                    Query.FillDDNon(ddlRole, "SELECT [RoleId],[RoleName] FROM [tbl_Role] ORDER BY RoleName", "RoleName", "RoleId");
                    Query.FillDDNon(ddlVendorId, "SELECT [BrandId],[BrandName] FROM [tbl_Brand] ORDER BY BrandName", "BrandName", "BrandId");
                    Query.FillDDNon(ddlSiteId, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY SiteName", "SiteName", "SiteCode");
                    Query.FillDDNon(ddlCountry, "SELECT [CountryId],[CountryName] FROM [tbl_Country] ORDER BY [CountryName]", "CountryName", "CountryId");
                    ddlCountry.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlState.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlDepartment.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlDesig.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlRole.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlVendorId.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlSiteId.Items.Insert(0, new ListItem("---Select---", "0"));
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
            sql = "SELECT MAX(SNo)+1 AS SId FROM [tbl_Employee]";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtEmpId.Text = "EMP0000" + DataReader[0].ToString();
                }
                else
                {
                    txtEmpId.Text = "EMP00001";
                }
                DataReader.Close();
            }
            else
            {
                txtEmpId.Text = "EMP00001";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }

            string constr = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT *,[dbo].[udf_Brand]([VendorId]) AS [VendorNm],[dbo].[udf_Site]([SiteId]) AS [SiteNm],[dbo].[udf_Emp]([EmpId]) AS [EmpNm],[dbo].[udf_Emp]([EmpId]) AS [EmpLastName],[dbo].[udf_Country]([Country]) AS [CountryNm],[dbo].[udf_State]([State]) AS [StateNm],[dbo].[udf_City]([City]) AS [CityNm],[dbo].[udf_Department](DepartmentId) AS [DepartmentNm],[dbo].[udf_Designation](DesignationId) AS [DesignationNm],[dbo].[udf_Role]([RoleId]) AS [RoleNm] FROM [tbl_Employee] WHERE [VendorId]='" + ddlVendorId.SelectedValue + "' AND [SiteId]='" + ddlSiteId.SelectedValue + "' ORDER BY [EmpName]"))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        DataTable dt = new DataTable();
                        cmd.CommandType = CommandType.Text;
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
                        sda.Fill(dt);
                        gvEmp.DataSource = dt;
                        gvEmp.DataBind();
                    }
                }
            }
            txtEmpName.Text = ""; txtAddress.Text = ""; txtPin.Text = ""; txtContactNo.Text = ""; txtEmail.Text = "";
            ddlCountry.SelectedIndex = 0; ddlState.Items.Clear(); ddlCity.Items.Clear();//ddlVendorId.SelectedIndex = 0;
            ddlState.Items.Insert(0, new ListItem("---Select---", "0")); //ddlSiteId.SelectedIndex = 0;
            ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlDepartment.SelectedIndex = 0;
            ddlDesig.SelectedIndex = 0;
            ddlRole.SelectedIndex = 0;
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (ddlVendorId.SelectedIndex > 0 && ddlSiteId.SelectedIndex > 0 && txtEmpName.Text.Trim() != "" && ddlDepartment.SelectedIndex > 0 && ddlDesig.SelectedIndex > 0 && ddlRole.SelectedIndex > 0)
            {
                try
                {
                    sql = "";
                    sql = "SELECT [EmpName] FROM [tbl_Employee] WHERE [VendorId]='" + ddlVendorId.SelectedValue + "' AND [SiteId]='" + ddlSiteId.SelectedValue + "' AND [EmpName]='" + txtEmpName.Text.Trim() + "' AND [EmpLastName]='" + txtEmpLastName.Text.Trim() + "'";
                    ds = db.ExecuteDataSet(CommandType.Text, sql);
                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            lblMsg.Text = "Employee \'" + txtEmpName.Text.Trim() + "\' is already exists...!";
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee \'" + txtEmpName.Text.Trim() + "\' is already exists...!');", true);
                            return;
                        }
                        ds.Dispose(); ds.Clear(); ds = null;
                    }
                    string constr = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(constr))
                    {
                        using (SqlCommand cmd = new SqlCommand("INSERT INTO tbl_Employee([VendorId],[SiteId],[EmpId],[EmpName],[EmpLastName],[EmpAdd],[Country],[State],[City],[Pin],[ContactNo],[EmailId],[DepartmentId],[DesignationId],[RoleId]) VALUES(@VendorId,@SiteId, @EmpId,@EmpName,@EmpLastName,@EmpAdd,@Country,@State,@City,@Pin,@ContactNo,@EmailId,@DepartmentId,@DesignationId,@RoleId)"))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.AddWithValue("@VendorId", ddlVendorId.SelectedValue);
                            cmd.Parameters.AddWithValue("@SiteId", ddlSiteId.SelectedValue);
                            cmd.Parameters.AddWithValue("@EmpId", txtEmpId.Text);
                            cmd.Parameters.AddWithValue("@EmpName", txtEmpName.Text.Trim());
                            cmd.Parameters.AddWithValue("@EmpLastName", txtEmpLastName.Text.Trim());
                            cmd.Parameters.AddWithValue("@EmpAdd", txtAddress.Text.Trim().Replace("'", "''"));
                            cmd.Parameters.AddWithValue("@Country", ddlCountry.SelectedValue);
                            cmd.Parameters.AddWithValue("@State", ddlState.SelectedValue);
                            cmd.Parameters.AddWithValue("@City", ddlCity.SelectedValue);
                            cmd.Parameters.AddWithValue("@Pin", txtPin.Text.Trim());
                            cmd.Parameters.AddWithValue("@ContactNo", txtContactNo.Text.Trim());
                            cmd.Parameters.AddWithValue("@EmailId", txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@DepartmentId", ddlDepartment.SelectedValue);
                            cmd.Parameters.AddWithValue("@DesignationId", ddlDesig.Text.Trim());
                            cmd.Parameters.AddWithValue("@RoleId", ddlRole.SelectedValue);
                            cmd.Connection = con;
                            con.Open();
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    gvbind();
                    lblMsg.Text = "Saved Successfully.";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Saved Successfully.');", true);
                }
                catch
                {
                    lblMsg.Text = "Error In Saving...!";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                }
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }
        }

        protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCountry.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlState, "SELECT [StateId],[StateName] FROM [tbl_State] WHERE [CountryId]='" + ddlCountry.SelectedValue + "' ORDER BY [StateName]", "StateName", "StateId");
                ddlState.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                ddlState.Items.Clear();
                ddlCity.Items.Clear();
                ddlState.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
            }

        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlState.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlCity, "SELECT [CityId],[CityName] FROM [tbl_City] WHERE [StateId]='" + ddlState.SelectedValue + "' ORDER BY [CityName]", "CityName", "CityId");
                ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                ddlCity.Items.Clear();
                ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }

        protected void gvEmp_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            HiddenField hfVendorId = (HiddenField)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfVendorId");
            HiddenField hfCountry = (HiddenField)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfCountry");
            HiddenField hfState = (HiddenField)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfState");
            HiddenField hfCity = (HiddenField)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfCity");
            HiddenField hfSiteId = (HiddenField)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfSiteId");
            HiddenField hfEmpId = (HiddenField)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfEmpId");
            HiddenField hfEmpLastName = (HiddenField)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfEmpLastName");
            HiddenField hfEmpFirstName = (HiddenField)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfEmpFirstName");
            HiddenField hfDept = (HiddenField)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfDept");
            HiddenField hfDesig = (HiddenField)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfDesig");
            HiddenField hfRole = (HiddenField)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfRole");
            Label lblEmpNm = (Label)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEmpNm");
            Label lblAddress = (Label)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblAddress");
            Label lblContact = (Label)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblContact");
            Label lblEmailId = (Label)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEmailId");
            Label lblPin = (Label)gvEmp.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPin");
            ddlVendorId.SelectedValue = hfVendorId.Value;
            ddlSiteId.SelectedValue = hfSiteId.Value;
            txtEmpId.Text = hfEmpId.Value;
            txtEmpLastName.Text = hfEmpLastName.Value;
            txtEmpName.Text = hfEmpFirstName.Value;
            txtAddress.Text = lblAddress.Text;
            txtPin.Text = lblPin.Text;
            txtContactNo.Text = lblContact.Text;
            txtEmail.Text = lblEmailId.Text;
            ddlCountry.SelectedValue = hfCountry.Value;
            Query.FillDDNon(ddlState, "SELECT [StateId],[StateName] FROM [tbl_State] WHERE [CountryId]='" + ddlCountry.SelectedValue + "' ORDER BY [StateName]", "StateName", "StateId");
            ddlState.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlState.SelectedValue = hfState.Value;
            Query.FillDDNon(ddlCity, "SELECT [CityId],[CityName] FROM [tbl_City] WHERE [StateId]='" + ddlState.SelectedValue + "' ORDER BY [CityName]", "CityName", "CityId");
            ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlCity.SelectedValue = hfCity.Value;
            ddlDepartment.SelectedValue = hfDept.Value;
            string val= hfDesig.Value;
            //hjlkl
            Query.FillDDNon(ddlDesig, "SELECT [DesignationId],[DesignationName] FROM [tbl_Designation] WHERE [DepartmentId]='" + ddlDepartment.SelectedValue + "' ORDER BY [DesignationName]", "DesignationName", "DesignationId");
            ddlDesig.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlDesig.SelectedValue = hfDesig.Value;
            ddlRole.SelectedValue = hfRole.Value;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (ddlVendorId.SelectedIndex > 0 && ddlSiteId.SelectedIndex > 0 && txtEmpName.Text.Trim() != "" && ddlDepartment.SelectedIndex > 0 && ddlDesig.SelectedIndex > 0 && ddlRole.SelectedIndex > 0)
            {
                sql = "";

                sql = "UPDATE [tbl_Employee] SET [EmpName]='" + txtEmpName.Text.Trim() + "',[EmpLastName]='" + txtEmpLastName.Text + "',[EmpAdd]='" + txtAddress.Text.Trim().Replace("'", "''") + "',[Country]='" + ddlCountry.SelectedValue + "',[State]='" + ddlState.SelectedValue + "',[City]='" + ddlCity.SelectedValue + "',[Pin]='" + txtPin.Text.Trim() + "',[ContactNo]='" + txtContactNo.Text.Trim() + "',[EmailId]='" + txtEmail.Text.Trim() + "',[DepartmentId]='" + ddlDepartment.SelectedValue + "',[DesignationId]='" + ddlDesig.Text.Trim() + "' WHERE [VendorId]='" + ddlVendorId.SelectedValue + "' AND [SiteId]='" + ddlSiteId.SelectedValue + "' AND [EmpId]='" + txtEmpId.Text + "'";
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
            if (ddlVendorId.SelectedIndex > 0 && ddlSiteId.SelectedIndex > 0 && txtEmpName.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [EmpId] FROM [tbl_User] WHERE [EmpId]='" + txtEmpId.Text.Trim() + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "Please Delete User Login First...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Delete User Login First...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "DELETE FROM [tbl_Employee] WHERE [VendorId]='" + ddlVendorId.SelectedValue + "' AND [SiteId]='" + ddlSiteId.SelectedValue + "' AND [EmpId]='" + txtEmpId.Text + "'";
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
        }

        protected void ddlVendorId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlVendorId.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlSiteId, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='" + ddlVendorId.SelectedValue + "' ORDER BY SiteName", "SiteName", "SiteCode");
                ddlSiteId.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                ddlSiteId.Items.Clear();
                ddlSiteId.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }

        protected void ddlSiteId_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvbind();

        }

        protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDepartment.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlDesig, "SELECT [DesignationId],[DesignationName] FROM [tbl_Designation] WHERE [DepartmentId]='" + ddlDepartment.SelectedValue + "' ORDER BY DesignationName", "DesignationName", "DesignationId");
                ddlDesig.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                ddlDesig.Items.Clear();
                ddlDesig.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }

    }
}