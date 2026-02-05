using System;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using swinlogbeat_cs.Config;
using swinlogbeat_cs.Filter;
using swinlogbeat_cs.Logging;
using swinlogbeat_cs.Output;

namespace swinlogbeat_cs.WinEvent
{
    class Watcher
    {
        private EventLogWatcher eventLogWatcher;
        private string logName;
        private string[] Ids;
        private LogLevel[] logLevels;
        private string[] ProviderNames;
        private Logger logger;
        private DataChannel<string> dataChannel;
        private FilterBuilder filterBuilder;
        private string facility;
        private Syslogformat foramt;

        public string LogName { get => logName; set => logName = value; }
        public string[] Ids1 { get => Ids; set => Ids = value; }
        public LogLevel[] LogLevels { get => logLevels; set => logLevels = value; }
        public string[] ProviderNames1 { get => ProviderNames; set => ProviderNames = value; }
        
        internal DataChannel<string> DataChannel { get => dataChannel; set => dataChannel = value; }
        public FilterBuilder FilterBuilder { get => filterBuilder; set => filterBuilder = value; }

        public static Watcher BuildWatcher(string logName,ConfigValue cfg)
        {

            Watcher ret = new Watcher();
            if (cfg.LogNames != null && cfg.LogNames.Get(logName) != null)
            {
                ret.logName = cfg.LogNames.Get(logName);
            }
            
            if(cfg.EventIds!=null && cfg.EventIds.Get(logName) != null)
            {
                ret.Ids = cfg.EventIds.Get(logName).Split(',');
            }

            if (cfg.Levels != null && cfg.Levels.Get(logName) != null)
            {
                string temp = cfg.Levels.Get(logName);
                ret.LogLevels = ConfigUtil.ParseStringToLogLevel(temp);
            }

            if (cfg.ProviderNames != null && cfg.ProviderNames.Get(logName)!=null)
            {
                ret.ProviderNames = cfg.ProviderNames.Get(logName).Split(',');
            }

            if (cfg.Facility != null && cfg.Facility.Get(logName) != null)
            {
                ret.facility = cfg.Facility.Get(logName);
            }
            ret.foramt = cfg.Format;
            ret.logger = Logger.GetLogger();
            return ret;
        }
        
        private string BuildQuery()
        {
            // build event id
            string eventIds = String.Empty;
            if (this.Ids != null)
            {
                StringBuilder sb = new StringBuilder();
                foreach (string el in this.Ids)
                {
                    sb.Append($"EventID={el} or ");
                }
                int len = sb.Length;
                sb.Remove(len - 3, 3);
                eventIds = $" ({sb.ToString()}) and "; ;
            }


            // build event level
            string levels = String.Empty;
            if (this.logLevels != null)
            {
                StringBuilder sb = new StringBuilder();
                foreach (LogLevel el in this.logLevels)
                {
                    sb.Append($"Level={(int)el} or ");
                }
                int len = sb.Length;
                sb.Remove(len - 3, 3);
                levels = $" ({sb.ToString()}) and "; ;
            }


            // build provider
            string providers = String.Empty;
            if (this.ProviderNames != null)
            {
                if (this.ProviderNames != null)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (string el in this.ProviderNames)
                    {
                        sb.Append($"@Name='{el}' or ");
                    }
                    int len = sb.Length;
                    sb.Remove(len - 3, 3);
                    providers = $" Provider[{sb.ToString()}] and ";
                }
            }
            string merge_condition = $"{eventIds} {levels} {providers}";
            merge_condition = merge_condition.Trim();
            if( !string.IsNullOrEmpty(merge_condition))
            {
                merge_condition = merge_condition.Substring(0, merge_condition.Length - 3);
                string queryString =
                    $"<QueryList>" +
                    $"  <Query Id=\"0\" Path=\"{this.LogName}\">" +
                    $"    <Select Path=\"{this.LogName}\">" +
                    $"        *[System[" +
                    $" {merge_condition} " +
                    $" ]]" +
                    $"    </Select>" +
                    $"  </Query>" +
                    $"</QueryList>";

                return queryString;
            }
            return string.Empty;
            
        }


