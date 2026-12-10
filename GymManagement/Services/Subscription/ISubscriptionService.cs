using System;
using System.Collections.Generic;
using GymManagement.Models;
using GymManagement.Models.Dtos;

namespace GymManagement.Services;

public interface ISubscriptionService
{
    List<SubscriptionListItem> GetAll();
    List<SubscriptionListItem> GetByMemberId(int memberId);
    int Add(int memberId, int planId, DateTime startDate);
    int Renew(int subscriptionId, DateTime? startDate = null);
    void Cancel(int subscriptionId);
}
