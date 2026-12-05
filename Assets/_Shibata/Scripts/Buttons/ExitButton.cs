using DG.Tweening;
using UnityEngine;

/// <summary>
/// 手紙を閉じるボタン（芝田さんのもの）。手紙を消して、スマホの画面（TextsGroup）を出す。
/// ボタンの登録・解除は土台の ButtonBehaviour が行う
/// </summary>
public class ExitButton : ButtonBehaviour
{
    [SerializeField]
    private CanvasGroup TextsGroup;
    [SerializeField]
    private CanvasGroup parentCanvasGroup;

    protected override void Awake()
    {
        base.Awake();
        TextsGroup.alpha = 0;
        TextsGroup.blocksRaycasts = false;
    }

    protected override void OnClick()
    {
        parentCanvasGroup.DOFade(0, 1);
        TextsGroup.DOFade(1, 1).OnComplete(() => TextsGroup.blocksRaycasts = true);
    }
}
