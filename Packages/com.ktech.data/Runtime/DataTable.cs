using System;
using System.Collections.Generic;

namespace KTech.Data
{
    //@brief 키 사전이 없는 표. 행 전체만 돌려준다.
    public class DataTable<TRow> : DataTableBase where TRow : class
    {
        private readonly TRow[] _rows = null;

        //@brief 엑셀 행 순서 그대로의 전체 행. 바꾸지 않는다.
        public IReadOnlyList<TRow> All => _rows;

        public override int Count => _rows.Length;

        protected DataTable(TRow[] InRows)
        {
            _rows = InRows ?? throw new ArgumentNullException(nameof(InRows));
        }
    }
}