using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace swinlogbeat_cs.Filter
{
    interface IFilter
    {
        bool Hit(string input);
    }   

}
