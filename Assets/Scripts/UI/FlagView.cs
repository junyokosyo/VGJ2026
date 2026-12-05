using UnityEngine;

/// <summary>
/// 進行状況のフラグに合わせて見た目を変える部品の土台（HideOnFlag・SpriteOnFlag などが継承する）。
/// 表示されたとき（OnEnable）・見ているフラグが立ったとき・新しいゲームになったときに Refresh が呼ばれる。
/// 継承した側は Refresh に「見た目をどう変えるか」だけを書く。
/// フラグは GameProgress に保存されるので、電池が切れて再起動しても状態が残る
/// </summary>
public abstract class FlagView : MonoBehaviour
{
    [Header("見るフラグ")]
    [SerializeField] private ProgressFlag _flag;

    /// <summary>
    /// 見ているフラグが立っているか
    /// </summary>
    protected bool IsSet => GameProgress.HasFlag(_flag);

    /// <summary>
    /// 表示されたら今の状態に合わせて、フラグの変化を受け取れるようにする
    /// </summary>
    protected virtual void OnEnable()
    {
        GameProgress.OnFlagSet += HandleFlagSet;
        GameProgress.OnReset += Refresh;
        Refresh();
    }

    /// <summary>
    /// 隠れたら登録を解除する（static なイベントなので、必ず解除する）
    /// </summary>
    protected virtual void OnDisable()
    {
        GameProgress.OnFlagSet -= HandleFlagSet;
        GameProgress.OnReset -= Refresh;
    }

    /// <summary>
    /// 見ているフラグが立ったときだけ見直す
    /// </summary>
    private void HandleFlagSet(ProgressFlag flag)
    {
        if (flag == _flag)
        {
            Refresh();
        }
    }

    /// <summary>
    /// 今のフラグの状態に合わせて、見た目を変える
    /// </summary>
    protected abstract void Refresh();
}
