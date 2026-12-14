namespace TeFlamurat.Models
{
    public class Categorie
    {
        public int Id { get; set; }
        
        public string? CategorieName { get; set; }

        public List<Item> items { get; set; } = new();
    }
}
