using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionVb02.Application.CqrsAndMediatr.Mediator.Commands.CategoryCommands
{
    public class CreateCategoryCommand : IRequest
    {
        public CreateCategoryCommand(string categoryName, string description)
        {
            CategoryName = categoryName;
            Description = description;
        }

        public string CategoryName { get; set; }
        public string Description { get; set; }
    }
}

