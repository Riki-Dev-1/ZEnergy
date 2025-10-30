using Microsoft.AspNetCore.Mvc;
using ZEnergyBL.Interfaces;
using ZEnergyEntities;

namespace ZEnergyApi.Controllers
{

    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StationController : ControllerBase
    {
        private readonly IStationBL _stationBL;

        public StationController(IStationBL stationBL)
        {
            _stationBL = stationBL;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var stations = await _stationBL.GetAll();
                return Ok(stations);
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
                var station = await _stationBL.GetById(id);
                if (station == null)
                    return NotFound($"Station with ID {id} not found.");

                return Ok(station);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving station: {ex.Message}");
            }
        }

        [HttpGet("address/all/{address}")]
        public async Task<IActionResult> GetAllByAddress(string address)
        {
            try
            {
                var stations = await _stationBL.GetAllByAddress(address);
                if (stations.Count == 0)
                    return NotFound($"No stations found at address '{address}'.");

                return Ok(stations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving stations by address: {ex.Message}");
            }
        }

        [HttpGet("coordinates/{id}")]
        public async Task<IActionResult> GetCoordinates(string id)
        {
            try
            {
                var coords = await _stationBL.GetCoordinates(id);
                if (coords == null)
                    return NotFound($"Coordinates not found for station {id}");

                return Ok(coords);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving coordinates: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StationDTO stationDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _stationBL.Create(stationDTO);
                return Ok("Station created successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating station: {ex.Message}");
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] StationDTO stationDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _stationBL.Update(stationDTO);
                return Ok("Station updated successfully");
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating station: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _stationBL.Delete(id);
                return Ok("Station deleted successfully");
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting station: {ex.Message}");
            }
        }
    }
}

