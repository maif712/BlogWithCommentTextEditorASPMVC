using System.ComponentModel.DataAnnotations;

namespace BlogWithCommentTextEditorASPMVC.Areas.Admin.Models.Dtos.Blog
{
    public class EditBlogDto
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(500)]
        public required string Title { get; set; }

        [Required]
        public required string Content { get; set; }
        public required string ExistingImagePath { get; set; }
    }
}
