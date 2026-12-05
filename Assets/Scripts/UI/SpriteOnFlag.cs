using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 進行状況のフラグに合わせて、Image の絵を差し替える部品。
/// 例：Memo のアイコン（Flag：MemoUnlocked。ロック中は鍵付きのメモ帳、解除したらふつうのメモ帳）
/// ・見直すタイミングは土台の FlagView が決める（表示されたとき・フラグが立ったとき・新しいゲームになったとき）
/// ・フラグは GameProgress に保存されるので、電池が切れて再起動しても状態が残る
/// </summary>
[RequireComponent(typeof(Image))]
public class SpriteOnFlag : FlagView
{
    [Header("フラグが立つ前の絵（例：鍵付き）")]
    [SerializeField] private Sprite _beforeSprite;

    [Header("フラグが立った後の絵（例：ふつう）")]
    [SerializeField] private Sprite _afterSprite;

    private Image _image;

    /// <summary>
    /// 自分の Image を取得する（OnEnable より先に呼ばれる）
    /// </summary>
    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    /// <summary>
    /// フラグの状態に合わせて絵を入れる（絵が空のほうは、今の絵のままにする）
    /// </summary>
    protected override void Refresh()
    {
        Sprite sprite = IsSet ? _afterSprite : _beforeSprite;

        if (sprite != null)
        {
            _image.sprite = sprite;
        }
    }
}
