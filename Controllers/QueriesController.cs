using AllatmenhelyDOGA.DTOS;
using AllatmenhelyDOGA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AllatmenhelyDOGA.Controllers
{
    [Route("queries")]
    [ApiController]
    public class QueriesController : ControllerBase
    {
        private readonly AnimalshelterContext adatbazis;
        public QueriesController(AnimalshelterContext context)
        {
            adatbazis = context;
        }

        [HttpGet("AllShelterWithAnimals")]
        public async Task<IActionResult> AllShelterWithAnimals()
        {
            try
            {
                var shelters = await adatbazis.Shelters
                    .Include(s => s.Animals)
                    .ToListAsync();

                return StatusCode(200, new
                {
                    message = "aha jo",
                    shelters = shelters
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                      message = "valami nem jo gec"
                });
            }
        }
        [HttpGet("AllAnimalWithShelter")]
        public async Task<IActionResult> AllAnimalWithShelter()
        {
            try
            {
                var animals = await adatbazis.Animals
                    .Join(adatbazis.Shelters,
                          a => a.ShelterId,
                          s => s.Id,
                          (a, s) => new
                          {
                              a.Id,
                              a.Name,
                              a.Species,
                              a.Age,
                              a.Weight,
                              a.RegTime,
                              ShelterName = s.Name
                          })
                    .ToListAsync();

                return StatusCode(200, new
                {
                    message = "aha jo",
                    animals = animals
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {   
                      message = "valami nem jo gec"
                });
            }
        }
        [HttpGet("animalsOfShelter")]
        public async Task<IActionResult> AnimalsOfShelter([FromQuery] Guid shelterId)
        {
            try
            {
                var shelter = await adatbazis.Shelters
                    .Include(s => s.Animals)
                    .Where(s => s.Id == shelterId)
                    .FirstOrDefaultAsync();

                    if (shelter == null)
                        return NotFound(new 
                        { 
                            message = "Shelter not found"
                        });

                    return StatusCode(200, new
                    {
                        message = "Shelter found",
                        shelter = shelter
                    });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "valami nem jo gec"
                });
            }
        }

        [HttpGet("AnimalCountByShelter")]
        public async Task<IActionResult> AnimalCountByShelter()
        {
            try
            {
                var animalcount = await adatbazis.Shelters
                   .Select(s => new
                   {
                       ShelterId = s.Id,
                       ShelterName = s.Name,
                       AnimalCount = s.Animals.Count()
                   })
                   .OrderByDescending(a => a.AnimalCount)
                   .ToListAsync();

                return StatusCode(200, new
                {
                    message = "Animals counted",
                    animalcount = animalcount
                });

            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "vaolami nem jo gec "
                });
            }
        }
    }
}
