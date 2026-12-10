using System;
using System.Collections.Generic;
using GymManagement.Models;
using GymManagement.Models.Dtos;

namespace GymManagement.Repositories;

public interface ISubscriptionRepository
{
    List<SubscriptionListItem> GetAll();
    List<SubscriptionListItem> GetByMemberId(int memberId);
    int Add(Subscription s);
    int Renew(int subscriptionId, DateTime? startDate = null);
    void Cancel(int subscriptionId);
}
