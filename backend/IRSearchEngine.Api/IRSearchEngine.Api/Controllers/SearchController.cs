using System.Text.Json;
using IRSearchEngine.Api.DTOs;
using IRSearchEngine.Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IRSearchEngine.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;

        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }

        [HttpPost]
        public async Task<IActionResult> Search(SearchRequest request)
        {
            var response = await _searchService.SearchAsync(request.query);
            var result = JsonSerializer.Deserialize<object>(response);

            return Ok(result);
        }
    }
}
