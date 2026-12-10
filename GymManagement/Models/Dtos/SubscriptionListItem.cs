using GymManagement.Models.Enum;

namespace GymManagement.Models.Dtos;

public class SubscriptionListItem
{
    public int SubscriptionID { get; set; }
    public int MemberID { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public int PlanID { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public SubscriptionStatus Status { get; set; }

    public string DisplayStatus => Status == SubscriptionStatus.Cancelled
        ? "Cancelled"
        : EndDate.Date < DateTime.Today
            ? "Expired"
            : EndDate.Date <= DateTime.Today.AddDays(7)
                ? "Expiring Soon"
                : Status.ToString();
}
