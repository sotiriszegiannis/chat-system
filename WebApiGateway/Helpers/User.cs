using System.Security.Claims;
using Repository;
using Shared.Enums;

namespace WebApiGateway.Session
{
    public class User
    {
        private readonly ILogger<User> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;
        public User(ILogger<User> logger, IHttpContextAccessor httpContextAccessor, IUserRepository userRepository)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
        }
        public int GetId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.UserData)!;
            var userId = userIdClaim?.Value;
            return int.Parse(userId!);
        }
        public async Task<AvatarGenderTypeEnum> GetAvatarGenderType()
        {
            var user = await _userRepository.Get(GetId());
            var avatarGenderTypeFromDb = user?.AvatarGenderType;
            if (!avatarGenderTypeFromDb.HasValue)
            {
                return AvatarGenderTypeEnum.Male;
            }
            else
                return avatarGenderTypeFromDb.Value;
        }
    }
}
