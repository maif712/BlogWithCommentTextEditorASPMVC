using BlogWithCommentTextEditorASPMVC.Models.Dtos.Comment;

namespace BlogWithCommentTextEditorASPMVC.Models.Dtos.Blog
{
    public class BlogPostDetailsViewModel
    {
        public SingleBlogPostDto SingleBlogPostDto { get; set; }
        public CreateCommentDto CreateCommentDto { get; set; } = new CreateCommentDto();

    }
}
