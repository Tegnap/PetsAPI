using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PetsAPI.Models;

namespace PetsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GazdaController : ControllerBase
    {
        [HttpPut("Update")]
        public IActionResult GetById(Gazdum gazda)
        {
            try
            {
                using (var context = new PetsContext())
                {
                    if (context.Gazda.Contains(gazda))
                    {
                        context.Gazda.Update(gazda);
                        context.SaveChanges();
                        return StatusCode(200, "siker");
                    }
                    else
                    {
                        return StatusCode(404, "rosssz");
                    }
                   
                    
                }
            }
            catch (Exception ex)
            {
                List<Kutya> valasz = new List<Kutya>();
                Kutya kutya = new Kutya()
                {
                    Id = -1,
                    Nev = ex.Message
                };
                valasz.Add(kutya);
                return StatusCode(400, valasz);
            }
        }
    }
}
