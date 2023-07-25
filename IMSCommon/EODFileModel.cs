using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
   public class EODFileModel
    {
        public decimal EODFileId { get; set; }
        public decimal EODCashpayoutId { get; set; }
        public string SaleLink { get; set; }
        public string PhysicalName { get; set; }
        public string SaleType { get; set; }
        public string Description { get; set; }
        public string InitBy { get; set; }
        public string VendorId { get; set; }
        public string SiteId { get; set; }
        public DateTime InitDate { get; set; }
        public bool Status { get; set; }
        public decimal FuelSale { get; set; }
        public decimal CStore { get; set; }
        public bool CondAccept { get; set; }
        public bool Struck { get; set; }
        public string SurveyShift { get; set; }
        public decimal OurPrice { get; set; }
        public decimal CompatitorPrice { get; set; }
    }
}
