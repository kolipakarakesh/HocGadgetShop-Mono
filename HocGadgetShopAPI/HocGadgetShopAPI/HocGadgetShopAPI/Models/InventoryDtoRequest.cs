namespace HocGadgetShopAPI.Models
{
    public class InventoryDtoRequest
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int QtyAvailable { get; set; }
        public int ReorderPoint {  get; set; }
    }
}
