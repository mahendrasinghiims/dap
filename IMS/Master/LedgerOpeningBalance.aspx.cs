#region [ Namespaces ]

using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;

#endregion

namespace IMS.Master
{
    public partial class LedgerOpeningBalance : System.Web.UI.Page
    {
        public List<LedgerModel> LedgerList
        {
            get
            { if (ViewState["AllLedgers"] != null) return ViewState["AllLedgers"] as List<LedgerModel>; else return new List<LedgerModel>(); }
            set { ViewState["AllLedgers"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["EId"] != null)
                {
                    txtAsOnDate.Text = (new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)).ToString("dd-MMM-yyyy");
                    LedgerList = new LedgerProvider().GetAllLedgers();

                    OnLoadEvents();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }

        #region [On Load Events]
        /// <summary>
        /// On Load Events
        /// </summary>
        private void OnLoadEvents()
        {
            BindAccountGroups();
            BindLedgerGrid();
        }
        #endregion

        #region [Bind Account Groups Dropdown]
        /// <summary>
        /// Bind Account Groups Dropdown
        /// </summary>
        private void BindAccountGroups()
        {
            List<AccountGroupModel> result = new AccountGroupProvider().GetAllAccountGroup("");

            result.Insert(0, new AccountGroupModel
            { AccountGroupId = 0, AccountGroupName = "<-Select->" });
            CommonFunctions.BindDropDownGeneric(result, "AccountGroupId", "AccountGroupName", ddlAccountGroup);
        }
        #endregion

        #region [Bind Ledger Grid]
        /// <summary>
        /// Bind Ledger Grid
        /// </summary>
        /// <param name="accountGroupId"></param>
        private void BindLedgerGrid(int accountGroupId = 0)
        {
            List<LedgerModel> LedgerLists = LedgerList
                                 .Where(cc => cc.AccountGroupId == accountGroupId || accountGroupId == 0).ToList();
            CommonFunctions.BindGridViewGeneric(LedgerLists, gvItems);
        }

        #endregion

        protected void ddlAccountGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            int.TryParse(ddlAccountGroup.SelectedValue, out int accountGroudId);
            BindLedgerGrid(accountGroudId);
        }


    }
}