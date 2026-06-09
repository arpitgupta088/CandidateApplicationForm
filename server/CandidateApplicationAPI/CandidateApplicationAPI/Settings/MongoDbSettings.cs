namespace CandidateApplicationAPI.Settings
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;
        public string CollectionName { get; set; } = null!;  
        // null! is null forgiving operator - tells that this property will be initialized later
    }
}
