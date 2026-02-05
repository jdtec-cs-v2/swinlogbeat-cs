using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using swinlogbeat_cs.WinEvent;
using Newtonsoft.Json;
using System.Net;
using System.Net.Sockets;

namespace swinlogbeat_cs.Output
{

    class RecordFormat
    {
        
        /// <summary>
        /// 
        /// <PRI>TIMESTAMP HOSTNAME TAG: MESSAGE
        /// PRI: 优先级字段，它是由设施（Facility）和严重性（Severity）组成，格式为 <Facility*8 + Severity>。
        /// TIMESTAMP: 事件的时间戳
        /// HOSTNAME: 事件来源的主机名或 IP 地址
        /// TAG: 生成日志的程序名
        /// MESSAGE: 日志的详细内容
        /// 
        /// [Facility]
        /// 0             kernel messages
        /// 1             user-level messages (default)
        /// 2             mail system
        /// 3             system daemons ( --> sysmon)
        /// 4             security/authorization messages
        /// 6             line printer subsystem
        /// 7             network news subsystem
        /// 8             UUCP subsystem
        /// 9             clock daemon(note 2)
        /// 10            security/authorization messages(note 1)
        /// 11            FTP daemon
        /// 12            NTP subsystem
        /// 13            log audit(note 1)
        /// 14            log alert(note 1)
        /// 15            clock daemon(note 2)
        /// 16            local use 0  (local0)
        /// 
        /// [Severity]
        /// 0       Emergency: system is unusable
        /// 1       Alert: action must be taken immediately
        /// 2       Critical: critical conditions
        /// 3       Error: error conditions
        /// 4       Warning: warning conditions
        /// 5       Notice: normal but significant condition
        /// 6       Informational: informational messages
        /// 7       Debug: debug-level messages
        /// 
        /// </summary>
        /// <param name="eventRecord"></param>
        /// <returns></returns>
        public static string rfc3164(string facility, EventLog rc)
        {
            StringBuilder sb = new StringBuilder();

            // pri=<Facility*8 + Severity>
            uint fac = 0;
            uint.TryParse(facility, out fac);

            // critical/crit(1),error/err(2),warning/warn(3),information/info(4),verbose(5)
            uint severity = 6;
            switch (rc.Level)
            {
                case 1:
                    severity = 2;
                    break;
                case 2:
                    severity = 3;
                    break;
                case 3:
                    severity = 4;
                    break;
                case 4:
                    severity = 6;
                    break;
                case 5:
                    severity = 5;
                    break;
                default:
                    severity = 6;
                    break;
            }

            uint pri = fac * 8 + severity;

            sb.Append($"<{pri}>");

            if (rc.TimeCreated.HasValue)
            {
                sb.Append(rc.TimeCreated.Value.ToString("MMM dd HH:mm:ss", new CultureInfo("en-US")));
            }else
            {
                sb.Append(DateTime.Now.ToString("MMM dd HH:mm:ss", new CultureInfo("en-US")));
            }

            sb.Append($" {GetLocalHostIp()}");
            
            sb.Append($" {rc.ProviderName}");
            
            string input = JsonConvert.SerializeObject(rc);
            sb.Append($":{input}");

            return sb.ToString();
        }

        public static string passThru(EventLog rc)
        {
            string input = JsonConvert.SerializeObject(rc);
            return input;
        }

        private static string GetLocalHostIp()
        {
            string localHostIp = string.Empty;
            IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    
                    localHostIp = ip.ToString();
                    break;
                    
                }
            }
            return localHostIp;
        }
    }
}
