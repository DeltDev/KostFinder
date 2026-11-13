using FluentAssertions;
using KostFinder.Application.DTOs.Offices;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Tests.Infrastructure.Repositories;

[TestFixture]
public class OfficeRepositoryTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private OfficeRepository _repository = null!;

    [SetUp]
    public void SetUp()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();

        _repository = new OfficeRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }

    [Test]
    public async Task GetActiveAsync_MixedActiveAndInactiveOffices_ReturnsOnlyActiveOfficesOrderedByName()
    {
        // Arrange
        _context.Offices.AddRange(
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Zebra Office",
                Address = "Addr 1",
                City = "Salatiga",
                Latitude = -7.35m,
                Longitude = 110.50m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Alpha Office",
                Address = "Addr 2",
                City = "Semarang",
                Latitude = -6.96m,
                Longitude = 110.33m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Closed Office",
                Address = "Addr 3",
                City = "Bandung",
                Latitude = -6.89m,
                Longitude = 107.58m,
                IsActive = false
            });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetActiveAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Select(o => o.Name).Should().ContainInOrder("Alpha Office", "Zebra Office");
    }

    [Test]
    public async Task GetAllAsync_MixedActiveAndInactiveOffices_ReturnsAllOfficesOrderedByName()
    {
        // Arrange
        _context.Offices.AddRange(
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Zebra Office",
                Address = "Addr 1",
                City = "Salatiga",
                Latitude = -7.35m,
                Longitude = 110.50m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Alpha Office",
                Address = "Addr 2",
                City = "Semarang",
                Latitude = -6.96m,
                Longitude = 110.33m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Closed Office",
                Address = "Addr 3",
                City = "Bandung",
                Latitude = -6.89m,
                Longitude = 107.58m,
                IsActive = false
            });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(3);
        result.Select(o => o.Name).Should().ContainInOrder("Alpha Office", "Closed Office", "Zebra Office");
    }

    [Test]
    public async Task GetAllAsync_NoOfficesExist_ReturnsEmptyList()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }

    [Test]
    public async Task GetAllAsync_SearchMatchesNameCityOrAddress_ReturnsMatchingOfficesCaseInsensitive()
    {
        // Arrange
        _context.Offices.AddRange(
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "PT. Formulatrix Indonesia",
                Address = "Jl. Soekarno Hatta No.121",
                City = "Salatiga",
                Latitude = -7.36m,
                Longitude = 110.51m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Semarang Hub",
                Address = "Jl. Tugu Wijaya III No.5",
                City = "Semarang",
                Latitude = -6.96m,
                Longitude = 110.33m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Innovation Lab",
                Address = "Jl. Dr. Djunjunan No.2",
                City = "Bandung",
                Latitude = -6.89m,
                Longitude = 107.58m,
                IsActive = false
            });
        await _context.SaveChangesAsync();

        // Act
        var byName = await _repository.GetAllAsync(new OfficeFilterQueryDto(Search: "  formulatrix  "));
        var byCity = await _repository.GetAllAsync(new OfficeFilterQueryDto(Search: "SEMARANG"));
        var byAddress = await _repository.GetAllAsync(new OfficeFilterQueryDto(Search: "djunjunan"));

        // Assert
        byName.Should().ContainSingle().Which.City.Should().Be("Salatiga");
        byCity.Should().ContainSingle().Which.Name.Should().Be("Semarang Hub");
        byAddress.Should().ContainSingle().Which.City.Should().Be("Bandung");
    }

    [Test]
    public async Task GetAllAsync_IsActiveTrue_ReturnsOnlyActiveOffices()
    {
        // Arrange
        _context.Offices.AddRange(
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Active Office",
                Address = "Addr 1",
                City = "Salatiga",
                Latitude = -7.35m,
                Longitude = 110.50m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Inactive Office",
                Address = "Addr 2",
                City = "Bandung",
                Latitude = -6.89m,
                Longitude = 107.58m,
                IsActive = false
            });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync(new OfficeFilterQueryDto(IsActive: true));

        // Assert
        result.Should().ContainSingle().Which.Name.Should().Be("Active Office");
    }

    [Test]
    public async Task GetAllAsync_IsActiveFalse_ReturnsOnlyInactiveOffices()
    {
        // Arrange
        _context.Offices.AddRange(
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Active Office",
                Address = "Addr 1",
                City = "Salatiga",
                Latitude = -7.35m,
                Longitude = 110.50m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Inactive Office",
                Address = "Addr 2",
                City = "Bandung",
                Latitude = -6.89m,
                Longitude = 107.58m,
                IsActive = false
            });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync(new OfficeFilterQueryDto(IsActive: false));

        // Assert
        result.Should().ContainSingle().Which.Name.Should().Be("Inactive Office");
    }

    [Test]
    public async Task GetAllAsync_SearchAndIsActiveCombined_ReturnsMatchingFilteredOffices()
    {
        // Arrange
        _context.Offices.AddRange(
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Salatiga Main",
                Address = "Jl. Soekarno Hatta",
                City = "Salatiga",
                Latitude = -7.35m,
                Longitude = 110.50m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Salatiga Old",
                Address = "Jl. Diponegoro",
                City = "Salatiga",
                Latitude = -7.33m,
                Longitude = 110.50m,
                IsActive = false
            });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync(new OfficeFilterQueryDto(Search: "Salatiga", IsActive: true));

        // Assert
        result.Should().ContainSingle().Which.Name.Should().Be("Salatiga Main");
    }

    [Test]
    public async Task GetSummaryAsync_OfficesExist_ReturnsAccurateCountsWithCaseInsensitiveDistinctCities()
    {
        // Arrange
        _context.Offices.AddRange(
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Salatiga Office 1",
                Address = "Addr 1",
                City = "Salatiga",
                Latitude = -7.35m,
                Longitude = 110.50m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Salatiga Office 2",
                Address = "Addr 2",
                City = " salatiga ",
                Latitude = -7.36m,
                Longitude = 110.51m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Bandung Lab",
                Address = "Addr 3",
                City = "Bandung",
                Latitude = -6.89m,
                Longitude = 107.58m,
                IsActive = false
            });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetSummaryAsync();

        // Assert
        result.TotalOffices.Should().Be(3);
        result.ActiveOffices.Should().Be(2);
        result.TotalCities.Should().Be(2);
    }

    [Test]
    public async Task GetSummaryAsync_NoOfficesExist_ReturnsZeroCounts()
    {
        // Act
        var result = await _repository.GetSummaryAsync();

        // Assert
        result.TotalOffices.Should().Be(0);
        result.ActiveOffices.Should().Be(0);
        result.TotalCities.Should().Be(0);
    }

    [Test]
    public async Task GetSummaryAsync_OfficesWithWhitespaceCity_ExcludesBlankCitiesFromTotalCities()
    {
        // Arrange
        _context.Offices.AddRange(
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Office With Blank City",
                Address = "Addr 1",
                City = "   ",
                Latitude = -7.35m,
                Longitude = 110.50m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Semarang Hub",
                Address = "Addr 2",
                City = "Semarang",
                Latitude = -6.96m,
                Longitude = 110.33m,
                IsActive = true
            });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetSummaryAsync();

        // Assert
        result.TotalOffices.Should().Be(2);
        result.ActiveOffices.Should().Be(2);
        result.TotalCities.Should().Be(1);
    }

    [Test]
    public async Task ExistsByNameAsync_MatchingNameDifferentCaseAndWhitespace_ReturnsTrue()
    {
        // Arrange
        _context.Offices.Add(new Office
        {
            Id = Guid.NewGuid(),
            Name = "PT. Formulatrix Indonesia Salatiga",
            Address = "Jl. Soekarno Hatta No.121",
            City = "Salatiga",
            Latitude = -7.36m,
            Longitude = 110.51m,
            IsActive = true
        });
        await _context.SaveChangesAsync();

        // Act
        var exists = await _repository.ExistsByNameAsync("  pt. formulatrix indonesia salatiga  ");

        // Assert
        exists.Should().BeTrue();
    }

    [Test]
    public async Task ExistsByNameAsync_NonExistentName_ReturnsFalse()
    {
        // Arrange
        _context.Offices.Add(new Office
        {
            Id = Guid.NewGuid(),
            Name = "PT. Formulatrix Indonesia Salatiga",
            Address = "Jl. Soekarno Hatta No.121",
            City = "Salatiga",
            Latitude = -7.36m,
            Longitude = 110.51m,
            IsActive = true
        });
        await _context.SaveChangesAsync();

        // Act
        var exists = await _repository.ExistsByNameAsync("Bandung Innovation Lab");

        // Assert
        exists.Should().BeFalse();
    }

    [Test]
    public async Task AddAsync_ValidOffice_PersistsOfficeToDatabase()
    {
        // Arrange
        var office = new Office
        {
            Id = Guid.NewGuid(),
            Name = "Formulatrix Yogyakarta Hub",
            Address = "Jl. Kaliurang KM 7, Sleman",
            City = "Yogyakarta",
            Latitude = -7.752411m,
            Longitude = 110.391285m,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // Act
        await _repository.AddAsync(office);

        // Assert
        var saved = await _context.Offices.AsNoTracking().FirstOrDefaultAsync(o => o.Id == office.Id);
        saved.Should().NotBeNull();
        saved!.Name.Should().Be("Formulatrix Yogyakarta Hub");
        saved.Address.Should().Be("Jl. Kaliurang KM 7, Sleman");
        saved.City.Should().Be("Yogyakarta");
        saved.Latitude.Should().Be(-7.752411m);
        saved.Longitude.Should().Be(110.391285m);
        saved.IsActive.Should().BeTrue();
    }

    [Test]
    public async Task AddAsync_OfficeWithKostDistances_PersistsOfficeAndDistancesAtomically()
    {
        // Arrange
        var kostId = Guid.NewGuid();
        _context.KostProperties.Add(new KostProperty
        {
            Id = kostId,
            Name = "Kost Sleman",
            Address = "Jl. Kaliurang",
            Latitude = -7.755000m,
            Longitude = 110.392000m,
            ContactNumber = "6281111111111"
        });
        await _context.SaveChangesAsync();

        var officeId = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var office = new Office
        {
            Id = officeId,
            Name = "Formulatrix Yogyakarta Hub",
            Address = "Jl. Kaliurang KM 7, Sleman",
            City = "Yogyakarta",
            Latitude = -7.752411m,
            Longitude = 110.391285m,
            IsActive = true,
            CreatedAt = now,
            KostOfficeDistances =
            [
                new KostOfficeDistance
                {
                    KostId = kostId,
                    OfficeId = officeId,
                    DistanceMeters = 298,
                    UpdatedAt = now
                }
            ]
        };

        // Act
        await _repository.AddAsync(office);
        _context.ChangeTracker.Clear();

        // Assert
        var savedOffice = await _context.Offices
            .AsNoTracking()
            .Include(o => o.KostOfficeDistances)
            .FirstOrDefaultAsync(o => o.Id == officeId);

        savedOffice.Should().NotBeNull();
        savedOffice!.KostOfficeDistances.Should().ContainSingle();
        savedOffice.KostOfficeDistances.Single().KostId.Should().Be(kostId);
        savedOffice.KostOfficeDistances.Single().DistanceMeters.Should().Be(298);
    }

    [Test]
    public async Task GetByIdAsync_OfficeExists_ReturnsOffice()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        _context.Offices.Add(new Office
        {
            Id = officeId,
            Name = "Salatiga Office",
            Address = "Jl. Soekarno Hatta",
            City = "Salatiga",
            Latitude = -7.36m,
            Longitude = 110.51m,
            IsActive = true
        });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(officeId);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(officeId);
        result.Name.Should().Be("Salatiga Office");
    }

    [Test]
    public async Task UpdateAsync_WithRecalculatedDistances_UpdatesOfficeAndUpsertsDistancesAtomically()
    {
        // Arrange
        var kost1Id = Guid.NewGuid();
        var kost2Id = Guid.NewGuid();
        _context.KostProperties.AddRange(
            new KostProperty
            {
                Id = kost1Id,
                Name = "Kost 1",
                Address = "Addr 1",
                Latitude = -7.36m,
                Longitude = 110.51m,
                ContactNumber = "6281111111111"
            },
            new KostProperty
            {
                Id = kost2Id,
                Name = "Kost 2",
                Address = "Addr 2",
                Latitude = -7.37m,
                Longitude = 110.52m,
                ContactNumber = "6282222222222"
            });

        var officeId = Guid.NewGuid();
        var createdAt = new DateTime(2026, 11, 10, 8, 0, 0, DateTimeKind.Utc);
        _context.Offices.Add(new Office
        {
            Id = officeId,
            Name = "Old Name",
            Address = "Old Addr",
            City = "Salatiga",
            Latitude = -7.36m,
            Longitude = 110.51m,
            IsActive = false,
            CreatedAt = createdAt,
            KostOfficeDistances =
            [
                new KostOfficeDistance
                {
                    KostId = kost1Id,
                    OfficeId = officeId,
                    DistanceMeters = 100,
                    UpdatedAt = createdAt
                }
            ]
        });
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var updatedAt = new DateTime(2026, 11, 12, 10, 0, 0, DateTimeKind.Utc);
        var updatedOffice = new Office
        {
            Id = officeId,
            Name = "New Name",
            Address = "New Addr",
            City = "Semarang",
            Latitude = -6.96m,
            Longitude = 110.33m,
            IsActive = true,
            CreatedAt = createdAt,
            UpdatedAt = updatedAt
        };

        var recalculatedDistances = new[]
        {
            new KostOfficeDistance
            {
                KostId = kost1Id,
                OfficeId = officeId,
                DistanceMeters = 450,
                UpdatedAt = updatedAt
            },
            new KostOfficeDistance
            {
                KostId = kost2Id,
                OfficeId = officeId,
                DistanceMeters = 900,
                UpdatedAt = updatedAt
            }
        };

        // Act
        var updated = await _repository.UpdateAsync(updatedOffice, recalculatedDistances);
        _context.ChangeTracker.Clear();

        // Assert
        updated.Should().BeTrue();
        var saved = await _context.Offices
            .AsNoTracking()
            .Include(o => o.KostOfficeDistances)
            .FirstOrDefaultAsync(o => o.Id == officeId);

        saved.Should().NotBeNull();
        saved!.Name.Should().Be("New Name");
        saved.Address.Should().Be("New Addr");
        saved.City.Should().Be("Semarang");
        saved.Latitude.Should().Be(-6.96m);
        saved.Longitude.Should().Be(110.33m);
        saved.IsActive.Should().BeTrue();
        saved.UpdatedAt.Should().Be(updatedAt);
        saved.KostOfficeDistances.Should().BeEquivalentTo(new[]
        {
            new { KostId = kost1Id, OfficeId = officeId, DistanceMeters = 450 },
            new { KostId = kost2Id, OfficeId = officeId, DistanceMeters = 900 }
        });
    }

    [Test]
    public async Task UpdateAsync_NonExistentOffice_ReturnsFalse()
    {
        // Arrange
        var office = new Office { Id = Guid.NewGuid(), Name = "Missing" };

        // Act
        var updated = await _repository.UpdateAsync(office, recalculatedDistances: null);

        // Assert
        updated.Should().BeFalse();
    }

    [Test]
    public async Task SoftDeleteAsync_ExistingOffice_SetsDeletedAtAndExcludesFromQueries()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var deletedAt = new DateTime(2026, 11, 12, 10, 0, 0, DateTimeKind.Utc);
        _context.Offices.Add(new Office
        {
            Id = officeId,
            Name = "To Delete",
            Address = "Addr",
            City = "Salatiga",
            Latitude = -7.35m,
            Longitude = 110.50m,
            IsActive = true
        });
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        var deleted = await _repository.SoftDeleteAsync(officeId, deletedAt);
        _context.ChangeTracker.Clear();

        // Assert
        deleted.Should().BeTrue();

        var activeQueryResult = await _repository.GetByIdAsync(officeId);
        activeQueryResult.Should().BeNull();

        var rawEntity = await _context.Offices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == officeId);

        rawEntity.Should().NotBeNull();
        rawEntity!.DeletedAt.Should().Be(deletedAt);
        rawEntity.UpdatedAt.Should().Be(deletedAt);
    }

    [Test]
    public async Task SoftDeleteAsync_NonExistentOrAlreadyDeletedOffice_ReturnsFalse()
    {
        // Arrange
        var missingId = Guid.NewGuid();
        var alreadyDeletedId = Guid.NewGuid();
        _context.Offices.Add(new Office
        {
            Id = alreadyDeletedId,
            Name = "Already Deleted",
            Address = "Addr",
            City = "Salatiga",
            Latitude = -7.35m,
            Longitude = 110.50m,
            IsActive = true,
            DeletedAt = DateTime.UtcNow.AddDays(-1)
        });
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        var missingResult = await _repository.SoftDeleteAsync(missingId, DateTime.UtcNow);
        var alreadyDeletedResult = await _repository.SoftDeleteAsync(alreadyDeletedId, DateTime.UtcNow);

        // Assert
        missingResult.Should().BeFalse();
        alreadyDeletedResult.Should().BeFalse();
    }

    [Test]
    public async Task GetAllAsync_SoftDeletedOffice_IsExcludedFromResults()
    {
        // Arrange
        _context.Offices.AddRange(
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Active Office",
                Address = "Addr 1",
                City = "Salatiga",
                Latitude = -7.35m,
                Longitude = 110.50m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Deleted Office",
                Address = "Addr 2",
                City = "Semarang",
                Latitude = -6.96m,
                Longitude = 110.33m,
                IsActive = true,
                DeletedAt = DateTime.UtcNow
            });
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().ContainSingle();
        result[0].Name.Should().Be("Active Office");
    }

    [Test]
    public async Task GetSummaryAsync_SoftDeletedOffice_IsExcludedFromCounts()
    {
        // Arrange
        _context.Offices.AddRange(
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Active Office",
                Address = "Addr 1",
                City = "Salatiga",
                Latitude = -7.35m,
                Longitude = 110.50m,
                IsActive = true
            },
            new Office
            {
                Id = Guid.NewGuid(),
                Name = "Deleted Office",
                Address = "Addr 2",
                City = "Bandung",
                Latitude = -6.89m,
                Longitude = 107.58m,
                IsActive = true,
                DeletedAt = DateTime.UtcNow
            });
        await _context.SaveChangesAsync();

        // Act
        var summary = await _repository.GetSummaryAsync();

        // Assert
        summary.TotalOffices.Should().Be(1);
        summary.ActiveOffices.Should().Be(1);
        summary.TotalCities.Should().Be(1);
    }

    [Test]
    public async Task ExistsByNameAsync_SoftDeletedOfficeWithSameName_ReturnsFalse()
    {
        // Arrange
        _context.Offices.Add(new Office
        {
            Id = Guid.NewGuid(),
            Name = "Deleted Office",
            Address = "Addr",
            City = "Salatiga",
            Latitude = -7.35m,
            Longitude = 110.50m,
            IsActive = true,
            DeletedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        // Act
        var exists = await _repository.ExistsByNameAsync("Deleted Office");

        // Assert
        exists.Should().BeFalse();
    }

    [Test]
    public async Task GetByIdIncludingDeletedAsync_SoftDeletedOffice_ReturnsOffice()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        _context.Offices.Add(new Office
        {
            Id = officeId,
            Name = "Deleted Office",
            Address = "Addr",
            City = "Salatiga",
            Latitude = -7.35m,
            Longitude = 110.50m,
            IsActive = true,
            DeletedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        var result = await _repository.GetByIdIncludingDeletedAsync(officeId);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(officeId);
        result.DeletedAt.Should().NotBeNull();
    }

    [Test]
    public async Task RestoreAsync_SoftDeletedOffice_ClearsDeletedAtAndSyncsDistances()
    {
        // Arrange
        var officeId = Guid.NewGuid();
        var kostId = Guid.NewGuid();
        var restoredAt = new DateTime(2026, 11, 12, 12, 0, 0, DateTimeKind.Utc);

        _context.KostProperties.Add(new KostProperty
        {
            Id = kostId,
            Name = "Kost Test",
            Description = "Desc",
            Address = "Addr",
            Latitude = -7.35m,
            Longitude = 110.50m,
            BasePriceMonthly = 1000000m,
            ContactName = "Owner",
            ContactNumber = "08123456789"
        });
        _context.Offices.Add(new Office
        {
            Id = officeId,
            Name = "Restorable Office",
            Address = "Addr",
            City = "Salatiga",
            Latitude = -7.36m,
            Longitude = 110.51m,
            IsActive = true,
            DeletedAt = DateTime.UtcNow.AddDays(-1)
        });
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var recalculatedDistances = new List<KostOfficeDistance>
        {
            new()
            {
                KostId = kostId,
                OfficeId = officeId,
                DistanceMeters = 1200,
                UpdatedAt = restoredAt
            }
        };

        // Act
        var restored = await _repository.RestoreAsync(officeId, restoredAt, recalculatedDistances);
        _context.ChangeTracker.Clear();

        // Assert
        restored.Should().BeTrue();
        var saved = await _context.Offices
            .Include(o => o.KostOfficeDistances)
            .FirstOrDefaultAsync(o => o.Id == officeId);

        saved.Should().NotBeNull();
        saved!.DeletedAt.Should().BeNull();
        saved.UpdatedAt.Should().Be(restoredAt);
        saved.KostOfficeDistances.Should().ContainSingle(d => d.KostId == kostId && d.DistanceMeters == 1200);
    }

    [Test]
    public async Task RestoreAsync_NonDeletedOrMissingOffice_ReturnsFalse()
    {
        // Arrange
        var activeId = Guid.NewGuid();
        _context.Offices.Add(new Office
        {
            Id = activeId,
            Name = "Active Office",
            Address = "Addr",
            City = "Salatiga",
            Latitude = -7.35m,
            Longitude = 110.50m,
            IsActive = true
        });
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        var activeResult = await _repository.RestoreAsync(activeId, DateTime.UtcNow, null);
        var missingResult = await _repository.RestoreAsync(Guid.NewGuid(), DateTime.UtcNow, null);

        // Assert
        activeResult.Should().BeFalse();
        missingResult.Should().BeFalse();
    }
}
