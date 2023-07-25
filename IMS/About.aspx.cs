using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS
{
    public partial class About : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //SftpClient sftpclient = new SftpClient("hostname", "username", "pwd");
            //sftpclient.Connect();
            //string localFilename = FUupload.PostedFile.FileName;
            //string remoteFilename = "/wwabc1/test/folder_one/test/" + Path.GetFileName(filename);
            //using (var fileStream = File.OpenRead(localFilename))
            //{
            //    sftpclient.UploadFile(fileStream, remoteFilename);
            //}
        }
    }
}
