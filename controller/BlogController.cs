using blogweb.model;
using blogweb.repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace blogweb.controller
{

    [ApiController]
    [Route("api/blogs")]
    public class BlogController : Controller
    {

        [HttpGet]
        public IActionResult getBlogs()
        {
            return Ok(BlogData.Blogs);
        }

        [HttpPost]
        public IActionResult postBlogs(Blog blog)
        {
            BlogData.Blogs.Add(new Blog { Id = BlogData.Blogs.Count + 1, Name = blog.Name, Description = blog.Description });
            return Ok(BlogData.Blogs);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBlog(int id, Blog blog)
        {
            int blogIndex = BlogData.Blogs.FindIndex(blog => id == blog.Id);
            if (blogIndex == -1) return NotFound("Blog with id: " + id + " not found.");

            BlogData.Blogs[blogIndex] = new Blog
            {
                Id = id,
                Name = blog.Name,
                Description = blog.Description
            };

            return Ok(BlogData.Blogs[blogIndex]);

        }

        [HttpDelete("{id}")]
        public ActionResult DeleteBlog(int id)
        {
            int blogIndex = BlogData.Blogs.FindIndex(blog => blog.Id == id);
            if (blogIndex == -1) return NotFound("Blog with id " + id + " not found.");

            BlogData.Blogs.RemoveAt(blogIndex);
            return Ok("deleted blog with id: " + id);
        }
    }

}
