using System.Threading.Tasks;

namespace Movie.Core.DomainContracts.Auth;

public interface IAuthUnitOfWork
{
  IAuthenticatedRepository AuthenticatedRepository { get; }
  Task CompleteAsync();
}