using System.Collections.Generic;
using GymManagement.Models;
using GymManagement.Models.Dtos;

namespace GymManagement.Repositories;

public interface IPaymentRepository
{
    List<PaymentListItem> GetAll();
    List<Payment> GetBySubscriptionId(int subscriptionId);
    int Add(Payment p);
}
