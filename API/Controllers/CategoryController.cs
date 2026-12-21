using Application.Categories.Commands;
using Application.Categories.DTOs;
using Application.Categories.Queries;
using Microsoft.AspNetCore.Mvc;



namespace API.Controllers
{

    public class CategoryController : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> getAllCategories()
        {
            return HandleResult(await Mediator.Send(new GetAllCategories.Query()));
        }

        [HttpPost]
        public async Task<ActionResult<string>> createCategory([FromBody] CreateCategoryDto dto)
        {
            return HandleResult(await Mediator.Send(new CreateCategory.Command { categoryDto = dto }));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<string>> editCategory(string id, [FromBody] EditCategoryDto dto)
        {
            return HandleResult(await Mediator.Send(new EditCategory.Command { categoryDto = dto, Id = id }));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<string>> deleteCategory(string id)
        {
            return HandleResult(await Mediator.Send(new DeleteCategory.Command { Id = id }));
        }



    }
}
