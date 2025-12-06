using MediatR;

namespace OnionVb02.Application.CqrsAndMediatr.Mediator.Commands.AppUserProfileCommands
{
    public class DeleteAppUserProfileCommand : IRequest
    {
        public DeleteAppUserProfileCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }       
    }
}
