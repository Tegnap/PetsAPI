using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PetsAPI.Models;

namespace PetsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FajtaController : ControllerBase
    {
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                using (var context = new PetsContext())
                {
                    var list = context.Fajta.ToList();
                    return Ok(list);
                }
            }
            catch (Exception ex)
            {
                List<Fajtum> valasz = new List<Fajtum>();
                Fajtum kutya = new Fajtum()
                {
                    Id = -1,
                    Megnevezes = ex.Message
                };
                valasz.Add(kutya);
                return StatusCode(400, valasz);
                return StatusCode(400, ex.Message);
            }
        }


        
    }
}
