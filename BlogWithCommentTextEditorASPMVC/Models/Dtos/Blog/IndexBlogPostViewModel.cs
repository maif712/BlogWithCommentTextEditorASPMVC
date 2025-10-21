using System.ComponentModel.DataAnnotations;

namespace BlogWithCommentTextEditorASPMVC.Models.Dtos.Blog
{
    public class IndexBlogPostViewModel
    {
        public Guid Id { get; set; }

        public required string Title { get; set; }

        public required string ImageThumbnail { get; set; }

        public DateTime CreatedAt { get; set; }

        public string AuthorName { get; set; }
    }
}
