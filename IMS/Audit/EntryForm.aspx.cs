using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.Configuration;

namespace IMS.Audit
{
    public partial class EntryForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var configuration = WebConfigurationManager.OpenWebConfiguration("~");
            var section = (ConnectionStringsSection)configuration.GetSection("connectionStrings");
            section.ConnectionStrings["RetailERPEntitiesPark"].ConnectionString = "Data Source=...";
            configuration.Save();
        }
    }
}