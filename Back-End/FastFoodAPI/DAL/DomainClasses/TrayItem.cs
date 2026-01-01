using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FastFoodAPI.DAL.DomainClasses
{
    public class TrayItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [ForeignKey("TrayId")]
        public int TrayId { get; set; } // need to set up FK for TrayId

        [Required]
        [ForeignKey("MenuItemId")]
        public int MenuItemId { get; set; } // need to set up FK for MenuItemId

        [Required]
        public int Qty { get; set; }

        [Timestamp]
        public byte[]? Timer { get; set; }
    }
}