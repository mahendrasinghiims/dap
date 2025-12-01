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
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Mobile
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool _flag = false;
            string constr = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT a.[SiteId],[dbo].[udf_Site](a.[SiteId]) AS [SiteNm],a.[EmpId],a.[UserId],a.[UserPwd],a.[Islogin],a.[SiteInfo],a.SNo FROM [tbl_User] a WHERE a.[UserId]='" + txtUserId.Text + "' AND a.[UserPwd]='" + Encrypt(txtPassword.Text) + "'"))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        DataTable dt = new DataTable();
                        cmd.CommandType = CommandType.Text;
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
                        sda.Fill(dt);
                        if (dt != null)
                        {
                            if (dt.Rows.Count > 0)
                            {
                                //Session["EmpNm"] = dt.Rows[0]["EmpName"].ToString();
                                //Session["mRoleID"] = dt.Rows[0]["RoleId"].ToString();
                                //Session["mDesig"] = dt.Rows[0]["DesignationId"].ToString();
                                //Session["VId"] = dt.Rows[0]["CompId"].ToString();//CompanyId/Brand Master
                                //Session["VName"] = dt.Rows[0]["VendorName"].ToString();
                                Session["SId"] = dt.Rows[0]["SiteId"].ToString();
                                Session["SNm"] = dt.Rows[0]["SiteNm"].ToString();
                                Session["EId"] = dt.Rows[0]["EmpId"].ToString();
                                //Session["SiteInfo"] = dt.Rows[0]["SiteInfo"].ToString();
                                Session["SNo"] = dt.Rows[0]["SNo"].ToString();
                                Session["UserId"] = dt.Rows[0]["UserId"].ToString();
                                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                                //Session["EODDt"] = null;
                                //Session["DEODt"] = null;
                                Response.Redirect("CreditCardVoucher.aspx");
                                   
                            }
                            else
                            {
                                lblInvalidUser.Visible = true;
                                lblInvalidUser.Text = "Invalid UserName or Password";
                            }
                        }
                    }
                }
            }
            if (_flag)
                Response.Redirect("Common/ChatServer.aspx?rs=1");
            //Response.Redirect("Common/Dashboard.aspx?path1=&path=");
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
    }
}