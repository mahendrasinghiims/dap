using System;
using System.IO;
using System.Web;

namespace IMS.Helpers
{
    public static class Logger
    {
        public static void LogError(Exception ex, string errorSource)
        {
            try
            {
                // Path to store log file in App_Data (safe and not web accessible)
                string logFilePath = HttpContext.Current.Server.MapPath("~/App_Data/ErrorLog.txt");

                // Ensure folder exists
                Directory.CreateDirectory(Path.GetDirectoryName(logFilePath));

                using (StreamWriter writer = new StreamWriter(logFilePath, true))
                {
                    writer.WriteLine("---------------------------------------------------------" + errorSource + "-----------------------------");
                    writer.WriteLine("Date/Time: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    writer.WriteLine("Message: " + ex.Message);
                    writer.WriteLine("Source: " + ex.Source);
                    writer.WriteLine("StackTrace: " + ex.StackTrace);
                    if (ex.InnerException != null)
                    {
                        writer.WriteLine("Inner Exception: " + ex.InnerException.Message);
                    }
                    writer.WriteLine("----------------------------END---------------------------------------------------------------------------");
                    writer.WriteLine();
                }
            }
            catch
            {
                // Avoid infinite loop if logging itself fails
            }
        }
        public static void LogMessage(string Message, string errorSource)
        {
            try
            {
                // Path to store log file in App_Data (safe and not web accessible)
                string logFilePath = HttpContext.Current.Server.MapPath("~/App_Data/ErrorLog.txt");

                // Ensure folder exists
                Directory.CreateDirectory(Path.GetDirectoryName(logFilePath));

                using (StreamWriter writer = new StreamWriter(logFilePath, true))
                {
                    writer.WriteLine("---------------------------------------------------------" + errorSource + "-----------------------------");
                    writer.WriteLine("Date/Time: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    writer.WriteLine("Message: " + Message);                   
                    writer.WriteLine("----------------------------END---------------------------------------------------------------------------");
                    writer.WriteLine();
                }
            }
            catch
            {
                // Avoid infinite loop if logging itself fails
            }
        }
    }
}
