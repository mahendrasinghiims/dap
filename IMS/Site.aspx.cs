using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS
{
    public partial class Site : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["mRoleID"].ToString() == "8") { ddlrole.Visible = true; }
                Query.FillDDNon(ddlSite, "EXEC usp_GetUserSiteList '" + Session["UserId"].ToString() + "'", "SiteName", "SiteCode");
                ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlSite.SelectedValue = Session["SId"].ToString();
                Session.Remove("DEODt");
                Session.Remove("VId");
                Session.Remove("VName");
                Session.Remove("SId");
                //Session.Remove("SNm");
                //Session.Remove("EId");               
            }
        }       

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            //DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_GetSiteDetails '" + ddlSite.SelectedValue + "'");
            //Session["SId"] = ddlSite.SelectedValue;
            //if (dt.Rows.Count > 0)
            //{
            //    Session["VId"] = dt.Rows[0]["CompId"].ToString();//CompanyId/Brand Master
            //    Session["VName"] = dt.Rows[0]["BrandName"].ToString();
            //    Session["SId"] = dt.Rows[0]["SiteCode"].ToString();
            //    Session["SNm"] = dt.Rows[0]["SiteName"].ToString();
            //}
            //Response.Redirect("Common/Dashboard.aspx?path1=&path=");

            if (Session["mRoleID"].ToString() == "8")
            {
                DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_GetSiteEmpDetails '" + ddlSite.SelectedValue + "','" + ddlrole.SelectedValue + "'");
                if (dt.Rows.Count > 0)
                {
                    Session["VId"] = dt.Rows[0]["CompId"].ToString();
                    Session["VName"] = dt.Rows[0]["BrandName"].ToString();
                    Session["SId"] = ddlSite.SelectedValue;
                    Session["SNm"] = ddlSite.SelectedItem;
                    Session["EId"] = dt.Rows[0]["EmpId"].ToString();
                    Session["stype"] = ddlrole.SelectedValue;
                    Response.Redirect("Common/ChatServer.aspx?rs=1");
                    //Response.Redirect("Common/Dashboard.aspx?path1=&path=");
                }
            }
            else
            {
                DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_GetSiteDetails '" + ddlSite.SelectedValue + "'");
                Session["SId"] = ddlSite.SelectedValue;
                if (dt.Rows.Count > 0)
                {
                    Session["VId"] = dt.Rows[0]["CompId"].ToString();//CompanyId/Brand Master
                    Session["VName"] = dt.Rows[0]["BrandName"].ToString();
                    Session["SId"] = dt.Rows[0]["SiteCode"].ToString();
                    Session["SNm"] = dt.Rows[0]["SiteName"].ToString();
                }
                Response.Redirect("Common/ChatServer.aspx?rs=1");
                //Response.Redirect("Common/Dashboard.aspx?path1=&path=");
            }

        }
    }
}