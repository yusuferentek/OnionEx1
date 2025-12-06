using MediatR;

namespace OnionVb02.Application.CqrsAndMediatr.Mediator.Commands.AppUserProfileCommands
{
    public class UpdateAppUserProfileCommand : IRequest
    {
        public UpdateAppUserProfileCommand(int id, string firstName, string lastName, int appUserId)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            AppUserId = appUserId;
        }

        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int AppUserId { get; set; }
    }   
}
