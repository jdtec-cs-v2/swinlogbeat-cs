using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics.Eventing.Reader;

using Newtonsoft.Json;

namespace swinlogbeat_cs.WinEvent
{
    class EventLog 
    {
        public  int Id { get; set; }
        public  byte? Version { get; set; }
        public  byte? Level { get; set; }
        public  int? Task { get; set; }
        public  short? Opcode { get; set; }
        public  long? Keywords { get; set; }
        public  long? RecordId { get; set; }
        public  string ProviderName { get; set; }
        public Guid? ProviderId { get; set; }
        public  string LogName { get; set; }
        public  int? ProcessId { get; set; }
        public  int? ThreadId { get; set; }
        public  string MachineName { get; set; }
        public  DateTime? TimeCreated { get; set; }
        public Guid? ActivityId { get; set; }
        public Guid? RelatedActivityId { get; set; }
        public  int? Qualifiers { get; set; }
        public  string LevelDisplayName { get; set; }
        public  string OpcodeDisplayName { get; set; }
        public  string TaskDisplayName { get; set; }
        public object Description { get; set; }
        public string DescriptionRawMessage { get; set; }

        public EventLog(EventRecord record)
        {
            string temp=string.Empty;
            try
            {
                this.Id = record.Id;
                this.Version = record.Version;
                this.Level = record.Level;
                this.Task = record.Task;
                this.Opcode = record.Opcode;
                this.Keywords = record.Keywords;
                this.ProviderName = record.ProviderName;
                this.ProviderId = record.ProviderId;
                this.LogName = record.LogName;
                this.ProcessId = record.ProcessId;
                this.ThreadId = record.ThreadId;
                this.MachineName = record.MachineName;
                this.TimeCreated = record.TimeCreated;
                this.ActivityId = record.ActivityId;
                this.RelatedActivityId = record.RelatedActivityId;
                this.Qualifiers = record.Qualifiers;
                if(!String.IsNullOrEmpty(this.ProviderName))
                {
                    this.LevelDisplayName = record.LevelDisplayName;
                }
                
                this.OpcodeDisplayName = record.OpcodeDisplayName;
                this.TaskDisplayName = record.TaskDisplayName;

                temp = record.FormatDescription();
                this.DescriptionRawMessage = EscapeJsonString(temp);
                //if (record.ProviderName.Equals("Microsoft-Windows-Sysmon", StringComparison.InvariantCultureIgnoreCase) ||
                //    record.ProviderName.Equals("Microsoft-Windows-Security-Auditing", StringComparison.InvariantCultureIgnoreCase))
                //{
                
                this.Description = FormatToJsonString(temp);
                    
                //}
            }
            catch(Exception e)
            {
                Logging.Logger.GetLogger().err($"error occur in \n{temp},providerName={this.ProviderName},EventLog construct\n{e.Message},\n{e.StackTrace}");
            }
            
        }

        private object FormatToJsonString(string orgString)
        {

            StringBuilder sb = new StringBuilder();

            if(string.IsNullOrEmpty(orgString))
            {
                return null;
            }

            try
            {
                string[] lines = orgString.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 1; i < lines.Length; i++)
                {
                    // : -> ":" 
                    sb.Append($"\"{ReplaceFirst(EscapeJsonString(lines[i]), ": ", "\":\"")}\",");

                }
                string jsonString = @"{" + sb.ToString(0, sb.Length - 1) + @"}";


                return JsonConvert.DeserializeObject(jsonString);
            }
            catch (Exception)
            {
                return null;

            }

        }

        static string EscapeJsonString(string input)
        {

            return input
                .Replace("\\", "\\\\")    // 转义反斜杠
                .Replace("\"", "\\\"")    // 转义双引号
                .Replace("\t", "\\t");    // 转义制表符
        }

        static string ReplaceFirst(string input, string oldValue, string newValue)
        {
            // 查找第一个匹配项的位置
            int index = input.IndexOf(oldValue);  
            if (index >= 0)  
            {
                return input.Substring(0, index) + newValue + input.Substring(index + oldValue.Length);
            }
            // 如果没有找到匹配项，则返回原字符串
            return input;  
        }
    }
}
