using Microsoft.AspNetCore.Identity;
using PrinudnaNaplata.Models.Dto.Auth;
using PrinudnaNaplata.Models.Dtos.Auth;
using Riok.Mapperly.Abstractions;

namespace PrinudnaNaplata.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class AuthMapper
{
    [MapProperty(nameof(IdentityUser.UserName), nameof(ChangePasswordResponseDto.Username))]
    [MapperIgnoreTarget(nameof(ChangePasswordResponseDto.Roles))]
    public partial ChangePasswordResponseDto ToChangePasswordResponse(IdentityUser source);

    [MapProperty(nameof(IdentityUser.UserName), nameof(ResetPasswordResponseDto.Username))]
    [MapperIgnoreTarget(nameof(ResetPasswordResponseDto.Roles))]
    public partial ResetPasswordResponseDto ToResetPasswordResponse(IdentityUser source);
}