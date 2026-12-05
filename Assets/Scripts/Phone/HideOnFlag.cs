using UnityEngine;

/// <summary>
/// 進行状況のフラグに合わせて、見た目を出したり消したりする部品。
/// 例：Memo のロックマーク（Flag：MemoUnlocked、Target：ロックマークの Image）
/// ・フラグが立っていなければ Target を出す、立ったら Target を消す（_showWhenSet をオンにすると逆になる）
/// ・見直すタイミングは土台の FlagView が決める（表示されたとき・フラグが立ったとき・新しいゲームになったとき）
/// ・Target 自身には付けない（消えたときに自分も止まって、また出せなくなる）。Target の親など、消えないオブジェクトに付ける
/// </summary>
public class HideOnFlag : FlagView
{
    [Header("出したり消したりするもの")]
    [SerializeField] private GameObject _target;

    [Header("オンにすると、フラグが立ったときに出す（ふだんは、立ったら消す）")]
    [SerializeField] private bool _showWhenSet;

    /// <summary>
    /// フラグの状態に合わせて、Target を出す・消す
    /// </summary>
    protected override void Refresh()
    {
        if (_target == null)
        {
            return;
        }

        _target.SetActive(IsSet == _showWhenSet);
    }
}
