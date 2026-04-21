using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Exer4.Models;

public class AgentsController : Controller
{
    private readonly SaleDbContext _context;

    public AgentsController(SaleDbContext context)
    {
        _context = context;
    }

    // GET: AGENTS
    public async Task<IActionResult> Index()
    {
        // Dùng .Include để ép EF Core móc sang bảng Orders mang dữ liệu về
        var agents = await _context.Agents
            .Include(a => a.Orders)
            .ToListAsync();

        return View(agents);
    }

    // GET: AGENTS/Details/5
    public async Task<IActionResult> Details(int? id) // Đổi thành id
    {
        if (id == null)
        {
            return NotFound();
        }

        var agent = await _context.Agents
            .FirstOrDefaultAsync(m => m.AgentId == id);
        if (agent == null)
        {
            return NotFound();
        }

        return View(agent);
    }

    // GET: AGENTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: AGENTS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AgentId,AgentName,Address")] Agent agent)
    {
        // Gỡ bỏ kiểm tra lỗi cho thuộc tính Orders
        ModelState.Remove("Orders");

        if (ModelState.IsValid)
        {
            _context.Add(agent);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(agent);
    }

    // GET: AGENTS/Edit/5
    public async Task<IActionResult> Edit(int? id) // Đổi thành id
    {
        if (id == null)
        {
            return NotFound();
        }

        var agent = await _context.Agents.FindAsync(id);
        if (agent == null)
        {
            return NotFound();
        }
        return View(agent);
    }

    // POST: AGENTS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("AgentId,AgentName,Address")] Agent agent) // Đổi thành id
    {
        if (id != agent.AgentId)
        {
            return NotFound();
        }

        // Gỡ bỏ kiểm tra lỗi cho thuộc tính Orders
        ModelState.Remove("Orders");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(agent);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AgentExists(agent.AgentId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(agent);
    }

    // GET: AGENTS/Delete/5
    public async Task<IActionResult> Delete(int? id) // Đổi thành id
    {
        if (id == null)
        {
            return NotFound();
        }

        var agent = await _context.Agents
            .FirstOrDefaultAsync(m => m.AgentId == id);
        if (agent == null)
        {
            return NotFound();
        }

        return View(agent);
    }

    // POST: AGENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) // Đổi thành id
    {
        var agent = await _context.Agents.FindAsync(id);
        if (agent != null)
        {
            _context.Agents.Remove(agent);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AgentExists(int id) // Đổi thành id
    {
        return _context.Agents.Any(e => e.AgentId == id);
    }
}