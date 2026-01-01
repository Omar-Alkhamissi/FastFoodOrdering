using FastFoodAPI.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace FastFoodAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DataController : ControllerBase
    {
        private readonly AppDbContext? _ctx;

        public DataController(AppDbContext context) // injected here
        {
            _ctx = context;
        }

        private static async Task<string> GetMenuItemJsonFromWebAsync()
        {
            const string url = "https://raw.githubusercontent.com/elauersen/info3067/master/mcdonalds.json";
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }


        [HttpGet]
        public async Task<ActionResult<string>> Index()
        {
            var json = await GetMenuItemJsonFromWebAsync();
            var util = new DataUtility(_ctx!);
            string payload;
            try
            {
                payload = await util.LoadNutritionInfoFromWebToDb(json)
                    ? "tables loaded"
                    : "problem loading tables";
            }
            catch (Exception ex)
            {
                payload = ex.Message;
            }

            return JsonSerializer.Serialize(payload);
        }
    }
}
