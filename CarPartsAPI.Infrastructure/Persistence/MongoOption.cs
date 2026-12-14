namespace CarPartsAPI.Infrastructure.Persistence
{
    /// <summary>
    /// Configuration settings for the MongoDB connection, bound from the "Mongo" configuration section.
    /// </summary>
    public class MongoOptions
    {
        /// <summary>
        /// The name of the configuration section these options are read from.
        /// </summary>
        public const string SectionName = "Mongo";

        /// <summary>
        /// The connection string used to connect to the MongoDB server.
        /// </summary>
        public string ConnectionString { get; set; } = "";

        /// <summary>
        /// The name of the database that contains the application's collections.
        /// </summary>
        public string DatabaseName { get; set; } = "";
    }
}
