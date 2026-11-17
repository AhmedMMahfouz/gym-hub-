using Gym_Hub.Enums;

namespace Gym_Hub.Models.Entity
{
    public class Payment
    {
        public int Id { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal AmountPayed { get; set; }
        public decimal AmountRemain {  get; set; }
        public PaymentStatus Status { get; set; }
        public int SubscriptionId {  get; set; }
        public Subscription Subscription { get; set; } = null!;
    }
}
