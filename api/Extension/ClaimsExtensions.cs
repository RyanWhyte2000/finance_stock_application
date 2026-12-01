using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Extension
{
    public static class ClaimsExtensions
    {
        public static string GetUserName(this System.Security.Claims.ClaimsPrincipal user)
        {
            return user?.Claims?.SingleOrDefault(x => x.Type.Equals("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"))?.Value;
        }
    }
}