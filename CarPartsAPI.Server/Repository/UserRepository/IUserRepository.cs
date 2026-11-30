using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model;

namespace CarPartsAPI.Server.Repository.UserRepository
{
    internal interface IUserRepository
    {
        Task<List<Post>> GetPosts();
    }
}
