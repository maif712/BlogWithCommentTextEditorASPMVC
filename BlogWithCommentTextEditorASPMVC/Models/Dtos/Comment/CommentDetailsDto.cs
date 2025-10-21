using System.ComponentModel.DataAnnotations;

namespace BlogWithCommentTextEditorASPMVC.Models.Dtos.Comment
{
    public class CommentDetailsDto
    {
        public required string Text { get; set; }
        public required string AuthorName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
