using System.Linq;
using Furni101.APP.Contexts;
using Furni101.APP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Furni101.APP.Controllers;

public class BlogController : Controller
{
    private readonly FurniDbContext _context;

    public BlogController(FurniDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var blogs = await _context.Blogs.Include(x => x.Employee).ToListAsync();
        return View(blogs);
    }
    public IActionResult Create()
    {
        ViewBag.Employees = _context.Employees.ToList();
        return View();

    }
    [HttpPost]
    public async Task<IActionResult> Create(Blog blog)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Employees = _context.Employees.ToList();
            return View();
        }
        blog.postDate = DateTime.Now;
        _context.Blogs.Add(blog);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
    public async Task<IActionResult>Update(int id)
    {
        var blog=await _context.Blogs.FindAsync(id);
        ViewBag.Employees = _context.Employees.ToList();
        return View(blog);
    }
    public async Task <IActionResult>Delete(int id)
    {
        var blog = await _context.Blogs.FindAsync(id);
        _context.Blogs.Remove(blog);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }
}
