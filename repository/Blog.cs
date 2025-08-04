using blogweb.model;
namespace blogweb.repository;

public class BlogData
{
    public static List<Blog> Blogs = new List<Blog>
    {
        new Blog{ Id = 1, Name = "eem", Description = "billion dollar brand" },
        new Blog{ Id = 2, Name = "eempire", Description = "multi task handle" },
        new Blog{ Id = 3, Name = "eem sub", Description = "creative zone" },
    };
}
