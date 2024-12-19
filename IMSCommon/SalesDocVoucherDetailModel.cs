
/*
 ****************************************************
 Author: Satyendra Singh
 Created Date: 13-October-2019
 Updated Date: 19-October-2019
 ****************************************************
 */
namespace IMSCommon
{
    public class SalesDocVoucherDetailModel
    {
        public decimal SalesDocDetailId { get; set; }
        public decimal SalesDocId { get; set; }
        public decimal Pk_ItemId { get; set; }
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Quantity { get; set; }
        public decimal NetAmount { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal VendorPayout { get; set; }
        public decimal LotteryPayout { get; set; }
        public decimal SafeDrop { get; set; }
        public decimal SalePricePerUOM { get; set; }
        public string Item { get; set; }
        public string PackSize { get; set; }
        public decimal VoucherQuantity { get; set; }
        public decimal VoucherNetAmount { get; set; }
        public decimal VoucherUnitPrice { get; set; }
        public decimal VoucherVendorPayout { get; set; }
        public decimal VoucherSafeDrop { get; set; }
        public decimal VoucherLotteryPayout { get; set; }
        public decimal StockInHand { get; set; }
        public decimal BalanceQuantity { get; set; }
        public decimal UsedOutsideQuantity { get; set; }
        public int DisplayOrder { get; set; }
        public decimal AdjustQty { get; set; }
        public decimal ExpiredQty { get; set; }
        public decimal PurchaseQty { get; set; }
    }
}

