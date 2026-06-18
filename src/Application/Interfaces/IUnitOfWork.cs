using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        IRepository<Domain.Entities.RefreshToken> RefreshTokens { get; }
        Task<int> CompleteAsync();
    }
}
