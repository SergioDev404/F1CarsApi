using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using F1CarsApi.Models;
using F1CarsApi.Data;

namespace F1CarsApi.Controllers
{
    [ApiController]
    [Route("api/cars")]
    public class CarsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CarsController(AppDbContext context)
        {
            _context = context;
        }

      
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Car>>> GetCars()
        {
            var cars = await _context.Cars
                .Include(c => c.Team)
                .ToListAsync();

            return Ok(cars);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Car>> GetCar(int id)
        {
            var car = await _context.Cars.FindAsync(id);

            if (car == null)
                return NotFound();

            return Ok(car);
        }
        [HttpPost]
        public async Task<ActionResult<Car>> CreateCar(Car car)
        {
            _context.Cars.Add(car);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCar), new { id = car.CarId }, car);
        }

    

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCar(int id, Car updatedCar)
        {
            if (id != updatedCar.CarId)
                return BadRequest();

            var car = await _context.Cars.FindAsync(id);
            if (car == null)
                return NotFound();

            car.Model = updatedCar.Model;
            car.Year = updatedCar.Year;
            car.Horsepower = updatedCar.Horsepower;
            car.TeamId = updatedCar.TeamId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCar(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null)
                return NotFound();

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
