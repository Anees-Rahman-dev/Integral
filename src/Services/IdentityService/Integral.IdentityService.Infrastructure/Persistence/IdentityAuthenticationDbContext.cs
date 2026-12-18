using Microsoft.EntityFrameworkCore;

namespace Integral.IdentityService.Infrastructure.Persistence
{
    public sealed class IdentityAuthenticationDbContext
        : IdentityDbContext
    {
        public IdentityAuthenticationDbContext(
            DbContextOptions<IdentityAuthenticationDbContext> options)
            : base(options)
        {
        }

        protected override bool IsAuthenticationContext => true;
    }
}
//Why do we need this class?
//During login, the user does not have an access token yet.

//During registration, the organization itself does not exist yet.

//During refresh, we may have an expired access token.

//Therefore, these operations cannot depend on an authenticated tenant context.