using System.ComponentModel.DataAnnotations;

namespace CleanArchitect.MVC.ViewModels.PollVoting
{
    public class PollQuestionCreateViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Câu hỏi là bắt buộc.")]
        [StringLength(1000, ErrorMessage = "Câu hỏi không được vượt quá {1} ký tự.")]
        public string Prompt { get; set; } = string.Empty;

        public int Type { get; set; }
        public string OptionsRaw { get; set; } = string.Empty;
    }
}
