using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
   public class ReportsModel
    {
    }
    public class CarWashModel
    {
        public string CarWashDate { get; set; }
        public string TotalCarWashSale { get; set; }
        public string GSTCollected { get; set; }
    }


    public class CStoreReportModel
    {
        public string CStoreDate { get; set; }
        public string TotalCStoreSale { get; set; }
        public string GSTCollected { get; set; }
        public string PSTCollected { get; set; }
    }
}
