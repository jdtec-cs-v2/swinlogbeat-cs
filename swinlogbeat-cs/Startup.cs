using swinlogbeat_cs.Config;
using swinlogbeat_cs.Logging;
using swinlogbeat_cs.Output;
using swinlogbeat_cs.WinEvent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace swinlogbeat_cs
{
    
    class Startup
    {
        private DataChannel<string> dataChannel = new DataChannel<string>();
        private ConfigValue config;
        private Logger logger;
        
        private ISender sender = null;

        internal ConfigValue Config { get => config; set => config = value; }

        public static Startup Build(ConfigValue config)
        {
            Startup ret = new Startup();
            ret.logger = Logger.GetLogger();
            ret.config = config;
            return ret;
        }
        public void Launch()
        {
            Console.CancelKeyPress += new ConsoleCancelEventHandler(CancelKeyPressHandler);

            logger.info("swinlogbeat start.");
            Console.WriteLine("swinlogbeat start.");
            Console.WriteLine("press Ctrl+C ,programme will stop.");


            foreach (string item in this.config.LogNames)
            {
                Watcher watcher = Watcher.BuildWatcher(item, this.config);
                watcher.DataChannel = dataChannel;
                watcher.FilterBuilder = Filter.FilterBuilder.Build(this.config.Filters);
                watcher.Startup();

                logger.info($"logName=({item}) watcher startup");
            }

            // send data to udp server.
            SelectSender();
            sender.Start();

            logger.info("swinlogbeat end.");
            Console.WriteLine("swinlogbeat end.");

        }

        private void SelectSender()
        {
            byte delimiter =0;
            switch ( this.config.FormatFraming)
            {
                case FormatFraming.line:
                    delimiter = 0x0a;
                    break;

                case FormatFraming.nul:
                    delimiter= 0;
                    break;

            }
            if (this.Config.Protocol == SyslogProtocol.tcp)
            {
                sender = new TcpSender(dataChannel, config.UdpServer, config.UdpPort) { LineSplitter = delimiter };
            }
            else if (this.Config.Protocol == SyslogProtocol.udp)
            {
                sender = new UdpSender(dataChannel, config.UdpServer, config.UdpPort) { LineSplitter = delimiter };

            } else if (this.Config.Protocol == SyslogProtocol.file)
            {
                sender = new FileSender(dataChannel,config.OutputPath) { LineSplitter = delimiter };

            }
        }

        private void CancelKeyPressHandler(object sender, ConsoleCancelEventArgs e)
        {
            if(this.sender != null )
            {
                this.sender.Cancel();
            }
            
            e.Cancel = true;  
        }
    }
}
