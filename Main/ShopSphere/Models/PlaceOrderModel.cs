using System.ComponentModel.DataAnnotations;

namespace TeFlamurat.Models
{
    public class PlaceOrderModel
    {
        [Required]
        [MinLength(4)]
        public string? Emri {  get; set; }

        [Required]

        public string? Adresa { get; set; }

        [Required]
        public string? Qyteti { get; set; }

        [Required]
        public string? Email { get; set; }

        [Required]
        public string? Telefoni {  get; set; }

        [Required]
        public string? Kodi { get; set; }

        [Required]
        public string? Shipping { get; set; }

        [Required]
        public string? Payment { get; set; }
    }
}
