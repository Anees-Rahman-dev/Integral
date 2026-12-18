namespace Integral.IdentityService.Domain.Common
{
    public interface ITenantOwnedEntity
    {
        Guid TenantId { get; set; }
    }
}

//Why are we creating this interface?
//Instead of checking every entity individually when saving database records, we can identify tenant-owned entities using a common interface.