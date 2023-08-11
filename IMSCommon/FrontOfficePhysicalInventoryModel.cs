using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
   public class FrontOfficePhysicalInventoryModel
    {
        /// <summary>
        /// Class Constructor
        /// </summary>
        public FrontOfficePhysicalInventoryModel()
        {
            FrontOfficePhysicalInventoryVoucherDetailModelList = new List<FrontOfficePhysicalInventoryDetailModel>();
            FrontOfficePhysicalInventoryVoucherItemList = new List<ItemModel>();
        }
        // Public Properties
        public List<FrontOfficePhysicalInventoryDetailModel> FrontOfficePhysicalInventoryVoucherDetailModelList { get; set; }
        public List<ItemModel> FrontOfficePhysicalInventoryVoucherItemList { get; set; }
        public decimal FrontOfficePhysicalInventoryId { get; set; }
        public string FrontOfficePhysicalInventoryDocNo { get; set; }
        public DateTime PhysicalInventoryDocDate { get; set; }
        public decimal TotalQuantity { get; set; }
        public int ItemCategoryId { get; set; }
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
        public DateTime PrintDate { get; set; }
        public string PrintComment { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }


        //--------------------------------------
        public decimal InwardQuantity { get; set; }
        public decimal OutwardQuantity { get; set; }
        public string StrInwardQuantity { get; set; }
        public string StrOutwardQuantity { get; set; }
        public decimal OpeningQuantity { get; set; }
        public decimal ActualQuantity { get; set; }
        public decimal PurchasedQuantity { get; set; }
        public decimal OpeningDifference { get; set; }
        public decimal SubTotalQuantity { get; set; }
        public decimal SalesQuntity { get; set; }
        public decimal NetAmount { get; set; }
        public string ItemName { get; set; }
        public int StockPointId { get; set; }
        public decimal FrontDifference { get; set; }
        public decimal ReturnQuantity { get; set; }
        public bool IsApproved { get; set; }
    }
}
