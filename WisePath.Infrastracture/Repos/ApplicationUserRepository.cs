using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WisePath.Domain.Interfaces;
using WisePath.Domain.Models;
using WisePath.Infrastracture.DataDBcontext;

namespace WisePath.Infrastracture.Repos;
public class ApplicationUserRepository : Repository<ApplicationUser> , IApplicationUser
{
    public ApplicationUserRepository(AppDBContext appDBContext) : base(appDBContext)
    {
        
    }

    public void Add(IApplicationUser entity)
    {
        throw new NotImplementedException();
    }

    public void AddRange(IEnumerable<IApplicationUser> entities)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<IApplicationUser> Get(Expression<Func<IApplicationUser, bool>>? expression = null, bool tracked = false, params Expression<Func<IApplicationUser, object>>[] includeProperties)
    {
        throw new NotImplementedException();
    }

    public IApplicationUser? GetOne(Expression<Func<IApplicationUser, bool>> expression, bool tracked = false, params Expression<Func<IApplicationUser, object>>[] includeProperties)
    {
        throw new NotImplementedException();
    }

    public void Remove(IApplicationUser entity)
    {
        throw new NotImplementedException();
    }

    public void RemoveRange(IEnumerable<IApplicationUser> entities)
    {
        throw new NotImplementedException();
    }
}
