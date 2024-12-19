using Data_Access;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class FuelSurvey : System.Web.UI.Page
    {
        SqlDatabase db;
        string _InitBy, _VendorId, _SiteId = string.Empty;
        DateTime _InitDate = DateTime.Now;
        public static int lstCount { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            lstCount = 0;
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Session["EODDt"].ToString() != "")
                    {
                        txtDate.Text = Session["EODDt"].ToString();
                    }
                    else
                    {
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    }
                    if (!string.IsNullOrWhiteSpace(txtDate.Text))
                    {
                        gvbind();
                        _InitDate = Convert.ToDateTime(txtDate.Text);
                    }
                    if (Session["EId"].ToString() != "")
                        _InitBy = Session["EId"].ToString();
                    if (Session["VId"].ToString() != "")
                        _VendorId = Session["VId"].ToString();
                    if (Session["SId"].ToString() != "")
                        _SiteId = Session["SId"].ToString();
                    //PoulateAmount();
                    lbMessage.Text = "";
                    DisableEnable();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        protected void btnAttachSurvey_Click(object sender, EventArgs e)
        {
            if (lstCount < 2)
            {
                FileUpload fu = (FileUpload)gvFuelSurvey.FooterRow.FindControl("fuFuel");
                TextBox txtDesc = (TextBox)gvFuelSurvey.FooterRow.FindControl("txtSDesc");
                TextBox txtOurPrice = (TextBox)gvFuelSurvey.FooterRow.FindControl("txtOurFuelPrice");
                TextBox txtCompetitorPrice = (TextBox)gvFuelSurvey.FooterRow.FindControl("txtCompetitorPrice");
                DropDownList ddlSurvey = (DropDownList)gvFuelSurvey.FooterRow.FindControl("ddlSurvey");
                DropDownList ddlfueltype = (DropDownList)gvFuelSurvey.FooterRow.FindControl("ddlFuelType");
                CheckBox chksame = (CheckBox)gvFuelSurvey.FooterRow.FindControl("chksame");
                CheckBox chkreplace = (CheckBox)gvFuelSurvey.FooterRow.FindControl("chkreplace");
                if(chkreplace.Checked)
                {
                    Session["File"] = txtDate.Text + "_Fuel_Survey"; 
                    Session["image"] = fu.PostedFile.FileName.ToString();
                    Session["imgType"] = fu.PostedFile.ContentType; 
                }
                //else if(chksame.Checked)
                //{
                //    Session["File"] = null;
                //    Session["image"] = null;
                //    Session["imgType"] = null;
                //}
                if (chksame.Checked && (Session["File"] != null && Session["image"] != null && Session["imgType"] != null))
                {
                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],[OurFuelPrice],[CompetitorPrice])" +
                                                          "VALUES('" + ddlfueltype.SelectedValue + "','" + Session["File"].ToString() + "','" + Session["image"].ToString() + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + ddlSurvey.SelectedValue + "','" + txtOurPrice.Text + "','" + txtCompetitorPrice.Text + "')");
                    DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType] IN('Fuel Survey','Diesel','Gas')");
                    if (srch != null)
                    {
                        gvFuelSurvey.DataSource = srch;
                        gvFuelSurvey.DataBind();
                        lstCount++;
                        if (srch.Rows.Count > 0)
                        {
                            ViewState["_gvFuelSurvey"] = "1";
                        }
                        srch.Dispose(); srch.Clear(); srch = null;
                    }
                    //return;
                }
                if (!string.IsNullOrEmpty(txtOurPrice.Text) && !string.IsNullOrEmpty(txtCompetitorPrice.Text))
                {

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter fuel prices');", true);
                    return;
                }

                if (ddlSurvey.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select shift!');", true);
                    return;
                }
                else
                {

                }
                if (ddlfueltype.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select Fuel type!');", true);
                    return;
                }
                if (fu != null)
                {
                    string filePath = null;
                    string file = "";
                    string fileName = null;
                    if (fu.PostedFile != null)
                    {
                        if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                        {
                            string imgType = fu.PostedFile.ContentType;
                            string imgName = fu.PostedFile.FileName.ToString();
                            if ((imgName != "" && fu.PostedFile.FileName != null) || Session["image"] != null)
                            {
                                if (chksame.Checked)
                                {
                                    Session["File"] = file;
                                    Session["image"] = imgName;
                                    Session["imgType"] = imgType;
                                }
                                else
                                {
                                    Session["File"] = null;
                                    Session["image"] = null;
                                    Session["imgType"] = null;
                                }
                                if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                                {
                                    fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                    DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType] IN('Fuel Survey','Diesel','Gas')");
                                    if (srchdt != null)
                                    {
                                        if (srchdt.Rows.Count == 0)
                                        {
                                            file = txtDate.Text + "_Fuel_Survey";
                                        }
                                        else
                                        {
                                            file = txtDate.Text + "_Fuel_Survey" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                        }
                                        srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                    }
                                    //file = "FSL"+DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                    filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                    if (File.Exists(filePath))
                                        File.Delete(filePath);
                                    fu.PostedFile.SaveAs(filePath);
                                    if (Session["File"] != null && Session["image"] != null)
                                    {
                                        file = Session["File"].ToString();
                                        imgName = Session["image"].ToString();
                                        imgType = Session["imgType"].ToString();
                                    }
                                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],[OurFuelPrice],[CompetitorPrice])" +
                                                              "VALUES('" + ddlfueltype.SelectedValue + "','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + ddlSurvey.SelectedValue + "','" + txtOurPrice.Text + "','" + txtCompetitorPrice.Text + "')");


                                    DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType] IN('Fuel Survey','Diesel','Gas')");
                                    if (srch != null)
                                    {
                                        gvFuelSurvey.DataSource = srch;
                                        gvFuelSurvey.DataBind();
                                        lstCount++;
                                        if (srch.Rows.Count > 0)
                                        {
                                            ViewState["_gvFuelSurvey"] = "1";
                                        }
                                        srch.Dispose(); srch.Clear(); srch = null;
                                    }


                                }
                            }
                        }
                    }
                }
                else
                {
                    Response.Write("Please upload related document.");
                }
            }
            else
            {
                lbMessage.Text = "You can add prices only for two shifts.";
                lbMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        private DataTable MakeNamesTable()
        {
            DataTable namesTable = new DataTable("Names");

            DataColumn SaleLink = new DataColumn();
            SaleLink.DataType = System.Type.GetType("System.String");
            SaleLink.ColumnName = "SaleLink";
            namesTable.Columns.Add(SaleLink);

            DataColumn OurFuelPrice = new DataColumn();
            OurFuelPrice.DataType = System.Type.GetType("System.String");
            OurFuelPrice.ColumnName = "OurFuelPrice";
            namesTable.Columns.Add(OurFuelPrice);

            DataColumn CompetitorPrice = new DataColumn();
            CompetitorPrice.DataType = System.Type.GetType("System.String");
            CompetitorPrice.ColumnName = "CompetitorPrice";
            namesTable.Columns.Add(CompetitorPrice);

            DataColumn PhysicalName = new DataColumn();
            PhysicalName.DataType = System.Type.GetType("System.String");
            PhysicalName.ColumnName = "PhysicalName";
            namesTable.Columns.Add(PhysicalName);

            DataColumn Description = new DataColumn();
            Description.DataType = System.Type.GetType("System.String");
            Description.ColumnName = "Description";
            namesTable.Columns.Add(Description);
            //namesTable.Columns["BudgetHeadid"].Unique = true;


            DataColumn SaleType = new DataColumn();
            SaleType.DataType = System.Type.GetType("System.String");
            SaleType.ColumnName = "SaleType";
            namesTable.Columns.Add(SaleType);

            DataColumn SurveyShift = new DataColumn();
            SurveyShift.DataType = System.Type.GetType("System.String");
            SurveyShift.ColumnName = "SurveyShift";
            namesTable.Columns.Add(SurveyShift);

            DataColumn Fueltype = new DataColumn();
            Fueltype.DataType = System.Type.GetType("System.String");
            Fueltype.ColumnName = "Fueltype";
            namesTable.Columns.Add(Fueltype);

            DataColumn EODFileID = new DataColumn();
            Fueltype.DataType = System.Type.GetType("System.String");
            Fueltype.ColumnName = "EODFileID";
            namesTable.Columns.Add(EODFileID);


            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTable.Columns.Add(srno);

            return namesTable;
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtDate.Text))
            {
                gvbind();
            }

        }
        void gvbind()
        {
            DataTable srch = null;
            DataTable table;
            table = MakeNamesTable();
            DataRow row;
            row = table.NewRow();
            row["SaleLink"] = "";
            row["PhysicalName"] = "";
            row["Description"] = "";
            row["SaleType"] = "";

            table.Rows.Add(row);

            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() +
                "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType] IN('Fuel Survey','Diesel','Gas')");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    ViewState["_gvFuelSurvey"] = "1";
                    gvFuelSurvey.DataSource = srch;
                    gvFuelSurvey.DataBind();
                    lstCount = srch.Rows.Count;
                }
                else
                {
                    ViewState["_gvFuelSurvey"] = "0";
                    gvFuelSurvey.DataSource = table;
                    gvFuelSurvey.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }
        protected void gvFuelSurvey_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "FSSurveyDelete")
                {
                    Label lblFuelSFName = (Label)gvFuelSurvey.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEODfileId");
                    string sql = "";
                    sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType] IN('Fuel Survey','Diesel','Gas') AND EODFileId='" + lblFuelSFName.Text + "'";
                    db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                    if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                        gvbind();
                        lbMessage.Text = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                        return;
                    }
                }
            }
            catch
            {
            }
        }

        void PoulateAmount()
        {

            if (_SiteId != null)
            {
                CommonModel model = new CommonProvider().GetFuelSurveyAmount(_InitBy, _VendorId, _SiteId, _InitDate);
                if (model != null)
                {
                    //txtCompetitorPrice.Text = model.CompetitorPrice.ToString("#.##");
                    //txtOurFuelPrice.Text = model.OurFuelPrice.ToString("#.##");
                }
            }
        }
    }
}