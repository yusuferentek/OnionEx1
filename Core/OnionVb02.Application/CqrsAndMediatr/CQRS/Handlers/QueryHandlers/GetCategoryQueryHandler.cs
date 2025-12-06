using OnionVb02.Application.CqrsAndMediatr.CQRS.Results.CategoryResults;
using OnionVb02.Contract.RepositoryInterfaces;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.QueryHandlers
{
    public class GetCategoryQueryHandler
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoryQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }


        public async Task<List<GetCategoryResponse>> Handle()
        {
            var categories = await _categoryRepository.GetAllAsync();
            var response = categories.Select(c => new GetCategoryResponse
            {
                Id = c.Id,
                Name = c.CategoryName,
                Description = c.Description
            }).ToList();
            return response;
        }
    }
}
