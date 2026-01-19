using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.DTO
{
    public class MultipleShiftProcessDTO
    {
        public List<String> ShiftId { get; set; }
        public String? ModifiedBy { get; set; }
    }
}
