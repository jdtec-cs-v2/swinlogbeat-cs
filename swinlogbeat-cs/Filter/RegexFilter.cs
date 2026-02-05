using System.Text.RegularExpressions;

namespace swinlogbeat_cs.Filter
{
    class RegexFilter : FilterBase, IFilter
    {
        bool IFilter.Hit(string input)
        {
            string pattern = this.FilterCfg.Value;
            return Regex.IsMatch(input, pattern);
        }
    }
}
