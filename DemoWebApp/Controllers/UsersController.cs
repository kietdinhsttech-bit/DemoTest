using DemoWebApp.Models;
using DemoWebApp.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

public class UserController : Controller
{
    private readonly UserAppService _service;

    public UserController(UserAppService service)
    {
        _service = service;
    }

    // Chỉ giữ 1 Index để tránh trùng lặp, hỗ trợ phân trang
    public async Task<IActionResult> Index(string q = "", int page = 1)
    {
        int pageSize = 10;
        var model = await _service.GetPagedAsync(page, pageSize, q);
        ViewBag.CurrentFilter = q;

        return View(model);
    }

    // Create
    public IActionResult Create()
    {
        var model = new UserRequest
        {
            Id = Guid.NewGuid().ToString().Substring(0, 8) // sinh ngẫu nhiên 8 ký tự
        };
        ViewBag.GenderOptions = new List<SelectListItem>
        {
            new SelectListItem { Value = "", Text = "Chọn giới tính" },
            new SelectListItem { Value = "Nam", Text = "Nam" },
            new SelectListItem { Value = "Nữ", Text = "Nữ" },
            new SelectListItem { Value = "Khác", Text = "Khác" }
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(UserRequest request)
    {
        if (!ModelState.IsValid)
            return View(request);

        // Nếu Id rỗng hoặc quá dài, xử lý
        if (string.IsNullOrWhiteSpace(request.Id))
            request.Id = Guid.NewGuid().ToString().Substring(0, 8);
        if (request.Id.Length > 8)
            request.Id = request.Id.Substring(0, 8);

        await _service.CreateAsync(request);
        return RedirectToAction("Index");
    }

    // Edit
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _service.GetByIdAsync(id);
        if (user == null) return NotFound();

        var model = new UserRequest
        {
            FullName = user.FullName,
            BirthDate = user.BirthDate,
            Gender = user.Gender,
            Email = user.Email,
            Phone = user.Phone,
            Address = user.Address
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(string id, UserRequest request)
    {
        if (!ModelState.IsValid)
            return View(request);

        await _service.UpdateAsync(id, request);
        return RedirectToAction("Index");
    }

    // Delete
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _service.GetByIdAsync(id);
        if (user == null) return NotFound();

        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirm(string id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction("Index");
    }
}
