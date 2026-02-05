using swinlogbeat_cs.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace swinlogbeat_cs.Filter
{
    class EqFilter  : FilterBase,IFilter
    {
        bool IFilter.Hit(string input)
        {
            if (base.FilterCfg.Method == MethodType.neq)
            {
                return !base.FilterCfg.Value.Equals(input,StringComparison.OrdinalIgnoreCase);
            }
            return base.FilterCfg.Value.Equals(input, StringComparison.OrdinalIgnoreCase);
        }
    }
}
