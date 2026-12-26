using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Brightpane.Tests;

/// <summary>Counts the rows that the app reads from the database.</summary>
public class ReadCounter : DbCommandInterceptor
{
    public int Rows { get; private set; }

    public void Reset() => Rows = 0;

    public override ValueTask<InterceptionResult> DataReaderClosingAsync(
        DbCommand command, DataReaderClosingEventData eventData, InterceptionResult result)
    {
        Rows += eventData.ReadCount - 1; // the last read only finds that there are no more rows
        return base.DataReaderClosingAsync(command, eventData, result);
    }
}
