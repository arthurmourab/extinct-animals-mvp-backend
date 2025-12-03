using Microsoft.AspNetCore.Mvc;

namespace extinct_animals_mvp_api.Controllers
{
    [ApiController]
    [Route("v0/[controller]")]
    public class AnimalController
    {
        [HttpPost]
        public IActionResult AddFavoriteAnimalAsync(long animalId)
        {
            return new OkResult();
        }

        [HttpDelete]
        public IActionResult RemoveFavoriteAnimalAsync(long animalId)
        {
            return new OkResult();
        }

        [HttpPost]
        public IActionResult UpdateAnimalNickNameAsync()
        {
            return new OkResult();
        }

        [HttpPost]
        public IActionResult GetAllFavoritesAnimalsAsync()
        {
            return new OkResult();
        }
    }
}
