using System.ComponentModel.DataAnnotations;
using PremierBank.Models;

namespace PremierBank.ViewModels.Support
{
    public class CreateTicketViewModel
    {
        [Required, MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required, MaxLength(2000)]
        public string Message { get; set; } = string.Empty;
    }

    public class SupportIndexViewModel
    {
        public List<SupportTicket> Tickets { get; set; } = new();
        public CreateTicketViewModel NewTicket { get; set; } = new();
    }

    public class AdminReplyViewModel
    {
        public int TicketId { get; set; }
        [Required, MaxLength(2000)]
        public string AdminReply { get; set; } = string.Empty;
        public string NewStatus { get; set; } = "InProgress";
    }
}
