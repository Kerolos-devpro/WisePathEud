using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WisePath.Domain.Interfaces;
using WisePath.Infrastracture.DataDBcontext;

namespace WisePath.Infrastracture.Repos;
public class UnitOfWork : IUnitOfWork
{

    private readonly AppDBContext _context;

    public UnitOfWork(AppDBContext appDBContext)
    {
        _context = appDBContext;
        ApplicationUser = new ApplicationUserRepository(appDBContext);
    }

    public IApplicationUser ApplicationUser { get; private set; }

    public void Commit()
    {
        _context.SaveChanges();
    }
}


