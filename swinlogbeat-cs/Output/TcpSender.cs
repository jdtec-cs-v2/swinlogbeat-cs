using swinlogbeat_cs.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace swinlogbeat_cs.Output
{
    class TcpSender:SenderBase,ISender
    {
        private TcpClient tcpClient = new TcpClient();
        private NetworkStream networkStream;
        private BinaryWriter writer;
        

        public TcpSender(DataChannel<string> dataChannel, string syslogServer, int port = 514)
            :base(dataChannel,syslogServer,port)
        {
           
            try
            {   
                tcpClient = new TcpClient(syslogServer, port);
                networkStream = tcpClient.GetStream();
                writer = new BinaryWriter(networkStream, Encoding.UTF8);
            }
            catch(Exception e)
            {
                base.logger.err($"({this.syslogServer}:{this.port}) cannot connect.cause:{e.StackTrace}");

            }
            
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
                if(item.Length>0)
                {
                    try
                    {
                        byte[] bytes = Encoding.UTF8.GetBytes(item);
                        byte[] expandedArray = new byte[bytes.Length + 1];
                        Array.Copy(bytes, expandedArray, bytes.Length);
                        expandedArray[expandedArray.Length - 1] = this.LineSplitter;
                        writer.Write(expandedArray);
                        writer.Flush();

                    }
                    catch(Exception e)
                    {
                        this.logger.err($"Tcp:({this.syslogServer}:{this.port}) send error.cause:{e.StackTrace}");
                    }
                    
                }
                

            }
        }
    }
}
