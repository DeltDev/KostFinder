using KostFinder.Application.Interfaces.Services;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;

namespace KostFinder.Application.Common.Helpers;

/// <summary>
/// Evaluates publication-status visibility rules for kost properties and their rooms.
/// </summary>
public static class KostVisibilityHelper
{
    public static bool CanView(KostProperty kost, ICurrentUserService currentUserService)
    {
        ArgumentNullException.ThrowIfNull(kost);
        ArgumentNullException.ThrowIfNull(currentUserService);

        if (kost.Status == PublicationStatus.Published)
        {
            return true;
        }

        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
        {
            return false;
        }

        var isPrivileged = currentUserService.IsInRole(nameof(UserRole.Admin))
            || currentUserService.IsInRole(nameof(UserRole.HumanResources));

        if (isPrivileged)
        {
            return true;
        }

        return currentUserService.IsInRole(nameof(UserRole.KostOwner))
            && kost.OwnerId.HasValue
            && kost.OwnerId.Value == currentUserService.UserId.Value;
    }
}
