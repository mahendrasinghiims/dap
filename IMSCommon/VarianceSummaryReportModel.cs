using System;

namespace IMSCommon
{
    public class VarianceSummaryReportModel
    {
        public string SiteName { get; set; } = string.Empty;
        public string SiteCode { get; set; } = string.Empty;
        public string ReportName { get; set; } = string.Empty;
        public string StrDate { get; set; } = string.Empty;

        // Variance (Back/Front office) - shown as Category + Difference
        public string VarianceBackOfficeCategoryName { get; set; } = string.Empty;
        public decimal VarianceBackOfficeDifference { get; set; }
        // For multi-item display (newline/<br/> separated) when showing all non-zero items.
        public string VarianceBackOfficeDifferenceText { get; set; } = string.Empty;
        public string VarianceFrontOfficeCategoryName { get; set; } = string.Empty;
        public decimal VarianceFrontOfficeDifference { get; set; }
        public string VarianceFrontOfficeDifferenceText { get; set; } = string.Empty;

        // Inventory (Back/Front office) - shown as Item + Difference
        public string InventoryBackOfficeItemName { get; set; } = string.Empty;
        public decimal InventoryBackOfficeDifference { get; set; }
        public string InventoryBackOfficeDifferenceText { get; set; } = string.Empty;
        public string InventoryFrontOfficeItemName { get; set; } = string.Empty;
        public decimal InventoryFrontOfficeDifference { get; set; }
        public string InventoryFrontOfficeDifferenceText { get; set; } = string.Empty;

        // Milk / WWF (all items)
        public string MilkItemName { get; set; } = string.Empty;
        public decimal MilkDifference { get; set; }
        public string MilkDifferenceText { get; set; } = string.Empty;
        public string WwfItemName { get; set; } = string.Empty;
        public decimal WwfDifference { get; set; }
        public string WwfDifferenceText { get; set; } = string.Empty;

        // Electronic settlement
        public decimal ElectronicDifferencePOS { get; set; }
        public decimal ElectronicDifferenceSettlements { get; set; }
        public decimal EftNotification { get; set; }

        // Bank drop (placeholder until wired)
        public string BankDropName { get; set; } = string.Empty;
        public decimal BankDropDifference { get; set; }

        // Lotto online (placeholder until wired)
        public decimal LottoOnlineDifferenceSold { get; set; }
        public decimal LottoOnlineDifferencePayout { get; set; }

        public decimal SumOfDifference { get; set; }
    }
}

