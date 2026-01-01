using FastFoodAPI.DAL.DomainClasses;
using Microsoft.EntityFrameworkCore;
namespace FastFoodAPI.DAL.DAO
{
    public class MenuItemDAO
    {
        private readonly AppDbContext _db;
        public MenuItemDAO(AppDbContext ctx)
        {
            _db = ctx;
        }
        public async Task<List<MenuItem>> GetAllByCategory(int id)
        {
            return await _db.MenuItems!.Where(item => item.Category!.Id == id).ToListAsync();
        }
    }
}