using System.ComponentModel.DataAnnotations;

namespace CornDome.Api.Models
{
    public class AddDeckCommentRequest
    {
        [Required]
        [StringLength(400, MinimumLength = 1)]
        public required string CommentText { get; set; }
    }
}
