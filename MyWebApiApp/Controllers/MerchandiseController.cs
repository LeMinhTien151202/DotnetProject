using Microsoft.AspNetCore.Mvc;
using MyWebApiApp.Models;

namespace MyWebApiApp.Controllers
{
    [Route("api/v1/[controller]")] // Change this line
    [ApiController]
    public class MerchandiseController : Controller
    {
        public static List<Merchandise> MerchandiseList = new List<Merchandise>
        {
            new Merchandise { Id = Guid.NewGuid(), Name = "T-Shirt", Description = "A cool t-shirt", Price = 19.99M },
        };

        [HttpGet] // Change this line to remove "/getAll"
        public IActionResult GetAll()
        {
            return Ok(MerchandiseList);
        }
        [HttpGet("{id}")] // Change this line to remove "/getAll"
        public IActionResult GetById(string id)
        {
            try
            {
                //linq
                var Merchandise = MerchandiseList.FirstOrDefault(x => x.Id == Guid.Parse(id));
                if (Merchandise == null)
                {
                    return NotFound(new { success = false, message = "Merchandise not found" });
                }
                return Ok(Merchandise);
            }
            catch (FormatException)
            {
                return BadRequest(new { success = false, message = "Invalid ID format" });
            }
        }

        [HttpPost]
        public IActionResult CreatedMerchandise(MerchandiseVM merchandiseVM)
        {
            var merchandise = new Merchandise
            {
                Id = Guid.NewGuid(),
                Name = merchandiseVM.Name,
                Description = merchandiseVM.Description,
                Price = merchandiseVM.Price
            };
            MerchandiseList.Add(merchandise);
            return Ok(new
            {
                success = true,
                data = merchandise
            });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMerchandise(string id, MerchandiseVM merchandiseVM)
        {
            try
            {
                var merchandise = MerchandiseList.FirstOrDefault(x => x.Id == Guid.Parse(id));
                if (merchandise == null)
                {
                    return NotFound(new { success = false, message = "Merchandise not found" });
                }
                if(id != merchandise.Id.ToString())
                {
                    return BadRequest(new { success = false, message = "ID cannot be updated because equal" });
                }
                merchandise.Name = merchandiseVM.Name;
                merchandise.Description = merchandiseVM.Description;
                merchandise.Price = merchandiseVM.Price;
                return Ok(new { success = true, data = merchandise });
            }
            catch (FormatException)
            {
                return BadRequest(new { success = false, message = "Invalid ID format" });
            }
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteMerchandise(string id)
        {
            try
            {
                var merchandise = MerchandiseList.FirstOrDefault(x => x.Id == Guid.Parse(id));
                if (merchandise == null)
                {
                    return NotFound(new { success = false, message = "Merchandise not found" });
                }
                MerchandiseList.Remove(merchandise);
                return Ok(new { success = true, message = "Merchandise deleted successfully" });
            }
            catch (FormatException)
            {
                return BadRequest(new { success = false, message = "Invalid ID format" });
            }
        }
    }
}
