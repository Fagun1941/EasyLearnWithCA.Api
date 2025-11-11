using EasyLearnWithCA.Application.Interfaces;
using EasyLearnWithCA.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Application.Category.Commands
{
    public record UpdateCategoryCourseCommand(int Id, string Name, string Description) : IRequest<bool>;

    public class UpdateCategoryCourseHandler : IRequestHandler<UpdateCategoryCourseCommand, bool>
    {
        private readonly IRepository<CategoryCourse> _repo;

        public UpdateCategoryCourseHandler(IRepository<CategoryCourse> repo)
        {
            _repo = repo;
        }

        public async Task<bool> Handle(UpdateCategoryCourseCommand request, CancellationToken ct)
        {
            var item = await _repo.GetByIdAsync(request.Id, ct);
            if (item == null) return false;

            item.CategoryCourseName = request.Name;
            item.CourseDescription = request.Description;

            await _repo.UpdateAsync(item, ct);
            await _repo.SaveChangesAsync(ct);
            return true;
        }
    }

}
