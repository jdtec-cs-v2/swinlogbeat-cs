using swinlogbeat_cs.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace swinlogbeat_cs.Filter
{
    class FilterBase
    {
        private FilterCfg filterCfg;
        public FilterCfg FilterCfg { get => filterCfg; set => filterCfg = value; }
    }

    class FilterBuilder
    {
        private List<FilterCfg> filterCfgs;
        private List<FilterBase> filters;

        public List<FilterCfg> Filters { get => filterCfgs; set => filterCfgs = value; }

        public static FilterBuilder Build(List<FilterCfg> filters)
        {
            FilterBuilder ret =new FilterBuilder { filterCfgs = filters };
            ret.GenerateFilter();

            return ret;
        }


        public bool Judge(string input)
        {
            bool hit = true;

            foreach(var item in this.filters)
            {
                if (item.FilterCfg.Cond == CondType.or)
                {
                    if ((item as IFilter).Hit(input))
                    {
                        hit = hit || true;
                        // already ture , then break
                        break;
                    }
                    else
                    {
                        hit = hit || false;
                    }

                }

                if (item.FilterCfg.Cond == CondType.and)
                {
                    if((item as IFilter).Hit(input))
                    {
                        hit = hit && true;
                    }
                    else
                    {
                        hit = hit && false;
                    }
                    
                }
            }

            return hit;
        }

        private void GenerateFilter()
        {
            List<FilterBase> ret = new List<FilterBase>();

            foreach(var item in this.Filters)
            {
                switch (item.Method)
                {
                    case MethodType.contain:
                        ret.Add(new ContainFilter { FilterCfg = item });
                        break;

                    case MethodType.eq:
                        ret.Add(new EqFilter { FilterCfg = item });
                        break;

                    case MethodType.neq:
                        ret.Add(new EqFilter { FilterCfg = item });
                        break;

                    case MethodType.ncontain:
                        ret.Add(new ContainFilter { FilterCfg = item });
                        break;

                    case MethodType.regex:
                        ret.Add(new RegexFilter { FilterCfg = item });
                        break;

                    default:
                        ret.Add(new ContainFilter { FilterCfg = item });
                        break;
                }
               
            }
            this.filters = ret;

        }
    }
}