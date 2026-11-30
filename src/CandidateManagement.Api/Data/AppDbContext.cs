using CandidateManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CandidateManagement.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Candidate> Candidates => Set<Candidate>();
}
