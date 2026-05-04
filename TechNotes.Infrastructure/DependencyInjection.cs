using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TechNotes.Application.Abstractions;
using TechNotes.Domain.Abstractions;
using TechNotes.Domain.Notes;
using TechNotes.Domain.Products;
using TechNotes.Domain.User;
using TechNotes.Infrastructure;
using TechNotes.Infrastructure.Authentication;
using TechNotes.Infrastructure.Repositories;

namespace TechNotes.Infrastructure;

public static class DependencyInjecction
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(Options =>
            Options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly("TechNotes.Infrastructure")
            )
        );

    

        // Registro del Contexto de Base de Datos para MediatR
        services.AddScoped<IApplicationDbContext>(sp => 
            sp.GetRequiredService<ApplicationDbContext>());

        // Registro de Contexto de Usuario (para saber quién está logueado)
        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, UserContext>();

        // Repositorios
        services.AddScoped<INoteRepository, NoteRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<TechNotes.Domain.Tickects.ITicketRepository, TechNotes.Infrastructure.Repositories.TicketRepository>();


        services.AddScoped<IUnitOfWork>(sp => 
                sp.GetRequiredService<ApplicationDbContext>());
        
        AddAuthentication(services);
    

        return services;
    }

    private static void AddAuthentication(IServiceCollection services)
    {
        // *** ESTA LÍNEA ES LA QUE HACÍA EXPLOTAR EL DOTNET RUN ***
        // Usamos la ruta completa para que MediatR encuentre TU servicio.
        services.AddScoped<TechNotes.Application.Authentication.IAuthenticationService, TechNotes.Infrastructure.Authentication.AuthenticationService>();

        services.AddScoped<AuthenticationStateProvider, ServerAuthenticationStateProvider>();
       

        services.PostConfigure<CookieAuthenticationOptions>(IdentityConstants.ApplicationScheme, options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/logout";
    options.AccessDeniedPath = "/access-denied";
    options.Cookie.Name = "TechNotesAuth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

        services.AddIdentityCore<User>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();
    }
}