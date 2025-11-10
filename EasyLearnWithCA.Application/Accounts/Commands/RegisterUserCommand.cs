using EasyLearnWithCA.Application.Accounts.DTOs;
using EasyLearnWithCA.Application.Interfaces;
using EasyLearnWithCA.Domain.Entities;
using EasyLearnWithCA.Repository.IRepository;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EasyLearnWithCA.Application.Accounts.Commands
{
    public record RegisterUserCommand(RegisterDTO RegisterDto) : IRequest<IdentityResult>;

    // Handler
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, IdentityResult>
    {
        private readonly IAccountRepository _repository;
        private readonly IAdminRepository _adminRepository;

        public RegisterUserCommandHandler(IAccountRepository repository, IAdminRepository adminRepository)
        {
            _repository = repository;
            _adminRepository = adminRepository;
        }

        public async Task<IdentityResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var user = new ApplicationUser
            {
                UserName = request.RegisterDto.Email,
                Email = request.RegisterDto.Email,
                FullName = request.RegisterDto.Name
            };

            var result = await _repository.RegisterUserAsync(user, request.RegisterDto.Password);

            if (!result.Succeeded) return result;

            await _adminRepository.AddStudentRoleAsync(user);

            return result;
        }
    }
}
