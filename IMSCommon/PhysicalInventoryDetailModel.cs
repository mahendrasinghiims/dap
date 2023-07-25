namespace IMSCommon
{
    public class PhysicalInventoryDetailModel
    {
        public decimal PhysicalInventoryDetailId { get; set; }
        public decimal PhysicalInventoryId { get; set; }
        public decimal Pk_ItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal DifferenceQuantity { get; set; }
        public decimal ReturnQuantity { get; set; }
        public decimal ExpiredQuantity { get; set; }
    }
}
