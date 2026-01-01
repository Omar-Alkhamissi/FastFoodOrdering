using FastFoodAPI.DAL;
using FastFoodAPI.DAL.DAO;
using FastFoodAPI.DAL.DomainClasses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FastFoodAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext? _ctx;

        public CategoryController(AppDbContext context) // injected here
        {
            _ctx = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<Category>>> Index()
        {
            CategoryDAO dao = new(_ctx!);
            List<Category> allCategories = await dao.GetAll();
            return allCategories;
        }

    }
}
