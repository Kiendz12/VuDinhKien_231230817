using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

// Đảm bảo VdkDbContext và VdkCatalog nằm trong cùng namespace với Controller, hoặc bạn đã dùng using cho chúng.

public class VdkCatalogController : Controller
{
    private readonly VdkDbContext _context;

    // Constructor để tiêm VdkDbContext
    public VdkCatalogController(VdkDbContext context)
    {
        _context = context;
    }

    // GET: VdkCatalog/VdkIndex (Danh sách, Yêu cầu Câu 4)
    public async Task<IActionResult> VdkIndex()
    {
        return View(await _context.VdkCatalog.ToListAsync());
    }

    //--------------------------------------------------------
    // 1. THÊM MỚI (ADD)
    //--------------------------------------------------------

    // GET: VdkCatalog/VdkAdd (Hiển thị Form)
    public IActionResult VdkAdd()
    {
        return View();
    }

    // POST: VdkCatalog/VdkAdd (Xử lý Thêm mới)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VdkAdd([Bind("vdkCateName,vdkCatePrice,vdkCateQty,vdkPicture,vdkCateActive")] VdkCatalog vdkCatalog)
    {
        if (ModelState.IsValid)
        {
            _context.Add(vdkCatalog);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(VdkIndex));
        }
        return View(vdkCatalog);
    }

    //--------------------------------------------------------
    // 2. XEM CHI TIẾT (VIEW)
    //--------------------------------------------------------

    // GET: VdkCatalog/VdkView/5
    public async Task<IActionResult> VdkView(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vdkCatalog = await _context.VdkCatalog.FirstOrDefaultAsync(m => m.vdkId == id);

        if (vdkCatalog == null)
        {
            return NotFound();
        }

        return View(vdkCatalog);
    }

    //--------------------------------------------------------
    // 3. SỬA (EDIT)
    //--------------------------------------------------------

    // GET: VdkCatalog/VdkEdit/5 (Hiển thị Form)
    public async Task<IActionResult> VdkEdit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vdkCatalog = await _context.VdkCatalog.FindAsync(id);
        if (vdkCatalog == null)
        {
            return NotFound();
        }
        return View(vdkCatalog);
    }

    // POST: VdkCatalog/VdkEdit/5 (Xử lý Sửa)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VdkEdit(int id, [Bind("vdkId,vdkCateName,vdkCatePrice,vdkCateQty,vdkPicture,vdkCateActive")] VdkCatalog vdkCatalog)
    {
        if (id != vdkCatalog.vdkId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(vdkCatalog);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.VdkCatalog.Any(e => e.vdkId == vdkCatalog.vdkId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(VdkIndex));
        }
        return View(vdkCatalog);
    }

    //--------------------------------------------------------
    // 4. XÓA (DELETE)
    //--------------------------------------------------------

    // GET: VdkCatalog/VdkDelete/5 (Hiển thị xác nhận)
    public async Task<IActionResult> VdkDelete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vdkCatalog = await _context.VdkCatalog.FirstOrDefaultAsync(m => m.vdkId == id);
        if (vdkCatalog == null)
        {
            return NotFound();
        }

        return View(vdkCatalog);
    }

    // POST: VdkCatalog/VdkDelete/5 (Thực hiện Xóa)
    [HttpPost, ActionName("VdkDelete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VdkDeleteConfirmed(int id)
    {
        var vdkCatalog = await _context.VdkCatalog.FindAsync(id);
        if (vdkCatalog != null)
        {
            _context.VdkCatalog.Remove(vdkCatalog);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(VdkIndex));
    }
}