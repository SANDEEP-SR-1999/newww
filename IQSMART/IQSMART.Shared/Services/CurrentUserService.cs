using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Services
{
    public class CurrentUserService
    {
        private readonly AuthenticationStateProvider _authProvider;
        private string? _username;

        public CurrentUserService(AuthenticationStateProvider authProvider)
        {
            _authProvider = authProvider;
        }

        public async Task<string> GetUsernameAsync()
        {
            if (!string.IsNullOrEmpty(_username))
                return _username;

            var authState = await _authProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            _username = user.Identity?.IsAuthenticated == true ? user.Identity.Name : "";

            return _username;
        }
    }
}
