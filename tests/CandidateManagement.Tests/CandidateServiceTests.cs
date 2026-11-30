using CandidateManagement.Api.Data;
using CandidateManagement.Api.Models;
using CandidateManagement.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CandidateManagement.Tests;

public class CandidateServiceTests
{
    private static CandidateService CreateService()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new CandidateService(new AppDbContext(options));
    }

    [Fact]
    public async Task CreateAsync_SavesCandidate()
    {
        var service = CreateService();
        var candidate = await service.CreateAsync(new Candidate
        {
            Name = "Ravi", Salary = 650000, Technology = ".NET"
        });

        Assert.True(candidate.Id > 0);
        Assert.Equal("Wrong", candidate.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenMissing()
    {
        var service = CreateService();
        Assert.Null(await service.GetByIdAsync(999));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenMissing()
    {
        var service = CreateService();
        Assert.False(await service.DeleteAsync(999));
    }
}
