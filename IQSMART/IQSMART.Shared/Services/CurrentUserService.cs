using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.IdentityModel.Tokens;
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
        private int?  _userId;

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

        public async Task<int> GetUserIdAsync()
        {
            if (_userId.HasValue)
                return _userId.Value;

            var authState = await _authProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            var userIdClaim = user.Claims.FirstOrDefault(c => c.Type == "UserId");
            _userId = userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;

            return _userId.Value;
        }

    }
}
