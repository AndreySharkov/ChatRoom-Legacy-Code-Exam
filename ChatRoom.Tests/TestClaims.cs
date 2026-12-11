using System.Security.Claims;

using ChatRoom.Data;

namespace ChatRoom.Tests
{
    public static class TestClaims
    {
        public static ClaimsPrincipal CreatePrincipal(ChatUser user)
        {
            ClaimsIdentity identity = new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, user.Id) },
                authenticationType: "Test");

            return new ClaimsPrincipal(identity);
        }
    }
}