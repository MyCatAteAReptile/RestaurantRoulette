using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantRoulette.Data;
using RestaurantRoulette.Models;
using RestaurantRoulette.Services;

namespace RestaurantRoulette.Controllers
{
    public class PlacesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPlaceParser _placeParser;
        private readonly IMapper _mapper;

        public PlacesController(
            ApplicationDbContext context, 
            UserManager<ApplicationUser> userManager, 
            IPlaceParser placeParser,
            IMapper mapper)
        {
            _context = context;
            _userManager = userManager;
            _placeParser = placeParser;
            _mapper = mapper;
        }

        // GET: Places
        public async Task<IActionResult> Index(
            string mode = "planned",
            int page = 1,
            int pageSize = 20,
            string? search = null)
        {
            ViewData["Title"] = "Места";
            ViewBag.Mode = mode;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Search = search;

            if (page < 1) page = 1;

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge(); //возможно стоит заменить на Autorize и убрать проверку

            IQueryable<Place> query = _context.Places.Include(p => p.Categories);

            query = mode switch
            {
                "planned" => query.Where(p => p.PlannedVisits.Any(v => v.UserId == user.Id)),
                "visited" => query.Where(p => p.PlaceVisits.Any(v => v.UserId == user.Id)),
                "excluded" => query.Where(p => p.ExcludedPlaces.Any(v => v.UserId == user.Id)),
                "all" => query,
                _ => query
            };

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.Name.Contains(search) ||
                    p.Description.Contains(search));
            }

            var totalCount = await query.CountAsync();

            var places = await query
                .OrderBy(p => p.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return View("Index", places);
        }

        // GET: Places/Visited
        public async Task<IActionResult> Visited()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge(); //возможно стоит заменить на Autorize и убрать проверку

            var visited = _context.PlaceVisits
                .Where(v => v.UserId == user.Id)
                .Select(v => v.Place)
                .ToList();

            ViewData["Title"] = "Visited";
            return View("List", visited);
        }

        // POST: Places/Visit
        public async Task<IActionResult> Visit(int placeId, DateTime? visitDate = null)
        {
            var user = await _userManager.GetUserAsync(User);
            //if (user == null)
            //    return Challenge();

            var newVisit = new PlaceVisit
            {
                UserId = user.Id,
                PlaceId = placeId,
                VisitDate = visitDate ?? DateTime.Now
            };
            //надо позаботиться о том, чтобы не добавлялись дублирующиеся визиты. Индекс или проверка перед добавлением
            _context.Add(newVisit);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Places", new { id = placeId });
        }

        // DELETE: Places/RemoveVisit
        public async Task<IActionResult> RemoveVisit(int placeId)
        {
            var user = await _userManager.GetUserAsync(User);
            //if (user == null)
            //    return Challenge();

            var plannedVisits = _context.PlaceVisits
                .Where(pv => pv.UserId == user.Id && pv.PlaceId == placeId);

            _context.PlaceVisits.RemoveRange(plannedVisits);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Places", new { id = placeId });
        }

        // GET: Places/Planned
        public async Task<IActionResult> Planned()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge(); //возможно стоит заменить на Autorize и убрать проверку

            var planned = _context.PlannedVisits
                .Where(v => v.UserId == user.Id)
                .Select(v => v.Place)
                .ToList();

            ViewData["Title"] = "Planned";
            return View("Places", planned);
        }

        // POST: Places/Plan
        public async Task<IActionResult> Plan(int placeId)
        {
            var user = await _userManager.GetUserAsync(User);
            //if (user == null)
            //    return Challenge();

            var newVisit = new PlannedVisit
            {
                UserId = user.Id,
                PlaceId = placeId,
            };
            //надо позаботиться о том, чтобы не добавлялись дублирующиеся визиты. Индекс или проверка перед добавлением
            _context.Add(newVisit);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Places", new { id = placeId });
        }

        // DELETE: Places/Unplan
        public async Task<IActionResult> Unplan(int placeId)
        {
            var user = await _userManager.GetUserAsync(User);
            //if (user == null)
            //    return Challenge();

            var plannedVisit = await _context.PlannedVisits
                .Where(pv => pv.UserId == user.Id && pv.PlaceId == placeId)
                .FirstOrDefaultAsync();
            //надо позаботиться о том, чтобы не добавлялись дублирующиеся визиты. Индекс или проверка перед добавлением
            _context.Remove(plannedVisit);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Places", new { id = placeId });
        }

        // GET: Places/Excluded
        public async Task<IActionResult> Excluded()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge(); //возможно стоит заменить на Autorize и убрать проверку

            var excluded = _context.ExcludedPlaces
                .Where(v => v.UserId == user.Id)
                .Select(v => v.Place)
                .ToList();

            ViewData["Title"] = "Excluded Places";
            return View("List", excluded);
        }

        // POST: Places/Exclude
        public async Task<IActionResult> Exclude(int placeId)
        {
            var user = await _userManager.GetUserAsync(User);
            //if (user == null)
            //    return Challenge();

            var newExcludedPlace = new ExcludedPlace
            {
                UserId = user.Id,
                PlaceId = placeId,
            };
            //надо позаботиться о том, чтобы не добавлялись дублирующиеся визиты. Индекс или проверка перед добавлением
            _context.Add(newExcludedPlace);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Places", new { id = placeId });
        }

        // DELETE: Places/Unexclude
        public async Task<IActionResult> Unexclude(int placeId)
        {
            var user = await _userManager.GetUserAsync(User);
            //if (user == null)
            //    return Challenge();

            var excludedPlace = await _context.ExcludedPlaces
                .Where(pv => pv.UserId == user.Id && pv.PlaceId == placeId)
                .FirstOrDefaultAsync();
            //надо позаботиться о том, чтобы не добавлялись дублирующиеся визиты. Индекс или проверка перед добавлением
            _context.Remove(excludedPlace);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Places", new { id = placeId });
        }

        // GET: Places/SearchForm
        public async Task<IActionResult> SearchForm()
        {
            return View(); // can put name here, but if same - havnt
        }

        // POST: Places/SearchResults
        public async Task<IActionResult> SearchResults(string SearchName, string SearchCategory, int SearchRating)
        {
            return View(
                "Index",
                await _context.Places
                .Where(p => p.Name == SearchName)
                .ToListAsync()
                );
        }

        // GET: Home/Places/RandomPlace
        public async Task<IActionResult> RandomPlace()
        {
            var user = await _userManager.GetUserAsync(User);

            var query = _context.Places
                .Where(p =>
                    !_context.PlaceVisits.Any(v => v.UserId == user.Id && v.PlaceId == p.Id) &&
                    !_context.PlannedVisits.Any(v => v.UserId == user.Id && v.PlaceId == p.Id) &&
                    !_context.ExcludedPlaces.Any(v => v.UserId == user.Id && v.PlaceId == p.Id)
                    );

            var count = await query.CountAsync();

            if (count == 0)
            {
                TempData["Message"] = "That's all. You have no place to go :(";
                return RedirectToAction("Index", "Home");
            }

            var skip = new Random().Next(count);
            var randomPlace = await query.Skip(skip).FirstOrDefaultAsync();

            return RedirectToAction("Details", "Places", new { id = randomPlace?.Id });
        }

        // GET: Places/AdminPage
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminPage()
        {
            return View();
        }

        // POST: Places/Upload
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not found");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            try
            {
                var newPlaces = await ProcessFile(filePath);

                await UpsertPlacesAsync(newPlaces);

                System.IO.File.Delete(filePath);

                return RedirectToAction("Index", "Home");
            }
            catch
            {
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);

                throw;
            }

        }

        private async Task<IEnumerable<Place>> ProcessFile(string path)
        {
            using var stream = new FileStream(path, FileMode.Open);
            return await _placeParser.ParseAsync(stream);
        }

        // POST: Places/UpsertPlacesAsync
        public async Task UpsertPlacesAsync(IEnumerable<Place> rawPlaces)
        {
            var places = rawPlaces //дубликаты по ExternalId выбрасываются, допустимая потеря на текущем этапе
                .GroupBy(p => p.ExternalId)
                .Select(g => g.First())
                .ToList();

            var externalIds = places.Select(p => p.ExternalId).ToList();

            var existingPlaces = await _context.Places
                .Where(p => externalIds.Contains(p.ExternalId))
                .Include(p => p.Categories)
                .ToDictionaryAsync(p => p.ExternalId);

            var updateTime = DateTime.UtcNow;

            foreach (var place in places)
            {
                if (existingPlaces.TryGetValue(place.ExternalId, out var dbPlace))
                {
                    _mapper.Map(place, dbPlace);
                    dbPlace.UpdateTime = updateTime;
                } 
                else
                {
                    _context.Add(place);
                    place.UpdateTime = updateTime;
                }
            }

            await _context.SaveChangesAsync();
        }

        // GET: Places/Details/5
        public async Task<IActionResult> Details(int? id, string? mode = null)
        {
            if (id == null)
            {
                return NotFound();
            }

            ViewBag.Mode = mode;

            var place = await _context.Places
                .Include(p => p.Categories)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (place == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge(); //возможно стоит заменить на Autorize и убрать проверку

            var isPlanned = _context.PlannedVisits
                .Any(p => p.UserId == user.Id && p.PlaceId == id);
            var visitDate = await _context.PlaceVisits
                .Where(v => v.UserId == user.Id && v.PlaceId == id)
                .Select(v => v.VisitDate)
                .FirstOrDefaultAsync();

            var isVisited = visitDate != null;

            var isExcluded = _context.ExcludedPlaces
                .Any(p => p.UserId == user.Id && p.PlaceId == id);

            var model = new PlaceDetailsViewModel
            {
                Place = place,
                IsPlanned = isPlanned,
                VisitDate = visitDate,
                IsVisited = isVisited,
                IsExcluded = isExcluded
            };

            return View(model);
        }

        //Temporary method to view place details with user status
        // GET: Places/DetailsWithStatus/5
        public async Task<IActionResult> DetailsWithStatus(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var place = await _context.Places.FindAsync(id);

            if (place == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge(); //возможно стоит заменить на Autorize и убрать проверку

            var isPlanned = _context.PlannedVisits
                .Any(p => p.UserId == user.Id && p.PlaceId == id);
            var isVisited = _context.PlaceVisits
                .Any(v => v.UserId == user.Id && v.PlaceId == id);

            var model = new PlaceDetailsViewModel
            {
                Place = place,
                IsPlanned = isPlanned,
                IsVisited = isVisited
            };

            return View(model);
        }

        // GET: Places/Create
        [Authorize]
        public IActionResult Create()
        {
            ViewData["Category"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // POST: Places/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Link,CategoryId")] Place place)
        {
            if (ModelState.IsValid)
            {
                _context.Add(place);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(place);
        }

        // GET: Places/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var place = await _context.Places.FindAsync(id);
            if (place == null)
            {
                return NotFound();
            }
            return View(place);
        }

        // POST: Places/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Link,Category")] Place place)
        {
            if (id != place.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(place);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PlaceExists(place.Id))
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
            return View(place);
        }

        // GET: Places/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var place = await _context.Places
                .FirstOrDefaultAsync(m => m.Id == id);
            if (place == null)
            {
                return NotFound();
            }

            return View(place);
        }

        [Authorize]
        public async Task<IActionResult> DeleteBeforeDate(DateTime cutoffDate)
        {
            await _context.Places
                .Where(p => p.UpdateTime < cutoffDate)
                .ExecuteDeleteAsync();

            return RedirectToAction("Index", "Home");
        }

        // POST: Places/Delete/5
        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var place = await _context.Places.FindAsync(id);
            if (place != null)
            {
                _context.Places.Remove(place);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PlaceExists(int id)
        {
            return _context.Places.Any(e => e.Id == id);
        }
    }
}
