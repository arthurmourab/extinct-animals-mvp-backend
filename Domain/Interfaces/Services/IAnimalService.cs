using Domain.Entities;
using Shared.Dtos;

namespace Domain.Interfaces.Services
{
    public interface IAnimalService
    {
        Task<Animal> CreateFavoriteAnimalAsync(AnimalDto newAnimal);
        Task<Animal> GetFavoriteAnimalByNameAsync(string binomialName);
        Task<IEnumerable<Animal>> GetAllFavoritesAnimalsAsync();
        Task<bool> DeleteFavoriteAnimalByIdAsync(long id);
        Task<Animal> PatchFavoriteAnimalNicknameAsync(long id, string nickname);
    }
}
