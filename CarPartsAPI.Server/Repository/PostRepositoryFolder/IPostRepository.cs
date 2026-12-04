using CarPartsAPI.Server.Model.Posts;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Server.Repository.PostRepository
    {
        internal interface IPostRepository
        {
            public Task AddPost(Post post);

            Task<List<Post>> GetPosts();
        }
    }
