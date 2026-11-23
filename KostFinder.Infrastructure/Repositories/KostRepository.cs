using KostFinder.Application.Common.Exceptions;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.Common.Models;
using KostFinder.Application.DTOs.Dashboard;
using KostFinder.Application.DTOs.Kosts;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

public class KostRepository(AppDbContext context) : IKostRepository
{
    public async Task AddAsync(KostProperty kost, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(kost.ConcurrencyStamp))
        {
            kost.ConcurrencyStamp = Guid.NewGuid().ToString("N");
        }

        await context.KostProperties.AddAsync(kost, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<KostProperty?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .KostProperties.AsNoTracking()
            .FirstOrDefaultAsync(k => k.Id == id, cancellationToken);
    }

    public async Task<KostProperty?> GetByIdIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .KostProperties.IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<KostCoordinateDto>> GetAllCoordinatesAsync(
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .KostProperties.AsNoTracking()
            .Select(k => new KostCoordinateDto(k.Id, k.Latitude, k.Longitude))
            .ToListAsync(cancellationToken);
    }

    public async Task<KostProperty?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .KostProperties.AsNoTracking()
            .Include(k => k.Images.OrderBy(i => i.DisplayOrder))
            .Include(k => k.KostFacilities)
            .ThenInclude(kf => kf.Facility)
            .Include(k =>
                k.KostOfficeDistances.Where(kod => kod.Office != null && kod.Office.IsActive)
            )
            .ThenInclude(kod => kod.Office)
            .Include(k => k.Rooms)
            .ThenInclude(r => r.Images.OrderBy(i => i.DisplayOrder))
            .Include(k => k.Rooms)
            .ThenInclude(r => r.RoomFacilities)
            .ThenInclude(rf => rf.Facility)
            .AsSplitQuery()
            .FirstOrDefaultAsync(k => k.Id == id, cancellationToken);
    }

    public async Task<bool> HasRoomsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Rooms.AsNoTracking().AnyAsync(r => r.KostId == id, cancellationToken);
    }

    public async Task<PagedResult<KostSummaryDto>> GetPagedAsync(
        KostFilterQueryDto filter,
        CancellationToken cancellationToken = default
    )
    {
        var query = ApplyFilters(
            context.KostProperties.AsNoTracking().Where(k => k.Status == PublicationStatus.Public),
            filter
        );

        var totalCount = await query.CountAsync(cancellationToken);

        var orderedQuery = ApplySorting(query, filter);

        var pageNumber = filter.PageNumber;
        var pageSize = filter.PageSize;
        var targetOfficeId = filter.OfficeId;

        var items = await orderedQuery
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(k => new KostSummaryDto
            {
                Id = k.Id,
                Name = k.Name,
                Type = k.Type,
                Address = k.Address,
                Latitude = k.Latitude,
                Longitude = k.Longitude,
                BasePriceMonthly = k.BasePriceMonthly,
                PrimaryThumbnailUrl =
                    k.Images.OrderBy(i => i.DisplayOrder)
                        .Select(i =>
                            !string.IsNullOrEmpty(i.ThumbnailPath) ? i.ThumbnailPath : i.ImagePath
                        )
                        .FirstOrDefault() ?? string.Empty,
                AvailableRooms = k.Rooms.Sum(r => (int?)r.AvailableRooms) ?? 0,
                IsAvailable = (k.Rooms.Sum(r => (int?)r.AvailableRooms) ?? 0) > 0,
                IsRecommended = k.IsRecommended,
                OfficeId = targetOfficeId.HasValue
                    ? k
                        .KostOfficeDistances.Where(d =>
                            d.Office != null
                            && d.Office.IsActive
                            && d.OfficeId == targetOfficeId.Value
                        )
                        .Select(d => (Guid?)d.OfficeId)
                        .FirstOrDefault()
                    : k
                        .KostOfficeDistances.Where(d => d.Office != null && d.Office.IsActive)
                        .OrderBy(d => d.DistanceMeters)
                        .Select(d => (Guid?)d.OfficeId)
                        .FirstOrDefault(),
                OfficeName =
                    (
                        targetOfficeId.HasValue
                            ? k
                                .KostOfficeDistances.Where(d =>
                                    d.Office != null
                                    && d.Office.IsActive
                                    && d.OfficeId == targetOfficeId.Value
                                )
                                .Select(d => d.Office!.Name)
                                .FirstOrDefault()
                            : k
                                .KostOfficeDistances.Where(d =>
                                    d.Office != null && d.Office.IsActive
                                )
                                .OrderBy(d => d.DistanceMeters)
                                .Select(d => d.Office!.Name)
                                .FirstOrDefault()
                    ) ?? string.Empty,
                DistanceToOfficeMeters = targetOfficeId.HasValue
                    ? k
                        .KostOfficeDistances.Where(d =>
                            d.Office != null
                            && d.Office.IsActive
                            && d.OfficeId == targetOfficeId.Value
                        )
                        .Select(d => (int?)d.DistanceMeters)
                        .FirstOrDefault()
                    : k
                        .KostOfficeDistances.Where(d => d.Office != null && d.Office.IsActive)
                        .OrderBy(d => d.DistanceMeters)
                        .Select(d => (int?)d.DistanceMeters)
                        .FirstOrDefault(),
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<KostSummaryDto>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
        };
    }

    public async Task<IReadOnlyList<FeaturedOfficeGroupDto>> GetFeaturedAsync(
        CancellationToken cancellationToken = default
    )
    {
        var offices = await context
            .Offices.AsNoTracking()
            .Where(o => o.IsActive)
            .Select(o => new { o.Id, o.Name, o.City })
            .ToListAsync(cancellationToken);

        var candidates = await (
            from kost in context.KostProperties.AsNoTracking()
            where kost.Status == PublicationStatus.Public && kost.Rooms.Any(r => r.AvailableRooms > 0)
            from distance in kost.KostOfficeDistances
            where distance.Office != null && distance.Office.IsActive
            select new
            {
                distance.OfficeId,
                distance.DistanceMeters,
                kost.Id,
                kost.Name,
                kost.Type,
                kost.Address,
                kost.BasePriceMonthly,
                kost.ContactNumber,
                AvailableRooms = kost.Rooms.Sum(r => (int?)r.AvailableRooms) ?? 0,
                PrimaryThumbnailUrl = kost.Images.OrderBy(i => i.DisplayOrder)
                    .Select(i =>
                        !string.IsNullOrEmpty(i.ThumbnailPath) ? i.ThumbnailPath : i.ImagePath
                    )
                    .FirstOrDefault() ?? string.Empty,
            }
        ).ToListAsync(cancellationToken);

        var facilityNames = await context
            .KostFacilities.AsNoTracking()
            .Select(kf => new { kf.KostId, Name = kf.Facility!.Name })
            .ToListAsync(cancellationToken);

        return offices
            .Select(office => new FeaturedOfficeGroupDto
            {
                OfficeId = office.Id,
                OfficeName = office.Name,
                City = office.City,
                Kosts = candidates
                    .Where(c => c.OfficeId == office.Id)
                    .OrderBy(c => c.DistanceMeters)
                    .Take(3)
                    .Select(c => new FeaturedKostDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Type = c.Type,
                        Address = c.Address,
                        PrimaryThumbnailUrl = c.PrimaryThumbnailUrl,
                        DistanceToOfficeMeters = c.DistanceMeters,
                        BasePriceMonthly = c.BasePriceMonthly,
                        AvailableRooms = c.AvailableRooms,
                        Facilities = facilityNames
                            .Where(f => f.KostId == c.Id)
                            .Select(f => f.Name)
                            .ToList(),
                        ContactNumber = c.ContactNumber,
                    })
                    .ToList(),
            })
            .ToList();
    }

    public async Task<PagedResult<ManagedKostItemDto>> GetManagedPagedAsync(
        ManageKostFilterQueryDto filter,
        Guid? ownerId = null,
        CancellationToken cancellationToken = default
    )
    {
        var filteredQuery = ApplyManagedFilters(context.KostProperties.AsNoTracking(), filter);
        if (ownerId.HasValue)
        {
            filteredQuery = filteredQuery.Where(k => k.OwnerId == ownerId.Value);
        }

        var totalCount = await filteredQuery.CountAsync(cancellationToken);
        var orderedQuery = ApplyManagedSorting(filteredQuery, filter);

        var pageNumber = filter.PageNumber;
        var pageSize = filter.PageSize;
        var targetOfficeId = filter.OfficeId;

        var items = await orderedQuery
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(k => new ManagedKostItemDto(
                k.Id,
                k.Name,
                k.Type,
                k.Address,
                k.Latitude,
                k.Longitude,
                k.BasePriceMonthly,
                k.Images.OrderBy(i => i.DisplayOrder)
                    .Select(i =>
                        !string.IsNullOrEmpty(i.ThumbnailPath) ? i.ThumbnailPath : i.ImagePath
                    )
                    .FirstOrDefault() ?? string.Empty,
                k.Rooms.Sum(r => (int?)r.AvailableRooms) ?? 0,
                k.Rooms.Count,
                k.Status,
                k.OwnerId,
                k.OwnerId.HasValue
                    ? context
                        .Users.Where(u => u.Id == k.OwnerId.Value)
                        .Select(u => u.FullName)
                        .FirstOrDefault()
                    : null,
                targetOfficeId.HasValue
                    ? k
                        .KostOfficeDistances.Where(d =>
                            d.Office != null
                            && d.Office.IsActive
                            && d.OfficeId == targetOfficeId.Value
                        )
                        .Select(d => (Guid?)d.OfficeId)
                        .FirstOrDefault()
                    : k
                        .KostOfficeDistances.Where(d => d.Office != null && d.Office.IsActive)
                        .OrderBy(d => d.DistanceMeters)
                        .Select(d => (Guid?)d.OfficeId)
                        .FirstOrDefault(),
                (
                    targetOfficeId.HasValue
                        ? k
                            .KostOfficeDistances.Where(d =>
                                d.Office != null
                                && d.Office.IsActive
                                && d.OfficeId == targetOfficeId.Value
                            )
                            .Select(d => d.Office!.Name)
                            .FirstOrDefault()
                        : k
                            .KostOfficeDistances.Where(d => d.Office != null && d.Office.IsActive)
                            .OrderBy(d => d.DistanceMeters)
                            .Select(d => d.Office!.Name)
                            .FirstOrDefault()
                ) ?? string.Empty,
                targetOfficeId.HasValue
                    ? k
                        .KostOfficeDistances.Where(d =>
                            d.Office != null
                            && d.Office.IsActive
                            && d.OfficeId == targetOfficeId.Value
                        )
                        .Select(d => (int?)d.DistanceMeters)
                        .FirstOrDefault()
                    : k
                        .KostOfficeDistances.Where(d => d.Office != null && d.Office.IsActive)
                        .OrderBy(d => d.DistanceMeters)
                        .Select(d => (int?)d.DistanceMeters)
                        .FirstOrDefault(),
                k.CreatedAt,
                k.UpdatedAt,
                k.IsRecommended
            ))
            .ToListAsync(cancellationToken);

        return new PagedResult<ManagedKostItemDto>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
        };
    }

    public async Task<ManageKostSummaryDto> GetManageSummaryAsync(
        Guid? ownerId = null,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.KostProperties.AsNoTracking();
        if (ownerId.HasValue)
        {
            query = query.Where(k => k.OwnerId == ownerId.Value);
        }

        var totalKosts = await query.CountAsync(cancellationToken);
        var publicCount = await query.CountAsync(
            k => k.Status == PublicationStatus.Public,
            cancellationToken
        );
        var privateCount = await query.CountAsync(
            k => k.Status == PublicationStatus.Private,
            cancellationToken
        );
        var unassignedCount = await query.CountAsync(k => k.OwnerId == null, cancellationToken);
        var totalRooms = await query.SelectMany(k => k.Rooms).CountAsync(cancellationToken);
        var availableRooms =
            await query
                .SelectMany(k => k.Rooms)
                .SumAsync(r => (int?)r.AvailableRooms, cancellationToken) ?? 0;

        return new ManageKostSummaryDto(
            TotalKosts: totalKosts,
            PublicCount: publicCount,
            PrivateCount: privateCount,
            UnassignedCount: unassignedCount,
            TotalRooms: totalRooms,
            AvailableRooms: availableRooms
        );
    }

    public Task<int> CountRecommendedAsync(CancellationToken cancellationToken = default)
    {
        return context
            .KostProperties.AsNoTracking()
            .CountAsync(k => k.IsRecommended, cancellationToken);
    }

    public async Task<IReadOnlyList<HrDashboardRecommendationDto>> GetHrRecommendedAsync(
        int limit,
        CancellationToken cancellationToken = default
    )
    {
        var items = await context
            .KostProperties.AsNoTracking()
            .Where(k => k.IsRecommended)
            .OrderByDescending(k => k.Status == PublicationStatus.Public)
            .ThenByDescending(k => k.Rooms.Sum(r => (int?)r.AvailableRooms) ?? 0)
            .ThenBy(k =>
                k.KostOfficeDistances.Where(d => d.Office != null && d.Office.IsActive)
                    .Select(d => (int?)d.DistanceMeters)
                    .Min() ?? int.MaxValue
            )
            .ThenBy(k => k.Name)
            .ThenBy(k => k.Id)
            .Take(limit)
            .Select(k => new
            {
                k.Id,
                k.Name,
                k.Address,
                k.BasePriceMonthly,
                AvailableRooms = k.Rooms.Sum(r => (int?)r.AvailableRooms) ?? 0,
                Rating = k.Reviews.Select(r => (double?)r.Rating).Average() ?? 0d,
                NearestCity = k
                    .KostOfficeDistances.Where(d => d.Office != null && d.Office.IsActive)
                    .OrderBy(d => d.DistanceMeters)
                    .Select(d => d.Office!.City)
                    .FirstOrDefault(),
                NearestDistanceMeters = k
                    .KostOfficeDistances.Where(d => d.Office != null && d.Office.IsActive)
                    .OrderBy(d => d.DistanceMeters)
                    .Select(d => (int?)d.DistanceMeters)
                    .FirstOrDefault(),
            })
            .ToListAsync(cancellationToken);

        return items
            .Select(k => new HrDashboardRecommendationDto(
                Id: k.Id,
                Name: k.Name,
                Area: string.IsNullOrWhiteSpace(k.NearestCity) ? k.Address : k.NearestCity!,
                DistanceKm: Math.Round((k.NearestDistanceMeters ?? 0) / 1000m, 1),
                AvailableRooms: k.AvailableRooms,
                MonthlyPrice: k.BasePriceMonthly,
                Rating: Math.Round((decimal)k.Rating, 1)
            ))
            .ToList();
    }

    public async Task<IReadOnlyList<OwnerDashboardKostDto>> GetOwnerDashboardKostsAsync(
        Guid ownerId,
        int limit,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .KostProperties.AsNoTracking()
            .Where(k => k.OwnerId == ownerId)
            .OrderByDescending(k => k.CreatedAt)
            .ThenBy(k => k.Name)
            .ThenBy(k => k.Id)
            .Take(limit)
            .Select(k => new OwnerDashboardKostDto(
                k.Id,
                k.Name,
                k.Address,
                k.Status,
                k.Rooms.Sum(r => (int?)r.AvailableRooms) ?? 0,
                k.Rooms.Count,
                k.BasePriceMonthly
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(
        KostProperty kost,
        IReadOnlyCollection<KostOfficeDistance>? recalculatedDistances,
        CancellationToken cancellationToken = default
    )
    {
        var existing = await context
            .KostProperties.Include(k => k.Images)
            .Include(k => k.KostFacilities)
            .Include(k => k.KostOfficeDistances)
            .FirstOrDefaultAsync(k => k.Id == kost.Id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        if (!string.IsNullOrEmpty(kost.ConcurrencyStamp))
        {
            if (
                !string.Equals(
                    existing.ConcurrencyStamp,
                    kost.ConcurrencyStamp,
                    StringComparison.Ordinal
                )
            )
            {
                throw new ConcurrencyConflictException(
                    "The kost property has been modified by another user. Please reload and try again."
                );
            }

            context.Entry(existing).Property(p => p.ConcurrencyStamp).OriginalValue =
                kost.ConcurrencyStamp;
        }

        existing.OwnerId = kost.OwnerId;
        existing.Name = kost.Name;
        existing.Description = kost.Description;
        existing.Type = kost.Type;
        existing.Address = kost.Address;
        existing.Latitude = kost.Latitude;
        existing.Longitude = kost.Longitude;
        existing.GmapsUrl = kost.GmapsUrl;
        existing.ContactName = kost.ContactName;
        existing.ContactNumber = kost.ContactNumber;
        existing.UpdatedByUserId = kost.UpdatedByUserId;
        existing.UpdatedAt = kost.UpdatedAt;
        existing.ConcurrencyStamp = Guid.NewGuid().ToString("N");

        var existingImages = existing.Images.ToList();
        if (existingImages.Count > 0)
        {
            context.KostImages.RemoveRange(existingImages);
        }

        if (kost.Images.Count > 0)
        {
            await context.KostImages.AddRangeAsync(kost.Images, cancellationToken);
        }

        var targetFacilityIds = kost.KostFacilities.Select(kf => kf.FacilityId).ToHashSet();
        var facilitiesToRemove = existing
            .KostFacilities.Where(kf => !targetFacilityIds.Contains(kf.FacilityId))
            .ToList();
        if (facilitiesToRemove.Count > 0)
        {
            context.KostFacilities.RemoveRange(facilitiesToRemove);
        }

        var existingFacilityIds = existing.KostFacilities.Select(kf => kf.FacilityId).ToHashSet();
        var facilitiesToAdd = targetFacilityIds
            .Where(facilityId => !existingFacilityIds.Contains(facilityId))
            .Select(facilityId => new KostFacility
            {
                KostId = existing.Id,
                FacilityId = facilityId,
            })
            .ToList();
        if (facilitiesToAdd.Count > 0)
        {
            await context.KostFacilities.AddRangeAsync(facilitiesToAdd, cancellationToken);
        }

        if (recalculatedDistances is not null)
        {
            var targetOfficeIds = recalculatedDistances.Select(d => d.OfficeId).ToHashSet();
            var distancesToRemove = existing
                .KostOfficeDistances.Where(d => !targetOfficeIds.Contains(d.OfficeId))
                .ToList();
            if (distancesToRemove.Count > 0)
            {
                context.KostOfficeDistances.RemoveRange(distancesToRemove);
            }

            var existingDistancesByOfficeId = existing.KostOfficeDistances.ToDictionary(d =>
                d.OfficeId
            );
            var distancesToAdd = new List<KostOfficeDistance>();
            foreach (var distance in recalculatedDistances)
            {
                if (
                    existingDistancesByOfficeId.TryGetValue(
                        distance.OfficeId,
                        out var existingDistance
                    )
                )
                {
                    existingDistance.DistanceMeters = distance.DistanceMeters;
                    existingDistance.UpdatedAt = distance.UpdatedAt;
                }
                else
                {
                    distancesToAdd.Add(distance);
                }
            }

            if (distancesToAdd.Count > 0)
            {
                await context.KostOfficeDistances.AddRangeAsync(distancesToAdd, cancellationToken);
            }
        }

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyConflictException(
                "The kost property has been modified by another user. Please reload and try again.",
                ex
            );
        }

        return true;
    }

    public async Task<bool> UpdateStatusAsync(
        Guid id,
        PublicationStatus status,
        Guid updatedByUserId,
        DateTime updatedAt,
        CancellationToken cancellationToken = default
    )
    {
        var existing = await context.KostProperties.FirstOrDefaultAsync(
            k => k.Id == id,
            cancellationToken
        );

        if (existing is null)
        {
            return false;
        }

        if (existing.Status != status)
        {
            existing.Status = status;
            existing.UpdatedByUserId = updatedByUserId;
            existing.UpdatedAt = updatedAt;
            existing.ConcurrencyStamp = Guid.NewGuid().ToString("N");

            try
            {
                await context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new ConcurrencyConflictException(
                    "The kost property has been modified by another user. Please reload and try again.",
                    ex
                );
            }
        }

        return true;
    }

    public async Task<bool> AssignOwnerAsync(
        Guid id,
        Guid? ownerId,
        Guid updatedByUserId,
        DateTime updatedAt,
        CancellationToken cancellationToken = default
    )
    {
        var existing = await context.KostProperties.FirstOrDefaultAsync(
            k => k.Id == id,
            cancellationToken
        );

        if (existing is null)
        {
            return false;
        }

        if (existing.OwnerId != ownerId)
        {
            existing.OwnerId = ownerId;
            existing.UpdatedByUserId = updatedByUserId;
            existing.UpdatedAt = updatedAt;
            existing.ConcurrencyStamp = Guid.NewGuid().ToString("N");

            try
            {
                await context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new ConcurrencyConflictException(
                    "The kost property has been modified by another user. Please reload and try again.",
                    ex
                );
            }
        }

        return true;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        Guid updatedByUserId,
        DateTime deletedAt,
        CancellationToken cancellationToken = default
    )
    {
        var existing = await context.KostProperties.FirstOrDefaultAsync(
            k => k.Id == id,
            cancellationToken
        );

        if (existing is null)
        {
            return false;
        }

        existing.DeletedAt = deletedAt;
        existing.UpdatedAt = deletedAt;
        existing.UpdatedByUserId = updatedByUserId;

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RestoreAsync(
        Guid id,
        Guid updatedByUserId,
        DateTime restoredAt,
        IReadOnlyCollection<KostOfficeDistance>? recalculatedDistances = null,
        CancellationToken cancellationToken = default
    )
    {
        var existing = await context
            .KostProperties.IgnoreQueryFilters()
            .Include(k => k.KostOfficeDistances)
            .FirstOrDefaultAsync(k => k.Id == id, cancellationToken);

        if (existing?.DeletedAt is null)
        {
            return false;
        }

        existing.DeletedAt = null;
        existing.UpdatedAt = restoredAt;
        existing.UpdatedByUserId = updatedByUserId;

        if (recalculatedDistances is not null)
        {
            var targetOfficeIds = recalculatedDistances.Select(d => d.OfficeId).ToHashSet();
            var distancesToRemove = existing
                .KostOfficeDistances.Where(d => !targetOfficeIds.Contains(d.OfficeId))
                .ToList();
            if (distancesToRemove.Count > 0)
            {
                context.KostOfficeDistances.RemoveRange(distancesToRemove);
            }

            var existingDistancesByOfficeId = existing.KostOfficeDistances.ToDictionary(d =>
                d.OfficeId
            );

            foreach (var distance in recalculatedDistances)
            {
                if (
                    existingDistancesByOfficeId.TryGetValue(
                        distance.OfficeId,
                        out var existingDistance
                    )
                )
                {
                    existingDistance.DistanceMeters = distance.DistanceMeters;
                    existingDistance.UpdatedAt = restoredAt;
                }
                else
                {
                    existing.KostOfficeDistances.Add(distance);
                }
            }
        }

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async  Task<bool> UpdateHrRecommendationAsync(
        Guid id, 
        bool isRecommended,
        Guid updatedByUserId, 
        DateTime updatedAt,
        CancellationToken cancellationToken)
    {
        var existing = await context.KostProperties.FirstOrDefaultAsync(
            k => k.Id == id,
            cancellationToken
        );

        if (existing is null)
        {
            return false;
        }

        existing.IsRecommended = isRecommended;
        existing.UpdatedByUserId = updatedByUserId;
        existing.UpdatedAt = updatedAt;
        existing.ConcurrencyStamp = Guid.NewGuid().ToString("N");
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyConflictException(
                "The kost property has been modified by another user. Please reload and try again.",
                ex
            );
        }

        return true;
    }

    private static IQueryable<KostProperty> ApplyFilters(
        IQueryable<KostProperty> query,
        KostFilterQueryDto filter
    )
    {
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var normalizedSearch = filter.SearchTerm.Trim().ToLowerInvariant();
            query = query.Where(k =>
                k.Name.ToLower().Contains(normalizedSearch)
                || k.Address.ToLower().Contains(normalizedSearch)
            );
        }

        if (filter.Type.HasValue)
        {
            var type = filter.Type.Value;
            query = query.Where(k => k.Type == type);
        }

        // Cast decimal to double so SQLite compares numerically rather than lexicographically on TEXT storage.
        if (filter.MinPrice.HasValue)
        {
            var minPrice = (double)filter.MinPrice.Value;
            query = query.Where(k => (double)k.BasePriceMonthly >= minPrice);
        }

        if (filter.MaxPrice.HasValue)
        {
            var maxPrice = (double)filter.MaxPrice.Value;
            query = query.Where(k => (double)k.BasePriceMonthly <= maxPrice);
        }

        if (filter.MaxDistanceKm.HasValue)
        {
            var maxMeters = filter.MaxDistanceKm.Value * 1000;
            if (filter.OfficeId.HasValue)
            {
                var officeId = filter.OfficeId.Value;
                query = query.Where(k =>
                    k.KostOfficeDistances.Any(d =>
                        d.Office != null
                        && d.Office.IsActive
                        && d.OfficeId == officeId
                        && d.DistanceMeters <= maxMeters
                    )
                );
            }
            else
            {
                query = query.Where(k =>
                    k.KostOfficeDistances.Any(d =>
                        d.Office != null && d.Office.IsActive && d.DistanceMeters <= maxMeters
                    )
                );
            }
        }
        else if (filter.OfficeId.HasValue)
        {
            var officeId = filter.OfficeId.Value;
            query = query.Where(k =>
                k.KostOfficeDistances.Any(d =>
                    d.Office != null && d.Office.IsActive && d.OfficeId == officeId
                )
            );
        }

        if (
            FacilityIdsParser.TryParse(filter.FacilityIds, out var facilityIds)
            && facilityIds.Count > 0
        )
        {
            foreach (var facilityId in facilityIds)
            {
                var targetFacilityId = facilityId;
                query = query.Where(k =>
                    k.KostFacilities.Any(kf => kf.FacilityId == targetFacilityId)
                    || k.Rooms.Any(r =>
                        r.RoomFacilities.Any(rf => rf.FacilityId == targetFacilityId)
                    )
                );
            }
        }

        if (filter.AvailableOnly == true)
        {
            query = query.Where(k => k.Rooms.Any(r => r.AvailableRooms > 0));
        }

        return query;
    }

    private static IQueryable<KostProperty> ApplySorting(
        IQueryable<KostProperty> query,
        KostFilterQueryDto filter
    )
    {
        var sortBy = filter.SortBy?.Trim().ToLowerInvariant() ?? "distance";
        var sortDirection = filter.SortDirection?.Trim().ToLowerInvariant() ?? "asc";
        var targetOfficeId = filter.OfficeId;

        return (sortBy, sortDirection) switch
        {
            ("price", "desc") => query
                .OrderByDescending(k => (double)k.BasePriceMonthly)
                .ThenBy(k => k.Name)
                .ThenBy(k => k.Id),

            ("price", _) => query
                .OrderBy(k => (double)k.BasePriceMonthly)
                .ThenBy(k => k.Name)
                .ThenBy(k => k.Id),

            ("createdat" or "newest", "desc") => query
                .OrderByDescending(k => k.CreatedAt)
                .ThenBy(k => k.Name)
                .ThenBy(k => k.Id),

            ("createdat" or "newest", _) => query
                .OrderBy(k => k.CreatedAt)
                .ThenBy(k => k.Name)
                .ThenBy(k => k.Id),

            ("distance", "desc") => targetOfficeId.HasValue
                ? query
                    .OrderByDescending(k =>
                        k.KostOfficeDistances.Where(d =>
                                d.Office != null
                                && d.Office.IsActive
                                && d.OfficeId == targetOfficeId.Value
                            )
                            .Select(d => (int?)d.DistanceMeters)
                            .Min() ?? int.MinValue
                    )
                    .ThenBy(k => k.Name)
                    .ThenBy(k => k.Id)
                : query
                    .OrderByDescending(k =>
                        k.KostOfficeDistances.Where(d => d.Office != null && d.Office.IsActive)
                            .Select(d => (int?)d.DistanceMeters)
                            .Min() ?? int.MinValue
                    )
                    .ThenBy(k => k.Name)
                    .ThenBy(k => k.Id),

            _ => targetOfficeId.HasValue
                ? query
                    .OrderBy(k =>
                        k.KostOfficeDistances.Where(d =>
                                d.Office != null
                                && d.Office.IsActive
                                && d.OfficeId == targetOfficeId.Value
                            )
                            .Select(d => (int?)d.DistanceMeters)
                            .Min() ?? int.MaxValue
                    )
                    .ThenBy(k => k.Name)
                    .ThenBy(k => k.Id)
                : query
                    .OrderBy(k =>
                        k.KostOfficeDistances.Where(d => d.Office != null && d.Office.IsActive)
                            .Select(d => (int?)d.DistanceMeters)
                            .Min() ?? int.MaxValue
                    )
                    .ThenBy(k => k.Name)
                    .ThenBy(k => k.Id),
        };
    }

    private IQueryable<KostProperty> ApplyManagedFilters(
        IQueryable<KostProperty> query,
        ManageKostFilterQueryDto filter
    )
    {
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var normalizedSearch = filter.SearchTerm.Trim().ToLowerInvariant();
            query = query.Where(k =>
                k.Name.ToLower().Contains(normalizedSearch)
                || k.Address.ToLower().Contains(normalizedSearch)
                || (
                    k.OwnerId.HasValue
                    && context.Users.Any(u =>
                        u.Id == k.OwnerId.Value && u.FullName.ToLower().Contains(normalizedSearch)
                    )
                )
            );
        }

        if (filter.Status.HasValue)
        {
            var status = filter.Status.Value;
            query = query.Where(k => k.Status == status);
        }

        if (filter.Type.HasValue)
        {
            var type = filter.Type.Value;
            query = query.Where(k => k.Type == type);
        }

        if (filter.IsAssigned.HasValue)
        {
            query = filter.IsAssigned.Value
                ? query.Where(k => k.OwnerId != null)
                : query.Where(k => k.OwnerId == null);
        }

        if (filter.IsRecommended.HasValue)
        {
            query = query.Where(k => k.IsRecommended == filter.IsRecommended.Value);
        }

        return query;
    }

    private static IQueryable<KostProperty> ApplyManagedSorting(
        IQueryable<KostProperty> query,
        ManageKostFilterQueryDto filter
    )
    {
        var sortBy = filter.SortBy?.Trim().ToLowerInvariant();

        return sortBy switch
        {
            "oldest" => query.OrderBy(k => k.CreatedAt).ThenBy(k => k.Name).ThenBy(k => k.Id),
            "name_asc" => query.OrderBy(k => k.Name).ThenBy(k => k.Id),
            "name_desc" => query.OrderByDescending(k => k.Name).ThenBy(k => k.Id),
            "price_asc" => query
                .OrderBy(k => (double)k.BasePriceMonthly)
                .ThenBy(k => k.Name)
                .ThenBy(k => k.Id),
            "price_desc" => query
                .OrderByDescending(k => (double)k.BasePriceMonthly)
                .ThenBy(k => k.Name)
                .ThenBy(k => k.Id),
            "available_rooms_desc" => query
                .OrderByDescending(k => k.Rooms.Sum(r => (int?)r.AvailableRooms) ?? 0)
                .ThenBy(k => k.Name)
                .ThenBy(k => k.Id),
            _ => query.OrderByDescending(k => k.CreatedAt).ThenBy(k => k.Name).ThenBy(k => k.Id),
        };
    }
}
