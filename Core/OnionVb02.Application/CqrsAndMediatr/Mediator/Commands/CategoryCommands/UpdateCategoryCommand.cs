using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.Mediator.Commands.CategoryCommands
{
    public class UpdateCategoryCommand : IRequest
    {
        public UpdateCategoryCommand(int id, string categoryName, string description)
        {
            Id = id;
            CategoryName = categoryName;
            Description = description;
        }

        public int Id { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
    }
}

