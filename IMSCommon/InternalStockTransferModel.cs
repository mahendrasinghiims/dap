using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class InternalStockTransferModel
    {
        /// <summary>
        /// Class Constructor
        /// </summary>
        public InternalStockTransferModel()
        {
            InternalStockTransferDetailModelList = new List<InternalStockTransferDetailModel>();
        }
        // Public Properties
        public List<InternalStockTransferDetailModel> InternalStockTransferDetailModelList { get; set; }
        public decimal InternalStockTransferID { get; set; }
        public string StockTransferVoucherNumber { get; set; }
        public DateTime StockTransferVoucherDate { get; set; }
        public string StrStockTransferVoucherDate { get; set; }
        public int FromStockPointId { get; set; }
        public int ToStockPointId { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int StockPointId { get; set; }
        public string StockPointName { get; set; }
        public string SiteIdFrom { get; set; }
        public string SiteIdTo { get; set; }
        public string SessionEntryDate { get; set; }
        public string EmployeeId { get; set; }
        public string ItemName { get; set; }
        public decimal ItemQuantity { get; set; }
        public int ItemCategoryId { get; set; }
        public string PackSize { get; set; }
        public int UOMId { get; set; }
        public int CompoundId { get; set; }
        public string UOMName { get; set; }
        public decimal CompundValue { get; set; }
        public decimal Total { get; set; }
        public string App5 { get; set; }
        public string App1 { get; set; }
        public string App1Comments { get; set; }
        public string App2 { get; set; }
        public string App2Comments { get; set; }
        public string App3 { get; set; }
        public string App3Comments { get; set; }
        public string App4 { get; set; }
        public string App4Comments { get; set; }
        public string InitiateBy { get; set; }
    }
}
