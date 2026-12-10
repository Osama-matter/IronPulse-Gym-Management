using GymManagement.Models.Enum;

namespace GymManagement.Models.Dtos;

public class PaymentListItem
{
    public int PaymentID { get; set; }
    public int SubscriptionID { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public int UserID { get; set; }
    public string UserName { get; set; } = string.Empty;
}
