using Data_Access;
//using Payroll.Model;
using PayrollDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Common
{
    public partial class ChatServer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["usrName"] = "";
                string query = "";
                if (Session["mRoleID"] != null)
                {

                    query = "EXEC usp_GetSiteEmployeeList '" + Session["EId"] + "' ,'" + Session["SId"] + "','" + Session["mRoleID"].ToString() + "'";

                }
                else
                {
                    Response.Redirect("~/default.aspx");
                }
                //DataTable dt = Query.ShowResult.FetchDataTable("EXEC SelectAll '" + query + "'");
                if (Session["SId"] != null)
                {
                    DataTable dt = PayrollQuery.ShowResult.FetchDataTable(query);
                    if (dt != null)
                    {
                        ViewState["usrInfo"] = dt;
                        if (dt.Rows.Count > 0)
                        {
                            ViewState["usrName"] = dt.Rows[0]["EmpName"].ToString();
                            ViewState["usrId"] = dt.Rows[0]["EmpId"].ToString();
                        }
                        //GridView1.DataSource = dt;[tbl_Message]
                        //GridView1.DataBind();
                    }
                    getRec();
                }
                else
                { Response.Redirect("~/default.aspx"); }
            }
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (txtMsg.Text.Trim() != "" && txtMsg.Text.Length > 0)
            {
                try
                {
                    if (Query.ShowResult.DMLanguage("INSERT INTO [tbl_Message]([UserFrom],[Message],[MessageDate],[UserImg],[Attachment],[UserTo],[Status]) VALUES('" + Session["EId"].ToString() + "','" + txtMsg.Text.Trim() + "','" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + "','" + "" + "','" + "" + "','" + ViewState["usrId"].ToString() + "','" + 0 + "')"))
                    {
                        txtMsg.Text = "";
                        getRec();
                    }
                    else
                    {

                    }
                }
                catch (Exception ex)
                {

                }
            }
            else
            {

            }

        }
        public void getRec()
        {
            // First Row
            string query = "";
            if (Session["mRoleID"] != null)
            {
                if (Session["mRoleID"].ToString() == "1" || Session["mRoleID"].ToString() == "5")
                {
                    //query = "tbl_Message WHERE (([UserFrom]=''" + Session["EId"].ToString() + "'' AND [UserTo]=''" + ViewState["usrId"].ToString() + "'') OR ([UserFrom]=''" + ViewState["usrId"].ToString() + "'' AND [UserTo]=''" + Session["EId"] + "''))";
                    query = "SELECT * FROM tbl_Message WHERE (([UserFrom]='" + Session["EId"].ToString() + "' AND [UserTo]='" + ViewState["usrId"].ToString() + "') OR ([UserFrom]='" + ViewState["usrId"].ToString() + "' AND [UserTo]='" + Session["EId"] + "')) ORDER BY [MessageDate] DESC";
                }
                else
                {
                    //query = "tbl_Message WHERE ([SiteId]=''" + Session["SId"] + "'' && [UserFrom]=''" + Session["EId"].ToString() + "'' && [UserTo]=''" + ViewState["usrId"].ToString() + "'') || ([UserFrom]=''" + ViewState["usrId"].ToString() + "'' && [UserTo]=''" + Session["EId"] + "''";
                    query = "SELECT * FROM tbl_Message WHERE ([SiteId]='" + Session["SId"] + "' AND (([UserFrom]='" + Session["EId"].ToString() + "' AND [UserTo]='" + ViewState["usrId"].ToString() + "') OR ([UserFrom]='" + ViewState["usrId"].ToString() + "' AND [UserTo]='" + Session["EId"] + "')) ORDER BY [MessageDate] DESC";
                }
            }
            else
            {
                Response.Redirect("~/default.aspx");
            }
            //DataTable dtmsg = Query.ShowResult.FetchDataTable("EXEC SelectAll '" + query + "'");
            DataTable dtmsg = Query.ShowResult.FetchDataTable(query);
            if (dtmsg != null)
            {
                ViewState["msgInfo"] = dtmsg;
            }
        }
        [WebMethod(EnableSession = true)]
        public static string GetEmpList(string name, string currname)
        {

            List<Message> msgList = new List<Message>();
            string query = "";
            string _ses = HttpContext.Current.Session["EId"].ToString();
            string SiteID = HttpContext.Current.Session["SId"].ToString();
            query = "EXEC [usp_updatemessagecnt] '" + name + "','" + SiteID + "'";
            Query.ShowResult.DMLanguage(query);
            query = "SELECT *,'" + _ses + "' AS SS FROM tbl_Message WHERE (([UserFrom]='" + currname + "' AND [UserTo]='" + name + "') OR ([UserFrom]='" + name + "' AND [UserTo]='" + currname + "')) ORDER BY [MessageDate] DESC";
            DataTable dtmsg = Query.ShowResult.FetchDataTable(query);
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dtmsg.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dtmsg.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }
        [WebMethod(EnableSession = true)]
        public static string SetEmpList(string name, string currMsg, string currStatus)
        {
            List<Message> msgList = new List<Message>();
            string query = "";
            string _ses = HttpContext.Current.Session["EId"].ToString();
            string _SId = HttpContext.Current.Session["SId"].ToString();

            if (currStatus == "1")
            {
                if (Query.ShowResult.DMLanguage("INSERT INTO [tbl_Message]([UserFrom],[Message],[MessageDate],[UserImg],[Attachment],[UserTo],[Status],[SiteId]) VALUES('" + _ses + "','" + currMsg + "','" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + "','" + "" + "','" + "" + "','" + name + "','" + 0 + "','" + _SId + "')"))
                {
                }
            }
            query = "SELECT *,'" + _ses + "' AS SS FROM tbl_Message WHERE (([UserFrom]='" + _ses + "' AND [UserTo]='" + name + "') OR ([UserFrom]='" + name + "' AND [UserTo]='" + _ses + "')) ORDER BY [MessageDate] DESC";
            DataTable dtmsg = Query.ShowResult.FetchDataTable(query);
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dtmsg.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dtmsg.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            Response.Redirect("Dashboard.aspx?path1=&path=");
        }
    }
}