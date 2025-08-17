using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using minitweet.application.contracts;
using minitweet.application.DTOs;
using minitweet.domain.entities;
using minitweet.infrastructure.data;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace minitweet.infrastructure.Repo
{
    public class UserRepo : Iuser
    {
        private readonly AppDbContext appDbContext;
        private readonly IConfiguration configuration;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public UserRepo(AppDbContext appDbContext,  
                        IConfiguration configuration, 
                        UserManager<ApplicationUser> userManager, 
                        SignInManager<ApplicationUser> signInManager)
        {
            this.appDbContext = appDbContext;
            this.configuration = configuration;
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        private Claim[] GetClaims(ApplicationUser user,IList<string> roles ) {
            var userClaims = new Claim[]
            {
                new Claim("UserId", user.Id.ToString()),
                //new Claim(ClaimTypes.Name, user.Name),
                new Claim("Gender", user.Gender),
                new Claim("Age",(DateTime.Now.Year - user.DOB.Year).ToString()),
                new Claim(ClaimTypes.Role, roles.FirstOrDefault()),
            };
            return userClaims;
        }

        private Claim[] GetExternalUserClaims(ApplicationUser user)
        {
            var userClaims = new Claim[]
            {
                new Claim("UserId", user.Id.ToString()),
                //new Claim(ClaimTypes.Name, user.Name),
                //new Claim("Gender", user.Gender),
                //new Claim("Age",(DateTime.Now.Year - user.DOB.Year).ToString()),
                new Claim(ClaimTypes.Role,"User"),
            };
            return userClaims;
        }

        public async Task<LoginResponse> LoginUserAsync(LoginDTO loginDTO)
        {
            var user = await userManager.FindByEmailAsync(loginDTO.Email);
            if (user != null && await userManager.CheckPasswordAsync(user, loginDTO.Password))
            {
               
                var jwtToken = await GenerateJWTToken(user);
                return new LoginResponse(true,"", jwtToken);
            }
            else
                return new LoginResponse(false, "Username or password is incorrect");
        }

        private async Task<string> GenerateJWTToken(ApplicationUser user, bool isExternalUser = false) {
            var roles = await userManager.GetRolesAsync(user);
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);
            Claim[] userClaims = [];
            if (isExternalUser)
            {
                userClaims = GetExternalUserClaims(user);
            }
            else
                userClaims = GetClaims(user, roles);
            //var userClaims = new Claim[]
            //{
            //new Claim("UserId", user.Id.ToString()),
            ////new Claim(ClaimTypes.Name, user.Name),
            //new Claim("Gender", user.Gender),
            //new Claim("Age",(DateTime.Now.Year - user.DOB.Year).ToString()),
            //new Claim(ClaimTypes.Role, roles.FirstOrDefault()),
            //};

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(userClaims),
                Expires = DateTime.UtcNow.AddDays(5),
                SigningCredentials=credentials
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var token = tokenHandler.WriteToken(securityToken);
            return token;

            //var token = new JwtSecurityToken(
            //        issuer: configuration["Jwt:Issuer"],
            //        audience: configuration["Jwt:Audience"],
            //        claims: userClaims,
            //        expires: DateTime.UtcNow.AddMinutes(5),
            //        signingCredentials: credentials
            //    );

            //return new JwtSecurityTokenHandler().WriteToken(token);

        } 

        public async Task<RegisterationResponse> RegisterUserAsync(RegisterUserDTO registerUserDTO)
        {
            ApplicationUser user = new ApplicationUser()
            {
                UserName = registerUserDTO.Email,
                Email = registerUserDTO.Email,
                FullName = registerUserDTO.FullName,
                Gender = registerUserDTO.Gender,
                DOB = DateOnly.FromDateTime(DateTime.Now.AddYears(-registerUserDTO.Age))
            };
            var result =  await userManager.CreateAsync(user, registerUserDTO.Password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, registerUserDTO.Role);
                return new RegisterationResponse(true, null);
            }
            else
                return new RegisterationResponse(false, result );
        }

        public  async Task<LoginResponse> ExternalLoginUserAsync(string remoteServerURL)
        {
            var info = await signInManager.GetExternalLoginInfoAsync();
            if (info == null)
                return new LoginResponse(false, "Error loading external login info.");

            var result = await signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false);
            if (result.Succeeded)
            {
                var user = await userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
                var token = await GenerateJWTToken(user); // use your token generator
                return new LoginResponse(true, "", token);
            }

            // If user doesn't exist, create them
            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            var userNew = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true // Optional: avoid email confirmation loop
            };
            var createResult = await userManager.CreateAsync(userNew);
            if (createResult.Succeeded)
            {
                await userManager.AddLoginAsync(userNew, info);
                var token = await GenerateJWTToken(userNew, true);
                return new LoginResponse(true, "", token);
            }
            return new LoginResponse(false, "Error adding user");

        }
    }
}
