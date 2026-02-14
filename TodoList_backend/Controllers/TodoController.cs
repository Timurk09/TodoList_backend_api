using Microsoft.AspNetCore.Mvc;
using TodoList.Data;
using TodoList.Models;

namespace TodoList.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly AppDbContext _context;
    public TodoController(AppDbContext context) => _context = context;
    [HttpGet] public IActionResult GetAll() { return Ok(_context.TodoItems.ToList()); }
    [HttpGet("{id}")] public IActionResult Get(int id)
    {
        if(_context.TodoItems.Find(id) == null) return NotFound();
        return Ok(_context.TodoItems.Find(id));
    }

    [HttpPost]
    public IActionResult Create([FromBody] TodoItem item)
    {
        _context.TodoItems.Add(item);
        _context.SaveChanges();
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] TodoItem item)
    {
        var existingItem = _context.TodoItems.Find(id);
        if(existingItem == null) return NotFound();
        existingItem.IsDone = item.IsDone;
        existingItem.Text = item.Text;
        _context.SaveChanges();
        return Ok(existingItem);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deletedItem = _context.TodoItems.Find(id);
        if(deletedItem == null) return NotFound();
        _context.TodoItems.Remove(deletedItem);
        _context.SaveChanges();
        return NoContent(); 
    }
}