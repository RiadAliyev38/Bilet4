using Bilet4.DAL;
using Bilet4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet4.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public MemberController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }


        public async Task<IActionResult> Index()
        {
            var members = await _appDbContext.Members.ToListAsync();
            return View(members);
        }


        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(Member member)
        {
            if (!ModelState.IsValid)
            {
                return View(member);
            }



            await _appDbContext.AddAsync(member);
            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var member = await _appDbContext.Members.FindAsync(id);

            if (member == null)
            {
                return NotFound();
            }

            return View(member);

        }


        [HttpPost]
        public async Task<IActionResult> Update(Member member)
        {

            var dbMember = await _appDbContext.Members.FindAsync(member.Id);

            if (dbMember == null)
                return NotFound();

            dbMember.Fullname = member.Fullname;
            dbMember.Image = member.Image;
            dbMember.Position = member.Position;



            await _appDbContext.SaveChangesAsync();


            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Detail(int id)
        {

            var member = await _appDbContext.Members.FirstOrDefaultAsync(m => m.Id == id);

            if (member == null)
                return NotFound();


            return View(member);
        }


        public async Task<IActionResult> Delete(int id)
        {

            var member = await _appDbContext.Members.FindAsync(id);

            if (member == null)
            {
                return NotFound();
            }

            _appDbContext.Members.Remove(member);
            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
