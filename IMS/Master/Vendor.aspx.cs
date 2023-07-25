using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;

namespace IMS.Master
{
    public partial class Vendor : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql; IDataReader DataReader = null;
        static int _vendorId = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["EId"] != null)
                {
                    Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                    ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                    Query.FillDDNon(ddlCountry, "SELECT [CountryId],[CountryName] FROM [tbl_Country] ORDER BY [CountryName]", "CountryName", "CountryId");
                    ddlCountry.Items.Insert(0, new ListItem("---Select---", "0"));
                    // gvbind();
                    BindVendorGrid();
                    BindModeOfPayment();
                    txtVendorId.Text = new VendorProvider().GenerateVendorCode();
                }
                else
                {
                    Response.Redirect("../default.aspx");
                }
            }
        }
        //void BindMOP()
        //{
        //    var result = Enum.GetNames(typeof(MOPEnum));
        //    if (result != null)
        //    {
        //        ddlModeOfPayment.DataSource = result;
        //        ddlModeOfPayment.DataBind();
        //    }

        //}
        void BindModeOfPayment()
        {
            var result = new CommonProvider().GetModeOfPayment();
            result.Insert(0, new CommonModel
            {
                MOPId = 0,
                MOPName = "<-Select->"
            });
            ddlModeOfPayment.DataSource = result;
            ddlModeOfPayment.DataTextField = "MOPName";
            ddlModeOfPayment.DataValueField = "MOPId";
            ddlModeOfPayment.SelectedIndex = 0;
            ddlModeOfPayment.DataBind();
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
        void BindVendorGrid()
        {
            sql = "";
            sql = "EXEC USP_GetVendor '" + ddlSite.SelectedValue + "'";
            DataTable dtSite = Query.ShowResult.FetchDataTable(sql);
            if (dtSite.Rows.Count > 0)
            {
                gvVendor.DataSource = dtSite;
                gvVendor.DataBind();
            }

        }
        void gvbind()
        {
            sql = "";
            sql = "SELECT MAX(SNo)+1 AS DId FROM [tbl_Vendor]";
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);

            if (DataReader != null)
            {
                DataReader.Close();
            }
            sql = "";
            sql = "SELECT [SiteId],[dbo].[udf_Site]([SiteId]) AS [SiteNm],[VendorID],[VendorCode],[VendorName],[VendorAdd],[dbo].[udf_Country]([Country]) AS [CountryNm],[Country],[dbo].[udf_State]([State]) AS [StateNm],[State],[dbo].[udf_City]([City]) AS [CityNm],[City],[Pin],[ContactNo1],[ContactNo2],[EmailId],[Website],[AccountNo],[SalesRep],[SalesRepContNo],[UserId],[UserPwd] FROM [tbl_Vendor] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [VendorID]";
            DataTable dtSite = Query.ShowResult.FetchDataTable(sql);
            if (dtSite != null)
            {
                gvVendor.DataSource = dtSite;
                gvVendor.DataBind();
                dtSite.Dispose(); dtSite.Clear(); dtSite = null;
            }
            else
            {
                //gvVendor.DataSource = gvVendor.EmptyDataText;
                //gvVendor.DataBind();
            }
            //if (DataReader != null) DataReader.Close();
            //DataReader = db.ExecuteReader(CommandType.Text, sql);
            //if (DataReader.Read())
            //{
            //    gvVendor.DataSource = DataReader;
            //    gvVendor.DataBind();
            //    DataReader.Close();
            //}
            //else
            //{
            //    gvVendor.DataSource = gvVendor.EmptyDataText;
            //    gvVendor.DataBind();
            //}
            //if (DataReader != null)
            //{
            //    DataReader.Close();
            //}
            txtVendorName.Text = ""; txtAddress.Text = ""; txtPin.Text = ""; txtContactNo1.Text = ""; txtContactNo2.Text = ""; txtEmail.Text = ""; txtWebsite.Text = "";
            txtUserId.Text = ""; txtSalesRep.Text = ""; txtSaleRepContNo.Text = ""; txtPass.Text = ""; txtAccountNo.Text = "";
            ddlCountry.SelectedIndex = 0; ddlState.Items.Clear(); ddlCity.Items.Clear();
            ddlState.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtVendorName.Text.Trim() != "" && ddlCountry.SelectedIndex > 0)
            {
                int mopId = 0;
                VendorModel model = new VendorModel();
                model.VendorId = _vendorId;
                int.TryParse(ddlModeOfPayment.SelectedValue, out mopId);
                model.VendorCode = txtVendorId.Text.Trim();
                model.VendorName = txtVendorName.Text.Trim();
                model.VendorAdd = txtAddress.Text.Trim();
                model.MOP = ddlModeOfPayment.SelectedItem.Text.Trim();
                model.MOPId = mopId;
                model.Country = ddlCountry.SelectedValue;
                model.State = ddlState.SelectedValue;
                model.City = ddlCity.SelectedValue;
                model.Pin = txtPin.Text.Trim();
                model.ContactNo1 = txtContactNo1.Text.Trim();
                model.ContactNo2 = txtContactNo2.Text.Trim();
                model.EmailId = txtEmail.Text.Trim();
                model.Website = txtWebsite.Text.Trim();
                model.AccountNo = txtAccountNo.Text.Trim();
                model.SalesRep = txtSalesRep.Text.Trim();
                model.SalesRepContNo = txtSaleRepContNo.Text.Trim();
                model.UserId = txtUserId.Text.Trim();
                model.UserPwd = txtPass.Text.Trim();
                model.SiteId = ddlSite.SelectedValue;

                var msgCode = new VendorProvider().SaveUpdateVendor(model);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindVendorGrid();
                Reset();
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }
        }

        protected void btnCopy_Click(object sender, EventArgs e)
        {
            if (ViewState["Site"].ToString() != ddlSite.SelectedValue)
            {
                int mopId = 0;
                VendorModel model = new VendorModel();
                model.VendorId = 0;
                int.TryParse(ddlModeOfPayment.SelectedValue, out mopId);
                model.VendorCode = new VendorProvider().GenerateVendorCode();
                model.VendorName = txtVendorName.Text.Trim();
                model.VendorAdd = txtAddress.Text.Trim();
                model.MOP = ddlModeOfPayment.SelectedItem.Text.Trim();
                model.MOPId = mopId;
                model.Country = ddlCountry.SelectedValue;
                model.State = ddlState.SelectedValue;
                model.City = ddlCity.SelectedValue;
                model.Pin = txtPin.Text.Trim();
                model.ContactNo1 = txtContactNo1.Text.Trim();
                model.ContactNo2 = txtContactNo2.Text.Trim();
                model.EmailId = txtEmail.Text.Trim();
                model.Website = txtWebsite.Text.Trim();
                model.AccountNo = txtAccountNo.Text.Trim();
                model.SalesRep = txtSalesRep.Text.Trim();
                model.SalesRepContNo = txtSaleRepContNo.Text.Trim();
                model.UserId = txtUserId.Text.Trim();
                model.UserPwd = txtPass.Text.Trim();
                model.SiteId = ddlSite.SelectedValue;

                var msgCode = new VendorProvider().SaveUpdateVendor(model);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindVendorGrid();
                Reset();
            }
            else
            {
                lblMsg.Text = "please select different site name";
            }
        }
        protected void gvVendor_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            HiddenField hfSiteId = (HiddenField)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfSiteId");
            HiddenField hfVendorCode = (HiddenField)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfVendorCode");
            HiddenField hfVendorId = (HiddenField)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfVendorId");
            HiddenField hfMOPId = (HiddenField)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfMOPId");
            HiddenField hfCountry = (HiddenField)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfCountry");
            HiddenField hfState = (HiddenField)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfState");
            HiddenField hfCity = (HiddenField)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfCity");
            //Label lblSiteId = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblSiteId");
            Label lblVendorName = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblVendorName");
            Label lblVendorAdd = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblVendorAdd");
            Label lblPin = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPin");
            Label lblContact1 = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblContact1");
            Label lblContact2 = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblContact2");
            Label lblEmailId = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEmailId");
            Label lblWebsite = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblWebsite");
            Label lblAcNo = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblAcNo");
            Label lblSalesRep = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblSalesRep");
            Label lblSaleRepContNo = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblSaleRepContNo");
            Label lblUId = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblUId");
            Label lblPwd = (Label)gvVendor.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblPwd");
            ddlSite.SelectedValue = hfSiteId.Value;
            txtVendorId.Text = hfVendorCode.Value;
            ddlModeOfPayment.SelectedValue = hfMOPId.Value;
            _vendorId = Convert.ToInt32(hfVendorId.Value);
            txtVendorName.Text = lblVendorName.Text;
            txtAddress.Text = lblVendorAdd.Text;
            txtAccountNo.Text = lblAcNo.Text;
            txtPin.Text = lblPin.Text;
            txtContactNo1.Text = lblContact1.Text;
            txtContactNo2.Text = lblContact2.Text;
            txtEmail.Text = lblEmailId.Text;
            txtWebsite.Text = lblWebsite.Text;
            txtSalesRep.Text = lblSalesRep.Text;
            txtSaleRepContNo.Text = lblSaleRepContNo.Text;
            txtUserId.Text = lblUId.Text;
            txtPass.Text = lblPwd.Text;
            txtAddress.Text = lblVendorAdd.Text;
            ddlCountry.SelectedValue = hfCountry.Value;
            ViewState["Site"] = hfSiteId.Value;
            //ddlCountry_SelectedIndexChanged(null, null);
            if (hfState.Value != "")
            {

                Query.FillDDNon(ddlState, "SELECT [StateId],[StateName] FROM [tbl_State] WHERE [CountryId]='" + ddlCountry.SelectedValue + "' ORDER BY [StateName]", "StateName", "StateId");
                ddlState.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlState.SelectedValue = hfState.Value;
            }
            if (hfCity.Value != "")
            {
                Query.FillDDNon(ddlCity, "SELECT [CityId],[CityName] FROM [tbl_City] WHERE [StateId]='" + ddlState.SelectedValue + "' ORDER BY [CityName]", "CityName", "CityId");
                ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlCity.SelectedValue = hfCity.Value;
            }
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtVendorName.Text.Trim() != "" && ddlCountry.SelectedIndex > 0)
            {
                if (_vendorId > 0)
                {
                    btnAdd_Click(null, null);
                }
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }
        }
        protected void btnDel_Click(object sender, EventArgs e)
        {
            if (_vendorId > 0)
            {
                int msgCode = new VendorProvider().DeleteVendor(_vendorId);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindVendorGrid();
                Reset();
            }
        }
        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindVendorGrid();
        }

        public void Reset()
        {
            txtVendorName.Text = txtAddress.Text = txtPin.Text = txtContactNo1.Text = txtContactNo2.Text =
                                 txtEmail.Text = txtWebsite.Text = txtAccountNo.Text = txtSalesRep.Text =
                                 txtSaleRepContNo.Text = txtUserId.Text = txtPass.Text = string.Empty;
            _vendorId = 0;
            ddlCountry.SelectedIndex = 0;
            ddlState.Items.Clear();
            ddlCity.Items.Clear();
            ddlSite.SelectedIndex = 0;
            ddlModeOfPayment.SelectedIndex = 0;
            ddlState.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlCity.Items.Insert(0, new ListItem("---Select---", "0"));
            txtVendorId.Text = new VendorProvider().GenerateVendorCode();
        }
    }
}