        public void Startup()
        {
            string queryString = this.BuildQuery();
            EventLogQuery eventsQuery;
            if (string.IsNullOrEmpty(queryString))
            {
                eventsQuery =  new EventLogQuery(this.LogName, PathType.LogName);
            }
            else
            {
                eventsQuery = new EventLogQuery(this.LogName, PathType.LogName, queryString);
            }

            
            this.eventLogWatcher = new EventLogWatcher(eventsQuery);
            this.eventLogWatcher.EventRecordWritten += EventLogWatcher_EventRecordWritten;
            this.eventLogWatcher.Enabled = true;
        }


        private void EventLogWatcher_EventRecordWritten(object sender, EventRecordWrittenEventArgs e)
        {
            // 设置为en
            CultureInfo newCulture = new CultureInfo("en-us");
            Thread.CurrentThread.CurrentCulture = newCulture;

            if (e.EventRecord != null)
            {
                try
                {
                    string input;
                    EventLog eventLog = new EventLog(e.EventRecord);
                    
                    if (this.foramt == Syslogformat.rfc3164)
                    {
                        input = RecordFormat.rfc3164(this.facility, eventLog);
                    }
                    else
                    {
                        input = RecordFormat.passThru(eventLog);
                    }
                    

                    if (this.filterBuilder.Judge(input))
                    {
                        this.dataChannel.Add(input);                        
                    }                   

                }
                catch (System.ArgumentException err)
                {
                    this.logger.err($"Serialize error occur,message={err.Message}\nTrace=\n{err.StackTrace}");
                    this.logger.err(e.EventRecord.ToXml());
                }
                
            }
            else
            {
                this.logger.err("事件记录为空或发生错误。");
            }
        }

        private void DisplayEventAndLogInformation(EventLogReader logReader)
        {
            for (EventRecord eventInstance = logReader.ReadEvent();
                null != eventInstance; eventInstance = logReader.ReadEvent())
            {
                Console.WriteLine("-----------------------------------------------------");
                Console.WriteLine("Event ID: {0}", eventInstance.Id);
                Console.WriteLine("Publisher: {0}", eventInstance.ProviderName);

                try
                {
                    Console.WriteLine("Description: {0}", eventInstance.FormatDescription());
                }
                catch (EventLogException)
                {
                    // The event description contains parameters, and no parameters were 
                    // passed to the FormatDescription method, so an exception is thrown.

                }

                // Cast the EventRecord object as an EventLogRecord object to 
                // access the EventLogRecord class properties
                EventLogRecord logRecord = (EventLogRecord)eventInstance;
                Console.WriteLine("Container Event Log: {0}", logRecord.ContainerLog);

                // <Event xmlns = "https://schemas.microsoft.com/win/2004/08/events/event" >
                //  < System >
                //    < Provider Name="Microsoft-Windows-TaskScheduler" 
                //        Guid="{de7b24ea-73c8-4a09-985d-5bdadcfa9017}" />
                //    <EventID>310</EventID>
                //    <Version>0</Version>
                //    <Level>4</Level>
                //    <Task>310</Task>
                //    <Opcode>0</Opcode>
                //    <Keywords>8000000000000000</Keywords>
                //    <TimeCreated SystemTime = "2006-02-28T21:51:44.754Z" />
                //    < EventRecordID > 7664 </ EventRecordID >
                //    < Correlation />
                //    < Execution ProcessID="1068" ThreadID="1496" />
                //    <Channel>Microsoft-Windows-TaskScheduler</Channel>
                //    <Computer>MyComputerName</Computer>
                //    <Security UserID = "S-1-5-14" />
                //  </ System >
                //  < UserData >
                //    < TaskEngineProcessStarted
                //        xmlns:auto-ns2="https://schemas.microsoft.com/win/2004/08/events" 
                //        xmlns="https://manifests.microsoft.com/win/2004/08/windows/eventlog">
                //      <TaskEngineName>S-1-5-14:NT AUTHORITY\Local Service:Interactive:LUA</TaskEngineName>
                //      <Command>taskeng.exe</Command>
                //      <ProcessID>6120</ProcessID>
                //      <ThreadID>5920</ThreadID>
                //    </TaskEngineProcessStarted>
                //  </UserData>
                //</Event> 
            }
        }
        
    }
}
