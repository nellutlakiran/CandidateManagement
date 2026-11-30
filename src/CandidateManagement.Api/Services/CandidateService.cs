using CandidateManagement.Api.Data;
using CandidateManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CandidateManagement.Api.Services;

public class CandidateService(AppDbContext db) : ICandidateService
{
    public Task<List<Candidate>> GetAllAsync() =>
        db.Candidates.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

    public Task<Candidate?> GetByIdAsync(int id) =>
        db.Candidates.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Candidate> CreateAsync(Candidate candidate)
    {
        db.Candidates.Add(candidate);
        await db.SaveChangesAsync();
        return candidate;
    }

    public async Task<bool> UpdateAsync(int id, Candidate candidate)
    {
        var existing = await db.Candidates.FindAsync(id);
        if (existing is null) return false;

        existing.Name = candidate.Name;
        existing.Salary = candidate.Salary;
        existing.Technology = candidate.Technology;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await db.Candidates.FindAsync(id);
        if (existing is null) return false;

        db.Candidates.Remove(existing);
        await db.SaveChangesAsync();
        return true;
    }
}
