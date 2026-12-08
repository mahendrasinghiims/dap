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

namespace Data_Access
{
    public class Query
    {
        SqlConnection con;
        SqlCommand cmd, cmd1;
        SqlDataAdapter da;
        DataTable dt;
        private static Query oADO;
        public static Query ShowResult
        {
            get
            {
                if (oADO == null)
                    oADO = new Query();
                return oADO;
            }
        }
        private Query()
        {
            con = new SqlConnection();
            string constr = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            con.ConnectionString = constr;
            cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandTimeout = 480;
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
        //        LogError(ex);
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
                    cmd.CommandTimeout = 360; // 3 minutes
                    con.Open();
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    LogError(ex);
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
            catch (Exception ex)
            {
                LogError(ex);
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
            catch (Exception err)
            {
                LogError(err);
                return false;
            }
        }

        public static bool Mail_Send(string to, string subject, string message, string MailAccount, string pwd, string bcc)//,  string bcc, AlternateView av
        {
            try
            {
                //System.Net.NetworkCredential loginInfo = new System.Net.NetworkCredential(MailAccount, pwd);
                //MailMessage msgMail = new MailMessage();
                //msgMail.AlternateViews.Add(av);
                //msgMail.From = new MailAddress(MailAccount);
                //msgMail.To.Add(new MailAddress(to));
                //msgMail.CC.Add(new MailAddress(cc));
                //msgMail.Bcc.Add(new MailAddress(bcc));
                //msgMail.Subject = subject;
                //SmtpClient client = new SmtpClient("smtp.gmail.com");
                //client.EnableSsl = true;
                //client.Port = 587;
                //client.UseDefaultCredentials = false;
                //client.Credentials = loginInfo;
                //client.Send(msgMail);
                //return true;


                System.Net.NetworkCredential loginInfo = new System.Net.NetworkCredential(MailAccount, pwd);
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(MailAccount, "EAS Reminder");
                msg.To.Add(new MailAddress(to));
                //msg.CC.Add(new MailAddress(cc));
                //msg.Bcc.Add(new MailAddress(bcc));
                msg.Subject = subject;
                msg.Body = message;
                msg.IsBodyHtml = true;
                SmtpClient client = new SmtpClient("smtpout.asia.secureserver.net");
                //SmtpClient client = new SmtpClient("smtp.mail.yahoo.com");
                client.EnableSsl = true;
                //client.Port = 80;
                client.Port = 587;
                client.UseDefaultCredentials = false;
                client.Credentials = loginInfo;
                client.Send(msg);
                return true;
            }
            catch (Exception)
            {
                //System.Net.NetworkCredential loginInfo = new System.Net.NetworkCredential(MailAccount, pwd);
                //MailMessage msgMail = new MailMessage();
                //msgMail.AlternateViews.Add(av);
                //msgMail.From = new MailAddress(MailAccount);
                //msgMail.To.Add(new MailAddress(to));
                //msgMail.CC.Add(new MailAddress(cc));
                //msgMail.Bcc.Add(new MailAddress(bcc));
                //msgMail.Subject = subject;
                //SmtpClient client = new SmtpClient("smtp.gmail.com");
                //client.EnableSsl = false;
                //client.Port = 465;
                //client.UseDefaultCredentials = false;
                //client.Credentials = loginInfo;
                //client.Send(msgMail);
                //return true;

                System.Net.NetworkCredential loginInfo = new System.Net.NetworkCredential(MailAccount, pwd);
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(MailAccount, "EAS Reminder");
                msg.To.Add(new MailAddress(to));
                //msg.CC.Add(new MailAddress(cc));
                //msg.Bcc.Add(new MailAddress(bcc));
                msg.Subject = subject;
                msg.Body = message;
                msg.IsBodyHtml = true;
                SmtpClient client = new SmtpClient("smtpout.asia.secureserver.net");
                //SmtpClient client = new SmtpClient("smtp.mail.yahoo.com");
                client.EnableSsl = false;
                client.Port = 3535;
                //client.Port = 465;
                client.UseDefaultCredentials = false;
                client.Credentials = loginInfo;
                client.Send(msg);
                return true;
                // return false;
            }
        }


        public static void FillDDNon(DropDownList drp, string qry, string textfield, string valuefield)
        {
            SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            SqlCommand cmd = new SqlCommand(qry, cnn);
            SqlDataReader dr = null;
            try
            {
                cnn.Open();
                dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                drp.DataSource = dr;
                drp.DataTextField = textfield;
                drp.DataValueField = valuefield;
                drp.DataBind();
            }
            catch (Exception ex)
            {

            }
            finally
            {
                if ((dr != null))
                {
                    dr.Close();
                }
                if (!(cnn.State == ConnectionState.Closed))
                {
                    cnn.Close();
                }
            }
        }
        public static string NumberToWords(int number)
        {
            if (number == 0)
                return "zero";

            if (number < 0)
                return "minus " + NumberToWords(Math.Abs(number));

            string words = "";
            if ((number / 1000000000) > 0)
            {
                words += NumberToWords(number / 1000000000) + " Billion ";
                number %= 1000000000;
            }

            if ((number / 10000000) > 0)
            {
                words += NumberToWords(number / 10000000) + " Crore ";
                number %= 10000000;
            }

            //if ((number / 1000000) > 0)
            //{
            //    words += NumberToWords(number / 1000000) + " Million ";
            //    number %= 1000000;
            //}


            if ((number / 100000) > 0)
            {
                words += NumberToWords(number / 100000) + " Lac ";
                number %= 100000;
            }


            if ((number / 1000) > 0)
            {
                words += NumberToWords(number / 1000) + " Thousand ";
                number %= 1000;
            }

            if ((number / 100) > 0)
            {
                words += NumberToWords(number / 100) + " Hundred ";
                number %= 100;
            }

            if (number > 0)
            {
                //if (words != "")
                //    words += "and ";

                var unitsMap = new[] { "zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                var tensMap = new[] { "zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

                if (number < 20)
                    words += unitsMap[number];
                else
                {
                    words += tensMap[number / 10];
                    if ((number % 10) > 0)
                        words += "-" + unitsMap[number % 10];
                }
            }

            return words;
        }
        //public static string NumberToWords(int number)
        //{
        //    if (number == 0)
        //        return "zero";

        //    if (number < 0)
        //        return "minus " + NumberToWords(Math.Abs(number));

        //    string words = "";

        //    if ((number / 1000000) > 0)
        //    {
        //        words += NumberToWords(number / 1000000) + " Million ";
        //        number %= 1000000;
        //    }

        //    if ((number / 1000) > 0)
        //    {
        //        words += NumberToWords(number / 1000) + " Thousand ";
        //        number %= 1000;
        //    }

        //    if ((number / 100) > 0)
        //    {
        //        words += NumberToWords(number / 100) + " Hundred ";
        //        number %= 100;
        //    }

        //    if (number > 0)
        //    {
        //        //if (words != "")
        //        //    words += "and ";

        //        var unitsMap = new[] { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
        //        var tensMap = new[] { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

        //        if (number < 20)
        //            words += unitsMap[number];
        //        else
        //        {
        //            words += tensMap[number / 10];
        //            if ((number % 10) > 0)
        //                words += "-" + unitsMap[number % 10];
        //        }
        //    }

        //    return words;
        //}
        public static string DecimalToWords(decimal nums)
        {
            var _format = nums.ToString();
            if (_format.Contains(".") && !_format.Contains(".00"))
            {
                string[] sides = _format.Split('.');
                return NumberToWords(Int32.Parse(sides[0])) + " and " + NumberToWords1(Int32.Parse(sides[1]));
            }
            else
            {
                return NumberToWords(Convert.ToInt32(nums)) + " Only.";
            }
        }
        public static string NumberToWords1(int number)
        {
            int num = number % 100;
            int num1 = number % 10;
            return NumberToWords(num) + " Paise Only.";
        }
        public static bool ENQueryReturnBool(string Command, System.Collections.Hashtable hsh_Parameters)
        {
            SqlConnection objConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            SqlCommand objCommand = new SqlCommand(Command, objConnection);
            objCommand.CommandType = CommandType.StoredProcedure;
            if ((hsh_Parameters != null))
            {
                System.Collections.IDictionaryEnumerator obj_Enm = hsh_Parameters.GetEnumerator();
                while (obj_Enm.MoveNext())
                {

                    objCommand.Parameters.AddWithValue(obj_Enm.Key.ToString(), obj_Enm.Value);
                }
            }
            try
            {
                objConnection.Open();
                objCommand.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                if ((objCommand != null))
                {
                    objCommand.Dispose();
                }
                if (!(objConnection.State == ConnectionState.Closed))
                {
                    objConnection.Close();
                }
            }
        }
        public DataTable DataReaderCommand(string qry)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(qry, con))
            {
                DataTable dt = new DataTable();
                try
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        dt.Load(dr);
                    }
                }
                catch (Exception ex)
                {
                    LogError(ex);
                }
                return dt;
            }
        }

        //public SqlDataReader DataReaderCommand(string qry)
        //{
        //    if (!OpenCon()) return null;
        //    cmd1.CommandText = qry;
        //    SqlDataReader dr = null;
        //    dr = cmd1.ExecuteReader();
        //    return dr;
        //}
        //public DataSet FetchDataSet(string sql)
        //{
        //    cmd.CommandText = sql;
        //    DataSet ds = new DataSet();
        //    try
        //    {
        //        da.MissingSchemaAction = MissingSchemaAction.AddWithKey;
        //        da.Fill(ds);
        //        return (ds);
        //    }
        //    catch (Exception ex)
        //    {
        //        LogError(ex);
        //        return null;
        //    }
        //}
        public DataSet FetchDataSet(string sql)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                try
                {
                    con.Open();
                    da.Fill(ds);
                }
                catch (Exception ex)
                {
                    LogError(ex);
                }
                return ds;
            }
        }

        public void LogError(Exception ex)
        {
            try
            {
                // Path to store log file (App_Data is recommended)
                string logFilePath = HttpContext.Current.Server.MapPath("~/App_Data/ErrorLog.txt");

                // Ensure directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(logFilePath));

                using (StreamWriter writer = new StreamWriter(logFilePath, true))
                {
                    writer.WriteLine("---------------------------------------------------------");
                    writer.WriteLine("Date/Time: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    writer.WriteLine("Message: " + ex.Message);
                    writer.WriteLine("Source: " + ex.Source);
                    writer.WriteLine("StackTrace: " + ex.StackTrace);
                    if (ex.InnerException != null)
                    {
                        writer.WriteLine("Inner Exception: " + ex.InnerException.Message);
                    }
                    writer.WriteLine("---------------------------------------------------------");
                    writer.WriteLine();
                }
            }
            catch
            {
                // If logging fails, do nothing (avoid recursive errors)
            }
        }
    }
}

