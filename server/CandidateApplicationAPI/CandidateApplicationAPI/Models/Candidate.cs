using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CandidateApplicationAPI.Models
{
    public class Candidate
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set;  }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Location {  get; set; } = null!;

        //File upload ke path store krne k liye string
        public string? ProfilePhoto { get; set; }
        public string? ResumeFile { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
