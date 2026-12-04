namespace CarPartsAPI.Server.Repository
{
    public class MongoOptions
    {
        public const string SectionName = "Mongo";

        public string ConnectionString { get; set; } = "";
        public string DatabaseName { get; set; } = "";
    }
}
