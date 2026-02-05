
using swinlogbeat_cs.Config;
using swinlogbeat_cs.Logging;
using System;
using System.Configuration;
using System.Threading;

namespace swinlogbeat_cs
{
    class Program
    {
        static void Main(string[] args)
        {

            // parse config file.
            ConfigValue config = ConfigValue.Parse();

            // create logger.
            Logger
              .InitLogger(config.OutputPath);

            // excute.
            Startup
              .Build(config)
              .Launch();

            // utill all logs is write.
            Logger
              .GetLogger()
              .StopLogging();

        }

    }
}
