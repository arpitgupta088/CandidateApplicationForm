using CandidateApplicationAPI.Models;
using CandidateApplicationAPI.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Security.Cryptography.X509Certificates;

namespace CandidateApplicationAPI.Repository
{
    public class CandidateRepository : ICandidateRepository
    {
        private readonly IMongoCollection<Candidate> _candidateCollection;
        public CandidateRepository(IOptions<MongoDbSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _candidateCollection = mongoDatabase.GetCollection<Candidate>(mongoDbSettings.Value.CollectionName);
        }

        //to fetch all candidates
        public async Task<List<Candidate>> GetAllAsync() => await _candidateCollection.Find(_ => true).ToListAsync();

        //unique email check krne ke liye
        public async Task<Candidate?> GetByEmailAsync(string email) => 
            await _candidateCollection.Find(x => x.Email == email).FirstOrDefaultAsync();

        //to add new candidate
        public async Task AddAsync(Candidate candidate) =>
            await _candidateCollection.InsertOneAsync(candidate);
    }
}
