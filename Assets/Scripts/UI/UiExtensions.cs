using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// どのスクリプトからでも使える、UI の小さな操作。
/// 拡張メソッドなので、image.SetAlpha(0.5f) や canvasGroup.FadeIn(0.3f) のように、その部品のメソッドのように呼べる
/// </summary>
public static class UiExtensions
{
    /// <summary>
    /// 色はそのままで、濃さ（alpha）だけ変える（Image・TextMeshPro どちらにも使える）
    /// </summary>
    public static void SetAlpha(this Graphic graphic, float alpha)
    {
        Color color = graphic.color;
        color.a = alpha;
        graphic.color = color;
    }

    /// <summary>
    /// 見える・押せるをまとめて切り替える（隠すと透明になり、後ろの画面の操作をじゃましない）。
    /// interactable は変えない（必要なら呼ぶ側で変える）
    /// </summary>
    public static void SetVisible(this CanvasGroup group, bool isVisible)
    {
        group.DOKill();
        group.alpha = isVisible ? 1f : 0f;
        group.blocksRaycasts = isVisible;
    }

    /// <summary>
    /// 透明からふわっと出す（押せるかどうかは変えない）。
    /// 戻り値の Tween に .SetEase(...) や .OnComplete(...) を続けて書ける
    /// </summary>
    public static Tween FadeIn(this CanvasGroup group, float duration)
    {
        group.DOKill();
        group.alpha = 0f;
        return group.DOFade(1f, duration).SetLink(group.gameObject);
    }

    /// <summary>
    /// 今の濃さから、ふわっと消す（押せるかどうかは変えない）
    /// </summary>
    public static Tween FadeOut(this CanvasGroup group, float duration)
    {
        group.DOKill();
        return group.DOFade(0f, duration).SetLink(group.gameObject);
    }

    /// <summary>
    /// 子をすべて消す（並べ直す前に使う）
    /// </summary>
    public static void DestroyChildren(this Transform parent)
    {
        foreach (Transform child in parent)
        {
            Object.Destroy(child.gameObject);
        }
    }

    /// <summary>
    /// リストの中身を混ぜる（同じ random なら毎回同じ並びになる）
    /// </summary>
    public static void Shuffle<T>(this IList<T> list, System.Random random)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
