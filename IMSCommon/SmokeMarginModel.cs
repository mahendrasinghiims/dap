using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
   public class SmokeMarginModel
    {
        List<SmokeMarginModel> lstSmokeMarginModels = new List<SmokeMarginModel>();
        public int Id { get; set; }
        public int ItemCategoryId { get; set; }
        public string ItemCategoryName { get; set; }
        public string Item { get; set; }
        public decimal Pk_ItemId { get; set; }
        public int PackSize { get; set; }
        public decimal BuyingPrice { get; set; }
        public decimal MarkUp { get; set; }
        public decimal SPOnePk { get; set; }
        public decimal MarginOnePk { get; set; }
        public decimal MarginOnePkDeal { get; set; }
        public decimal SPOnePkDeal { get; set; }
        public decimal SPTwoPk { get; set; }
        public decimal MarginTwoPk { get; set; }
        public decimal MarginTwoPkDeal { get; set; }
        public decimal SPTwoPkDeal { get; set; }
        public decimal RegularCarton { get; set; }
        public decimal MarginRegularCarton { get; set; }
        public decimal DiscountedCarton { get; set; }
        public decimal MarginDiscountedCarton { get; set; }
        public string CreatedBy { get; set; }
        public string SiteCode { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime TransactionDate { get; set; }
        public List<SmokeMarginModel> LstSmokeMarginModels
        { get => lstSmokeMarginModels; set => lstSmokeMarginModels = value; }
    }
}
