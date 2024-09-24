using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities.Base
{
    public abstract class BaseTracked : BaseEntity
    {
        public BaseTracked()
        {

        }

        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public long UpdatedBy { get; set; }

        public void FillCreated(long userId)
        {
            CreatedBy = userId;
            CreatedOn = DateTime.UtcNow;

            UpdatedBy = userId;
            UpdatedOn = DateTime.UtcNow;
        }

        public void FillUpdated(long userId)
        {
            UpdatedBy = userId;
            UpdatedOn = DateTime.UtcNow;
        }
    }
}
