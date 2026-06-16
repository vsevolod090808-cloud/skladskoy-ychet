using System;

namespace WindowsFormsApp1.Models
{
    [Serializable]
    public class InventoryItem
    {
        public int Id { get; set; }
        public string InventoryNumber { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
        public string Note { get; set; }

        public InventoryItem()
        {
            InventoryNumber = string.Empty;
            Name = string.Empty;
            Location = string.Empty;
            Status = "Исправно";
            Note = string.Empty;
        }
    }
}
