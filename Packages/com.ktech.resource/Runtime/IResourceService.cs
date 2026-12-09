using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace KTech.Resource
{
    //@brief 리소스 로드의 진입점. 앱 수명 서비스로 등록하고, 로드는 CreateScope로 받은 스코프에서만 한다.
    public interface IResourceService
    {
        //@brief 새 스코프를 연다. 그 스코프로 로드하고 만든 것은 스코프 Dispose에서 전부 해제된다.
        //@note 스코프는 쓰는 쪽의 수명에 맞춰 열고 닫는다(화면, 스테이지, 앱 등).
        public IResourceScope CreateScope();

        //@brief 주소 목록 중 찾을 수 없는 주소를 돌려준다. 모두 있으면 빈 목록. 에셋은 로드하지 않는다.
        //@note 시작할 때 테이블이 가리키는 주소를 한 번에 검사하는 데 쓴다(빠진 주소를 실제 로드 전에 찾는다).
        //@exception OperationCanceledException InToken이 취소됐을 때.
        public UniTask<IReadOnlyList<string>> ValidateAsync(IReadOnlyList<string> InAddresses, CancellationToken InToken = default);
    }
}