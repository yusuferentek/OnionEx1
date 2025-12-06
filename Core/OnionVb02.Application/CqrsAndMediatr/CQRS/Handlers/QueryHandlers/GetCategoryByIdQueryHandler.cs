using OnionVb02.Application.CqrsAndMediatr.CQRS.Queries.CategoryQueries;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Results.CategoryResults;
using OnionVb02.Contract.RepositoryInterfaces;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.QueryHandlers
{
    public class GetCategoryByIdQueryHandler
    {
        private readonly ICategoryRepository _categoryRepository;
        public GetCategoryByIdQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<GetCategoryByIdResponse> Handle(GetCategoryByIdQuery request)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id);
            if (category == null)
            {
                return new GetCategoryByIdResponse();
            }
            var response = new GetCategoryByIdResponse
            {
                Id = category.Id,
                Name = category.CategoryName,
                Description = category.Description
            };
            return response;
        }
    }
}
