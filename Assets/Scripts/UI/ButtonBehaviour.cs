using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ボタンが押されたときの処理を書くための土台（AppIcon・HomeButton などが継承する）。
/// 継承した側は OnClick だけを書けばよい。
/// 自分でも Awake を書くときは、最初に base.Awake() を呼ぶこと（呼ばないと Button が取れない）
/// </summary>
[RequireComponent(typeof(Button))]
public abstract class ButtonBehaviour : MonoBehaviour
{
    /// <summary>
    /// 自分の Button
    /// </summary>
    protected Button Button { get; private set; }

    /// <summary>
    /// 自分の Button を取得する
    /// </summary>
    protected virtual void Awake()
    {
        Button = GetComponent<Button>();
    }

    /// <summary>
    /// 表示されたら、押されたときの処理を登録する
    /// </summary>
    protected virtual void OnEnable()
    {
        Button.onClick.AddListener(OnClick);
    }

    /// <summary>
    /// 隠れたら登録を解除する（表示されるたびに登録し直すので、二重にならない）
    /// </summary>
    protected virtual void OnDisable()
    {
        Button.onClick.RemoveListener(OnClick);
    }

    /// <summary>
    /// 押されたときの処理
    /// </summary>
    protected abstract void OnClick();
}
