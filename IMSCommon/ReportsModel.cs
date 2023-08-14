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


    public class FuelCommissionReportModel
    {
        public string MonthName { get; set; }
        public decimal SumOfTotalFuelVolume{ get; set; }
        public decimal SumOfTotalFuelSale { get; set; }
        public decimal SumOfTotalFuelCommission { get; set; }
        public decimal SumOfGSTReceivedOnFC { get; set; }
    }
}
