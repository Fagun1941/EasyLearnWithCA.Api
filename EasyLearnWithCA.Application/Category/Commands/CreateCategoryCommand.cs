using EasyLearnWithCA.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EasyLearnWithCA.Domain.Entities;


namespace EasyLearnWithCA.Application.Category.Commands
{
    public record CreateCategoryCommand(string Name, string Description) : IRequest<int>;

    public class CreateCategoryCourseHandler : IRequestHandler<CreateCategoryCommand, int>
    {
        private readonly IRepository<CategoryCourse> _repo;

        public CreateCategoryCourseHandler(IRepository<CategoryCourse> repo)
        {
            _repo = repo;
        }

        public async Task<int> Handle(CreateCategoryCommand request, CancellationToken ct)
        {
            var entity = new CategoryCourse
            {
                CategoryCourseName = request.Name,
                CourseDescription = request.Description
            };

            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);
            return entity.CategoryCourseId;
        }
    }

}
