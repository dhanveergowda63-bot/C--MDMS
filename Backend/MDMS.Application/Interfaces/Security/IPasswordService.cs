
using MDMS.Domain.Entities;

namespace MDMS.Application.Interfaces.Security;

public interface IPasswordService
{
    string HashPassword(
        User user,
        string password);

    bool VerifyPassword(
        User user,
        string password);

    bool NeedsRehash(
        User user,
        string password);
}
