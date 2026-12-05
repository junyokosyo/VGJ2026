using UnityEngine;

/// <summary>
/// ホーム画面のアプリアイコン。押すと指定したアプリを開く
/// （ボタンの登録・解除は土台の ButtonBehaviour が行う）
/// </summary>
public class AppIcon : ButtonBehaviour
{
    [SerializeField] private PhoneNavigator _navigator;
    [SerializeField] private AppId _appId;

    /// <summary>
    /// 指定したアプリを開く
    /// </summary>
    protected override void OnClick()
    {
        _navigator.OpenApp(_appId);
    }
}
