using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.CategoryCommands;
using OnionVb02.Contract.RepositoryInterfaces;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.CommandHandlers
{
    public class CreateCategoryCommandHandler
    {
        private readonly ICategoryRepository _categoryRepository;
        public CreateCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task Handle(CreateCategoryCommand request)
        {
            var category = new Domain.Entities.Category
            {
                CategoryName = request.CategoryName,
                Description = request.Description
            };
            await _categoryRepository.CreateAsync(category);
        }
    }
}
