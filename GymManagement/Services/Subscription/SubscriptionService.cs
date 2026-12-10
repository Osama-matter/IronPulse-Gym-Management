using System;
using System.Collections.Generic;
using GymManagement.Models;
using GymManagement.Models.Dtos;
using GymManagement.Repositories;

namespace GymManagement.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly ISubscriptionRepository _repo;

    public SubscriptionService(ISubscriptionRepository repo) => _repo = repo;

    public List<SubscriptionListItem> GetAll() => _repo.GetAll();

    public List<SubscriptionListItem> GetByMemberId(int memberId)
    {
        if (memberId <= 0)
            throw new InvalidOperationException("Please select a valid member.");

        return _repo.GetByMemberId(memberId);
    }

    public int Add(int memberId, int planId, DateTime startDate)
    {
        Validate(memberId, planId);

        return _repo.Add(new Subscription
        {
            MemberID = memberId,
            PlanID = planId,
            StartDate = startDate.Date
        });
    }

    public int Renew(int subscriptionId, DateTime? startDate = null)
    {
        if (subscriptionId <= 0)
            throw new InvalidOperationException("Please select a valid subscription.");

        return _repo.Renew(subscriptionId, startDate?.Date);
    }

    public void Cancel(int subscriptionId)
    {
        if (subscriptionId <= 0)
            throw new InvalidOperationException("Please select a valid subscription.");

        _repo.Cancel(subscriptionId);
    }

    private static void Validate(int memberId, int planId)
    {
        if (memberId <= 0)
            throw new InvalidOperationException("Please select a valid member.");

        if (planId <= 0)
            throw new InvalidOperationException("Please select a valid plan.");
    }
}
