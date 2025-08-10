using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace HospitalManagement.UI.Auth
{
    public class TokenProvider
    {
        public string? AccessToken { get; set; }
        public DateTimeOffset? ExpiresAt { get; set; }
        public void Clear() { AccessToken = null; ExpiresAt = null; }
    }

    public class AuthHeaderHandler : DelegatingHandler
    {
        private readonly TokenProvider _tokens;
        public AuthHeaderHandler(TokenProvider tokens) => _tokens = tokens;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            if (!string.IsNullOrWhiteSpace(_tokens.AccessToken))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokens.AccessToken);
            return base.SendAsync(req, ct);
        }
    }

    // Auth state provider that builds ClaimsPrincipal from JWT
    public class JwtAuthStateProvider : AuthenticationStateProvider
    {
        private readonly TokenProvider _tokens;
        public JwtAuthStateProvider(TokenProvider tokens) => _tokens = tokens;

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(BuildState());

        public void NotifyUserAuthentication() => NotifyAuthenticationStateChanged(Task.FromResult(BuildState()));
        public void NotifyUserLogout()
        {
            _tokens.Clear();
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()))));
        }

        private AuthenticationState BuildState()
        {
            if (string.IsNullOrWhiteSpace(_tokens.AccessToken))
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(_tokens.AccessToken);

            var identity = new ClaimsIdentity(jwt.Claims, "jwt");
            var user = new ClaimsPrincipal(identity);
            return new AuthenticationState(user);
        }
    }

}
