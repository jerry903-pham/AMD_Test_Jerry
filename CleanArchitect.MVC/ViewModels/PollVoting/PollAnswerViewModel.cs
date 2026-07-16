using System.ComponentModel.DataAnnotations;

namespace CleanArchitect.MVC.ViewModels.PollVoting
{
    public class PollAnswerViewModel
    {
        [Required]
        public Guid QuestionId { get; set; }

        [Required]
        public int QuestionType { get; set; }

        [StringLength(2000, ErrorMessage = "Nội dung trả lời không được vượt quá {1} ký tự.")]
        public string? ResponseText { get; set; }

        public List<Guid> SelectedOptionIds { get; set; } = new List<Guid>();
    }
}
