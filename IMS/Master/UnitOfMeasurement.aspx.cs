using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Master
{
    public partial class UnitOfMeasurement : System.Web.UI.Page
    {
        UOMModel model = new UOMModel();
        #region [UOM Primary Key]
        /// <summary>
        /// UOM Primary Key
        /// </summary>
        public int Pk_UOMId
        {
            get { int id = 0; int.TryParse(hdfPk_UOMId.Value, out id); return id; }
            set { hdfPk_UOMId.Value = value.ToString(); }
        }
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {

                    BindUOMDataGrid();
                    BindUOM();
                    btnDel.Visible = false;
                    lblName.Visible = txtValue.Visible = cmbUOM.Visible = false;
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        public void BindUOMDataGrid(string searchKeywork = "")
        {
            int recordCount;
            var res = new UOMProvider().GetUOMList().OrderBy(cc => cc.UOMCompoundValue).ToList();
            var lstUom = new UOMProvider().GetUOM(model, out recordCount);
            grdUOM.DataSource = res;
            grdUOM.DataBind();
            lblRecordCount.Text = res.Count.ToString();
        }
        private void BindUOM()
        {
            UOMModel model = new UOMModel();
            int recordCount;
            List<UOMModel> lstGetUOM = new UOMProvider().GetUOM(model, out recordCount).Where(cc => cc.IsActive).ToList();
            lstGetUOM.Insert(0, new UOMModel
            {
                UOMId = 0,
                UOMName = "<-Select->"
            });
            CommonFunctions.BindDropDownGeneric(lstGetUOM, "UOMId", "UOMName", cmbUOM);
        }
        private void PopulateRecord()
        {
            model = new UOMProvider().GetUOMById(Pk_UOMId);
            BindUOM();
            txtUOMDescription.Text = model.Description;
            txtUOMName.Text = model.UOMName;
            if (model.UOMCompoundValue > 0)
            {
                txtValue.Text = model.UOMCompoundValue.ToString();
                isCompound.Checked = true;
            }
            else
            {
                txtValue.Text = string.Empty;
                isCompound.Checked = false;
            }
            isCompound_CheckedChanged(null, null);
            cmbUOM.SelectedValue = Convert.ToString(model.UOMCompoundId);
            isActiveBox.Checked = model.IsActive;
            SetActiveStatus(model.IsActive);
            txtUOMName_TextChanged(null, null);
            btnDel.Visible = true;
        }
        private void SetActiveStatus(bool isActive)
        {
            if (isActive)
                lblIsActiveStatus.Text = "Active";
            else lblIsActiveStatus.Text = "Inactive";
        }
        protected void chkIsActive_CheckedChanged(object sender, EventArgs e)
        { SetActiveStatus(isActiveBox.Checked ? true : false); }
        protected void isCompound_CheckedChanged(object sender, EventArgs e)
        {
            if (isCompound.Checked ? true : false)
                lblName.Visible = txtValue.Visible = cmbUOM.Visible = true;
            else
                lblName.Visible = txtValue.Visible = cmbUOM.Visible = false;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                UOMModel uomModel = new UOMModel();
                if (!string.IsNullOrEmpty(txtUOMName.Text))
                {
                    decimal compoundValue = 0M; int unitId = 0;
                    decimal.TryParse(txtValue.Text, out compoundValue);
                    uomModel.UOMId = Pk_UOMId;
                    uomModel.UOMName = txtUOMName.Text;
                    if (compoundValue > 0M)
                        uomModel.UOMCompoundValue = compoundValue;
                    else
                        uomModel.UOMCompoundValue = 1;
                    int.TryParse(cmbUOM.SelectedValue.ToString(), out unitId);
                    uomModel.UOMCompoundId = unitId;
                    uomModel.CreatedBy = 1;
                    if (txtUOMDescription.Text != "")
                        uomModel.Description = txtUOMDescription.Text;
                    uomModel.IsActive = isActiveBox.Checked ? true : false;
                    uomModel.CreatedDate = DateTime.Now;
                    var msgCode = new UOMProvider().SaveUpdateUOM(uomModel);
                    if (msgCode != (int)ScreenMessageEnum.RecordAlreadyExists)
                    {
                        Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                        BindUOMDataGrid();
                        Reset();
                    }
                    else
                    {
                        txtUOMName.Text = string.Empty;
                        txtUOMDescription.Text = string.Empty;

                    }
                }
                else
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter mandatory fields...!');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", ex.Message, true);
            }
        }
        protected void txtUOMName_TextChanged(object sender, EventArgs e)
        {
            // string strTextboxValue = ((TextBox)sender).Text;
            string strTextboxValue = txtUOMName.Text;
            if (!string.IsNullOrEmpty(strTextboxValue))
            {
                lblCompound.Visible = isCompound.Visible = true;
                lblName.Text = "1 " + strTextboxValue + " =";
            }
            else
            {
                lblCompound.Visible = isCompound.Visible = false;
                lblName.Text = string.Empty;
            }
        }
        protected void grdUOM_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                // UOM Id
                Label lblUOMId = (Label)grdUOM.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblUOMId");
                Label lblUOMName = (Label)grdUOM.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblUOMName");

                int pk_UOMId = 0;
                int.TryParse(lblUOMId.Text, out pk_UOMId);
                Pk_UOMId = pk_UOMId;
                txtUOMName.Text = lblUOMName.Text;
                PopulateRecord();

            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }

        private void Reset()
        {
            Pk_UOMId = 0;
            txtValue.Text = txtUOMName.Text = txtUOMDescription.Text = string.Empty;
            isCompound.Checked = false;
            isCompound_CheckedChanged(null, null);
            cmbUOM.SelectedIndex = model.UOMCompoundId;
            isActiveBox.Checked = true;
            SetActiveStatus(true);
            BindUOM();
        }

        #region [Delete Button Click Event]
        /// <summary>
        /// Delete Button Click Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                int msgCode = new UOMProvider().deleteUOM(Pk_UOMId, 1);
                if (msgCode == (int)ScreenMessageEnum.RecordDeletedSuccessfully)
                { lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode); Reset(); }
                else lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        #endregion

        //protected void txtSearch_TextChanged(object sender, EventArgs e)
        //{
        //    string searchKeyword = string.Empty;
        //    if (sender != null)
        //        searchKeyword = ((TextBox)sender).Text;
        //    model.SearchKeyword = txtSearch.Text;
        //    BindUOMDataGrid(model.SearchKeyword);
        //}
    }
}