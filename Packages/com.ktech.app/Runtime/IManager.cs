using System.Threading;
using Cysharp.Threading.Tasks;

namespace KTech.App
{
    //@brief Context 안의 기능 단위 수명 계약. 소유한 Context가 ManagerGroup으로 실행한다.
    public interface IManager
    {
        //@brief 데이터와 에셋을 읽는다. 형제 매니저는 아직 로드 전일 수 있으므로 부르지 말 것.
        public UniTask OnLoadAsync(CancellationToken InCancellation);

        //@brief 모든 매니저의 로드가 끝난 뒤 불린다. 형제를 써서 초기 상태를 맞춘다.
        public void Initialize();

        //@brief 모든 매니저의 Initialize가 끝난 뒤 불린다. 이벤트를 구독한다.
        public void BindEvent();

        //@brief 모든 매니저의 BindEvent가 끝난 뒤 불린다. 흐름을 시작한다. 하나씩 기다리므로 오래 기다리지 말 것.
        public UniTask OnEnterAsync(CancellationToken InCancellation);

        //@brief 매 프레임 불린다.
        public void Update();

        //@brief 해제 첫 단계. 형제가 모두 살아 있는 마지막 지점이므로 형제를 부르는 정리는 여기서 한다.
        public void OnExit();

        //@brief 구독만 끊는다. 형제를 부르지 말 것.
        public void UnBindEvent();

        //@brief 자기 자원만 해제한다. 형제를 부르지 말 것.
        public void OnRelease();
    }
}