using System.ComponentModel.DataAnnotations;

namespace CandidateManagement.Api.Models;

public class Candidate
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 10000000)]
    public decimal Salary { get; set; }

    [Required, StringLength(80)]
    public string Technology { get; set; } = string.Empty;
}
