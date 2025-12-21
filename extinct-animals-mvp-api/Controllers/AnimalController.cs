using Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos;
using Shared.Models;

namespace extinct_animals_mvp_api.Controllers
{
    [ApiController]
    [Route("v0/[controller]")]
    public class AnimalController : Controller
    {
        private readonly IAnimalService _animalService;
        public AnimalController(IAnimalService animalService)
        {
            _animalService = animalService;
        }


        [HttpPost]
        public async Task<ActionResult<ApiResponse>> CreateFavoriteAnimalAsync([FromBody] AnimalDto newAnimal)
        {
            try
            {
                var response = await _animalService.CreateFavoriteAnimalAsync(newAnimal);
                return Ok(new ApiResponse
                {
                    StatusCode = 200,
                    Success = true,
                    Message = "Animal created successfully",
                    Data = response
                });
            }

            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    StatusCode = 500,
                    Success = false,
                    Message = "An error occurred while creating the Animal.",
                    Data = ex.Message
                });
            }
        }


        [HttpGet]
        public async Task<ActionResult<ApiResponse>> GetFavoriteAnimalByNameAsync([FromQuery] string binomialName)
        {
            try
            {
                var response = await _animalService.GetFavoriteAnimalByNameAsync(binomialName);

                return Ok(new ApiResponse
                {
                    StatusCode = 200,
                    Success = true,
                    Message = "Animal retrieved successfully",
                    Data = response
                });

            }

            catch (Exception ex)
            {
                if (ex.Message == "Animal not found")
                {
                    return StatusCode(404, new ApiResponse
                    {
                        StatusCode = 404,
                        Success = false,
                        Message = "An error occurred while retrieving the animal.",
                        Data = ex.Message
                    });
                }

                return StatusCode(500, new ApiResponse
                {
                    StatusCode = 500,
                    Success = false,
                    Message = "An error occurred while retrieving the animal.",
                    Data = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("all")]
        public async Task<ActionResult<ApiResponse>> GetAllFavoritesAnimalsAsync()
        {
            try
            {
                var response = await _animalService.GetAllFavoritesAnimalsAsync();

                return Ok(new ApiResponse
                {
                    StatusCode = 200,
                    Success = true,
                    Message = "Animals retrieved successfully",
                    Data = response
                });

            }

            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    StatusCode = 500,
                    Success = false,
                    Message = "An error occurred while retrieving the animals.",
                    Data = ex.Message
                });
            }
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ActionResult<ApiResponse>> DeleteFavoriteAnimalByIdAsync([FromRoute] long id)
        {
            try
            {
                var response = await _animalService.DeleteFavoriteAnimalByIdAsync(id);
                if (response)
                {
                    return Ok(new ApiResponse
                    {
                        StatusCode = 200,
                        Success = true,
                        Message = "Animal deleted successfully",
                        Data = response
                    });
                }

                return StatusCode(404, new ApiResponse
                {
                    StatusCode = 404,
                    Success = true,
                    Message = "Animal not found",
                    Data = response
                });


            }

            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    StatusCode = 500,
                    Success = false,
                    Message = "An error occurred while deleting the animal.",
                    Data = ex.Message
                });
            }
        }

        [HttpPatch]
        [Route("{id}")]
        public async Task<ActionResult<ApiResponse>> PatchFavoriteAnimalNicknameAsync([FromRoute] long id, [FromBody] string nickname)
        {
            try
            {
                var response = await _animalService.PatchFavoriteAnimalNicknameAsync(id, nickname);

                return Ok(new ApiResponse
                {
                    StatusCode = 200,
                    Success = true,
                    Message = "Animals updated successfully",
                    Data = response
                });

            }

            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    StatusCode = 500,
                    Success = false,
                    Message = "An error occurred while updating the animal.",
                    Data = ex.Message
                });
            }
        }
    }
}
