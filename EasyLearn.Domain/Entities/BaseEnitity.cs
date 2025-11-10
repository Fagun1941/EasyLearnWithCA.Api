using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyLearnWithCA.Domain.Entities
{
    public class BaseEnitity
    {
        public bool IsDeleted { get; set; } = false;
    }
}
