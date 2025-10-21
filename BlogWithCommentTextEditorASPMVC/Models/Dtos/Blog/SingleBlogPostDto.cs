using BlogWithCommentTextEditorASPMVC.Models.Dtos.Comment;
using System.ComponentModel.DataAnnotations;

namespace BlogWithCommentTextEditorASPMVC.Models.Dtos.Blog
{
    public class SingleBlogPostDto
    {
        public Guid Id { get; set; }

        public required string Title { get; set; }

        public required string Content { get; set; }

        public DateTime CreatedAt { get; set; }

        public string AuthorName { get; set; }

        public List<CommentDetailsDto> CommentDetailsDto { get; set; } = new List<CommentDetailsDto>();
    }
}
