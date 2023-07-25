using Data_Access;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class PhoneSalesComp : System.Web.UI.Page
    {
        private SqlDatabase db;
        string sql = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["EId"] != null)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (!IsPostBack)
                {
                    if (Request.QueryString["sy"] != null)
                    {
                        string[] _rngDate = Request.QueryString["sy"].ToString().Split('/');
                        txtDate.Text = _rngDate[0].ToString();
                        txtToDate.Text= _rngDate[1].ToString();
                        BindGridview();
                    }
                    //BindGridview();
                }
            }
            else
            { Response.Redirect("../default.aspx"); }
        }
        private void BindGridview()
        {
            sql = "";
            sql = "EXEC [dbo].[spGetPhoneSalesList] '" + txtDate.Text + "','" + txtToDate.Text + "'";
            DataSet ds = Query.ShowResult.FetchDataSet(sql);
            if (ds != null)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvPhoneSales.DataSource = ds.Tables[0];
                    gvPhoneSales.DataBind();
                }
                if (ds.Tables[1].Rows.Count > 0)
                {
                    gvIncommSales.DataSource = ds.Tables[1];
                    gvIncommSales.DataBind();
                }
                if (ds.Tables[2].Rows.Count > 0)
                {
                    gvNotIncomm.DataSource = ds.Tables[2];
                    gvNotIncomm.DataBind();
                    foreach (GridViewRow rw in gvNotIncomm.Rows)
                    {
                        HtmlAnchor aItem0 = (HtmlAnchor)rw.FindControl("aItem0");
                        Label lblVoucherNo = (Label)rw.FindControl("lblVoucherNo");
                        Label lblStrSessionDate = (Label)rw.FindControl("lblStrSessionDate");
                        aItem0.HRef = "~/EOD/PhoneCardSale.aspx?v=" + lblVoucherNo.Text + "&vt=" + lblStrSessionDate.Text + "&sy=" + txtDate.Text + "/" + txtToDate.Text;
                    }
                }
                if (ds.Tables[3].Rows.Count > 0)
                {
                    gvNotInPhoneCard.DataSource = ds.Tables[3];
                    gvNotInPhoneCard.DataBind();
                }
                if (ds.Tables[4].Rows.Count > 0)
                {
                    gvMatch.DataSource = ds.Tables[4];
                    gvMatch.DataBind();
                    foreach(GridViewRow rw in gvMatch.Rows)
                    {
                        HtmlAnchor aItem = (HtmlAnchor)rw.FindControl("aItem");
                        Label lblTotQty = (Label)rw.FindControl("lblTotQty");
                        Label lblIncommTotQty = (Label)rw.FindControl("lblIncommTotQty");
                        Label lblPrice = (Label)rw.FindControl("lblPrice");
                        Label lblIncommPrice = (Label)rw.FindControl("lblIncommPrice");
                        Label lblActFee = (Label)rw.FindControl("lblActFee");
                        Label lblIncommActFee = (Label)rw.FindControl("lblIncommActFee");
                        Label lblTotGST = (Label)rw.FindControl("lblTotGST");
                        Label lblIncommTotGST = (Label)rw.FindControl("lblIncommTotGST");
                        Label lblVoucherNo = (Label)rw.FindControl("lblVoucherNo");
                        Label lblStrSessionDate = (Label)rw.FindControl("lblStrSessionDate");
                        aItem.HRef = "~/EOD/PhoneCardSale.aspx?v=" + lblVoucherNo.Text+"&vt="+ lblStrSessionDate.Text+"&sy="+txtDate.Text+"/"+txtToDate.Text;
                        if (Convert.ToDouble(lblTotQty.Text) != Convert.ToDouble(lblIncommTotQty.Text))
                        {
                            lblTotQty.Style["background-color"] = "#F71376";
                            lblIncommTotQty.Style["background-color"] = "#F71376";
                        }
                        if (Convert.ToDouble(lblPrice.Text)!= Convert.ToDouble(lblIncommPrice.Text))
                        {
                            lblPrice.Style["background-color"] = "#E31B1D";
                            lblIncommPrice.Style["background-color"] = "#E31B1D";
                        }
                        if (Convert.ToDouble(lblActFee.Text) != Convert.ToDouble(lblIncommActFee.Text))
                        {
                            lblActFee.Style["background-color"] = "#F1E27B";
                            lblIncommActFee.Style["background-color"] = "#F1E27B";
                        }
                        if (Convert.ToDouble(lblTotGST.Text) != Convert.ToDouble(lblIncommTotGST.Text))
                        {
                            lblTotGST.Style["background-color"] = "#F69E20";
                            lblIncommTotGST.Style["background-color"] = "#F69E20";
                        }
                    }
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow item in gvPhoneSales.Rows)
            {
                TextBox txtPhoneNo = (TextBox)item.FindControl("txtPhoneNo");
                Label lblPhoneCard = (Label)item.FindControl("lblPhoneCard");
                foreach (GridViewRow gvr in gvIncommSales.Rows)
                {
                    TextBox txtIncommNo = (TextBox)gvr.FindControl("txtIncommNo");
                    Label lblIncommInvoiceID = (Label)gvr.FindControl("lblIncommInvoiceID");
                    if (txtPhoneNo.Text == txtIncommNo.Text)
                    {
                        sql = "";
                        sql = "EXEC [dbo].[usp_insertPhoneSalesReconcile] '" + lblPhoneCard.Text + "','" + lblIncommInvoiceID.Text + "','" + Session["EId"].ToString() + "'";
                        Query.ShowResult.DMLanguage(sql);
                    }
                    else { }
                }
            }
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Phone Card Sales Reconcile Saved !');", true);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGridview();
        }
    }
}