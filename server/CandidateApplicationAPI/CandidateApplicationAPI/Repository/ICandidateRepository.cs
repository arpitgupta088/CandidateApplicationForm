using CandidateApplicationAPI.Models;

namespace CandidateApplicationAPI.Repository
{
    public interface ICandidateRepository
    {
        Task<List<Candidate>> GetAllAsync();
        Task<Candidate?>GetByEmailAsync(string email);
        Task AddAsync(Candidate candidate);
    }
}
