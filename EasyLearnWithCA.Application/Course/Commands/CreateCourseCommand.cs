using EasyLearnWithCA.Application.Course.DTOs;
using EasyLearnWithCA.Application.Interfaces;
using MediatR;
using Entities = EasyLearnWithCA.Domain.Entities;


namespace EasyLearnWithCA.Application.Course.Commands
{
    public record CreateCourseCommand(CreateCourseDTO Course) : IRequest<int>;

    public class CreateCourseHandler : IRequestHandler<CreateCourseCommand, int>
    {
        private readonly IRepository<Entities.Course> _repo;

        public CreateCourseHandler(IRepository<Entities.Course> repo)
        {
            _repo = repo;
        }

        public async Task<int> Handle(CreateCourseCommand request, CancellationToken ct)
        {
            var Dto = request.Course;
            var course = new Entities.Course
            {
                Title = Dto.Title,
                Description = Dto.Description,
                Price = Dto.Price,
                CategoryCourseId = Dto.CategoryCourseId,
                TeacherId = Dto.TeacherId,
                MaxNumberOfEnroll = Dto.MaxNumberEnroll,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(course, ct);
            await _repo.SaveChangesAsync(ct);

            return course.CourseId;
        }
    }
}
