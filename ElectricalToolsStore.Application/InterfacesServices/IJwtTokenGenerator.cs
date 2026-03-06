using ElectricalToolsStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.InterfacesServices
{
    public interface IJwtTokenGenerator
    {
        string GenerateAccessToken(User user);
        RefreshToken GenerateRefreshToken();
    }
}
