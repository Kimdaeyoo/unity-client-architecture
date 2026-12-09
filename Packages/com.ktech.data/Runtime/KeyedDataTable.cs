using System.Collections.Generic;

namespace KTech.Data
{
    //@brief 키 사전이 있는 표. All, Get, TryGet을 준다.
    public abstract class KeyedDataTable<TKey, TRow> : DataTable<TRow> where TRow : class
    {
        private readonly Dictionary<TKey, TRow> _rowsByKey = null;

        protected KeyedDataTable(TRow[] InRows) : base(InRows)
        {
            _rowsByKey = new Dictionary<TKey, TRow>(InRows.Length);
            for (int i = 0, length = InRows.Length; i < length; ++i)
            {
                var key = GetKey(InRows[i]);
                _rowsByKey.Add(key, InRows[i]);
            }
        }

        //@brief 행의 키. 컨버터가 키 열을 돌려주게 만든다. 생성자에서 불리므로 파생 클래스의 필드를 쓰지 않는다.
        protected abstract TKey GetKey(TRow InRow);

        //@brief 키로 찾는다. 없으면 TableSet.OnMissingKey로 경고하고 null을 돌려준다.
        public TRow Get(TKey InKey)
        {
            if (_rowsByKey.TryGetValue(InKey, out var row) == true)
                return row;

            ReportMissingKey(InKey);
            return null;
        }

        //@brief 키로 찾는다. 없어도 경고하지 않는다.
        public bool TryGet(TKey InKey, out TRow OutRow)
        {
            return _rowsByKey.TryGetValue(InKey, out OutRow);
        }
    }
}