using Zoologico.Models;

namespace Zoologico.Services
{
    public class AnimalService
    {
        public List<Animal> Animales { get; set; } = new();

        public void AgregarAnimal(Animal animal)
        {
            Animales.Add(animal);
        }
    }
}