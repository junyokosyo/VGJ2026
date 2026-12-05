using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ホームの Email のアイコンを、未読・既読の絵に切り替える（内田さんのものを、フラグで動くように変更）。
/// Email を一度開くと EmailApp が EmailSeen のフラグを立て、アイコンが既読の絵になる。
/// フラグは GameProgress に保存されるので、電池が切れて再起動しても・ページを開き直しても既読のまま。
/// インスペクターの「見るフラグ」は EmailSeen にする
/// </summary>
public class EmailReadOR : FlagView
{
    [Header("Email のアイコン（ボタン）")]
    [SerializeField] private Button _emailIcon;

    [Header("未読の絵・既読の絵")]
    [SerializeField] private Sprite _notReadEmailImage;
    [SerializeField] private Sprite _readEmailImage;

    /// <summary>
    /// フラグが立っていれば既読、立っていなければ未読の絵にする
    /// </summary>
    protected override void Refresh()
    {
        if (_emailIcon == null)
        {
            return;
        }

        Sprite sprite = IsSet ? _readEmailImage : _notReadEmailImage;

        if (sprite != null)
        {
            _emailIcon.image.sprite = sprite;
        }
    }
}
