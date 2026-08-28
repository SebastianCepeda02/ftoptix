#region Using directives
using System;
using FTOptix.HMIProject;
using FTOptix.NetLogic;
using UAManagedCore;
#endregion

public class ExportCsvFileDates : BaseNetLogic
{
    public override void Start()
    {
        // Insert code to be executed when the user-defined logic is started
        Project.Current.GetVariable("NetLogic/DataLoggerExporter/From").Value = DateTime.Now.AddDays(-1);
        Project.Current.GetVariable("NetLogic/DataLoggerExporter/To").Value = DateTime.Now;
        Project.Current.GetVariable("NetLogic/DataLoggerExporter1/From").Value = DateTime.Now.AddDays(-1);
        Project.Current.GetVariable("NetLogic/DataLoggerExporter1/To").Value = DateTime.Now;
        Project.Current.GetVariable("NetLogic/DataLoggerExporter2/From").Value = DateTime.Now.AddDays(-1);
        Project.Current.GetVariable("NetLogic/DataLoggerExporter2/To").Value = DateTime.Now;
        Project.Current.GetVariable("NetLogic/DataLoggerExporter3/From").Value = DateTime.Now.AddDays(-1);
        Project.Current.GetVariable("NetLogic/DataLoggerExporter3/To").Value = DateTime.Now;
        Project.Current.GetVariable("NetLogic/DataLoggerExporter4/From").Value = DateTime.Now.AddDays(-1);
        Project.Current.GetVariable("NetLogic/DataLoggerExporter4/To").Value = DateTime.Now;
        Project.Current.GetVariable("NetLogic/DataLoggerExporter5/From").Value = DateTime.Now.AddDays(-1);
        Project.Current.GetVariable("NetLogic/DataLoggerExporter5/To").Value = DateTime.Now;
        Project.Current.GetVariable("NetLogic/DataLoggerExporter5/From1").Value = DateTime.Now.AddDays(-1);  // esta linea y la siguiente es para la consulta de sql
        Project.Current.GetVariable("NetLogic/DataLoggerExporter5/To1").Value = DateTime.Now.AddDays(-1).AddHours(23).AddMinutes(59);
    }

    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
    }
}
