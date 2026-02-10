using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Hobron.Conferences.Services;
using Microsoft.AspNetCore.Authorization;

namespace Hobron.Conferences.Controllers
{
    [Authorize]
    public class EventsController : Controller
    {
        private readonly IEventService _service;

        public EventsController(IEventService service)
        {
            _service = service;
        }

        // GET /Events
        public async Task<IActionResult> Index()
        {
            var events = await _service.GetAllEventsAsync();
            return View(events); // optional: you can add an MVC view at Views/Events/Index.cshtml later
        }
    }
}