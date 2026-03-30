# Identity ViewModels & Services Guide

This guide explains how to use the new Identity ViewModels and Services for managing users and roles in your Blazor application with FluentUI components.

## What Was Created

### DTOs (Data Transfer Objects)
- **UserDTO** - Represents user data with properties like Email, UserName, PhoneNumber, Roles, etc.
- **RoleDTO** - Represents role data with Name and NormalizedName properties
- **UserClaimDTO** - For managing user claims

### Services
- **IUserService / UserService** - Handles all user operations
- **IRoleService / RoleService** - Handles all role operations

### ViewModels
- **IUserViewModel / UserViewModel** - ViewModel for user management pages
- **IRoleViewModel / RoleViewModel** - ViewModel for role management pages

### Example Pages
- **/admin/users** - User management page with FluentUI components
- **/admin/roles** - Role management page with FluentUI components

## Registration in Program.cs

All services are already registered in your `Program.cs`:

```csharp
// Identity services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();

// Identity view models
builder.Services.AddScoped<IUserViewModel, UserViewModel>();
builder.Services.AddScoped<IRoleViewModel, RoleViewModel>();

// RoleManager support
builder.Services.AddIdentityCore<IdentityUser>(...)
    .AddRoles<IdentityRole>()
    .AddRoleManager()
```

## Usage Examples

### Basic CRUD Operations in a Razor Page

```razor
@page "/admin/users"
@inject IUserViewModel UserViewModel

@code {
    private List<UserDTO> users = new();

    protected override async Task OnInitializedAsync()
    {
        var filter = new QueryFilter
        {
            Page = 1,
            PageSize = 50,
            Search = ""
        };

        var result = await UserViewModel.SearchAsync(filter);

        // Handle result using LanguageExt Either pattern
        result.Match(
            usersList => users = usersList.ToList(),
            error => {
                // Handle error - error.Description contains the message
                Console.WriteLine($"Error: {error.Description}");
            }
        );
    }

    private async Task CreateUser()
    {
        var newUser = new UserDTO
        {
            UserName = "johndoe",
            Email = "john@example.com",
            PhoneNumber = "1234567890",
            EmailConfirmed = true
        };

        var result = await UserViewModel.CreateAsync(newUser, "SecurePassword123!");

        result.Match(
            user => {
                // Success - user created
                Console.WriteLine($"User created: {user.UserName}");
            },
            error => {
                // Handle error
                Console.WriteLine($"Error: {error.Code} - {error.Description}");
            }
        );
    }

    private async Task UpdateUser(UserDTO user)
    {
        user.PhoneNumber = "9876543210";

        var result = await UserViewModel.EditAsync(user);

        result.Match(
            updatedUser => {
                // Success
            },
            error => {
                // Handle error
            }
        );
    }

    private async Task DeleteUser(string userId)
    {
        var result = await UserViewModel.DeleteAsync(userId);

        result.Match(
            success => {
                // User deleted successfully
            },
            error => {
                // Handle error
            }
        );
    }
}
```

### Managing User Roles

```razor
@code {
    private async Task AddUserToRole(string userId, string roleName)
    {
        var result = await UserViewModel.AddToRoleAsync(userId, roleName);

        result.Match(
            success => {
                // Role added
            },
            error => {
                if (error == UserError.RoleNotFound)
                {
                    // Role doesn't exist
                }
            }
        );
    }

    private async Task RemoveUserFromRole(string userId, string roleName)
    {
        var result = await UserViewModel.RemoveFromRoleAsync(userId, roleName);
        // Handle result...
    }

    private async Task<List<string>> GetUserRoles(string userId)
    {
        var result = await UserViewModel.GetRolesAsync(userId);

        return result.Match(
            roles => roles.ToList(),
            error => new List<string>()
        );
    }
}
```

### Password Management

```razor
@code {
    private async Task ChangePassword(string userId, string currentPassword, string newPassword)
    {
        var result = await UserViewModel.ChangePasswordAsync(userId, currentPassword, newPassword);

        result.Match(
            success => {
                // Password changed
            },
            error => {
                if (error == UserError.PasswordMismatch)
                {
                    // Current password is incorrect
                }
            }
        );
    }

    private async Task ResetUserPassword(string userId, string token, string newPassword)
    {
        var result = await UserViewModel.ResetPasswordAsync(userId, token, newPassword);

        result.Match(
            success => {
                // Password reset
            },
            error => {
                if (error == UserError.InvalidToken)
                {
                    // Token is invalid or expired
                }
            }
        );
    }

    private async Task<string> GeneratePasswordResetToken(string userId)
    {
        var result = await UserViewModel.GeneratePasswordResetTokenAsync(userId);

        return result.Match(
            token => token,
            error => string.Empty
        );
    }
}
```

### Email Confirmation

