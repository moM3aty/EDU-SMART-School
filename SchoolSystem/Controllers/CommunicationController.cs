using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data;
using SchoolSystem.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.Controllers
{
    [Authorize]
    public class CommunicationController : Controller
    {
        private readonly SchoolContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommunicationController(SchoolContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 1. البريد الوارد
        public async Task<IActionResult> Inbox()
        {
            var userId = _userManager.GetUserId(User);
            var messages = await _context.Messages
                .Include(m => m.Sender)
                .Where(m => m.ReceiverId == userId)
                .OrderByDescending(m => m.SentDate)
                .ToListAsync();

            return View(messages);
        }

        // 2. إنشاء رسالة جديدة
        public IActionResult Compose()
        {
            // للتسهيل: سنعرض قائمة بكل المستخدمين (في الواقع العملي يجب فلترتها)
            ViewData["ReceiverId"] = new SelectList(_context.Users, "Id", "Email");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Compose(Message message)
        {
            // تعيين المرسل تلقائياً
            message.SenderId = _userManager.GetUserId(User);
            message.SentDate = DateTime.Now;
            message.IsRead = false;

            // إزالة التحقق من Sender و Receiver Navigation Properties
            ModelState.Remove("Sender");
            ModelState.Remove("Receiver");

            if (ModelState.IsValid)
            {
                _context.Add(message);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Inbox));
            }
            ViewData["ReceiverId"] = new SelectList(_context.Users, "Id", "Email", message.ReceiverId);
            return View(message);
        }

        // 3. التقويم المدرسي
        public async Task<IActionResult> Calendar()
        {
            var events = await _context.SchoolEvents
                .OrderBy(e => e.StartDate)
                .ToListAsync();
            return View(events);
        }

        // صفحة قراءة الرسالة
        public async Task<IActionResult> Read(int id)
        {
            var userId = _userManager.GetUserId(User);
            var message = await _context.Messages
                .Include(m => m.Sender)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (message == null) return NotFound();

            // التحقق من الصلاحية (هل المستخدم هو المستلم أو المرسل؟)
            if (message.ReceiverId != userId && message.SenderId != userId)
            {
                return Forbid();
            }

            // تحديث حالة القراءة
            if (message.ReceiverId == userId && !message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            return View(message);
        }
    }
}