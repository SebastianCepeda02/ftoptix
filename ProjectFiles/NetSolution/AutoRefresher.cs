#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.HMIProject;
using FTOptix.NetLogic;
using FTOptix.System;
using FTOptix.UI;
using FTOptix.NativeUI;
using FTOptix.WebUI;
using FTOptix.DataLogger;
using FTOptix.SQLiteStore;
using FTOptix.Store;
using FTOptix.S7TiaProfinet;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.Alarm;
using FTOptix.CommunicationDriver;
using FTOptix.Core;
using FTOptix.EventLogger;
using FTOptix.Report;
using FTOptix.Modbus;
using FTOptix.CODESYS;
#endregion

public class AutoRefresher : BaseNetLogic
{
    FTOptix.UI.DataGrid dataGrid;
    //FTOptix.UI.DataGrid dataGrid1;
    public override void Start()
    {
        var autoRefreshCheckBox = LogicObject.Owner.Owner.Get<CheckBox>("ValueAutoRefresh");
        var activeVariable = autoRefreshCheckBox.CheckedVariable;
        activeVariable.VariableChange += OnActiveVariableChanged;
    }

    private void OnActiveVariableChanged(object sender, VariableChangeEventArgs e)
    {
        if ((bool)e.NewValue)
        {
            dataGrid = (FTOptix.UI.DataGrid)Owner;
            refreshTask = new PeriodicTask(RefreshDataGrid, 1100, LogicObject);
            refreshTask.Start();

           // dataGrid1 = (FTOptix.UI.DataGrid)Owner;
           // refreshTask = new PeriodicTask(RefreshDataGrid, 1100, LogicObject);
           // refreshTask.Start();
        }
        else
        {
            refreshTask?.Dispose();
        }
    }

    public override void Stop()
    {
        refreshTask?.Dispose();
    }

    public void RefreshDataGrid()
    {
        dataGrid.Refresh();
        //dataGrid1.Refresh();
    }

    private PeriodicTask refreshTask;
}
