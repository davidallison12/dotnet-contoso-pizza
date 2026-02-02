using dotnet_contoso_pizza.Models;
using dotnet_contoso_pizza.Services;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_contoso_pizza.Controllers;

[ApiController]
[Route("[controller]")]

public class PizzaController : ControllerBase
{
    public PizzaController()
    {   
    }
     // GET all action
    [HttpGet]
    public ActionResult<List<Pizza>> GetAll() =>
        PizzaService.GetAll();

    // GET by Id action
    [HttpGet("{id}")]
    public ActionResult<Pizza> Get(int id)
    {
        var pizza = PizzaService.Get(id);
        if(pizza == null)
            return NotFound(); // Status: 404

        return pizza; // Status: 200
    }

    // POST action'
    [HttpPost]
    public IActionResult Create([FromBody]Pizza pizza)
    {
        // Code will save pizza and return result
        PizzaService.Add(pizza);
        return CreatedAtAction(nameof(Get), new{ id = pizza.Id}, pizza);
    }

    // PUT action
    [HttpPut("{id}")]
    public IActionResult Update(int id, Pizza pizza)
    {
        // Code will update pizza and return result
        if (id != pizza.Id)
            return BadRequest(); // Status 400
        
        var existingPizza = PizzaService.Get(id);
        if(existingPizza is null)
            return NotFound(); // Status 404

        PizzaService.Update(pizza);

        return NoContent(); // Status 204
    }

    // DELETE action
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        // Code will delete pizza and return a result
        var pizza = PizzaService.Get(id);

        if (pizza is null)
            return NotFound(); // Status 404
        
        PizzaService.Delete(id);

        return NoContent(); // Status 204
    }
}   