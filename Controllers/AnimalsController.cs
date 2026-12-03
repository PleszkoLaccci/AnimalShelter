using AllatmenhelyDOGA.DTOS;
using AllatmenhelyDOGA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AllatmenhelyDOGA.Controllers
{
    [Route("animals")]
    [ApiController]
    public class AnimalsController : ControllerBase
    {
        private readonly AnimalshelterContext adatbazis;
        public AnimalsController(AnimalshelterContext context)
        {
            adatbazis = context;
        }

        [HttpPost("newAnimal")]
        public async Task<IActionResult> NewAnimal([FromBody] NewAnimalDTO newAnimalDTO)
        {
            try
            {
                if (!await adatbazis.Shelters.AnyAsync(s => s.Id == newAnimalDTO.ShelterId))
                    return BadRequest(new 
                    { message = "Shelter not found" 
                    });

                var animal = new Animal()
                {
                    Id = Guid.NewGuid(),
                    Name = newAnimalDTO.Name!,
                    Species = newAnimalDTO.Species!,
                    Age = newAnimalDTO.Age,
                    Weight = newAnimalDTO.Weight,
                    ShelterId = newAnimalDTO.ShelterId,
                    RegTime = DateTime.Now,
                };
                adatbazis.Animals.Add(animal);
                await adatbazis.SaveChangesAsync();
                return StatusCode(201, new
                {
                    message = "Animal added successfully",
                    animal = animal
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

        [HttpGet("allAnimal")]
        public async Task<IActionResult> AllAnimal()
        {
            try
            {
                var animals = await adatbazis.Animals.ToListAsync();
                if (animals.Count == 0)
                    return NotFound(new { message = "No animals found" });
                return StatusCode(200, new
                {
                    message = "Animals found",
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

        [HttpGet("byId")]
        public async Task<IActionResult> ById([FromQuery] Guid id)
        {
            try
            {
                var animal = await adatbazis.Animals.FindAsync(id);
                if (animal == null)
                    return NotFound(new { message = "Animal not found" });
                return StatusCode(200, new
                {
                    message = "Animal found",
                    animal = animal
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

        [HttpPut("updateAnimal")]
        public async Task<IActionResult> UpdateAnimal([FromQuery] Guid id, [FromBody] AnimalUpdateDTO updateDTO)
        {
            try
            {
                var animal = await adatbazis.Animals.FindAsync(id);
                if (animal == null)
                {
                    return NotFound(new
                    {
                        message = "Animal not found"
                    });
                }

                else
                {
                    animal.Name = updateDTO.Name ?? animal.Name;
                    animal.Species = updateDTO.Species ?? animal.Species;
                    animal.Age = updateDTO.Age != 0 ? updateDTO.Age : animal.Age;
                    animal.Weight = updateDTO.Weight != 0 ? updateDTO.Weight : animal.Weight;
                    animal.ShelterId = updateDTO.ShelterId != Guid.Empty ? updateDTO.ShelterId : animal.ShelterId;

                    adatbazis.Animals.Update(animal);
                    await adatbazis.SaveChangesAsync();

                    return StatusCode(200, new
                    {
                        message = "Animal updated successfully",
                        animal = animal
                    });
                }
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "valami nem jo gec"
                });
            }
        }
        [HttpDelete("deleteAnimal")]
        public async Task<IActionResult> DeleteAnimal([FromQuery] Guid id)
        {
            var animal = await adatbazis.Animals.FindAsync(id);

            if (animal == null)
            {
                return NotFound(new
                {
                    message = "Animal not found"
                });
            }
            else
            {
                adatbazis.Animals.Remove(animal);
                await adatbazis.SaveChangesAsync();
                return StatusCode(200, new
                {
                    message = "Animal deleted successfully"
                });
            }
        }

    }
}
