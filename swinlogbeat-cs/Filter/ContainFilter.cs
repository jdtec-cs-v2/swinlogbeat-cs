using swinlogbeat_cs.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace swinlogbeat_cs.Filter
{
    class ContainFilter : FilterBase, IFilter
    {
       
        bool IFilter.Hit(string input)
        {
            if (base.FilterCfg.Method == MethodType.ncontain)
            {
                return !input.Contains(this.FilterCfg.Value);
            }
            return input.Contains(this.FilterCfg.Value);
        }
    }
}
