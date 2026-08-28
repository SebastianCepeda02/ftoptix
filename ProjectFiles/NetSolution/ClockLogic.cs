#region Using directives
using System;
using CoreBase = FTOptix.CoreBase;
using FTOptix.HMIProject;
using UAManagedCore;
using FTOptix.UI;
using FTOptix.NetLogic;
using FTOptix.Alarm;
using FTOptix.SerialPort;
using FTOptix.WebUI;
using FTOptix.Store;
using FTOptix.DataLogger;
using FTOptix.SQLiteStore;
using FTOptix.EventLogger;
using FTOptix.Report;
using FTOptix.Core;
using FTOptix.Modbus;
using FTOptix.CODESYS;
#endregion

public class ClockLogic : BaseNetLogic
{
	public override void Start()
	{
		periodicTask = new PeriodicTask(UpdateTime, 1000, LogicObject);
		periodicTask.Start();
	}

	public override void Stop()
	{
		periodicTask.Dispose();
		periodicTask = null;
	}

	private void UpdateTime()
	{
		var actual_day = LogicObject.GetVariable("Time/Day").Value.Value;
		DateTime localTime = DateTime.Now;
		
		LogicObject.GetVariable("Time").Value = localTime;
		LogicObject.GetVariable("Time/Year").Value = localTime.Year;
		LogicObject.GetVariable("Time/Month").Value = localTime.Month;
		LogicObject.GetVariable("Time/Day").Value = localTime.Day;
		LogicObject.GetVariable("Time/Hour").Value = localTime.Hour;
		LogicObject.GetVariable("Time/Minute").Value = localTime.Minute;
		LogicObject.GetVariable("Time/Second").Value = localTime.Second;



		if ((int)actual_day != localTime.Day)
		{
			Report report = (Report)Project.Current.Get("Reports/Reports1");
			Guid guid = new Guid();
			ResourceUri resourceUri = new ResourceUri("file:///D:/Reportes/" + "Reporte" + localTime.ToString("_MM-dd-yyyy") + ".pdf");
			report.GeneratePdf(resourceUri, "en-US", out guid);
		}  
		
		
	}
private PeriodicTask periodicTask;
    
}
