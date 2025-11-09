using System;
using Microsoft.AspNetCore.Mvc;
using FinalLabWeb.Models;
using FinalLabWeb.Services;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace FinalLabWeb.Controllers
{
    public class StaffsController : Controller
    {
        private readonly IStaffService _service;
        private readonly IWebHostEnvironment _env;

        public StaffsController(IStaffService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        public IActionResult Index()
        {
            var all = _service.GetAll();
            return View(all);
        }

        public IActionResult Details(Guid id)
        {
            var staff = _service.GetById(id);
            if (staff == null) return NotFound();
            return View(staff);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Staff staff, IFormFile photo)
        {
            if (!ModelState.IsValid)
            {
                Console.WriteLine("⚠️ ModelState invalid:");
                foreach (var kv in ModelState)
                {
                    foreach (var err in kv.Value.Errors)
                        Console.WriteLine($"{kv.Key}: {err.ErrorMessage}");
                }
                return View(staff);
            }

            if (photo != null && photo.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await photo.CopyToAsync(stream);
                staff.PhotoFileName = $"/uploads/{fileName}";
            }

            try
            {
                _service.Create(staff);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(staff);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public IActionResult Edit(Guid id)
        {
            var staff = _service.GetById(id);
            if (staff == null) return NotFound();
            return View(staff);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Staff staff, IFormFile? photo)
        {
            var existing = _service.GetById(id);
            if (existing == null) return NotFound();

            // Xoá lỗi “photo required” sinh ra bởi binder (nếu có)
            ModelState.Remove("photo");

            // Đảm bảo update đúng bản ghi
            staff.Id = id;

            // Không upload ảnh mới -> giữ ảnh cũ
            if (photo == null || photo.Length == 0)
            {
                staff.PhotoFileName = existing.PhotoFileName;
            }
            else
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await photo.CopyToAsync(stream);
                staff.PhotoFileName = $"/uploads/{fileName}";
            }

            if (!ModelState.IsValid) return View(staff);

            _service.Update(staff);
            return RedirectToAction(nameof(Index));
        }


        // GET: Staffs/Delete/5
        public IActionResult Delete(Guid id)
        {
            var staff = _service.GetById(id);
            if (staff == null) return NotFound();
            return View(staff);
        }

        // POST: Staffs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }

    }
}
