using CarPartsAPI.Domain.Entities;
using MongoDB.Bson.Serialization;


namespace CarPartsAPI.Infrastructure.Persistence
{
    public static class MongoMappings
    {

        private static bool _isInitialized = false;

        public static void Initialize()
        {
            if (_isInitialized)
                return;
            _isInitialized = true;


            BsonClassMap.RegisterClassMap<Post>(cm =>
            {
                cm.AutoMap();
                cm.SetIdMember(cm.GetMemberMap(p => p._Id));
            });

            BsonClassMap.RegisterClassMap<Employee>(cm =>
            {
                cm.AutoMap();
                cm.SetIdMember(cm.GetMemberMap(e => e._Id));
            });
            BsonClassMap.RegisterClassMap<YearlyStatistics>(cm =>
            {
                cm.AutoMap();
                cm.SetIdMember(cm.GetMemberMap(s => s._Year));
            });


        }
    }
}
