using ContosoPizza.Models;
using ContosoPizza.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContosoPizza.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PizzaController : ControllerBase
    {
        private readonly PizzaService _pizzaService;

        public PizzaController(PizzaService pizzaService)
        {
            _pizzaService = pizzaService;
        }

        // GET all pizzas
        [HttpGet]
        public ActionResult<List<Pizza>> GetAll() =>
            _pizzaService.GetAll();

        // GET pizza by id
        [HttpGet("{id}")]
        public ActionResult<Pizza> Get(int id)
        {
            var pizza = _pizzaService.Get(id);

            if (pizza == null)
                return NotFound();

            return pizza;
        }

        // POST create pizza
        [HttpPost]
        public ActionResult<Pizza> Post([FromBody] Pizza newPizza)
        {
            var createdPizza = _pizzaService.Create(newPizza);
            return CreatedAtAction(nameof(Get), new { id = createdPizza.Id }, createdPizza);
        }

        // PUT update pizza
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Pizza updatedPizza)
        {
            var pizza = _pizzaService.Get(id);

            if (pizza == null)
                return NotFound();

            _pizzaService.Update(id, updatedPizza);
            return NoContent();
        }

        // DELETE pizza
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var pizza = _pizzaService.Get(id);

            if (pizza == null)
                return NotFound();

            _pizzaService.Delete(id);
            return NoContent();
        }
    }
}
