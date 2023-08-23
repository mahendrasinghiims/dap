using System;
using System.IO;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Data_Access;
using System.Web;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Security.Cryptography;

namespace IMS
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           //string sec= DateTime.Now.ToString("ss");
            if (!IsPostBack)
            {
                //Session["EmpNm"] = "Administrator";
                //Session["mRoleID"] = "9";
            }
            //Random rnd = new Random();
            //int num = rnd.Next();
        }

        protected void btnEnter_Click(object sender, EventArgs e)
        {
            bool _flag = false;
            string constr = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT b.[CompId],a.[SiteId],[dbo].[udf_Site](b.[SiteId]) AS [SiteNm],a.[EmpId],b.[EmpName],a.[UserId],a.[UserPwd],b.[RoleId],b.[DesignationId],[dbo].[udf_BrandName](b.[CompId]) AS [VendorName],a.[Islogin],a.[SiteInfo],a.SNo FROM [tbl_User] a INNER JOIN RetailERP_park.dbo.[tbl_Employee] b ON a.[EmpId]=b.[EmpId] WHERE a.[UserId]='" + txtUserId.Text + "' AND a.[UserPwd]='" + Encrypt(txtPassword.Text) + "'"))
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
                                Session["EmpNm"] = dt.Rows[0]["EmpName"].ToString();
                                Session["mRoleID"] = dt.Rows[0]["RoleId"].ToString();
                                Session["mDesig"] = dt.Rows[0]["DesignationId"].ToString();
                                Session["VId"] = dt.Rows[0]["CompId"].ToString();//CompanyId/Brand Master
                                Session["VName"] = dt.Rows[0]["VendorName"].ToString();
                                Session["SId"] = dt.Rows[0]["SiteId"].ToString();
                                Session["SNm"] = dt.Rows[0]["SiteNm"].ToString();
                                Session["EId"] = dt.Rows[0]["EmpId"].ToString();
                                Session["SiteInfo"] = dt.Rows[0]["SiteInfo"].ToString();
                                Session["SNo"] = dt.Rows[0]["SNo"].ToString();
                                Session["UserId"] = dt.Rows[0]["UserId"].ToString();
                                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                                Session["EODDt"] = null;
                                Session["DEODt"] = null;

                                //if (dt.Rows[0]["Islogin"].ToString().Trim() == "True")
                                //{
                                //DataReader.Close();
                                //DataReader.Dispose();
                                //Response.Cache.SetCacheability(HttpCacheability.NoCache);
                                //FormsAuthentication.SetAuthCookie(this.TxtUsetId.Text.Trim(), false);

                                //Response.Redirect("../EAS/Common/Welcome.aspx?path1=&path=", false);
                                _flag = true;
                                //string query = "EXEC usp_InsertEmpAudit '" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "','Insert'";
                                //Query.ShowResult.FetchDataTable(query);
                                if (dt.Rows[0]["RoleId"].ToString() == "1" || dt.Rows[0]["RoleId"].ToString() == "3" || dt.Rows[0]["RoleId"].ToString() == "4" || dt.Rows[0]["RoleId"].ToString() == "8")
                                {
                                    Server.Transfer("Site.aspx");
                                    //Response.Redirect("Common/ChatServer.aspx?rs=1");
                                }
                                else
                                    Response.Redirect("Common/ChatServer.aspx?rs=1");
                                //Response.Redirect("Common/Dashboard.aspx?path1=&path=");
                                //}
                                //else
                                //{
                                //    _flag = false;
                                //    mpeChange.Show();
                                //}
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

        protected void btnChange_Click(object sender, EventArgs e)
        {
            if (txtNewPwd.Text.Trim() != "" && txtOldPwd.Text.Trim() != "" && txtConfPwd.Text.Trim() != "")
            {
                if (txtNewPwd.Text == txtConfPwd.Text)
                {
                    if (Query.ShowResult.DMLanguage("UPDATE [tbl_User] SET [UpdatedDate]='" + DateTime.Now + "',[UserPwd]='" + Encrypt(txtNewPwd.Text.Replace("'", "''")) + "',[Islogin]=" + 1 + " WHERE [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [EmpId]='" + Session["EId"].ToString() + "'"))
                    {
                        mpeChange.Hide();
                        Response.Redirect("Common/Dashboard.aspx?path1=&path=");
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('OOPs ! Password Could Not Changed, Please Try Again...!');", true);
                    }
                }
                else
                {
                    txtConfPwd.Text = "";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Password Do Not Match...!');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter All Fields...!');", true);
            }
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

    }
}
