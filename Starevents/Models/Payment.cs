using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Starevents.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public string? PaymentId { get; set; }
        public decimal Amount { get; set; }
        public string? Status { get; set; }
        public DateTime Date { get; set; }
        public string? PaymentMethod { get; set; }
        public int TicketId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? RefundAmount { get; set; }

        public DateTime? RefundDate { get; set; }

        public virtual Ticket? Ticket { get; set; }
    }
}