using Data_Access;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using PayrollDataAccess;
using System.Configuration;
using System.Text;
using System.Security.Cryptography;
using System.IO;

namespace IMS.Common
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {

            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            ChangeUserPassword();
        }
        private void ChangeUserPassword()
        {
            if(txtPassword.Text!=txtConfirmPwd.Text)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Password and confirm password do not match. !');", true); return;
            }
            string sql = "";
            sql = "EXEC [dbo].[usp_changePassword] '" + Session["UserId"].ToString() + "','" + Encrypt(txtCurrentPassword.Text) + "','" + Encrypt(txtConfirmPwd.Text) + "'";
            Query.ShowResult.FetchDataTable(sql);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Password Change Successfully !');", true); return;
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