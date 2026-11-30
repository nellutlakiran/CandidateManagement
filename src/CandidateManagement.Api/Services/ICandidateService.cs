using CandidateManagement.Api.Models;

namespace CandidateManagement.Api.Services;

public interface ICandidateService
{
    Task<List<Candidate>> GetAllAsync();
    Task<Candidate?> GetByIdAsync(int id);
    Task<Candidate> CreateAsync(Candidate candidate);
    Task<bool> UpdateAsync(int id, Candidate candidate);
    Task<bool> DeleteAsync(int id);
}
