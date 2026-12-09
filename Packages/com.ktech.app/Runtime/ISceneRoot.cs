using System.Threading;
using Cysharp.Threading.Tasks;

namespace KTech.App
{
    //@brief 씬 하나의 내용을 소유하는 루트 컴포넌트 계약. 씬의 루트 오브젝트 하나에 이것을 구현한 MonoBehaviour를 붙인다.
    public interface ISceneRoot
    {
        //@brief 씬에 들어온다. 이전 씬은 아직 내려가지 않았으므로 화면이 비지 않는다. [Inject] 멤버는 이미 채워져 있다.
        public UniTask EnterAsync(CancellationToken InCancellation);

        //@brief 씬에서 나간다. EnterAsync가 끝난 씬에만 한 번 불린다. 다음 씬은 이미 들어온 상태이고, 이 씬은 이 호출 뒤에 언로드된다.
        public UniTask ExitAsync();

        //@brief 이전 씬의 언로드까지 끝난 뒤 한 번 불린다. 전환이 다 끝난 뒤에 보일 일을 여기서 시작한다.
        public void OnSceneTransitionCompleted();
    }
}