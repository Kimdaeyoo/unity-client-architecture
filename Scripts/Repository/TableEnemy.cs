using System;
using System.Collections.Generic;
using System.Linq;

[TableName("table_Enemy")]
public class TableEnemy : GenericTable<TdEnemy>
{
    public Dictionary<int, TdEnemy> Data { get; private set; } = null;

    protected override void Set(List<TdEnemy> InList)
    {
        try
        {
            Data = InList.ToDictionary(x => x.INDEX);
        }
        catch (Exception e)
        {
            Debugger.Log($"table_Enemy Exception : {e}");
        }
    }

    public TdEnemy Get(int InKey)
    {
        if (Data.TryGetValue(InKey, out var data) == false)
            return null;

        return data;
    }
}