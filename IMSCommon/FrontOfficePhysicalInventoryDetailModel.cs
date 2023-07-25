namespace IMSCommon
{
    public class FrontOfficePhysicalInventoryDetailModel
    {
        public decimal FrontOfficePhysicalInventoryDetailId { get; set; }
        public decimal FrontOfficePhysicalInventoryId { get; set; }
        public int ItemSubCategoryId { get; set; }
        public decimal Quantity { get; set; }
        public decimal DifferenceQuantity { get; set; }
        public decimal ReturnQuantity { get; set; }
    }
}
