using System;
using System.Collections.Generic;

namespace IMSCommon
{
    [Serializable]
    public class ItemModel
    {
        public ItemModel()
        {
            UOMList = new List<UOMModel>();
        }
        public List<UOMModel> UOMList { get; set; }
        public decimal Pk_ItemId { get; set; }
        public bool IsEditEnabled { get; set; }
        public int SNo { get; set; }
        public string VendorId { get; set; }
        public string SiteId { get; set; }
        public string Category { get; set; }
        public int CategoryId { get; set; }
        public int ItemCategoryId { get; set; }
        public string ItemCategoryName { get; set; }
        public string SubCategory { get; set; }
        public string SubSubCategory { get; set; }
        public string ItemId { get; set; }
        public string Item { get; set; }
        public string ItemDescript { get; set; }
        public string Brand { get; set; }
        public string UOM { get; set; }
        public string UOMName { get; set; }
        public int UOMId { get; set; }
        public string UOMValue { get; set; }
        public decimal UOMCompoundValue { get; set; }
        public int UOMCompoundId { get; set; }
        public string PackSize { get; set; }
        public decimal PurchasePricePerPack { get; set; }
        public decimal PurchasePricePerUOM { get; set; }
        public decimal Discount { get; set; }
        public decimal SalePrice { get; set; }
        public decimal SalePricePerUOM { get; set; }
        public decimal Volume { get; set; }
        public DateTime CreatedDate { get; set; }
        public string SearchKeyword { get; set; }
        public int StockPointId { get; set; }
        public string StockPointName { get; set; }
        public decimal CommissionRate { get; set; }
        public int SubCategoryId { get; set; }
        public int SubSubCategoryId { get; set; }

        public int PriceMasterId { get; set; }
        public bool IsManagdInInventory { get; set; }


        // Sales Doc Voucher
        public decimal VoucherUnitPrice { get; set; }
        public decimal VoucherQuantity { get; set; }
        public decimal VoucherNetAmount { get; set; }

        public decimal GrandTotal { get; set; }
        public decimal ItemQuantity { get; set; }

        public decimal VoucherVendorPayout { get; set; }
        public decimal VoucherLotteryPayout { get; set; }
        public decimal VoucherSafeDrop { get; set; }

        public decimal ItemQuantityForDayBefore { get; set; }
        public decimal ItemPhysicalQuantityForDayBefore { get; set; }
        public decimal ItemDifferenceQuantityForDayBefore { get; set; }
        public decimal ActivatedLotteryQuantity { get; set; }
        public decimal PurchasedQuantity { get; set; }
        public decimal SoldQuantity { get; set; }
        public decimal TransferredQuantity { get; set; }
        public decimal ActivatedTicketQuantity { get; set; }

        public decimal InwardQuantity { get; set; }
        public decimal OutwardQuantity { get; set; }
        public decimal StockInHand { get; set; }
        public decimal BalanceQuantity { get; set; }
        public decimal Difference1 { get; set; }
        public decimal Difference2 { get; set; }
        public string StrStockInHand { get; set; }
        public string StrTransferredQuantity { get; set; }
        public DateTime OpeningDate { get; set; }
        public DateTime ReferenceDate { get; set; }
        public decimal SoldQuantityfordiff1 { get; set; }
        public decimal SoldQuantityfordiff2 { get; set; }
        public decimal UsedOutsideQuantity { get; set; }
        public string StrSaleDocVoucherDate { get; set; }
        public int DisplayOrder { get; set; }
        public decimal ReturnQuantity { get; set; }
        public decimal PurchaseQty { get; set; }
        public decimal AdjustQty { get; set; }
        public decimal CurrentQty { get; set; }
        public decimal NetPurchasePrice { get; set; }
        public decimal UsedOutSideAmount { get; set; }
        public decimal BalanceStockAmount { get; set; }
        public decimal SoldQtyAmt { get; set; }
        public decimal ExpiredQty { get; set; }
        public decimal ActivationFee { get; set; }
        public decimal GST { get; set; }
        public decimal ExternalStockReceived { get; set; }
        public decimal ExternalStockTransfered { get; set; }

        public string ExternalStockReceivedSite { get; set; }
        public string  ExternalStockTransferedSite { get; set; }
        public int ParentItem { get; set; }
        public Boolean IsDeleted { get; set; }
        public DateTime DeletedDate { get; set; } 
        public decimal ReceivedStock { get; set; }
    }
}
