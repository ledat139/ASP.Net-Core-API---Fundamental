using HotelListingApi.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HotelListingApi.Controllers
{ 
    [Route("api/[controller]")]
    [ApiController]
    public class HotelController : ControllerBase
    {
        private static List<Hotel> hotels = new List<Hotel>
        {
            new Hotel { Id = 1, Name = "Hotel A", Address = "123 Main St", Rating = 4.5 },
            new Hotel { Id = 2, Name = "Hotel B", Address = "456 Elm St", Rating = 3.8 },
            new Hotel { Id = 3, Name = "Hotel C", Address = "789 Oak St", Rating = 4.2 }
        };

        // GET: api/<HotelController>
        [HttpGet]
        public ActionResult<Hotel> Get()
        {
            return Ok(hotels);
        }

        // GET api/<HotelController>/5
        [HttpGet("{id}")]
        public ActionResult<Hotel> Get(int id)
        {
            var hotel = hotels.FirstOrDefault(h => h.Id == id);
            if (hotel == null)
            {
                return NotFound();
            }
            return hotel;
        }

        // POST api/<HotelController>
        [HttpPost]
        public ActionResult<Hotel> Post([FromBody] Hotel newHotel)
        {
            if(hotels.Any(h => h.Id == newHotel.Id))
            {
                return BadRequest("Hotel with the same ID already exists.");
            }

            hotels.Add(newHotel);
            return CreatedAtAction(nameof(Get), new { id = newHotel.Id }, newHotel);
        }

        // PUT api/<HotelController>/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Hotel updatedHotel)
        {
            var exsistingHotel = hotels.FirstOrDefault(h => h.Id == id);

            if(exsistingHotel == null)
            {
                return NotFound();
            }

            exsistingHotel.Name = updatedHotel.Name;
            exsistingHotel.Address = updatedHotel.Address;
            exsistingHotel.Rating = updatedHotel.Rating;

            return NoContent();
        }

        // DELETE api/<HotelController>/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var hotel = hotels.FirstOrDefault(h => h.Id == id);
            if (hotel == null)
            {
                return NotFound("Hotel not found");
            }

            hotels.Remove(hotel);
            return NoContent();
        }
    }
}
