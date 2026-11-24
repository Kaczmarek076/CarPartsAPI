using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model;
using CarPartsAPI.Server.Repository.MockDatabase;

namespace CarPartsAPI.Server.Repository.PostRepository
{
    internal class PostRepository : IPostRepository
    {
        private readonly Mockdatabase? _postDatabase = new Mockdatabase();
        public void AddPost(Post post)
        {
            _postDatabase.AddPost(post);
        }

        public List<Post> GetPosts()
        {
            return _postDatabase.GetPosts();
        }
    }
}
