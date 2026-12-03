using CornDome.Models.Main;
using System.ComponentModel.DataAnnotations;

namespace CornDome.Api.Models
{
    public class SaveDeckRequest
    {
        [Required(ErrorMessage = "Deck cannot be empty")]
        public required string DeckContent { get; set; }
        [Required]
        public DeckVisibility Visibility { get; set; }
        [StringLength(400)]
        public string Description { get; set; } = "";
        [Required]
        public int IconId { get; set; }
        public int? DeckId { get; set; }
        [Required]
        [StringLength(100)]
        public required string DeckName { get; set; }
    }
}