```razor
@code {
    private async Task SendEmailConfirmation(string userId)
    {
        var result = await UserViewModel.GenerateEmailConfirmationTokenAsync(userId);

        result.Match(
            token => {
                // Send email with token
                var callbackUrl = $"https://yourapp.com/confirm-email?userId={userId}&token={token}";
                // Use your email service to send the email
            },
            error => {
                // Handle error
            }
        );
    }

    private async Task ConfirmEmail(string userId, string token)
    {
        var result = await UserViewModel.ConfirmEmailAsync(userId, token);

        result.Match(
            success => {
                // Email confirmed
            },
            error => {
                if (error == UserError.InvalidToken)
                {
                    // Token is invalid or expired
                }
            }
        );
    }
}
```

### Role Management

```razor
@page "/admin/roles"
@inject IRoleViewModel RoleViewModel

@code {
    private List<RoleDTO> roles = new();

    protected override async Task OnInitializedAsync()
    {
        var filter = new QueryFilter { Page = 1, PageSize = 50 };
        var result = await RoleViewModel.SearchAsync(filter);

        result.Match(
            rolesList => roles = rolesList.ToList(),
            error => { /* Handle error */ }
        );
    }

    private async Task CreateRole(string roleName)
    {
        var newRole = new RoleDTO { Name = roleName };
        var result = await RoleViewModel.CreateAsync(newRole);

        result.Match(
            role => {
                // Role created
            },
            error => {
                if (error == RoleError.RoleExists)
                {
                    // Role already exists
                }
            }
        );
    }

    private async Task CheckRoleExists(string roleName)
    {
        var result = await RoleViewModel.RoleExistsAsync(roleName);

        result.Match(
            exists => {
                if (exists)
                {
                    // Role exists
                }
            },
            error => { /* Handle error */ }
        );
    }
}
```

## Error Handling

All service methods return `Either<T, Error>` from LanguageExt for functional error handling:

```csharp
public static class UserError
{
    public static readonly Error NotFound = new Error("UserError.NotFound", "User not found");
    public static readonly Error UserExists = new Error("UserError.Exists", "User already exists");
    public static readonly Error PasswordMismatch = new Error("UserError.PasswordMismatch", "Incorrect password");
    public static readonly Error InvalidToken = new Error("UserError.InvalidToken", "Invalid token");
    public static readonly Error RoleNotFound = new Error("UserError.RoleNotFound", "Role not found");
}

public static class RoleError
{
    public static readonly Error NotFound = new Error("RoleError.NotFound", "Role not found");
    public static readonly Error RoleExists = new Error("RoleError.Exists", "Role already exists");
    public static readonly Error HasUsers = new Error("RoleError.HasUsers", "Role cannot be deleted while it has users");
}
```

## Using with FluentUI Components

The example pages show how to use these ViewModels with FluentUI components:

- **FluentDataGrid** - Display users/roles with pagination and sorting
- **FluentDialog** - Create/Edit modals
- **FluentTextField** - Input fields with validation
- **FluentButton** - Actions with icons
- **FluentCheckbox** - Boolean properties
- **FluentIcon** - Visual indicators

## Best Practices

1. **Always handle Either results** - Use `.Match()` to handle both success and error cases
2. **Authorize admin pages** - Use `[Authorize(Roles = "Admin")]` attribute
3. **Validate inputs** - Use DataAnnotations and ValidationMessage components
4. **Show appropriate feedback** - Display success/error messages to users
5. **Check for existing users/roles** - Before creating, check if they already exist
6. **Use transactions** - When performing multiple operations, consider wrapping them
7. **Handle lockouts** - Be aware of user lockout status when performing operations

## Security Considerations

1. **Always require authorization** for admin pages
2. **Validate all inputs** before passing to services
3. **Use strong password requirements** (handled by Identity options)
4. **Log all administrative actions** for audit trails
5. **Implement rate limiting** for sensitive operations
6. **Use HTTPS** for all authentication operations
7. **Consider 2FA** for admin accounts

## Next Steps

1. Create initial admin user in database or through seeding
2. Set up role-based authorization for your application
3. Customize Identity options in Program.cs (password requirements, lockout settings, etc.)
4. Add email service implementation for email confirmation
5. Implement user profile management pages
6. Add audit logging for admin actions
7. Consider implementing user impersonation for support

## Troubleshooting

**"Service not registered" error**
- Ensure services are registered in Program.cs
- Check that your page has `@rendermode InteractiveServer` if needed

**"Role not found" error**
- Make sure the role exists before adding users to it
- Use `RoleExistsAsync` to check first

**"User not found" error**
- Verify the user ID is correct (should be string representation of Guid)
- Use `GetByIdAsync` to check if user exists before operations

**Database errors**
- Ensure migrations are applied
- Check database connection string
- Verify Identity tables are created