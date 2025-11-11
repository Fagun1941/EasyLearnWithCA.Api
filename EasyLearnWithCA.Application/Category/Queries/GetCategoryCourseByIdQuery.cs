using EasyLearnWithCA.Application.Category.DTOs;
using EasyLearnWithCA.Application.Interfaces;
using EasyLearnWithCA.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Application.Category.Queries
{
    public record GetCategoryCourseByIdQuery(int Id) : IRequest<CategoryCourseDto?>;

    public class GetCategoryCourseByIdHandler : IRequestHandler<GetCategoryCourseByIdQuery, CategoryCourseDto?>
    {
        private readonly IRepository<CategoryCourse> _repo;

        public GetCategoryCourseByIdHandler(IRepository<CategoryCourse> repo)
        {
            _repo = repo;
        }

        public async Task<CategoryCourseDto?> Handle(GetCategoryCourseByIdQuery request, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(request.Id, ct);
            if (entity == null) return null;

            return new CategoryCourseDto(entity.CategoryCourseId, entity.CategoryCourseName, entity.CourseDescription);
        }
    }

}
