using Declaration.Domain.Entity.Security;


namespace Declaration.Domain.Entity
{
    public class UserAutomationSettings
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public int CompanyId { get; set; }

        // When to run prefill+calculate automatically
        public bool AutoPrefillEnabled { get; set; }
        public int AutoPrefillDayOfMonth { get; set; } = 15; // run on 15th of each month

        // Auto-submit after calculate (risky — off by default)
        public bool AutoSubmitEnabled { get; set; } = false;

        // Notification preferences
        public bool NotifyOnPrefillComplete { get; set; } = true;
        public bool NotifyOnSubmitDeadlineApproaching { get; set; } = true;
        // Georgian law: deadline is 15th of following month
        public int DeadlineReminderDaysBeforeDeadline { get; set; } = 3;

        // Navigation
        public AppUser User { get; set; } = null!;
        public Company Company { get; set; } = null!;
    }
}
