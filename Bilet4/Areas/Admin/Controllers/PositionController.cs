using System.Diagnostics.CodeAnalysis;
using Bilet4.Areas.Admin.ViewModels.Position;
using Bilet4.DAL;
using Bilet4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Bilet4.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public PositionController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IActionResult> Index()
        {
            var positions= await _appDbContext.Position.ToListAsync();
            return View(positions);
        }


        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreatePositionVM positionVm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            Position position = new Position()
            {           
                Name = positionVm.Name,
            };

            await _appDbContext.AddAsync(position);
            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int? id)
        {
            if(id== null || id<1)
            {
                return BadRequest();
            }
            var position = await _appDbContext.Position.FirstOrDefaultAsync(p=>p.Id==id);

            if (position == null)
            {
                return NotFound();
            }

            UpdatePositionVM positionVM = new UpdatePositionVM()
            {
                Name=position.Name
            };
            return View(positionVM);

        }


        [HttpPost]
        public async Task<IActionResult> Update(int? id ,UpdatePositionVM positionVm)
        {
            
            var dbposition = await _appDbContext.Position.FirstOrDefaultAsync(p=> p.Id==id);
            
            if (dbposition == null)
                return NotFound();

            dbposition.Name = positionVm.Name;

            await _appDbContext.SaveChangesAsync();


            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Detail(int id)
        {

            var position = await _appDbContext.Position.Include(p => p.Members).FirstOrDefaultAsync(p=>p.Id==id);

            if (position == null)
                return NotFound();


            return View(position);
        }


        public async Task<IActionResult> Delete(int id)
        {
            

            var position = await _appDbContext.Position.FindAsync(id);        

            if(position == null)
            {
                return NotFound();
            }

            _appDbContext.Position.Remove(position);
            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }


    }
}
