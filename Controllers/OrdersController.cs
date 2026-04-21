
using Exer4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class OrdersController : Controller
{
    private readonly SaleDbContext _context;

    public OrdersController(SaleDbContext context)
    {
        _context = context;
    }

    // GET: ORDERS
    public async Task<IActionResult> Index()
    {
        // Lấy Đơn hàng KÈM THEO thông tin Đại lý (để in ra tên thay vì số ID)
        var saleDbContext = _context.Orders.Include(o => o.Agent);
        return View(await saleDbContext.ToListAsync());
    }

    // GET: ORDERS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .Include(o => o.Agent) // Lấy thông tin Đại lý
            .Include(o => o.OrderDetails) // THÊM: Lấy danh sách Chi tiết đơn hàng
                .ThenInclude(od => od.Item) // THÊM: Từ Chi tiết móc sang lấy luôn thông tin Sản phẩm
            .FirstOrDefaultAsync(m => m.OrderId == id);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    // GET: ORDERS/Create
    public IActionResult Create()
    {
        // Cung cấp danh sách Đại Lý và Sản Phẩm cho Giao diện
        ViewData["AgentId"] = new SelectList(_context.Agents, "AgentId", "AgentName");
        ViewData["ItemId"] = new SelectList(_context.Items, "ItemId", "ItemName");
        return View();
    }

    // POST: ORDERS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    // POST: Orders/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    // Tham số phải khớp chính xác với thẻ name="..." trong file HTML
    public async Task<IActionResult> Create(int AgentId, List<OrderDetail> details)
    {
        // 1. Tạo Đơn hàng mới (Order)
        var newOrder = new Order
        {
            AgentId = AgentId,
            OrderDate = DateTime.Now // Tự động lấy giờ hiện tại
        };

        _context.Orders.Add(newOrder);
        await _context.SaveChangesAsync(); // Lưu để SQL Server sinh ra OrderId

        // 2. Kiểm tra xem người dùng có chọn sản phẩm nào không
        if (details != null && details.Count > 0)
        {
            // Lặp qua từng món hàng được gửi lên từ Form
            foreach (var item in details)
            {
                // Gắn mã đơn hàng vừa tạo cho từng món chi tiết
                item.OrderId = newOrder.OrderId;

                // Lấy giá trị UnitAmount (tùy chọn: bạn có thể truy vấn bảng Item để lấy giá gốc)
                // Ở đây mình tạm để 0 hoặc lấy từ form nếu có

                _context.OrderDetails.Add(item);
            }
            // Lưu toàn bộ chi tiết đơn hàng xuống Database
            await _context.SaveChangesAsync();
        }

        // 3. Lưu xong thì đá về trang Danh sách đơn hàng
        return RedirectToAction(nameof(Index));
    }

    // GET: ORDERS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }
        return View(order);
    }

    // POST: ORDERS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("OrderId,OrderDate,AgentId")] Order order)
    {
        if (id != order.OrderId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(order);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(order.OrderId))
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
        return View(order);
    }

    // GET: ORDERS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // THÊM .Include(o => o.Agent) VÀO ĐÂY NỮA
        var order = await _context.Orders
            .Include(o => o.Agent)
            .FirstOrDefaultAsync(m => m.OrderId == id);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    // POST: ORDERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order != null)
        {
            _context.Orders.Remove(order);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool OrderExists(int? orderid)
    {
        return _context.Orders.Any(e => e.OrderId == orderid);
    }
}
