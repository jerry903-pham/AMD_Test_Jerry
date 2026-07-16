using System.ComponentModel.DataAnnotations;

namespace CleanArchitect.MVC.ViewModels.PollVoting
{
    public class PollCreateViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Tiêu đề Poll là bắt buộc.")]
        [StringLength(250, ErrorMessage = "Tiêu đề Poll không được vượt quá {1} ký tự.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Mô tả Poll không được vượt quá {1} ký tự.")]
        public string? Description { get; set; }

        public bool RequireLogin { get; set; }
        public bool IsAnonymous { get; set; }
        public DateTimeOffset? StartsAt { get; set; }
        public DateTimeOffset? EndsAt { get; set; }
        public List<PollQuestionCreateViewModel> Questions { get; set; } = new List<PollQuestionCreateViewModel>();
    }
}
