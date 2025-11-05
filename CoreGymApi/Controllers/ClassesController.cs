using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace CoreGymApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassesController : ControllerBase
    {
        // Exempeldata (i minnet)
        private static List<GymClass> classes = new List<GymClass>
        {
            new GymClass { Id = 1, Title = "Yoga", Time = "Måndag 10:00", Instructor = "Lisa", MaxParticipants = 20, SpotsLeft = 5 },
            new GymClass { Id = 2, Title = "Spinning", Time = "Tisdag 18:00", Instructor = "Kalle", MaxParticipants = 15, SpotsLeft = 3 }
        };

        private static List<Booking> bookings = new List<Booking>();

        [HttpGet]
        public ActionResult<IEnumerable<GymClass>> GetClasses()
        {
            return Ok(classes);
        }

        [HttpPost("book/{id}")]
        public ActionResult<BookingResponse> BookClass(int id, [FromBody] BookingRequest request)
        {
            var gymClass = classes.Find(c => c.Id == id);
            if (gymClass == null) return NotFound(new { message = "Passet finns inte" });
            if (gymClass.SpotsLeft <= 0) return BadRequest(new { message = "Inga platser kvar" });

            gymClass.SpotsLeft--;

            var booking = new Booking
            {
                BookingId = bookings.Count + 1,
                ClassId = gymClass.Id,
                MemberEmail = request.MemberEmail
            };
            bookings.Add(booking);

            return Ok(new BookingResponse
            {
                Message = "Bokning lyckades",
                Booking = booking
            });
        }

        [HttpGet("bookings")]
        public ActionResult<IEnumerable<Booking>> GetBookings()
        {
            return Ok(bookings);
        }
    }

    // Modeller
    public class GymClass
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Time { get; set; }
        public string Instructor { get; set; }
        public int MaxParticipants { get; set; }
        public int SpotsLeft { get; set; }
    }

    public class BookingRequest
    {
        public string MemberEmail { get; set; }
    }

    public class Booking
    {
        public int BookingId { get; set; }
        public int ClassId { get; set; }
        public string MemberEmail { get; set; }
    }

    public class BookingResponse
    {
        public string Message { get; set; }
        public Booking Booking { get; set; }
    }
}
