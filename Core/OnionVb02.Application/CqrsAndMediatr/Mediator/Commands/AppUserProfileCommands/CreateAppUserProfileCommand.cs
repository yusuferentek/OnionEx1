using MediatR;

namespace OnionVb02.Application.CqrsAndMediatr.Mediator.Commands.AppUserProfileCommands
{
    public class CreateAppUserProfileCommand : IRequest
    {
        public CreateAppUserProfileCommand(string firstName, string lastName, int appUserId)
        {
            FirstName = firstName;
            LastName = lastName;
            AppUserId = appUserId;
        }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int AppUserId { get; set; }
    }
}
