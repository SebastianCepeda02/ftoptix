#region Using directives
using System;
using FTOptix.HMIProject;
using FTOptix.NetLogic;
using FTOptix.Store;
using UAManagedCore;
#endregion

public class InsertValues1 : BaseNetLogic
{
    // Store myStore;
    // Table myTable;
    //  string[] dbColumns = { "LocalTimestamp", "Temperatura Chumacera Delantera TC-1", "Vibración Chumacera Delantera TC-1", "GPP Chumacera Delantera TC-1", "Temperatura Chumacera Trasera TC-1", "Vibración Chumacera Trasera TC-1", "GPP Chumasera Trasera TC-1" };

    public override void Start()
    {
        // Insert code to be executed when the user-defined logic is started
        // myStore = Project.Current.Get<Store>("DataStores/EmbeddedDatabase1");
        // myTable = myStore.Tables.Get<Table>("DataLogger5");
    }

    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
    }

    [ExportMethod]
    public void InsertCustomQuery()
    {
        // Get the current project folder.
        _ = Project.Current;

        // Save the names of the columns of the table to an array
        string[] columns = { "LocalTimestamp", "Temperatura Chumacera Delantera TC-2", "Vibración Chumacera Delantera TC-2", "GPP Chumacera Delantera TC-2", "Temperatura Chumacera Trasera TC-2", "Vibración Chumacera Trasera TC-2", "GPP Chumacera Trasera TC-2", "Timestamp" };

        // Create and populate a matrix with values to insert into the odbc table
        object[,] rawValues = new object[1, 8];

        // Column LocalTimeStamp
        rawValues[0, 0] = DateTime.Now;

        // Column VariableToLog1
        rawValues[0, 1] = (float)Project.Current.GetVariable("Model/Tridecanter_2(558)/CHUMACERA DELANTERA/TEMP_DEL_TC-2").Value;

        // Column VariableToLog2
        rawValues[0, 2] = (float)Project.Current.GetVariable("Model/Tridecanter_2(558)/CHUMACERA DELANTERA/VIBRAC_DEL_TC-2").Value;

        // Column VariableToLog3
        rawValues[0, 3] = (float)Project.Current.GetVariable("Model/Tridecanter_2(558)/CHUMACERA DELANTERA/GPP_DEL_TC-2").Value;

        // Column VariableToLog4
        rawValues[0, 4] = (float)Project.Current.GetVariable("Model/Tridecanter_2(558)/CHUMACERA TRASERA/TEMP_TRAS_TC-2").Value;

        // Column VariableToLog5
        rawValues[0, 5] = (float)Project.Current.GetVariable("Model/Tridecanter_2(558)/CHUMACERA TRASERA/VIBRAC_TRAS_TC-2").Value;

        // Column VariableToLog6
        rawValues[0, 6] = (float)Project.Current.GetVariable("Model/Tridecanter_2(558)/CHUMACERA TRASERA/GPP_TRAS_TC-2").Value;

        // Column TimeStamp
        rawValues[0, 7] = DateTime.UtcNow;

        var myStore = LogicObject.Owner as Store;

        // Get Table1 from myStore
        var table1 = myStore.Tables.Get<Table>("DataLogger6");

        // Insert values into table1
        table1.Insert(columns, rawValues);
        // myTable.Insert(dbColumns, rawValues);
    }

}

