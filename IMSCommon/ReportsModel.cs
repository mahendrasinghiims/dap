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
        public DateTime? TransactionDate { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal SumOfTotalCarWashSale { get; set; }
        public decimal SumOfTotalGSTCollected { get; set; }
    }


    public class CStoreReportModel
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string CStoreDate { get; set; }
        public DateTime SaleDocDate { get; set; }
        public string TotalCStoreSale { get; set; }
        public string GSTCollected { get; set; }
        public string PSTCollected { get; set; }
        public decimal SumOfTotalCStoreSale { get; set; }
        public decimal SumOfGSTCollected { get; set; }
        public decimal SumOfPSTCollected { get; set; }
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



    public class RentReportModel
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal SumTotalDailyRent { get; set; }
        public decimal SumGrandTotalGSTPaid { get; set; }

        public DateTime TransactionDate { get; set; }
        public string StrTransactionDate { get; set; }
        public decimal TotalDailyRent { get; set; }
        public decimal GrandTotalGSTPaid { get; set; }
    }



    public class GSTReportModel
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public DateTime TransactionDate { get; set; }
        public string StrTransactionDate { get; set; }

        // Daily Report Properties
        public decimal TotalSaleExcludeGST { get; set; }
        public decimal TotalCarWashSale { get; set; }
        public decimal TotalFuelCommission { get; set; }
        public decimal TotalGSTReceivedOnSale { get; set; }
        public decimal TotalGSTReceivedOnFuelCommission { get; set; }
        public decimal TotalGSTPaidOnInvoice { get; set; }
        public decimal TotalGSTPaidOnRent { get; set; }


        // Monthly Report Properties
        public decimal SumOfTotalSaleExcludeGST { get; set; }
        public decimal SumOfTotalCarWashSale { get; set; }
        public decimal SumOfTotalFuelCommission { get; set; }
        public decimal SumOfTotalGSTReceivedOnSale { get; set; }
        public decimal SumOfTotalGSTReceivedOnFuelCommission { get; set; }
        public decimal SumOfTotalGSTPaidOnInvoice { get; set; }
        public decimal SumOfTotalGSTPaidOnRent { get; set; }


        public decimal TotalGSTPaid { get; set; }
        public decimal TotalGSTReceived { get; set; }
        public decimal TotalGSTBalance { get; set; }

    }



    public enum ReportTypeEnum
    {
        Mothly = 1,
        Daily = 2,
        CStoreMonthlyReport = 3,
        FuelMonthlyReport = 4,
        CarWashMonthlyReport = 5,
        EmployeePaymentMonthlyReport = 6,
        CashSettlementMonthlyReport = 7,
        ElectronicSettlementReport = 8,
        CarWashDetailedMonthlyReport = 9,
        GSTMonthlyReport = 13,
        GSTDailyReport = 14
    }
}
