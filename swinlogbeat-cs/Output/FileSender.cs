using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace swinlogbeat_cs.Output
{
    class FileSender : SenderBase, ISender
    {
        private BinaryWriter writer;
        private string filePath;
        private string currentFileName;
        
        public FileSender(DataChannel<string> dataChannel, string filePath)
            : base(dataChannel, null, 0)
        {
            this.filePath = filePath;
            RotationFile();

        }

        private void RotationFile()
        {

            string temp = $"{this.filePath}{DateTime.Now.ToString("yyyy-MM-ddHH")}.txt";
            if(!temp.Equals(this.currentFileName))
            {
                FileStream fs = new FileStream(temp, FileMode.Append, FileAccess.Write);
                BufferedStream bufferedStream = new BufferedStream(fs);
                this.writer = new BinaryWriter(bufferedStream, Encoding.UTF8);
                this.currentFileName = temp;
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
                RotationFile();
                string item = dataChannel.Remove();
                
                if (item.Length > 0)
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
                    catch (Exception e)
                    {
                        this.logger.err($"Tcp:({this.syslogServer}:{this.port}) send error.cause:{e.StackTrace}");
                    }

                }


            }
        }
    }
}
