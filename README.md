# SWinlogBeat(C#版)

## 概述

- Simple, Fast, Light windows log collector for windows 7 and 10,include windows event and sysmon logs.

### 与winlogbeat比较

No. | 特性  | winlogbeat | swinlogbeat
--| -- |--| --
1 | 依赖性 | 依赖powershell |  无第三依赖
2 | 适应性 | 最新版对windows7支持已停止支持 |  windows7 and windows 10
3 | 执行文件  | 67.8MB |  29KB(本体)，0.58MB(含引用依赖时)
4 | 内存开销  | 28MB |  10MB
5 | 运行时线程开销  | 24个 |  10个

### 实现语言

如下考虑，割爱rust，而采用C# .net框架。

- 目标环境包含windows 7，而rust的最新版(现时点：1.8.6)已不支撑windows 7，需要回退到1.4.6以前才行

## 程序结构

从Windows Kernel模块到红色框组件为本程序的实现逻辑。

![windows event](./images/win-event.png)

- 通过系统监视器 (Sysmon) 从内核中获取系统活动日志
- 通过Windows Eventlog取得Windows事件日志
- 用C#语言实现对事件日志变更进行订阅

## 详细说明

### 依赖模块Sysmon

本程序依赖Sysmon，用于从内核中获取系统活动日志。Sysmon是微软开发的一款系统监视器。

