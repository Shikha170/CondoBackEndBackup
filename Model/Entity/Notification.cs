namespace CondoClaims.Model.Entity
{
    public class Notification
    {
        public Guid NotificationId { get; set; }
        public Guid UserId { get; set; }

        public Guid ClaimId { get; set; }
        public string NotificationName { get; set; }
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public bool ForAdjuster { get; set; }

        public DateTime Created { get; set; }

    }
}
