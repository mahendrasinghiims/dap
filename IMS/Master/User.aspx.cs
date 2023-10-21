using System;
using System.IO;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Data;
using Data_Access;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Security.Cryptography;

namespace IMS.Master
{
    public partial class User : System.Web.UI.Page
    {
        DataTable dtUser = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["EId"] != null)
                {
                    Decrypt("fc0iUkg331qk3V8HY6MWvQ==");
                    Query.FillDDNon(ddlVendorId, "SELECT [CompId],[BrandName] FROM [tbl_Brand] ORDER BY [BrandName]", "BrandName", "CompId");
                    //Query.FillDDNon(ddlSiteId, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY SiteName", "SiteName", "SiteCode");
                    //Query.FillDDNon(ddlEmpName, "SELECT [EmpId],[EmpName] FROM [tbl_Employee] ORDER BY EmpName", "EmpName", "EmpId");
                    ddlVendorId.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlSiteId.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlEmpName.Items.Insert(0, new ListItem("---Select---", "0"));

                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        void gvbind()
        {
            string constr = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT b.[CompId],[dbo].[udf_BrandName](b.[CompId]) AS [VendorNm],b.[SiteId],[dbo].[udf_Site](b.[SiteId]) AS [SiteNm],b.[EmpName],a.[EmpId],a.[UserId],a.[UserPwd],a.[SiteInfo],a.[SiteInfoNm] FROM [tbl_User] a INNER JOIN [RetailERP_Park].dbo.[tbl_Employee] b ON a.[EmpId]=b.[EmpId] WHERE a.[CompId]='" + ddlVendorId.SelectedValue + "' AND a.[SiteId]='" + ddlSiteId.SelectedValue + "'"))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        DataTable dt = new DataTable();
                        cmd.CommandType = CommandType.Text;
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
                        sda.Fill(dt);
                        gvUsers.DataSource = dt;
                        gvUsers.DataBind();
                        //foreach (GridViewRow rw in gvUsers.Rows)
                        //{
                        //    Label lblDecrypt = (Label)rw.FindControl("lblDecrypt");
                        //    Label lblPwd = (Label)rw.FindControl("lblPwd");
                        //    lblDecrypt.Text = Decrypt(lblPwd.Text);
                        //}
                    }
                }
            }
            txtUserId.Text = "";
            //ddlVendorId.SelectedIndex = 0; ddlSiteId.SelectedIndex = 0; 
            ddlEmpName.SelectedIndex = 0;
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string strSite = "",strSiteNm="";bool _flag=false;
                foreach (DataListItem dli in dlSite.Items)
                {
                    HiddenField hfSite = (HiddenField)dli.FindControl("hfSite");
                    CheckBox cbSite = (CheckBox)dli.FindControl("cbSite");
                    if (cbSite.Checked)
                    {
                        if (_flag)
                        {
                            strSite += "'',''" + hfSite.Value;
                            strSiteNm += "'',''" + cbSite.Text;
                        }
                        else
                        {
                            strSite = hfSite.Value;
                            strSiteNm = cbSite.Text;
                            _flag = true;
                        }
                    }
                }
                dtUser = Query.ShowResult.FetchDataTable("SELECT [UserId] FROM [tbl_User] WHERE [UserId]='" + txtUserId.Text.Trim() + "'");
                if (dtUser != null)
                {
                    if (dtUser.Rows.Count > 0)
                    {
                        lblMsg.Text = "User Id \'" + txtUserId.Text.Trim() + "\' is already exists...!";                        
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('User Id \'" + txtUserId.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    dtUser.Dispose(); dtUser.Clear(); dtUser = null;
                }
                string constr = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO tbl_User([CompId],[SiteId],[EmpId],[UserId],[UserPwd],[Islogin],[SiteInfo],[SiteInfoNm],usertype) VALUES(@VendorId,@SiteId,@EmpId,@UserId, @Password,'0','" + strSite + "','" + strSiteNm + "',2)"))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@VendorId", ddlVendorId.SelectedValue);
                        cmd.Parameters.AddWithValue("@SiteId", ddlSiteId.SelectedValue);
                        cmd.Parameters.AddWithValue("@EmpId", ddlEmpName.SelectedValue);
                        cmd.Parameters.AddWithValue("@UserId", txtUserId.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", Encrypt(txtPwd.Text.Trim()));
                        cmd.Connection = con;
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                //Response.Redirect(Request.Url.AbsoluteUri);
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

        protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    e.Row.Cells[7].Text = Decrypt(e.Row.Cells[6].Text);
            //}
        }

        private string Encrypt(string clearText)
        {
            string EncryptionKey = "MAKV2SPBNI99212";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        private string Decrypt(string cipherText)
        {
            string EncryptionKey = "MAKV2SPBNI99212";
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            HiddenField hfVendorId = (HiddenField)gvUsers.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfVendorId");
            HiddenField hfSiteId = (HiddenField)gvUsers.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfSiteId");
            HiddenField hfEmpId = (HiddenField)gvUsers.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfEmpId");
            HiddenField hfSiteInfo = (HiddenField)gvUsers.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfSiteInfo");
            Label lblUId = (Label)gvUsers.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblUId");
            ddlVendorId.SelectedValue = hfVendorId.Value;
            Query.FillDDNon(ddlSiteId, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='" + hfVendorId.Value + "' ORDER BY SiteName", "SiteName", "SiteCode");
            ddlSiteId.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlSiteId.SelectedValue = hfSiteId.Value;
            Query.FillDDNon(ddlEmpName, "SELECT [EmpId],[EmpName] FROM RetailERP_Park.dbo.[tbl_Employee] WHERE [CompId]='" + hfVendorId.Value + "' AND [SiteId]='" + hfSiteId.Value + "' ORDER BY EmpName", "EmpName", "EmpId");
            ddlEmpName.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlEmpName.SelectedValue = hfEmpId.Value;
            txtUserId.Text = lblUId.Text;
            DataTable dtSite = Query.ShowResult.FetchDataTable("SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='" + ddlVendorId.SelectedValue + "' ");
            if (dtSite != null)
            {
                if (dtSite.Rows.Count > 0)
                {
                    chkAll.Style["display"] = "inline-block";
                }
                else
                {
                    chkAll.Style["display"] = "none";
                }
                dlSite.DataSource = dtSite;
                dlSite.DataBind();
                string[] siteList = hfSiteInfo.Value.Trim().Split(',');
                for (int i = 0; i < siteList.Length; i++)
                {
                    foreach (DataListItem dli in dlSite.Items)
                    {
                        HiddenField hfSite = (HiddenField)dli.FindControl("hfSite");
                        CheckBox cbSite = (CheckBox)dli.FindControl("cbSite");
                        if (hfSite.Value.Trim() == siteList[i].ToString().Replace("'", ""))
                        {
                            cbSite.Checked = true;
                        }
                    }
                }
                dtSite.Dispose(); dtSite.Clear(); dtSite = null;
            }

        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string strSite = "",strSiteNm=""; bool _flag = false;
                foreach (DataListItem dli in dlSite.Items)
                {
                    HiddenField hfSite = (HiddenField)dli.FindControl("hfSite");
                    CheckBox cbSite = (CheckBox)dli.FindControl("cbSite");
                    if (cbSite.Checked)
                    {
                        if (_flag)
                        {
                            strSite += "'',''" + hfSite.Value;
                            strSiteNm += "'',''" + cbSite.Text;
                        }
                        else
                        {
                            strSite = hfSite.Value;
                            strSiteNm = cbSite.Text;
                            _flag = true;
                        }
                    }
                }
                string constr = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE [tbl_User] SET [UserId]='" + txtUserId.Text.Trim() + "',[UserPwd]='" + Encrypt(txtPwd.Text.Trim()) + "',[SiteInfo]='" + strSite + "',[SiteInfoNm]='" + strSiteNm + "' WHERE [EmpId]='" + ddlEmpName.SelectedValue + "' AND [CompId]='" + ddlVendorId.SelectedValue + "' AND [SiteId]='" + ddlSiteId.SelectedValue + "'"))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@EmpId", ddlEmpName.SelectedValue);
                        cmd.Parameters.AddWithValue("@UserId", txtUserId.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", Encrypt(txtPwd.Text.Trim()));
                        cmd.Parameters.AddWithValue("@SiteInfo", strSite);
                        cmd.Connection = con;
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                //Response.Redirect(Request.Url.AbsoluteUri);
                gvbind();
                lblMsg.Text = "Updated Successfully.";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Updated Successfully.');", true);
            }
            catch
            {
                lblMsg.Text = "Error In Updating...!";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Updating...!');", true);
            }
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                string constr = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM [tbl_User] WHERE [EmpId]='" + ddlEmpName.SelectedValue + "' AND [CompId]='" + ddlVendorId.SelectedValue + "' AND [SiteId]='"+ddlSiteId.SelectedValue+"'"))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@EmpId", ddlEmpName.SelectedValue);
                        cmd.Connection = con;
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        lblMsg.Text = "Deleted Successfully.";
                    }
                }
                //Response.Redirect(Request.Url.AbsoluteUri);
                gvbind();
                lblMsg.Text = "Deleted Successfully.";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Deleted Successfully.');", true);
            }
            catch
            {
                lblMsg.Text = "Error In Deleting...!";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deleting...!');", true);
            }
        }

        protected void ddlVendorId_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvUsers.DataSource = gvUsers.EmptyDataText;
            gvUsers.DataBind();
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
            DataTable dtSite = Query.ShowResult.FetchDataTable("SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='" + ddlVendorId.SelectedValue + "' ");
            if (dtSite != null)
            {
                if (dtSite.Rows.Count > 0)
                {
                    chkAll.Style["display"] = "inline-block";
                }
                else
                {
                    chkAll.Style["display"] = "none";
                }
                dlSite.DataSource = dtSite;
                dlSite.DataBind();
                dtSite.Dispose(); dtSite.Clear(); dtSite = null;
            }
        }

        protected void ddlSiteId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlVendorId.SelectedIndex > 0 && ddlSiteId.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlEmpName, "SELECT [EmpId],[EmpName] FROM RetailERP_Park.dbo.[tbl_Employee] WHERE [CompId]='" + ddlVendorId.SelectedValue + "' AND [SiteId]='" + ddlSiteId.SelectedValue + "' ORDER BY EmpName", "EmpName", "EmpId");
                ddlEmpName.Items.Insert(0, new ListItem("---Select---", "0"));
                gvbind();
            }
            else
            {
                ddlEmpName.Items.Clear();
                ddlEmpName.Items.Insert(0, new ListItem("---Select---", "0")); 
                gvUsers.DataSource = gvUsers.EmptyDataText;
                gvUsers.DataBind();
            }
        }

    }
}