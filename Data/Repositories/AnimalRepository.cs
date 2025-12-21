using Domain.Entities;
using Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories
{
    public class AnimalRepository : IAnimalRepository
    {
        private readonly MyDbContext _context;
        public AnimalRepository(MyDbContext context)
        {
            _context = context;
        }

        public async Task<Animal> CreateFavoriteAnimalAsync(Animal animal)
        {
            _context.Animals.Add(animal);
            await _context.SaveChangesAsync();
            return animal;
        }

        public async Task<Animal> GetFavoriteAnimalByNameAsync(string binomialName)
        {
            var animal = await _context.Animals.FirstOrDefaultAsync(a => a.BinomialName == binomialName);

            return animal ?? throw new Exception("Animal not found");
        }

        public async Task<IEnumerable<Animal>> GetAllFavoritesAnimalsAsync()
        {
            return await _context.Animals.ToListAsync();
        }

        public async Task<bool> DeleteFavoriteAnimalByIdAsync(long id)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null)
            {
                return false;
            }
            _context.Animals.Remove(animal);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Animal> PatchFavoriteAnimalNicknameAsync(long id, string nickname)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null)
            {
                throw new Exception("Animal not found");
            }
            animal.Nickname = nickname;
            _context.Animals.Update(animal);
            await _context.SaveChangesAsync();
            return animal;
        }
    }
}
