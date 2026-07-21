using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Codesys_Automation.User_Controls
{
    public interface ICustomControl : IEnumerable
    {
        string Comment { get; set; }
    }
}
