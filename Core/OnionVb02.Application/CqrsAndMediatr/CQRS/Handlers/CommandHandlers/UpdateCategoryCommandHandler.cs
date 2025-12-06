using OnionVb02.Application.CqrsAndMediatr.CQRS.Commands.CategoryCommands;
using OnionVb02.Contract.RepositoryInterfaces;

namespace OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.CommandHandlers
{
    public class UpdateCategoryCommandHandler
    {
        private readonly ICategoryRepository _categoryRepository;
        public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task Handle(UpdateCategoryCommand request)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id);
            if (category != null)
            {
                category.CategoryName = request.CategoryName;
                category.Description = request.Description;
                category.UpdatedDate = DateTime.Now;
                category.Status = Domain.Enums.DataStatus.Updated;
                await _categoryRepository.SaveChangesAsync();
            }
        }
    }
}
