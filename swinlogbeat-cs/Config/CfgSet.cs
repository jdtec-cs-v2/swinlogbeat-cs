using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Collections.Specialized;

namespace swinlogbeat_cs.Config
{

    class ConfigValue
    {
        private NameValueCollection logNames;
        private NameValueCollection eventIds;
        private NameValueCollection levels;
        private NameValueCollection providerNames;
        private NameValueCollection facility;
        private List<FilterCfg> filters;
        private string outputPath;
        private string udpServer;
        private int udpPort;
        private SyslogProtocol protocol;
        private Syslogformat format;
        private FormatFraming formatFraming;

        public NameValueCollection LogNames { get => logNames; set => logNames = value; }
        public NameValueCollection EventIds { get => eventIds; set => eventIds = value; }
        public NameValueCollection Levels { get => levels; set => levels = value; }
        public NameValueCollection ProviderNames { get => providerNames; set => providerNames = value; }
        public string OutputPath { get => outputPath; set => outputPath = value; }
        public string UdpServer { get => udpServer; set => udpServer = value; }
        public int UdpPort { get => udpPort; set => udpPort = value; }
        public List<FilterCfg> Filters { get => filters; set => filters = value; }
        public SyslogProtocol Protocol { get => protocol; set => protocol = value; }
        public NameValueCollection Facility { get => facility; set => facility = value; }
        public Syslogformat Format { get => format; set => format = value; }
        public FormatFraming FormatFraming { get => formatFraming; set => formatFraming = value; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("logNames:");
            if (this.logNames != null)
            {
                foreach (string key in this.logNames)
                {
                    sb.AppendLine($"\t{key}: {this.logNames[key]}");
                }
            }


            sb.AppendLine("EventIds:");
            if (this.eventIds != null)
            {
                foreach (string key in this.eventIds)
                {
                    sb.AppendLine($"\t{key}: {this.eventIds[key]}");
                }
            }

            sb.AppendLine("levels:");
            if (this.levels != null)
            {
                foreach (string key in this.levels)
                {
                    sb.AppendLine($"\t{key}: {this.levels[key]}");
                }
            }

            sb.AppendLine("providerNames:");
            if (this.providerNames != null)
            {
                foreach (string key in this.providerNames)
                {
                    sb.AppendLine($"\t{key}: {this.providerNames[key]}");
                }
            }

            sb.AppendLine("Facility:");
            if (this.Facility != null)
            {
                foreach (string key in this.Facility)
                {
                    sb.AppendLine($"\t{key}: {this.Facility[key]}");
                }
            }

            sb.AppendLine("filters:");
            if (this.Filters != null)
            {
                foreach (var element in this.Filters)
                {
                    sb.AppendLine($"\tId: {element.Id}, Value: {element.Value},Cond: {element.Cond},Method:{element.Method}");
                }
            }

            sb.AppendLine("outputPath:" + this.outputPath);
            sb.AppendLine("syslogServer:" + this.UdpServer);
            sb.AppendLine("syslogPort:" + this.udpPort);
            sb.AppendLine("syslogProtocol:" + this.protocol);
            sb.AppendLine("syslogformat:" + this.Format);
            sb.AppendLine("formatFraming:" + this.FormatFraming);
            return sb.ToString();

        }


        public static ConfigValue Parse()
        {
            ConfigValue ret = new ConfigValue();
            try
            {
                // parse config.
                ret.LogNames = (NameValueCollection)ConfigurationManager.GetSection("logName");
                ret.EventIds = (NameValueCollection)ConfigurationManager.GetSection("EventId");
                ret.Levels = (NameValueCollection)ConfigurationManager.GetSection("Level");
                ret.ProviderNames = (NameValueCollection)ConfigurationManager.GetSection("ProviderName");
                ret.Facility = (NameValueCollection)ConfigurationManager.GetSection("Facility");
                ret.OutputPath = ConfigurationManager.AppSettings["outputPath"];
                ret.UdpServer = ConfigurationManager.AppSettings["syslogServer"];
                ret.udpPort = int.Parse(ConfigurationManager.AppSettings["syslogPort"]);

                ret.protocol = (SyslogProtocol)Enum.Parse(typeof(SyslogProtocol), ConfigurationManager.AppSettings["syslogProtocol"]);
                ret.Format = (Syslogformat)Enum.Parse(typeof(Syslogformat), ConfigurationManager.AppSettings["syslogformat"]);
                ret.FormatFraming = (FormatFraming)Enum.Parse(typeof(FormatFraming), ConfigurationManager.AppSettings["formatFraming"]);

                FilterTypeSection section = (FilterTypeSection)ConfigurationManager.GetSection("Filter");
                ret.filters = new List<FilterCfg>();

                foreach (FilterCfg element in section.Filter)
                {
                    ret.filters.Add(element);
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("config file parse error occur.{0}", e.Message);
                Environment.Exit(0);

            }
            return ret;
        }
    }

    public class FilterTypeSection : ConfigurationSection
    {

        [ConfigurationProperty("", IsDefaultCollection = true)]
        public FilterTypeCollection Filter
        {
            get { return (FilterTypeCollection)this[""]; }
        }
    }

    public class FilterTypeCollection : ConfigurationElementCollection
    {
        protected override ConfigurationElement CreateNewElement()
        {
            return new FilterCfg();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((FilterCfg)element).Id;
        }

        public FilterCfg this[int index]
        {
            get { return (FilterCfg)BaseGet(index); }
        }

    }

    public class FilterCfg : ConfigurationElement
    {
        [ConfigurationProperty("Cond", DefaultValue = CondType.and, IsRequired = false)]
        public CondType Cond
        {
            get { return (CondType)this["Cond"]; }
            set { this["Cond"] = value; }
        }

        [ConfigurationProperty("Method", DefaultValue = MethodType.contain, IsRequired = false)]
        public MethodType Method
        {
            get { return (MethodType)this["Method"]; }
            set { this["Method"] = value; }
        }
       
        [ConfigurationProperty("Value", DefaultValue = "", IsRequired = false)]
        public string Value
        {
            get { return (string)this["Value"]; }
            set { this["Value"] = value; }
        }

        [ConfigurationProperty("Id", DefaultValue = "1", IsRequired = true)]
        public string Id
        {
            get { return (string)this["Id"]; }
            set { this["Id"] = value; }
        }
    }

    public enum CondType
    {
        and,
        or
    }

    public enum MethodType
    {
        contain,
        eq,
        neq,
        ncontain,
        regex
    }


    public enum LogLevel
    {
        critical=1,
        error,
        warning,
        information,
        verbose
    }

    public enum SyslogProtocol
    {
        tcp,
        udp,
        file
    }

    public enum Syslogformat
    {
        passThru,
        rfc3164
    }

    public enum FormatFraming
    {
        line,
        nul
    }

    class ConfigUtil
    {
        public static LogLevel[] ParseStringToLogLevel(string value)
        {
            string[] temp_arr = value.Split(',');
            LogLevel[] logLevels = new LogLevel[temp_arr.Length];
            int i = 0;
            foreach (string el in temp_arr)
            {
                logLevels[i] = (LogLevel)Enum.Parse(typeof(LogLevel), el);
                i += 1;
            }

            return logLevels;
        }
    }


}
