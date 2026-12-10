using System;
using System.Collections.Generic;
using GymManagement.Models;
using GymManagement.Models.Dtos;
using GymManagement.Models.Enum;
using GymManagement.Repositories;

namespace GymManagement.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _repo;

    public PaymentService(IPaymentRepository repo) => _repo = repo;

    public List<PaymentListItem> GetAll() => _repo.GetAll();

    public List<Payment> GetBySubscriptionId(int subscriptionId)
    {
        if (subscriptionId <= 0)
            throw new InvalidOperationException("Please select a valid subscription.");

        return _repo.GetBySubscriptionId(subscriptionId);
    }

    public int Add(int subscriptionId, decimal amount, DateTime paymentDate, PaymentMethod paymentMethod, int userId)
    {
        Validate(subscriptionId, amount, paymentDate, paymentMethod, userId);

        return _repo.Add(new Payment
        {
            SubscriptionID = subscriptionId,
            Amount = amount,
            PaymentDate = paymentDate.Date,
            PaymentMethod = paymentMethod,
            UserID = userId
        });
    }

    private static void Validate(int subscriptionId, decimal amount, DateTime paymentDate, PaymentMethod paymentMethod, int userId)
    {
        if (subscriptionId <= 0)
            throw new InvalidOperationException("Please select a valid subscription.");

        if (amount <= 0)
            throw new InvalidOperationException("Payment amount must be greater than zero.");

        if (paymentDate.Date > DateTime.Today)
            throw new InvalidOperationException("Payment date cannot be in the future.");

        if (!Enum.IsDefined(paymentMethod))
            throw new InvalidOperationException("Payment method must be Cash or Card.");

        if (userId <= 0)
            throw new InvalidOperationException("Please select a valid user.");
    }
}
