using UnityEngine;

/// <summary>
/// 決まったフェーズのあいだだけ、アイコンの印（バッジ）を出す部品。
/// 例：3D Bird のピンクの点（FindNumber のあいだ＝ロッカーの話を聞いてから、番号を見つけるまで）
/// 例：Email の赤い「2」（最初から、エンディングまで）
/// ・Target は Show From 以上、Hide From より前のフェーズのときだけ出る
/// ・ホーム画面が出るたび（OnEnable）と、フラグが立った・新しいゲームになったときに見直す
/// ・Target 自身には付けない（消えたときに自分も止まって、また出せなくなる）。アイコンなど、消えないオブジェクトに付ける
/// </summary>
public class PhaseBadge : MonoBehaviour
{
    [Header("出したり消したりする印")]
    [SerializeField] private GameObject _target;

    [Header("このフェーズから出す")]
    [SerializeField] private GamePhase _showFrom = GamePhase.MemoLock;

    [Header("このフェーズになったら消す")]
    [SerializeField] private GamePhase _hideFrom = GamePhase.Ended;

    /// <summary>
    /// 表示されたら今の状態に合わせて、フラグの変化を受け取れるようにする
    /// </summary>
    private void OnEnable()
    {
        GameProgress.OnFlagSet += HandleFlagSet;
        GameProgress.OnReset += Refresh;
        Refresh();
    }

    /// <summary>
    /// 隠れたら登録を解除する（static なイベントなので、必ず解除する）
    /// </summary>
    private void OnDisable()
    {
        GameProgress.OnFlagSet -= HandleFlagSet;
        GameProgress.OnReset -= Refresh;
    }

    /// <summary>
    /// どのフラグでもフェーズが変わりうるので、毎回見直す
    /// </summary>
    private void HandleFlagSet(ProgressFlag flag)
    {
        Refresh();
    }

    /// <summary>
    /// 今のフェーズに合わせて、印を出す・消す
    /// </summary>
    private void Refresh()
    {
        if (_target == null)
        {
            return;
        }

        GamePhase current = GamePhases.Current;
        _target.SetActive(current >= _showFrom && current < _hideFrom);
    }
}
