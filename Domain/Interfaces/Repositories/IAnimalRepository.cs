using Domain.Entities;

namespace Domain.Interfaces.Repositories
{
    public interface IAnimalRepository
    {
        Task<Animal> CreateFavoriteAnimalAsync(Animal animal);
        Task<Animal> GetFavoriteAnimalByNameAsync(string binomialName);
        Task<IEnumerable<Animal>> GetAllFavoritesAnimalsAsync();
        Task<bool> DeleteFavoriteAnimalByIdAsync(long id);
        Task<Animal> PatchFavoriteAnimalNicknameAsync(long id, string nickname);
    }
}
