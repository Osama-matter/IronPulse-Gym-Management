using System;
using System.Collections.Generic;
using GymManagement.Models;
using GymManagement.Models.Dtos;
using GymManagement.Models.Enum;

namespace GymManagement.Services;

public interface IPaymentService
{
    List<PaymentListItem> GetAll();
    List<Payment> GetBySubscriptionId(int subscriptionId);
    int Add(int subscriptionId, decimal amount, DateTime paymentDate, PaymentMethod paymentMethod, int userId);
}
