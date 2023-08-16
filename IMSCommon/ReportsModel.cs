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
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal SumOfTotalFuelVolume { get; set; }
        public decimal SumOfTotalFuelSale { get; set; }
        public decimal SumOfTotalFuelCommission { get; set; }
        public decimal SumOfGSTReceivedOnFC { get; set; }

        public DateTime TransactionDate { get; set; }
        public string StrTransactionDate { get; set; }
        public decimal TotalFuelSale { get; set; }
        public decimal TotalFuelCommission { get; set; }
        public decimal GstReceivedOnFuelCommission { get; set; }
        public decimal TotalFuelVolume { get; set; }

    }

    public enum StoredProcedureType
    {
        Mothly = 1,
        Daily = 2
    }


}
