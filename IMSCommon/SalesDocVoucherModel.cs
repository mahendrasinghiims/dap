using System;
using System.Collections.Generic;

/*
 ****************************************************
 Author: Satyendra Singh
 Created Date: 13-October-2019
 Updated Date: 19-October-2019
 ****************************************************
 */
namespace IMSCommon
{
    public class SalesDocVoucherModel
    {
        /// <summary>
        /// Class Constructor
        /// </summary>
        public SalesDocVoucherModel()
        {
            SalesDocVoucherDetailModelList = new List<SalesDocVoucherDetailModel>();
            SalesDocVoucherTenderDetailModelList = new List<SalesDocVoucherDetailModel>();
            SalesDocVoucherItemList = new List<ItemModel>();
        }

        // Public Properties
        public List<SalesDocVoucherDetailModel> SalesDocVoucherDetailModelList { get; set; }
        public List<SalesDocVoucherDetailModel> SalesDocVoucherTenderDetailModelList { get; set; }
        public List<ItemModel> SalesDocVoucherItemList { get; set; }
        public decimal SalesDocId { get; set; }
        public string SaleDocNo { get; set; }
        public DateTime SaleDocDate { get; set; }
        public string StrSaleDocDate { get; set; }
        public int CategoryTypeId { get; set; }
        public string CompId { get; set; }
        public string SiteId { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsReturned { get; set; }
        public int ItemCategoryId { get; set; }
        public string ItemCategoryName { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsTransactionPosted { get; set; }



        public string InitiateBy { get; set; }
        public DateTime InitiateDate { get; set; }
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
        public string StrStatus { get; set; }
        public decimal Discount { get; set; }
        public decimal GiftCardActivation { get; set; }
        public decimal Tax { get; set; }
        public decimal ContainerDeposite { get; set; }
        public decimal OverShort { get; set; }
        public decimal TotalVendorPayout { get; set; }
        public decimal TotalLotteryPayout { get; set; }
        public decimal TotalSafeDrop { get; set; }

        public decimal TotalSoldQuantity { get; set; }
        public decimal VendorPayout { get; set; }
        public decimal LotteryPayout { get; set; }
        public decimal SafeDrop { get; set; }


        /* ------------Online Lotto Record Properties--------------*/
        public decimal OnlineLottoSaleId { get; set; }
        public decimal OnlineLottoSold { get; set; }
        public decimal OnlineLottoPayout { get; set; }
        public decimal BackOfficeSold { get; set; }
        public decimal BackOfficePayout { get; set; }
        public decimal CancelledSold { get; set; }
        public decimal CancelledPayout { get; set; }
        public decimal TotalSold { get; set; }
        public decimal TotalPayout { get; set; }
        public decimal ShiftDiffSold { get; set; }
        public decimal ShiftDiffPayout { get; set; }
        public string StrSaleDocVoucherDate { get; set; }
        public int DisplayOrder { get; set; }

        public decimal TotalLottoSold { get; set; }
        public decimal ScratchWinQty { get; set; }
        public bool IsApproved { get; set; }
        public decimal PurchaseQty { get; set; }
    }
}
