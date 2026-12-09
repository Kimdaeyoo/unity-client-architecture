using System.Threading;
using Cysharp.Threading.Tasks;

namespace KTech.App
{
    //@brief 앱을 이루는 큰 단위(시스템, 데이터, 로직 등)의 수명 계약. CompositionRoot가 ContextRunner로 목록 순서대로 실행한다.
    public interface IContext
    {
        //@brief 데이터와 에셋을 읽어 조회할 수 있게 만든다. 목록에서 뒤에 있는 Context는 아직 로드 전이므로 그 결과를 쓰지 말 것.
        public UniTask OnLoadAsync(CancellationToken InCancellation);

        //@brief 모든 Context의 로드가 끝난 뒤 불린다. 형제 Context를 써서 초기 상태를 맞춘다.
        public void Initialize();

        //@brief 모든 Context의 Initialize가 끝난 뒤 불린다. 흐름(씬 전환 등)을 시작한다.
        public UniTask OnEnterAsync(CancellationToken InCancellation);

        //@brief 매 프레임 불린다. 자기 OnLoadAsync가 끝난 다음부터 불리며, Initialize 전일 수 있다.
        public void Update();

        //@brief 자기 자원을 해제한다. 목록 역순으로 불리므로 뒤쪽 Context는 이미 해제됐고 앞쪽 Context는 아직 살아 있다.
        public void OnRelease();
    }
}