using IMS.Helpers;
using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Data_Access;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Controls
{
    public partial class IMS : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (BlockLaterAuditDate())
                return;

            //if (Session["Datetime"] != null)
            //{
            //int priviousMinute = Convert.ToDateTime(Session["Datetime"]).Minute;
            //int currentMinute = System.DateTime.Now.ToString("yyyy-MM-dd").Minute;
            //if ((currentMinute - priviousMinute) > 10)
            //{
            //     string query = "EXEC usp_InsertEmpAudit '" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "','Update'";
            //     Query.ShowResult.FetchDataTable(query);
            //     Response.Redirect("../default.aspx");
            //    }
            //}
            //else
            //{ Response.Redirect("../default.aspx"); }
            //if (Session["EId"] == null)
            //{
            //    Response.Redirect("../default.aspx");
            //}
            try
            {


                if (!IsPostBack)
                {
                    if (Session["SId"] != "" && Session["SId"] != null)
                    {
                        lblUser.Text = Session["EmpNm"] == null ? "" : Session["EmpNm"].ToString();
                        lblVendor.Text = Session["VName"] == null ? "" : Session["VName"].ToString();
                        lblSite.Text = "Site : " + (Session["SNm"] == null ? "" : Session["SNm"].ToString());
                        lblVendor1.Text = Session["VName"] == null ? "" : Session["VName"].ToString();
                        //lblSite1.Text = Session["SId"].ToString();
                        string _lbl = "2";
                        StringBuilder objstr = new StringBuilder();
                        objstr.Append("<ul class=\"sidebar-menu\"><li class=\"header\"><font size=\"4px;\" color=\"#fff\">Retail ERP</font></li>");
                        //<script src=\"../Scripts/jquery.min2.1.1.js\" type=\"text/javascript\"></script><div class=\"form-group\"><div class=\"input-group date\"><span class=\"input-group-addon\">Date Of Entry</span><asp:TextBox ID=\"txtDate\" runat=\"server\" class=\"form-control pull-right\" AutoPostBack=\"True\" ClientIDMode=\"Static\"></asp:TextBox></div></div></li>");

                        //DataTable hdr = Query.ShowResult.FetchDataTable("SELECT DISTINCT A.[Parent_component_id],B.[COMPONENT_NAME] FROM ROLE_PRIVILEGE A LEFT OUTER JOIN COMPONENT B ON A.[Parent_component_id]=B.[COMPONENT_ID] WHERE A.[ROLE_ID]='" + Session["mRoleID"].ToString() + "'");
                        string roleId = Session["stype"] != null ? Session["stype"].ToString() : (Session["mRoleID"] == null ? "" : Session["mRoleID"].ToString());
                        string vendorId = Session["VId"] == null ? "" : Session["VId"].ToString().Replace("'", "''");
                        string query = "";
                        if (roleId != "" && vendorId != "")
                        {
                            query = "SELECT DISTINCT A.[Parent_component_id],B.[COMPONENT_NAME], B.ORDER_BY, B.COMPONENT_ID FROM ROLE_PRIVILEGE A JOIN COMPONENT B ON A.[Parent_component_id]=B.[COMPONENT_ID] WHERE A.[ROLE_ID]='" + roleId.Replace("'", "''") + "' AND B.CompId='" + vendorId + "' and b.active='T' order by B.ORDER_BY";
                        }
                        DataTable hdr = string.IsNullOrEmpty(query) ? new DataTable() : Query.ShowResult.FetchDataTable(query);
                        DataTable subhdr = null;
                        if (hdr != null)
                        {
                            foreach (DataRow rw in hdr.Rows)
                            {
                                if (rw["Parent_component_id"].ToString().Trim() != "32")
                                {
                                    if (rw["Parent_component_id"].ToString().Trim() == "23")
                                    {
                                        objstr.Append("<li class=\"treeview\"><a class='no-date-check ' href=\"#\"><i class=\"fa fa-dashboard\"></i><span>" + rw["COMPONENT_NAME"].ToString() + "</span><span class=\"pull-right-container\"><i class=\"fa fa-angle-left pull-right\"></i></span></a><ul class=\"treeview-menu\">");//                    <li class=\"header\">" + rw["COMPONENT_NAME"].ToString() + "</li>
                                        if (roleId != "" && vendorId != "")
                                        {
                                            subhdr = Query.ShowResult.FetchDataTable("SELECT A.[Parent_component_id],A.[COMPONENT_ID],B.[COMPONENT_NAME],B.[DEFAULT_VIEW],B.[LEVEL] FROM ROLE_PRIVILEGE A LEFT OUTER JOIN COMPONENT B ON A.[Parent_component_id]=B.[PARENT_COMPONENT_ID] AND A.[COMPONENT_ID]=B.[COMPONENT_ID] WHERE A.[ROLE_ID]='" + roleId.Replace("'", "''") + "' AND A.[Parent_component_id]='" + rw["Parent_component_id"].ToString() + "' AND B.CompId='" + vendorId + "' and b.active='T' ORDER BY B.[ORDER_BY]");
                                        }
                                        if (subhdr != null)
                                        {
                                            foreach (DataRow rw2 in subhdr.Rows)
                                            {
                                                if (rw2["DEFAULT_VIEW"].ToString().Trim() != "")
                                                {
                                                    if (_lbl.Trim() != rw2["LEVEL"].ToString().Trim())
                                                    {
                                                        //objstr.Append("<hr/>");
                                                        _lbl = rw2["LEVEL"].ToString();
                                                    }
                                                    objstr.Append("<li><a class='no-date-check' href=\"" + rw2["DEFAULT_VIEW"].ToString() + "\"><i class=\"no-date-check fa fa-dashboard\"></i> <span>" + rw2["COMPONENT_NAME"].ToString() + "</span></a></li>");
                                                }

                                            }
                                            objstr.Append("</ul></li>");
                                            subhdr.Dispose(); subhdr.Clear(); subhdr = null;
                                        }
                                    }
                                    else
                                    {
                                        objstr.Append("<li class=\"treeview\"><a href=\"#\"><i class=\"fa fa-dashboard\"></i><span>" + rw["COMPONENT_NAME"].ToString() + "</span><span class=\"pull-right-container\"><i class=\"fa fa-angle-left pull-right\"></i></span></a><ul class=\"treeview-menu\">");//                    <li class=\"header\">" + rw["COMPONENT_NAME"].ToString() + "</li>
                                        if (roleId != "" && vendorId != "")
                                        {
                                            subhdr = Query.ShowResult.FetchDataTable("SELECT A.[Parent_component_id],A.[COMPONENT_ID],B.[COMPONENT_NAME],B.[DEFAULT_VIEW],B.[LEVEL] FROM ROLE_PRIVILEGE A LEFT OUTER JOIN COMPONENT B ON A.[Parent_component_id]=B.[PARENT_COMPONENT_ID] AND A.[COMPONENT_ID]=B.[COMPONENT_ID] WHERE A.[ROLE_ID]='" + roleId.Replace("'", "''") + "' AND A.[Parent_component_id]='" + rw["Parent_component_id"].ToString() + "' AND B.CompId='" + vendorId + "' and b.active='T' ORDER BY B.[ORDER_BY]");
                                        }
                                        if (subhdr != null)
                                        {
                                            foreach (DataRow rw2 in subhdr.Rows)
                                            {
                                                if (rw2["DEFAULT_VIEW"].ToString().Trim() != "")
                                                {
                                                    if (_lbl.Trim() != rw2["LEVEL"].ToString().Trim())
                                                    {
                                                        //objstr.Append("<hr/>");
                                                        _lbl = rw2["LEVEL"].ToString();
                                                    }
                                                    objstr.Append("<li><a href=\"" + rw2["DEFAULT_VIEW"].ToString() + "\"><i class=\"fa fa-dashboard\"></i> <span>" + rw2["COMPONENT_NAME"].ToString() + "</span></a></li>");
                                                }

                                            }
                                            objstr.Append("</ul></li>");
                                            subhdr.Dispose(); subhdr.Clear(); subhdr = null;
                                        }
                                    }
                                }
                            }
                            hdr.Dispose(); hdr.Clear(); hdr = null;
                        }
                        objstr.Append("</ul>");
                        Lheader.InnerHtml = objstr.ToString();
                        //<div class=\"container\"><ul class=\"mainnav\"><li class=\"active\"><a href=\"../Control/Dashboard.aspx\">");
                        ViewState["MyViewStateINV"] = null;
                        string logoVendor = Session["VId"] == null ? "" : Session["VId"].ToString().Trim();
                        if (logoVendor == "SL-V001")
                        {
                            imglogo.ImageUrl = "~/dist/img/logosl.png";
                        }
                        else if (logoVendor == "PK-V001")
                        {
                            imglogo.ImageUrl = "~/dist/img/Plogo.png";
                        }
                        else if (logoVendor == "HK-V001")
                        {
                            imglogo.ImageUrl = "~/dist/img/logoH.png";
                        }
                    }
                    else
                    {
                        Response.Redirect("../default.aspx");
                    }
                }
            }
            catch (Exception ex)
            {
                Helpers.Logger.LogError(ex, "MasterPage");
                Response.Redirect("../default.aspx");
            }

        }
        private bool BlockLaterAuditDate()
        {
            if (!AuditDateGate.IsEnabled || Session["mRoleID"] == null || Session["mRoleID"].ToString().Trim() != "3" || Session["SId"] == null)
                return false;

            string path = Request.Path ?? "";
            if (path.IndexOf("/Audit/", StringComparison.OrdinalIgnoreCase) < 0)
                return false;
            if (path.IndexOf("SSRVAudit.aspx", StringComparison.OrdinalIgnoreCase) >= 0 || path.IndexOf("DeoAudit.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
                return false;

            DateTime auditDate;
            if (!AuditDateGate.TryParseAuditDate(Request.QueryString["Date"], out auditDate))
                return false;

            DateTime pending;
            bool known;
            bool hasPending = AuditDateGate.TryReadRemembered(Session["SId"].ToString(), out pending, out known);
            if (!known)
                hasPending = AuditDateGate.TryGetEarliestPending(Session["SId"].ToString(), out pending);
            if (!hasPending || auditDate.Date <= AuditDateGate.AllowedThrough(pending))
                return false;

            string list = Session["AuditType"] != null && string.Equals(Session["AuditType"].ToString(), "deo", StringComparison.OrdinalIgnoreCase)
                ? "~/Audit/DeoAudit.aspx"
                : "~/Audit/SSRVAudit.aspx";
            Response.Redirect(list);
            return true;
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            //string query = "EXEC usp_InsertEmpAudit '" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "','Update'";
            //Query.ShowResult.FetchDataTable(query);
            Session.RemoveAll();
            Session.Abandon();
            Response.Redirect("../default.aspx");
        }
    }
}