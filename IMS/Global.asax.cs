using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace IMS
{
    public class Global : System.Web.HttpApplication
    {

        void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup

        }

        void Application_End(object sender, EventArgs e)
        {
            //  Code that runs on application shutdown

        }

        void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError(); // Get the exception
            Helpers.Logger.LogMessage(ex.Message, "Error Message");
            Helpers.Logger.LogMessage(ex.StackTrace, "Error StackTrace");
            //LogError(ex); // Call custom logger
        }

        void Session_Start(object sender, EventArgs e)
        {
            //Session.Timeout = 60;
            // Code that runs when a new session is started
        }

        void Session_End(object sender, EventArgs e)
        {
            // Code that runs when a session ends. 
            // Note: The Session_End event is raised only when the sessionstate mode
            // is set to InProc in the Web.config file. If session mode is set to StateServer 
            // or SQLServer, the event is not raised.

        }
        //private void LogError(Exception ex)
        //{
        //    try
        //    {
        //        // Path to store log file (App_Data is recommended)
        //        string logFilePath = HttpContext.Current.Server.MapPath("~/App_Data/ErrorLog.txt");

        //        // Ensure directory exists
        //        Directory.CreateDirectory(Path.GetDirectoryName(logFilePath));

        //        using (StreamWriter writer = new StreamWriter(logFilePath, true))
        //        {
        //            writer.WriteLine("---------------------------------------------------------");
        //            writer.WriteLine("Date/Time: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        //            writer.WriteLine("Message: " + ex.Message);
        //            writer.WriteLine("Source: " + ex.Source);
        //            writer.WriteLine("StackTrace: " + ex.StackTrace);
        //            if (ex.InnerException != null)
        //            {
        //                writer.WriteLine("Inner Exception: " + ex.InnerException.Message);
        //            }
        //            writer.WriteLine("---------------------------------------------------------");
        //            writer.WriteLine();
        //        }
        //    }
        //    catch
        //    {
        //        // If logging fails, do nothing (avoid recursive errors)
        //    }
        //}


    }
}
