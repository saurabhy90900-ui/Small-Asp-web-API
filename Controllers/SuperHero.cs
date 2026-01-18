using EmployeeApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuperHeroController : ControllerBase
    {
        public static List<SuperHero> superHeros = new List<SuperHero>()
       {
           new SuperHero {id = 1, Name = "spider man",power = "Throw spider", place ="Mumbai"},
           new SuperHero {id = 2, Name = "Iron man",power = "Iron Power", place ="UP"},
           new SuperHero {id = 3, Name = "Bat man",power = "Kala Power", place ="Pune"},
           new SuperHero {id = 4, Name = "Captain America",power = "Muscel power", place ="Gujrat"}
       };
        [HttpGet]
        public async Task<ActionResult<List<SuperHero>>> GetsuperHeros()
        {
            return Ok(superHeros);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHeroById(int id)
        {
            var data = superHeros.Find(X => X.id == id);
            if (data == null)

                return NotFound("Super hero Not Found");
            return Ok(data);

        }

        [HttpPost]
        public async Task<IActionResult> createHeros(SuperHero hero)
        {
            superHeros.Add(hero);
            return Ok(superHeros);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, SuperHero hero)
        {
            SuperHero? superHero = superHeros.Find(x => x.id == id);
            if (superHero == null)
                return NotFound("Superhero not found of that number");
            superHero.Name = hero.Name;
            superHero.power = hero.power;
            superHero.place = hero.place;
            return Ok(superHero);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletebyid(int id)
        {
            SuperHero? superHero = superHeros.Find(x => x.id == id);
            if (superHero == null)
                return NotFound("superher not found");
            superHeros.Remove(superHero);
            return Ok(superHeros);


        }
    }
}