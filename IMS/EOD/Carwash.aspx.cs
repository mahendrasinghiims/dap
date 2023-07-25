using Data_Access;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class Carwash : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Query.ShowResult.DMLanguage("EXEC usp_insertCarwash " + txtItemSalePos.Text + "," + txtGSTCollected.Text + "," + txtTotalSalePos.Text + "," + txtTotalPos.Text + "," + txtTapWashPayment.Text + "," + txtCanadianCash.Text + "," + txtDiff.Text + "," + txtAutomativeProdOther.Text + "," + txtGSTOnAutomative.Text + "," + txtTapWash.Text + "," + txtOneMinCarWash.Text + "," + txtGSTOnOneMinCarWash.Text + "," + txtTotal.Text + "," + txtSaleDiff.Text + "," + txtDummyCoins.Text + "," + txtCarWashMoneyCoins.Text + "," + txtDummyCoins.Text + "," + txtTotalCoins.Text + "," + txtCashDiff.Text + ",'" + Session["SId"] + "','" + txtDate.Text + "'"))
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Car Wash Create Successfully.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Submit.');", true);
                return;
            }

        }
        private void TotalSalePos()
        {
            if (txtItemSalePos.Text != "" && txtGSTCollected.Text != "")
            {
                txtTotalSalePos.Text = (Convert.ToDecimal(txtItemSalePos.Text) + Convert.ToDecimal(txtGSTCollected.Text)).ToString();
            }
        }
        private void TotalPosDiff()
        {
            if (txtTotalPos.Text != "" && txtTapWashPayment.Text != "" && txtCanadianCash.Text != "" && txtTotalSalePos.Text != "")
            {
                txtDiff.Text = (Convert.ToDecimal(txtTotalSalePos.Text) - (Convert.ToDecimal(txtTotalPos.Text) + Convert.ToDecimal(txtTapWashPayment.Text) + Convert.ToDecimal(txtCanadianCash.Text))).ToString();
            }
        }
        private void TotalCarwash()
        {
            if (txtAutomativeProdOther.Text != "" && txtGSTOnAutomative.Text != "" && txtTapWash.Text != "" && txtOneMinCarWash.Text != "" && txtGSTOnOneMinCarWash.Text != "")
            {
                txtTotal.Text = (Convert.ToDecimal(txtAutomativeProdOther.Text) + Convert.ToDecimal(txtGSTOnAutomative.Text) + Convert.ToDecimal(txtTapWash.Text) + Convert.ToDecimal(txtOneMinCarWash.Text) + Convert.ToDecimal(txtGSTOnOneMinCarWash.Text)).ToString();
            }
            if(txtTotal.Text!=""&& txtDiff.Text!="")
            {
                txtSaleDiff.Text = (Convert.ToDecimal(txtTotal.Text)-Convert.ToDecimal(txtDiff.Text)).ToString();
            }
            
        }
        private void TotalCoins()
        {
            if (txtDummyCoins.Text != "" && txtCarWashMoneyCoins.Text != "")
            {
                txtTotalCoins.Text = (Convert.ToDecimal(txtDummyCoins.Text) + Convert.ToDecimal(txtCarWashMoneyCoins.Text)).ToString();
                CashDiff();
            }
        }
        private void CashDiff()
        {
            if (txtTotalCoins.Text != "" && txtOneMinCarWash.Text != "" && txtGSTOnOneMinCarWash.Text != "")
            {
                txtCashDiff.Text = (Convert.ToDecimal(txtTotalCoins.Text) - (Convert.ToDecimal(txtOneMinCarWash.Text) + Convert.ToDecimal(txtGSTOnOneMinCarWash.Text))).ToString();
            }
        }

        protected void txtItemSalePos_TextChanged(object sender, EventArgs e)
        {
            TotalSalePos();
        }
        protected void txtGSTCollected_TextChanged(object sender, EventArgs e)
        {
            TotalSalePos();
        }
        protected void txtTotalPos_TextChanged(object sender, EventArgs e)
        {
            TotalPosDiff();
        }
        protected void txtTapWashPayment_TextChanged(object sender, EventArgs e)
        {
            TotalPosDiff();
        }
        protected void txtCanadianCash_TextChanged(object sender, EventArgs e)
        {
            TotalPosDiff();
        }
        protected void txtAutomativeProdOther_TextChanged(object sender, EventArgs e)
        {
            TotalCarwash();
        }
        protected void txtGSTOnAutomative_TextChanged(object sender, EventArgs e)
        {
            TotalCarwash();
        }
        protected void txtTapWash_TextChanged(object sender, EventArgs e)
        {
            TotalCarwash();
        }
        protected void txtOneMinCarWash_TextChanged(object sender, EventArgs e)
        {
            TotalCarwash();
        }
        protected void txtGSTOnOneMinCarWash_TextChanged(object sender, EventArgs e)
        {
            TotalCarwash();
        }        
        protected void txtCarWashMoneyCoins_TextChanged(object sender, EventArgs e)
        {
            TotalCoins();
        }
        protected void txtDummyCoins_TextChanged(object sender, EventArgs e)
        {
            TotalCoins();
        }
        
    }
}