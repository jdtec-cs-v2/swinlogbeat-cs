using swinlogbeat_cs.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace swinlogbeat_cs.Output
{
    class UdpSender : SenderBase, ISender
    {
        private UdpClient udpClient;

        public UdpSender(DataChannel<string> dataChannel, string syslogServer, int port = 514)
            : base(dataChannel, syslogServer, port)
        {
            this.udpClient = new UdpClient(this.syslogServer, this.port);

        }

        void ISender.Start()
        {
            Thread consumerThread = new Thread(InteriorSend);
            consumerThread.Start();
            consumerThread.Join();

        }

        void ISender.Cancel()
        {
            this.canCancel = true;
        }

        private void InteriorSend()
        {
            while (!this.canCancel)
            {
                string item = dataChannel.Remove();
                if (item.Length > 0)
                {
                    try
                    {
                       
                        byte[] bytes = Encoding.UTF8.GetBytes(item);
                        byte[] expandedArray = new byte[bytes.Length+1];

                        Array.Copy(bytes, expandedArray, bytes.Length);
                        expandedArray[expandedArray.Length - 1] = this.LineSplitter;

                        udpClient.Send(expandedArray, expandedArray.Length);                        


                    }
                    catch (Exception e)
                    {
                        this.logger.err($"Udp:({this.syslogServer}:{this.port}) send error.cause:{e.StackTrace}");
                    }

                }


            }
        }
    }
}
