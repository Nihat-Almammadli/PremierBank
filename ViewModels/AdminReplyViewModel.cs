using System;

namespace PremierBank.ViewModels
{
    public class AdminReplyViewModel
    {
        public int TicketId { get; set; }
        public string AdminReply { get; set; } = string.Empty;
        public string NewStatus { get; set; } = "InProgress";
    }
}