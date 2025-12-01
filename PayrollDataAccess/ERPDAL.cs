using System;
using System.IO;
using System.Web;
using System.Text;
using System.Data;
using System.Net.Mail;
using System.Collections;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using System.Web.Security;
using System.Xml;

namespace PayrollDataAccess
{
    public class ERPDAL
    {
        SqlConnection con;
        SqlCommand cmd, cmd1;
        SqlDataAdapter da;
        DataTable dt;
        private static ERPDAL oADO;
        public static ERPDAL ShowResult
        {
            get
            {
                if (oADO == null)
                    oADO = new ERPDAL();
                return oADO;
            }
        }
        private ERPDAL()
        {
            con = new SqlConnection();
            string constr = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            con.ConnectionString = constr;
            cmd = new SqlCommand();
            cmd.Connection = con;
            da = new SqlDataAdapter(cmd);
            SqlCommandBuilder cb = new SqlCommandBuilder(da);
            cmd1 = new SqlCommand();
            cmd1.Connection = con;
        }
        //public DataTable FetchDataTable(string sql)
        //{
        //    cmd.CommandText = sql;
        //    dt = new DataTable();
        //    try
        //    {
        //        da.MissingSchemaAction = MissingSchemaAction.AddWithKey;
        //        da.Fill(dt);
        //        return (dt);
        //    }
        //    catch (Exception ex)
        //    {
        //        return dt;
        //    }
        //}
        public DataTable FetchDataTable(string sql)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                try
                {
                    con.Open();
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    
                }
                return dt;
            }
        }

        bool OpenCon()
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                return true;
            }
            catch
            {
                return false;

            }
        }
        bool CloseCon()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
                return true;
            }
            catch
            {
                return false;

            }
        }
        public bool DMLanguage(string sql)
        {
            if (!OpenCon()) return false;
            cmd1.CommandText = sql;
            try
            {
                int nor = cmd1.ExecuteNonQuery();
                if (nor <= 0)
                    return false;
                return true;
            }
#pragma warning disable CS0168 // The variable 'err' is declared but never used
            catch (Exception err)
#pragma warning restore CS0168 // The variable 'err' is declared but never used
            {
                return false;
            }
        }
    }
}
