using FastFoodAPI.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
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
        private readonly string _menuDataUrl;

        public DataController(AppDbContext context, IConfiguration configuration) // injected here
        {
            _ctx = context;
            _menuDataUrl = configuration["MenuData:Url"] ?? string.Empty;
        }

        private static async Task<string> GetMenuItemJsonFromWebAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                throw new InvalidOperationException("MenuData:Url is not configured.");
            }

            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }


        [HttpGet]
        public async Task<ActionResult<string>> Index()
        {
            var json = await GetMenuItemJsonFromWebAsync(_menuDataUrl);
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
