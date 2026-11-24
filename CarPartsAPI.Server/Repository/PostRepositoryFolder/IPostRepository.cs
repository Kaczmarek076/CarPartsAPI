using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Server.Repository.PostRepository
{
    internal interface IPostRepository
    {
        public void AddPost(Model.Post post);

        public List<Model.Post> GetPosts();
    }
}
