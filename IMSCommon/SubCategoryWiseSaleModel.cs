using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
   public class SubCategoryWiseSaleModel
    {
        public SubCategoryWiseSaleModel()
        {
            SaleVoucherDetailModelList = new List<SubCategorySaleDocDetailModel>();
            SaleVoucherItemList = new List<ItemModel>();
        }
        public List<SubCategorySaleDocDetailModel> SaleVoucherDetailModelList { get; set; }
        public List<ItemModel> SaleVoucherItemList { get; set; }
        public decimal SaleDocId { get; set; }
        public string SaleDocNo { get; set; }
        public DateTime SaleDocDate { get; set; }
        public decimal TotalQuantity { get; set; }
        public int ItemCategoryId { get; set; }
        public int StockPointId { get; set; }
        public string CompId { get; set; }
        public string SiteId { get; set; }
        public string InitiateBy { get; set; }
        public string InitiateComment { get; set; }
        public string App1 { get; set; }
        public DateTime App1Date { get; set; }
        public string App1Comment { get; set; }
        public string App2 { get; set; }
        public DateTime App2Date { get; set; }
        public string App2Comment { get; set; }
        public string App3 { get; set; }
        public DateTime App3Date { get; set; }
        public string App3Comment { get; set; }
        public string App4 { get; set; }
        public DateTime App4Date { get; set; }
        public string App4Comment { get; set; }
        public string App5 { get; set; }
        public DateTime App5Date { get; set; }
        public string App5Comment { get; set; }
        public string PrintComment { get; set; }
        public int Status { get; set; }
        public DateTime PrintDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string StrSaleDocVoucherDate { get; set; }
        public bool IsApproved { get; set; }
    }
}
