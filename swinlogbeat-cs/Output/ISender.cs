using swinlogbeat_cs.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace swinlogbeat_cs.Output
{
    public interface ISender
    {
        void Start();
        void Cancel();
    }

    public class SenderBase
    {
        protected DataChannel<string> dataChannel;
        protected bool canCancel = false;
        protected Logger logger;
        protected string syslogServer;
        protected int port;
        private byte lineSplitter = 0x0a;
        
        public bool CanCancel { get => canCancel; set => canCancel = value; }
        public byte LineSplitter { get => lineSplitter; set => lineSplitter = value; }

        public SenderBase(DataChannel<string> dataChannel, string syslogServer, int port = 514)
        {
            this.dataChannel = dataChannel;
            this.logger = Logger.GetLogger();
            this.syslogServer = syslogServer;
            this.port = port;
        }
    }
}
