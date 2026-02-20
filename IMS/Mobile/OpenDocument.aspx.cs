using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System;
using System.IO;
using System.Net;
using System.Web;

namespace IMS.Mobile
{
    public partial class OpenDocument : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Basic session guard (Mobile login sets these)
            if (Session["UserId"] == null)
            {
                Response.Redirect("Default.aspx", false);
                return;
            }

            string filePath = Request.QueryString["filePath"];
            if (string.IsNullOrWhiteSpace(filePath))
            {
                Response.StatusCode = 400;
                Response.ContentType = "text/plain";
                Response.Write("Missing filePath.");
                return;
            }

            string downloadUrl;
            try
            {
                downloadUrl = IMS.OneDriveApiUploader.GetRawDownloadUrl(filePath);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                Response.ContentType = "text/plain";
                Response.Write("Could not build download URL. " + ex.Message);
                return;
            }

            try
            {
                var request = (HttpWebRequest)WebRequest.Create(downloadUrl);
                request.Method = "GET";

                using (var upstream = (HttpWebResponse)request.GetResponse())
                {
                    string fileName = Path.GetFileName(filePath) ?? "document";
                    fileName = SanitizeFileName(fileName);

                    string contentType =
                        upstream.ContentType
                        ?? GuessContentTypeFromExtension(Path.GetExtension(fileName));

                    Response.Clear();
                    Response.BufferOutput = false;
                    Response.ContentType = contentType;
                    Response.AddHeader("X-Content-Type-Options", "nosniff");
                    Response.AddHeader("Content-Disposition", $"inline; filename=\"{fileName}\"");

                    using (var stream = upstream.GetResponseStream())
                    {
                        if (stream != null)
                            stream.CopyTo(Response.OutputStream);
                    }

                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
            catch (WebException wex)
            {
                var resp = wex.Response as HttpWebResponse;
                Response.StatusCode = resp != null ? (int)resp.StatusCode : 500;
                Response.ContentType = "text/plain";
                Response.Write("Unable to fetch document.");
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                Response.ContentType = "text/plain";
                Response.Write("Error streaming document. " + ex.Message);
            }
        }

        private static string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return "document";
            // Avoid header injection / invalid characters
            fileName = fileName.Replace("\"", "").Replace("\r", "").Replace("\n", "");
            foreach (char c in Path.GetInvalidFileNameChars())
                fileName = fileName.Replace(c.ToString(), "_");
            return fileName;
        }

        private static string GuessContentTypeFromExtension(string ext)
        {
            ext = (ext ?? "").Trim().ToLowerInvariant();
            switch (ext)
            {
                case ".pdf": return "application/pdf";
                case ".png": return "image/png";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".gif": return "image/gif";
                case ".txt": return "text/plain";
                case ".csv": return "text/csv";
                case ".htm":
                case ".html": return "text/html";
                default: return "application/octet-stream";
            }
        }
    }
}