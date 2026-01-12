
using DataAccess.EFCore;
using DataAccess.Repositories.Abstract;

namespace DataAccess.Repositories.Concrete.EFCore
{
    public class EFProductRepository : EFBaseRepository<Product, AppDbContext>, IProductRepository
    {
        public EFProductRepository(AppDbContext context) : base(context)
        {
        }
    }
}
