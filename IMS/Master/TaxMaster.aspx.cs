using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Master
{
    public partial class TaxMaster : System.Web.UI.Page
    {
        #region [TaxId Primary Key]
        /// <summary>
        /// TaxId Primary Key
        /// </summary>
        public int Pk_TaxId
        {
            get { int id = 0; int.TryParse(hdfPk_TaxId.Value, out id); return id; }
            set { hdfPk_TaxId.Value = value.ToString(); }
        }
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    btnDel.Visible = false;
                    BindTaxGrid();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        void BindTaxGrid()
        {
            List<TaxModel> result = new TaxProvider().GetAllTaxes();
            grdTax.DataSource = result;
            grdTax.DataBind();
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int  msgCode = 0;
                decimal taxValue = 0M;
                decimal.TryParse(txtValue.Text, out taxValue);
                if (!string.IsNullOrWhiteSpace(txtTaxName.Text) && !string.IsNullOrWhiteSpace(txtValue.Text))
                {
                    TaxModel model = new TaxModel();
                    model.TaxId = Pk_TaxId;
                    model.Name = txtTaxName.Text.Trim();
                    model.Value = taxValue;
                    msgCode = new TaxProvider().SaveUpdateTaxes(model);
                    BindTaxGrid();
                    ClearScreen();
                }
                else msgCode = (int)ScreenMessageEnum.FieldsCannotBeLeftBlank;
                btnSave.Style["display"] = "inline-block";
                btnDel.Visible = false;
                btnUpdate.Visible = false;
                lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        void ClearScreen()
        {
            txtTaxName.Text = txtValue.Text = string.Empty;
        }
        protected void grdTax_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // Tax ID Name
            Label lblTaxId = (Label)grdTax.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblTaxId");
            int pk_TaxId = 0;
            int.TryParse(lblTaxId.Text, out pk_TaxId);
            Pk_TaxId = pk_TaxId;
            if(Pk_TaxId>0)
            {
                TaxModel model = new TaxProvider().GetTaxById(Pk_TaxId);
                txtValue.Text = model.Value.ToString("#.##");
                txtTaxName.Text = model.Name;
                btnUpdate.Style["display"] = "inline-block";
                btnDel.Style["display"] = "inline-block";
                btnDel.Visible = true;
                btnSave.Style["display"] = "none";
            }
            else
            {
                btnDel.Style["display"] = "none";
                btnUpdate.Style["display"] = "none";
                btnSave.Style["display"] = "inline-block";
            }
            
        }
    }
}