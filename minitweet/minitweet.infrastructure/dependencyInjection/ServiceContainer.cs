using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using minitweet.application.contracts;
using minitweet.domain.entities;
using minitweet.infrastructure.data;
using minitweet.infrastructure.Repo;
using minitweet.infrastructure.services;
using System.Text;


namespace minitweet.infrastructure.dependencyInjection
{
    public static class ServiceContainer
    {

        public static IServiceCollection InfrastructureServices(this IServiceCollection services, IConfiguration configuration) {

            services.AddIdentityApiEndpoints<ApplicationUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>();

            services.Configure<IdentityOptions>(options => {
                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.User.RequireUniqueEmail = true;
            });

            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(
                    configuration.GetConnectionString("Default"),
                    b=> b.MigrationsAssembly( typeof(ServiceContainer).Assembly.FullName)),
                    ServiceLifetime.Scoped
                );

            services.AddAuthentication(options => {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = IdentityConstants.ApplicationScheme;
                options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
            })
                .AddJwtBearer(options => {
                options.SaveToken = false;
                options.TokenValidationParameters = new TokenValidationParameters {
                    ValidateIssuer = false,
                    ValidateAudience= false,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:key"]!))
                };
                
            }).AddGoogle(options => {
                options.ClientId = configuration["Authentication:Google:ClientId"];
                options.ClientSecret = configuration["Authentication:Google:ClientSecret"];
                options.CallbackPath = "/signin-google";
            });



            services.AddAuthorization(options => {
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                .RequireAuthenticatedUser()
                .Build();

                options.AddPolicy("FemalesOnly", policy => policy.RequireClaim("Gender", "Female"));
                options.AddPolicy("AgeUnder10", policy => policy.
                RequireAssertion(context => Int32.Parse(context.User.Claims.First(x=>x.Type == "Age").Value) >10 ) );
            });


            services.AddHttpContextAccessor();

            services.AddScoped<Iuser, UserRepo>();
            services.AddScoped<IUserProfile, UserProfileRepo>();
            services.AddScoped<IPost, PostRepo>();
            services.AddSingleton<IBlobService, BlobService>();
            services.AddSingleton<IQueueService, QueueService>();


            return services;
        }
    }
}
