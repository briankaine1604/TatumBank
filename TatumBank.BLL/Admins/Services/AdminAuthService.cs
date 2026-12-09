using TatumBank.BLL.Admins.DTOs;
using TatumBank.BLL.Admins.Interface;
using TatumBank.BLL.Auth.Interface;
using TatumBank.BLL.Common;
using TatumBank.BLL.Common.Interface;

namespace TatumBank.BLL.Admins.Services
{
    public class AdminAuthService : IAdminAuthService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        public AdminAuthService(IAdminRepository adminRepository, IPasswordHasher passwordHasher, ITokenService tokenService)
        {
            _adminRepository = adminRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }
        public async Task<AdminLoginResponseDto?> LoginAsync(AdminLoginDtos request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var admin = await _adminRepository.GetByEmailAsync(email);

            if(admin == null)
            {
                return null;
            }

            if (!_passwordHasher.Verify(request.Password, admin.PasswordHash))
                return null;

            var (token, expiresAt) = _tokenService.CreateAdminToken(admin);

            return new AdminLoginResponseDto
            {
                Token = token,
                ExpiresAt = TimeHelper.ToLagos(expiresAt),
                Email = admin.Email
            };
        }
    }
}
