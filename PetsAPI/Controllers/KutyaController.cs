using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetsAPI.Models;

namespace PetsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KutyaController : ControllerBase
    {
        [HttpGet("GetById{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using (var context = new PetsContext())
                {
                    var list = context.Kutyas.Where(x => x.Id == id).FirstOrDefault();
                    if (list == null)
                        return StatusCode(404, "Nincsen ilyen ");
                    return Ok(list);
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

        [HttpDelete("DeletById{id}")]
        public IActionResult DeletById(int id)
        {
            try
            {
                using (var context = new PetsContext())
                {
                    
                    if (context.Kutyas.Select(x => x.Id).Contains(id))
                    {
                        Kutya kutya = new Kutya()
                        {
                            Id = id
                        };
             
                        context.Kutyas.Remove(kutya);
                        context.SaveChanges();
                        return Ok("Siker");
                    }
                    else {
                        return StatusCode(404, "nincsen");
                    }
                    
                    
                }
            }
            catch (Exception ex)
            {
                List<Kutya> valasz = new List<Kutya>();
                Kutya lista = new Kutya()
                {
                    Id = -1,
                    Nev = ex.Message
                };
                valasz.Add(lista);
                return StatusCode(400, valasz);
            }
        }

        [HttpGet("GetAllDTO")]
        public IActionResult GetAllDTO()
        {
            try
            {
                using (var context = new PetsContext())
                {
                    var list = context.Kutyas.Include(f => f.Fajta).Include(g => g.Gazda).Select(x => new KutyaDTO()
                    {
                        KutyaId = x.Id,
                        KutyaEletkor = x.Eletkor,
                      
                        KutyaFajta = x.Fajta.Megnevezes,
                        KutyaGazda = x.Gazda.Nev
                    }).ToList();
                    if (list == null)
                        return StatusCode(404, "Nincsen ilyen ");
                    return Ok(list);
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

        [HttpPost("Add")]
        public IActionResult Post(Kutya kutya)
        {
            try
            {
                using (var context = new PetsContext())
                {

                    
                        context.Kutyas.Add(kutya);
                        context.SaveChanges();
                        return Ok("Siker");
                    


                }
            }
            catch (Exception ex)
            {
                List<Kutya> valasz = new List<Kutya>();
                Kutya lista = new Kutya()
                {
                    Id = -1,
                    Nev = ex.Message
                };
                valasz.Add(lista);
                return StatusCode(400, valasz);
            }
        }
    }
}
