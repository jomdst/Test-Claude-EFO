using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Base
{
    public abstract class BaseRepository<TDbContext> : IBaseRepository<TDbContext> where TDbContext : BaseDataContext
    {
        public abstract TDbContext CreateNewReadDataContext();

        public abstract TDbContext CreateNewWriteDataContext();

        public virtual void UseReaderDataContext(Action<TDbContext> useContext)
        {
            using (var ctx = CreateNewReadDataContext())
            {
                useContext(ctx);
            }
        }

        public async Task UseReaderDataContextAsync(Func<TDbContext, Task> useContext)
        {
            using (var ctx = CreateNewReadDataContext())
            {
                await useContext(ctx);
            }
        }

        public void UseWriterDataContext(Action<TDbContext> useContext)
        {
            using (var ctx = CreateNewWriteDataContext())
            {
                useContext(ctx);
            }
        }

        public async Task UseWriterDataContextAsync(Func<TDbContext, Task> useContext)
        {
            using (var ctx = CreateNewWriteDataContext())
            {
                await useContext(ctx);
            }
        }
    }
}
