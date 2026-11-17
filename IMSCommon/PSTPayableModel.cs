namespace IMSCommon
{
    public class PSTPayableModel
    {
        public decimal ID { get; set; }
        public string CompanyName { get; set; }
        public string MonthName { get; set; }
        public int MonthNo { get; set; }
        public decimal TotalPSTPaid { get; set; }
        public decimal TotalPSTReceived { get; set; }
        public decimal TotalPSTPayable { get; set; }
        public decimal TotalAmountPaid { get; set; }
        public decimal TotalBalance { get; set; }
        public bool IsQuaterly { get; set; }
        public string QuarterName { get; set; }
        public bool IsPenality { get; set; }
        public decimal PenalityAmount { get; set; }
        public decimal PenalityAmountPaid { get; set; }
        public string PSTFileName { get; set; }
        public string Remarks { get; set; }
    }
}
