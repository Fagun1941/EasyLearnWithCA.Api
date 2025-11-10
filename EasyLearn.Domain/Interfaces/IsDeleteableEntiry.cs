using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Domain.Interfaces
{
    public interface IDeleteableEntity
    {
        public bool IsDeleted { get; set; }
    }
}
