using CarPartsAPI.Server.Model.User;
using CarPartsAPI.Server.Model.Users;

namespace CarPartsAPI.Server.Repository.LoginRepository
{
    internal interface ILoginRepository
    {
       
        public Task<Employee?> LoginSuccesfull(EmployeeCredentials credentials);
    }
}
