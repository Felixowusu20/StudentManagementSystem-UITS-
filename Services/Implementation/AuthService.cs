using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentPortalApi.Models;
using StudentPortalApi.Models.Data;
using StudentPortalApi.Models.Dtos;
using StudentPortalApi.Services;
using StudentPortalApi.Services.Interface;

namespace StudentPortalApi.Services.Implementation;

public sealed class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ITokenService _tokenService;
    private readonly SmsContext _context;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        ITokenService tokenService,
        SmsContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _context = context;
    }

    public async Task<AuthResult<RegisterResponseData>> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim();
        var user = new ApplicationUser
        {
            Email = email,
            UserName = email,
            FirstName = request.FirstName?.Trim(),
            LastName = request.LastName?.Trim(),
        };

        var createResult = await _userManager.CreateAsync(user, request.Password).ConfigureAwait(false);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors.Select(e => e.Description).ToArray();
            return AuthResult<RegisterResponseData>.Fail("Registration failed", errors);
        }

        const string role = "Student";
        if (!await _roleManager.RoleExistsAsync(role).ConfigureAwait(false))
            await _roleManager.CreateAsync(new IdentityRole(role)).ConfigureAwait(false);

        await _userManager.AddToRoleAsync(user, role).ConfigureAwait(false);

        var roles = await _userManager.GetRolesAsync(user).ConfigureAwait(false);
        var token = _tokenService.CreateToken(user, roles);

        var payload = new RegisterResponseData(
            token.AccessToken,
            token.ExpiresAtUtc,
            new UserSummary(user.Id, user.Email ?? email, user.FirstName, user.LastName));

        return AuthResult<RegisterResponseData>.Ok(payload, "Registration successful");
    }

    public async Task<AuthResult<LoginResponseData>> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim();
        var user = await _userManager.FindByEmailAsync(email).ConfigureAwait(false);
        if (user is null)
            return AuthResult<LoginResponseData>.Fail("Invalid credentials.");

        var passwordOk = await _signInManager
            .CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: false)
            .ConfigureAwait(false);
        if (!passwordOk.Succeeded)
            return AuthResult<LoginResponseData>.Fail("Invalid credentials.");

        var roles = await _userManager.GetRolesAsync(user).ConfigureAwait(false);
        var token = _tokenService.CreateToken(user, roles);

        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == user.Id, ct)
            .ConfigureAwait(false);

        StudentSummary? studentSummary = student is null
            ? null
            : new StudentSummary(
                student.StudentId,
                student.FirstName,
                student.LastName,
                student.BirthDate,
                student.Phone,
                student.GenderId,
                student.CollegeId,
                student.ProgrammeId,
                student.DepartmentId,
                student.FacultyId,
                student.LevelId);

        var payload = new LoginResponseData(
            token.AccessToken,
            token.ExpiresAtUtc,
            new UserSummary(user.Id, user.Email ?? email, user.FirstName, user.LastName),
            studentSummary);

        return AuthResult<LoginResponseData>.Ok(payload, "Login successful");
    }
}
