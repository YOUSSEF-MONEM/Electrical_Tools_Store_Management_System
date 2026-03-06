using ElectricalToolsStore.Application.DTOs.Auth;
using ElectricalToolsStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.InterfacesServices
{
    public interface IAuthServicecs
    {
        Task<AuthResponseDto> Register(RegisterUserDto registerUserDto);
        Task<AuthResponseDto> Login(LoginDto loginDto);
        Task<AuthResponseDto> RefreshToken(string refreshToken);


    }
}
