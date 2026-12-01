using FlightBooking.Dtos.FlightDtos;
using FlightBooking.Entities;
using FlightBooking.Services.FlightServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlightBooking.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class FlightsController : Controller
    {

        private readonly IFlightService _flightServices;

        public FlightsController(IFlightService flightServices)
        {
            _flightServices = flightServices;
        }

        public async Task<IActionResult> FlightList()
        {
            var values = await _flightServices.GetAllFlightsAsync();
            return View(values);
        }
        [HttpGet]
        public IActionResult CreateFlight()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFlight(CreateFlightDto createFlightDto)
        {

            await _flightServices.CreateFlightAsync(createFlightDto);

            return RedirectToAction("FlightList");

        }


    }
}
