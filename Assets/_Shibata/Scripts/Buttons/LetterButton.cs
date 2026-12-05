using DG.Tweening;
using UnityEngine;

/// <summary>
/// 封筒を押すと、封筒が消えて手紙の中身が出る（芝田さんのもの。ボタンの登録・解除は土台の ButtonBehaviour が行う）
/// </summary>
public class LetterButton : ButtonBehaviour
{
    [SerializeField]
    private CanvasGroup _contentsLatters;
    private CanvasGroup _latter;

    protected override void Awake()
    {
        base.Awake();
        _latter = GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        _contentsLatters.alpha = 0;
        _contentsLatters.blocksRaycasts = false;
    }

    protected override void OnClick()
    {
        _latter.DOFade(0, 1);
        _contentsLatters.DOFade(1, 1).OnComplete(() => _contentsLatters.blocksRaycasts = true);
    }
}
