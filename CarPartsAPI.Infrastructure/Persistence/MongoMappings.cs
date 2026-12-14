using CarPartsAPI.Domain.Entities;
using MongoDB.Bson.Serialization;


namespace CarPartsAPI.Infrastructure.Persistence
{
    /// <summary>
    /// Registers how domain entities are mapped to MongoDB documents.
    /// </summary>
    public static class MongoMappings
    {

        private static bool _isInitialized = false;


        /// <summary>
        /// Registers the class maps for <see cref="Post"/>, <see cref="Employee"/>,
        /// and <see cref="YearlyStatistics"/>. Must be called once at startup,
        /// before the first MongoDB operation. Later calls do nothing.
        /// </summary>
        public static void Initialize()
        {
            if (_isInitialized)
                return;
            _isInitialized = true;


            BsonClassMap.RegisterClassMap<Post>(cm =>
            {
                cm.AutoMap();
                cm.SetIdMember(cm.GetMemberMap(p => p.Id));
            });

            BsonClassMap.RegisterClassMap<Employee>(cm =>
            {
                cm.AutoMap();
                cm.SetIdMember(cm.GetMemberMap(e => e.Id));
            });
            BsonClassMap.RegisterClassMap<YearlyStatistics>(cm =>
            {
                cm.AutoMap();
                cm.SetIdMember(cm.GetMemberMap(s => s.Year));
            });


        }
    }
}
