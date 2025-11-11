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
    public record GetAllCategoryCoursesQuery() : IRequest<List<CategoryCourseDto>>;

    public class GetAllCategoryCoursesHandler : IRequestHandler<GetAllCategoryCoursesQuery, List<CategoryCourseDto>>
    {
        private readonly IRepository<CategoryCourse> _repo;

        public GetAllCategoryCoursesHandler(IRepository<CategoryCourse> repo)
        {
            _repo = repo;
        }

        public async Task<List<CategoryCourseDto>> Handle(GetAllCategoryCoursesQuery request, CancellationToken ct)
        {
            var data = await _repo.GetAllAsync(ct);

            return data.Select(x => new CategoryCourseDto(
                x.CategoryCourseId,
                x.CategoryCourseName,
                x.CourseDescription
            )).ToList();
        }
    }
}
