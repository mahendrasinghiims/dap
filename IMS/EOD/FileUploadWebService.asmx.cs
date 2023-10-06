using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace IMS.EOD
{
    /// <summary>
    /// Summary description for FileUploadWebService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class FileUploadWebService : System.Web.Services.WebService
    {

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }
        [WebMethod]
        public string UploadFile()
        {
            try
            {
                if (HttpContext.Current.Request.Files.Count > 0)
                {
                    HttpPostedFile file = HttpContext.Current.Request.Files[0];
                    string fileName = GenerateUniqueFileName(file.FileName);
                   // string fileName = Path.GetFileName(file.FileName);
                    string filePath = HttpContext.Current.Server.MapPath("~/FileUpload/GSTPayable/") + fileName;
                    file.SaveAs(filePath);
                    return fileName;
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
        private string GenerateUniqueFileName(string originalFileName)
        {
            string fileExtension = Path.GetExtension(originalFileName);
            string datePrefix = DateTime.Now.ToString("yyyyMMdd");
            string uniqueFileName = datePrefix + "_" + new Random().Next(1000, 9999) + fileExtension;
            return uniqueFileName;
        }
    }
}
