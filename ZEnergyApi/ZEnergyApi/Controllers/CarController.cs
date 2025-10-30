using Microsoft.AspNetCore.Mvc;
using ZEnergyBL.Interfaces;
using ZEnergyEntities;

namespace ZEnergyApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CarController : ControllerBase
    {
        private readonly ICarBL _carBL;

        public CarController(ICarBL carBL)
        {
            _carBL = carBL;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var cars = await _carBL.GetAll();
                return Ok(cars);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var car = await _carBL.GetById(id);
                if (car == null)
                    return NotFound($"Car with ID {id} not found");

                return Ok(car);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving car: {ex.Message}");
            }
        }

        [HttpGet("plate/{plate}")]
        public async Task<IActionResult> GetByPlateNumber(string plate)
        {
            try
            {
                var car = await _carBL.GetByPlateNumber(plate);
                if (car == null)
                    return NotFound($"Car with plate {plate} not found");

                return Ok(car);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving car by plate: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CarDTO carDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _carBL.Create(carDTO);
                return Ok("Car created successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating car: {ex.Message}");
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] CarDTO carDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _carBL.Update(carDTO);
                return Ok("Car updated successfully");
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating car: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _carBL.Delete(id);
                return Ok("Car deleted successfully");
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting car: {ex.Message}");
            }
        }
    }
}

