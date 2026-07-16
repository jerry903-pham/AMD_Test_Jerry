using System.ComponentModel.DataAnnotations;

namespace CleanArchitect.MVC.ViewModels.PollVoting
{
    public class PollVoteViewModel
    {
        [Required]
        public Guid PollId { get; set; }

        public List<PollAnswerViewModel> Answers { get; set; } = new List<PollAnswerViewModel>();
    }
}
