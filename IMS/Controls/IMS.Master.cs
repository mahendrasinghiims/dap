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
                        lblUser.Text = Session["EmpNm"].ToString();
                        lblVendor.Text = Session["VName"].ToString();
                        lblSite.Text = "Site : " + Session["SNm"].ToString();
                        lblVendor1.Text = Session["VName"].ToString();
                        //lblSite1.Text = Session["SId"].ToString();
                        string _lbl = "2";
                        StringBuilder objstr = new StringBuilder();
                        objstr.Append("<ul class=\"sidebar-menu\"><li class=\"header\"><font size=\"4px;\" color=\"#fff\">Retail ERP</font></li>");
                        //<script src=\"../Scripts/jquery.min2.1.1.js\" type=\"text/javascript\"></script><div class=\"form-group\"><div class=\"input-group date\"><span class=\"input-group-addon\">Date Of Entry</span><asp:TextBox ID=\"txtDate\" runat=\"server\" class=\"form-control pull-right\" AutoPostBack=\"True\" ClientIDMode=\"Static\"></asp:TextBox></div></div></li>");

                        //DataTable hdr = Query.ShowResult.FetchDataTable("SELECT DISTINCT A.[Parent_component_id],B.[COMPONENT_NAME] FROM ROLE_PRIVILEGE A LEFT OUTER JOIN COMPONENT B ON A.[Parent_component_id]=B.[COMPONENT_ID] WHERE A.[ROLE_ID]='" + Session["mRoleID"].ToString() + "'");
                        string query = "";
                        if (Session["stype"] != null)
                        {
                            query = $"SELECT DISTINCT A.[Parent_component_id],B.[COMPONENT_NAME], B.ORDER_BY, B.COMPONENT_ID FROM ROLE_PRIVILEGE A JOIN COMPONENT B ON A.[Parent_component_id]=B.[COMPONENT_ID] WHERE A.[ROLE_ID]='{Session["stype"].ToString()}' AND B.CompId='" + Session["VId"].ToString() + "' and b.active='T' order by B.ORDER_BY";
                        }
                        else
                        {
                            query = $"SELECT DISTINCT A.[Parent_component_id],B.[COMPONENT_NAME], B.ORDER_BY, B.COMPONENT_ID FROM ROLE_PRIVILEGE A JOIN COMPONENT B ON A.[Parent_component_id]=B.[COMPONENT_ID] WHERE A.[ROLE_ID]='{Session["mRoleID"].ToString()}' AND B.CompId='" + Session["VId"].ToString() + "' and b.active='T' order by B.ORDER_BY";
                        }
                        DataTable hdr = Query.ShowResult.FetchDataTable(query);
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
                                        if (Session["stype"] != null)
                                        {
                                            subhdr = Query.ShowResult.FetchDataTable("SELECT A.[Parent_component_id],A.[COMPONENT_ID],B.[COMPONENT_NAME],B.[DEFAULT_VIEW],B.[LEVEL] FROM ROLE_PRIVILEGE A LEFT OUTER JOIN COMPONENT B ON A.[Parent_component_id]=B.[PARENT_COMPONENT_ID] AND A.[COMPONENT_ID]=B.[COMPONENT_ID] WHERE A.[ROLE_ID]='" + Session["stype"].ToString() + "' AND A.[Parent_component_id]='" + rw["Parent_component_id"].ToString() + "' AND B.CompId='" + Session["VId"].ToString() + "' and b.active='T' ORDER BY B.[ORDER_BY]");
                                        }
                                        else { subhdr = Query.ShowResult.FetchDataTable("SELECT A.[Parent_component_id],A.[COMPONENT_ID],B.[COMPONENT_NAME],B.[DEFAULT_VIEW],B.[LEVEL] FROM ROLE_PRIVILEGE A LEFT OUTER JOIN COMPONENT B ON A.[Parent_component_id]=B.[PARENT_COMPONENT_ID] AND A.[COMPONENT_ID]=B.[COMPONENT_ID] WHERE A.[ROLE_ID]='" + Session["mRoleID"].ToString() + "' AND A.[Parent_component_id]='" + rw["Parent_component_id"].ToString() + "' AND B.CompId='" + Session["VId"].ToString() + "' and b.active='T' ORDER BY B.[ORDER_BY]"); }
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
                                        if (Session["stype"] != null)
                                        {
                                            subhdr = Query.ShowResult.FetchDataTable("SELECT A.[Parent_component_id],A.[COMPONENT_ID],B.[COMPONENT_NAME],B.[DEFAULT_VIEW],B.[LEVEL] FROM ROLE_PRIVILEGE A LEFT OUTER JOIN COMPONENT B ON A.[Parent_component_id]=B.[PARENT_COMPONENT_ID] AND A.[COMPONENT_ID]=B.[COMPONENT_ID] WHERE A.[ROLE_ID]='" + Session["stype"].ToString() + "' AND A.[Parent_component_id]='" + rw["Parent_component_id"].ToString() + "' AND B.CompId='" + Session["VId"].ToString() + "' and b.active='T' ORDER BY B.[ORDER_BY]");
                                        }
                                        else { subhdr = Query.ShowResult.FetchDataTable("SELECT A.[Parent_component_id],A.[COMPONENT_ID],B.[COMPONENT_NAME],B.[DEFAULT_VIEW],B.[LEVEL] FROM ROLE_PRIVILEGE A LEFT OUTER JOIN COMPONENT B ON A.[Parent_component_id]=B.[PARENT_COMPONENT_ID] AND A.[COMPONENT_ID]=B.[COMPONENT_ID] WHERE A.[ROLE_ID]='" + Session["mRoleID"].ToString() + "' AND A.[Parent_component_id]='" + rw["Parent_component_id"].ToString() + "' AND B.CompId='" + Session["VId"].ToString() + "' and b.active='T' ORDER BY B.[ORDER_BY]"); }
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
                        if (Session["VId"].ToString().Trim() == "SL-V001")
                        {
                            imglogo.ImageUrl = "~/dist/img/logosl.png";
                        }
                        else if (Session["VId"].ToString() == "PK-V001")
                        {
                            imglogo.ImageUrl = "~/dist/img/Plogo.png";
                        }
                        else if (Session["VId"].ToString() == "HK-V001")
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