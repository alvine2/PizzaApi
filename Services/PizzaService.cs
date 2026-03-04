using PizzaApi.Models;

namespace PizzaApi.Services
{
    public class PizzaService
    {
        private static int _nextId = 1;
        private static readonly List<Pizza> Pizzas = new()
        {
            new Pizza { Id = _nextId++, Name = "Margherita", IsGlutenFree = false },
            new Pizza { Id = _nextId++, Name = "Hawaiian", IsGlutenFree = false },
            new Pizza { Id = _nextId++, Name = "Meat Lover's", IsGlutenFree = false }
        };

        public List<Pizza> GetAll() => Pizzas;

        public Pizza? Get(int id) => Pizzas.FirstOrDefault(p => p.Id == id);

        public void Add(Pizza pizza)
        {
            pizza.Id = _nextId++;
            Pizzas.Add(pizza);
        }

        public void Delete(int id)
        {
            var pizza = Get(id);
            if (pizza is not null)
                Pizzas.Remove(pizza);
        }
    }
}
