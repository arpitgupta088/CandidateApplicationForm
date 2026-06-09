using CandidateApplicationAPI.Models;
using CandidateApplicationAPI.Repository;

namespace CandidateApplicationAPI.Supervisor
{
    public class CandidateSupervisor : ICandidateSupervisor
    {
        private readonly ICandidateRepository _candidateRepository;

        public CandidateSupervisor(ICandidateRepository candidateRepository)
        {
            _candidateRepository = candidateRepository;
        }

        public async Task<List<Candidate>> GetAllAsync() => await _candidateRepository.GetAllAsync();

        public async Task<Candidate?> GetByEmailAsync(string email)
        {
            return await _candidateRepository.GetByEmailAsync(email);          // '=>' ki jagah 'return' krke bhi likh skte hain
        }

        public async Task AddAsync(Candidate candidate) =>
            await _candidateRepository.AddAsync(candidate);
    }
}
