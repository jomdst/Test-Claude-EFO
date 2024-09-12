using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Base
{
    public interface IBaseRepository<TDbContext> where TDbContext : DbContext
    {
        TDbContext CreateNewReadDataContext();
        TDbContext CreateNewWriteDataContext();

        void UseReaderDataContext(Action<TDbContext> useContext);
        void UseWriterDataContext(Action<TDbContext> useContext);

        Task UseReaderDataContextAsync(Func<TDbContext, Task> useContext);
        Task UseWriterDataContextAsync(Func<TDbContext, Task> useContext);
    }
}
