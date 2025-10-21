using System.ComponentModel.DataAnnotations;

namespace BlogWithCommentTextEditorASPMVC.Models.Dtos.Comment
{
    public class CreateCommentDto
    {
        [Required]
        [MaxLength(1000)]
        public string Text { get; set; }

        [Required]
        [MaxLength(100)]
        public string AuthorName { get; set; }

        public Guid BlogPostId { get; set; }
    }
}
