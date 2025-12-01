using Data_Access;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Master
{
    public partial class CreditCardUserMaster : System.Web.UI.Page
    {
        DataTable ConsoTable = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bindCredidCard();
                BindGridview();
            }
        }
        private void bindCredidCard()
        {
            DataTable siteData = Query.ShowResult.FetchDataTable("EXEC usp_GetCieditCardList");
            chkCreditCardList.DataSource = siteData;
            chkCreditCardList.DataTextField = "Particular";
            chkCreditCardList.DataValueField = "CrCardNo";
            chkCreditCardList.DataBind();
        }
        private void BindGridview()
        {
            DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_GetCieditCardUserList");
            if (dt.Rows.Count > 0)
            {
                gvUser.DataSource = dt;
                gvUser.DataBind();
            }
            else
            {
                gvUser.DataSource = null;
                gvUser.DataBind();

            }
        }
        protected void gvUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnSubmit.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            Label lblUId = (Label)gvUser.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblUserName");
            FillCreditCard(lblUId.Text);
        }
        private void FillCreditCard(string UserId)
        {
            // Get all site mappings for the given credit card number
            ConsoTable = Query.ShowResult.FetchDataTable("SELECT CrCardNo,UserId FROM tbl_UserCreditCardMappin WHERE UserId = '" + UserId + "'");

            if (ConsoTable != null && ConsoTable.Rows.Count > 0)
            {
                // Loop through all items in the checkbox list
                foreach (ListItem item in chkCreditCardList.Items)
                {
                    // Set checked = true if the item's value (SiteId) exists in the fetched mapping table
                    DataRow[] matchedRows = ConsoTable.Select("CrCardNo = '" + item.Value + "'");
                    item.Selected = matchedRows.Length > 0;
                }
                txtUserName.Text = ConsoTable.Rows[0]["UserId"].ToString();
                txtUserName.Enabled = false;
            }
            else
            {
                // If no mapping found, make sure no item is selected
                foreach (ListItem item in chkCreditCardList.Items)
                {
                    item.Selected = false;
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            bool isselected = false;
            foreach (ListItem item in chkCreditCardList.Items)
            {
                if (item.Selected) { isselected = true; }
            }
            if (txtUserName.Text.Trim() != "" && txtPassword.Text.Trim() != ""&& isselected==true)
            {
                string constr = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO tbl_User([CompId],[SiteId],[EmpId],[UserId],[UserPwd],[Islogin],[SiteInfo],[SiteInfoNm],usertype) VALUES(@VendorId,@SiteId,@EmpId,@UserId, @Password,'0','0','0',3)"))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@VendorId", "PK-V001");
                        cmd.Parameters.AddWithValue("@SiteId", "0");
                        cmd.Parameters.AddWithValue("@EmpId", txtUserName.Text);
                        cmd.Parameters.AddWithValue("@UserId", txtUserName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", Encrypt(txtPassword.Text.Trim()));
                        cmd.Connection = con;
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                foreach (ListItem item in chkCreditCardList.Items)
                {
                    if (item.Selected)
                        Query.ShowResult.DMLanguage("INSERT INTO tbl_UserCreditCardMappin (UserId, CrCardNo) VALUES ('" + txtUserName.Text + "', '" + item.Value + "')");

                }
                bindCredidCard();
                BindGridview();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Create Successfully.');", true);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter User Name, Password and creditcard name Fields.');", true);
            }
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

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            bool isselected = false;
            foreach (ListItem item in chkCreditCardList.Items)
            {
                if (item.Selected) { isselected = true; }
            }
            if (txtUserName.Text.Trim() != "" && txtPassword.Text.Trim() != "" && isselected == true)
            {
                Query.ShowResult.DMLanguage("DELETE FROM [tbl_UserCreditCardMappin] WHERE [UserId]='" + txtUserName.Text + "'");
                foreach (ListItem item in chkCreditCardList.Items)
                {
                    if (item.Selected)
                        Query.ShowResult.DMLanguage("INSERT INTO tbl_UserCreditCardMappin (UserId, CrCardNo) VALUES ('" + txtUserName.Text + "', '" + item.Value + "')");

                }
                bindCredidCard();
                BindGridview();
                clearText();
                btnSubmit.Style["display"] = "inline-block";
                btnUpdate.Style["display"] = "none";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter User Name, Password and creditcard name Fields.');", true);
            }
        }

        public void clearText()
        {
            txtUserName.Text = "";
        }
    }
}