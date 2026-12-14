namespace TeFlamurat.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string? ItemName { get; set; }
        public string? ItemColor { get; set; }
        public double ItemPrice { get; set; }
        public string? ItemDescription { get; set; }
        public string? ItemPictureURL { get; set; }
        public bool InStock { get; set; }
        public int CategorieId { get; set; }

        public int Discount { get; set; }
        public Categorie Categorie { get; set; }
    }
}
