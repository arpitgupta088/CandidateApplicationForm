using CandidateApplicationAPI.Models;
namespace CandidateApplicationAPI.Supervisor
{
    public interface ICandidateSupervisor
    {
        Task<List<Candidate>> GetAllAsync();
        Task<Candidate?> GetByEmailAsync(string email);
        Task AddAsync(Candidate candidate);
    }
}
