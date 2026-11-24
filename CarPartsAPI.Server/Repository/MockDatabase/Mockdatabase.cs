using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model;

namespace CarPartsAPI.Server.Repository.MockDatabase
{
    internal class Mockdatabase
    {
        public static List<Post> PostsList { get; set; } = new List<Post>();

        public void AddPost(Post post)
        {
            PostsList.Add(post);
        }
        public List<Post> GetPosts()
        {
            return PostsList;
        }
    }
}
