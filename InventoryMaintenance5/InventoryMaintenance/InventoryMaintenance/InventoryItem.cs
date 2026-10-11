namespace InventoryMaintenance
{
    public class InventoryItem
    {
        // George Feldmann
        public InventoryItem() { }

        // George Feldmann
        public InventoryItem(int itemNo, string description, decimal price)
        {
            ItemNo = itemNo;
            Description = description;
            Price = price;
        }

        public int ItemNo { get; set; }
        public string Description { get; set; } = "";
        public decimal Price { get; set; }

        // George Feldmann
        public string GetDisplayText() => $"{ItemNo}    {Description} ({Price:c})";
    }
}