Sysmon的详细介绍：

 >*System Monitor* (*Sysmon*) is a Windows system service and device driver that, once installed on a system, remains resident across system reboots to monitor and log system activity to the Windows event log. It provides detailed information about process creations, network connections, and changes to file creation time. By collecting the events it generates using [Windows Event Collection](https://msdn.microsoft.com/library/windows/desktop/bb427443(v=vs.85).aspx) or [SIEM](https://en.wikipedia.org/wiki/security_information_and_event_management) agents and subsequently analyzing them, you can identify malicious or anomalous activity and understand how intruders and malware operate on your network. The service runs as a [protected process](https://learn.microsoft.com/en-us/windows/win32/services/protecting-anti-malware-services-#system-protected-process), thus disallowing a wide range of user mode interactions.

[最新版sysmon的详细介绍](https://learn.microsoft.com/en-us/sysinternals/downloads/sysmon)

#### Sysmon Usage

- Install: `sysmon64 -i [<configfile>]`
- Update configuration: `sysmon64 -c [<configfile>]`
- Install event manifest: `sysmon64 -m`
- Print schema: `sysmon64 -s`
- Uninstall: `sysmon64 -u [force]`

#### Sysmon Configfile

本程序中的[sysmonconfig-export.xml](./swinlogbeat-cs/sysmon/config/sysmonconfig-export.xml)，用于配置sysmon日志的过滤规则。是以[sysmonconfig-export.xml](https://github.com/SwiftOnSecurity/sysmon-config/blob/master/sysmonconfig-export.xml)为基础进行了定制修改。

#### Sysmon执行文件

- 对于windows7环境：

windows7环境下只能安装sysmon10，已准备在下面目录中。

```cmd

cd swinlogbeat-cs\swinlogbeat-cs\sysmon\bin\sysmon10

```

操作系统为64位时，执行Sysmon64.exe，为32位时执行Sysmon.exe

- 对于windows10环境

从如下链接下载最新版Sysmon：[最新Sysmon](https://learn.microsoft.com/en-us/sysinternals/downloads/sysmon)

### swinlogbeat-cs

- **类型：** .net console application
- **启动：** 命令行方式启动，无界面

### 配置文件

配置文件名：swinlogbeat-cs.exe.config。用于配置日志的logName、Level、ProviderName、Filter等。与执行文件swinlogbeat-cs.exe放置同一目录中。

- logName：配置日志的logName，必须配置，其中sysmon为sysmon模块所输出的日志，其它的为windows事件日志
- EventId：配置日志的EventId，可选
- Level：配置日志的Level，可选
- ProviderName：配置日志的ProviderName，可选
- Facility：配置日志的Facility，可选
- Filter：配置日志的Filter，可选

配置文件中的各参数的详细用途及说明见xml注释。

``` xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <configSections>
    <section name="logName" type="System.Configuration.NameValueSectionHandler"/>
    <section name="EventId" type="System.Configuration.NameValueSectionHandler"/>
    <section name="Level" type="System.Configuration.NameValueSectionHandler"/>
    <section name="ProviderName" type="System.Configuration.NameValueSectionHandler"/>
    <section name="Facility" type="System.Configuration.NameValueSectionHandler"/>
    <section name="Filter" type="swinlogbeat_cs.Config.FilterTypeSection,swinlogbeat-cs"/>
  </configSections>
  <appSettings>
    <!--- output log path -->
    <add key="outputPath" value=".\\"/>
    
    <add key="syslogServer" value="127.0.0.1"/>
    <add key="syslogPort" value="5888"/>
    
    <!--- choice:tcp or udp or file. output to file in outputPath path when set file-->
    <add key="syslogProtocol" value="file"/>
    <!--- choice:passThru or rfc3164 -->
    <add key="syslogformat" value="rfc3164"/>
    <!--- choice:line or nul,line is '0x0a' ,nul is '0' -->
    <add key="formatFraming" value="line"/>
    
  </appSettings>
  <logName>
    <!--set event log channel,must more than one.-->
    
    <add key="security" value="Security"/>
    <add key="sysmon" value="Microsoft-Windows-Sysmon/Operational"/>
    <!--add key="system" value="System"/-->
    <!--add key="application" value="Application"/-->
    <add key="powershellex" value="Windows PowerShell"/>
    <add key="powershell" value="Microsoft-Windows-PowerShell/Operational"/>
    
    <!--add key="bits" value="Microsoft-Windows-Bits-Client/Operational"/-->
    <!--add key="device" value="Microsoft-Windows-DeviceSetupManager/Admin"/-->
    <!--add key="driver" value="Microsoft-Windows-DriverFrameworks-UserMode/Operational"/-->
    <!--add key="kernel" value="Microsoft-Windows-Kernel-PnP/Configuration"/-->
    <!--add key="partition" value="Microsoft-Windows-Partition/Diagnostic"/-->
    <!--add key="storsvc" value="Microsoft-Windows-Storsvc/Diagnostic"/-->
    <!--add key="taskope" value="Microsoft-Windows-TaskScheduler/Operational"/-->
    <!--add key="taskmts" value="Microsoft-Windows-TaskScheduler/Maintenance"/-->
    <!--add key="userpnp" value="Microsoft-Windows-UserPnp/DeviceInstall"/-->
    <!--add key="windef" value="Microsoft-Windows-Windows Defender/Operational"/-->
    <!--add key="activity" value="Microsoft-Windows-WMI-Activity/Operational"/-->
    <!--add key="clsinstaller" value="Microsoft-Windows-WPD-ClassInstaller/Operational"/-->
  </logName>
  
  <EventId>
    <!--description: select event by set id,and ids are separated by commas   /-->
    <add key="powershellex" value="800"/>
    <add key="powershell" value="4103,4104,4105,4106,24577,24578"/>
    <add key="security" value="4728,4720,4722,4738,4724"/>
  </EventId>
  
  <Level>
    <!-- description: critical/crit(1),error/err(2),warning/warn(3),information/info(4),verbose(5)-->
    <add key="sysmon" value="critical, error, warning,information,verbose"/>
    <add key="system" value="critical, error, warning"/>
    <add key="application" value="critical, error, warning"/>
  </Level>
  
  <ProviderName>
    <!--noset will all,provider array, provider name are separated by commas-->
    <add key="sysmon" value="Microsoft-Windows-Sysmon"/>
    <add key="powershell" value="PowerShell"/>
    <add key="security" value="Microsoft-Windows-Security-Auditing"/>
  </ProviderName>
  
  <Facility>
    <!-- default is 1(user-level messages)-->
    <add key="sysmon" value="1"/>
    <add key="system" value="0"/>
    <add key="application" value="1"/>
    <add key="powershell" value="1"/>
    
  </Facility>
  
  <Filter>
    <!-- description: contain,eq,neq,ncontain,regex-->
    <!--regex reference:https://learn.microsoft.com/zh-cn/dotnet/standard/base-types/regular-expressions -->
    <!--add Id="1" Cond="and" Method="contain" Value="notepad.exe"/-->
    <!--add Id="2" Cond="and" Method="regex" Value="&quot;Level&quot;:0.*"/-->
  </Filter>  
</configuration>
```

### 如何运行

步骤如下：

- 安装sysmon以及更新sysmon configuration

  ```cmd
  sysmon64.exe -i sysmonconfig-export.xml  
  ```

- 修改swinlogbeat-cs.exe.config中的输出配置以适应目标环境，包括syslogServer、syslogProtocol

- 以管理员权限打开cmd，执行swinlogbeat-cs.exe

  - windows7(.net fw 3.5):

  ```cmd

  copy swinlogbeat-cs\swinlogbeat-cs\bin\Release\merge\swinlogbeat-cs.exe \to\path\
  cd \to\path
  swinlogbeat-cs.exe

  ```

  - windows10(.net fw 4.0):

  ```cmd

  copy swinlogbeat-cs\swinlogbeat-cs\bin\Release\dotnet4\merge\swinlogbeat-cs.exe \to\path\
  cd \to\path
  swinlogbeat-cs.exe

  ```
  