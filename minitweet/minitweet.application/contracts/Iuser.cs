

using minitweet.application.DTOs;

namespace minitweet.application.contracts
{
    public interface Iuser
    {
        Task<RegisterationResponse> RegisterUserAsync(RegisterUserDTO registerUserDTO);
        Task<LoginResponse> LoginUserAsync(LoginDTO loginDTO);

        Task<LoginResponse> ExternalLoginUserAsync(string remoteServerURL);



    }
}
