using Domain.Entities;
using Domain.Interfaces.Repositories;
using Domain.Interfaces.Services;
using Shared.Dtos;

namespace Services.Services
{
    public class AnimalService : IAnimalService
    {
        private readonly IAnimalRepository _animalRepository;
        public AnimalService(IAnimalRepository animalRepository)
        {
            _animalRepository = animalRepository;
        }
        public async Task<Animal> CreateFavoriteAnimalAsync(AnimalDto newAnimal)
        {
            var entityAnimal = MapAnimalDtoToEntity(newAnimal);

            return await _animalRepository.CreateFavoriteAnimalAsync(entityAnimal);
        }

        public async Task<Animal> GetFavoriteAnimalByNameAsync(string binomialName)
        {
            return await _animalRepository.GetFavoriteAnimalByNameAsync(binomialName);
        }

        public async Task<IEnumerable<Animal>> GetAllFavoritesAnimalsAsync()
        {
            return await _animalRepository.GetAllFavoritesAnimalsAsync();
        }

        public async Task<bool> DeleteFavoriteAnimalByIdAsync(long id)
        {
            return await _animalRepository.DeleteFavoriteAnimalByIdAsync(id);
        }

        public async Task<Animal> PatchFavoriteAnimalNicknameAsync(long id, string nickname)
        {
            return await _animalRepository.PatchFavoriteAnimalNicknameAsync(id, nickname);
        }

        private Animal MapAnimalDtoToEntity(AnimalDto animalDto)
        {
            return new Animal
            {
                BinomialName = animalDto.BinomialName!,
                CommonName = animalDto.CommonName!,
                ImageSrc = animalDto.ImageSrc!,
                LastRecord = animalDto.LastRecord!,
                Location = animalDto.Location!,
                Nickname = animalDto.Nickname!,
                ShortDesc = animalDto.ShortDesc!,
                WikiLink = animalDto.WikiLink!
            };
        }
    }
}
