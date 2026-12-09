using System;

namespace KTech.Data
{
    //@brief 표의 키 열을 정한다. 컨버터가 손으로 쓴 partial 표 파일에서 이 특성을 읽어 키 사전을 만들 열과 키 형식을 정한다.
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class TableKeyAttribute : Attribute
    {
        //@brief 키 사전을 만들지 않는다.
        public const string NO_KEY = "";

        //@brief 키 열 이름. NO_KEY면 사전이 없다.
        public string Column { get; }

        public TableKeyAttribute(string InColumn)
        {
            Column = InColumn ?? NO_KEY;
        }
    }
}