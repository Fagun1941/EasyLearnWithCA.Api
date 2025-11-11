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
    public record DeleteCategoryCourseCommand(int Id) : IRequest<bool>;

    public class DeleteCategoryCourseHandler : IRequestHandler<DeleteCategoryCourseCommand, bool>
    {
        private readonly IRepository<CategoryCourse> _repo;

        public DeleteCategoryCourseHandler(IRepository<CategoryCourse> repo)
        {
            _repo = repo;
        }

        public async Task<bool> Handle(DeleteCategoryCourseCommand request, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(request.Id, ct);
            if (entity == null) return false;

            await _repo.DeleteAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return true;
        }
    }

}
