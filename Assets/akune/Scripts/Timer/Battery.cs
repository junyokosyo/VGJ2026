using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ステータスバーの電池の表示（デモと同じ：10% から始まり、40秒で 0% になる。4秒で 1% ずつ減る）。
/// 時間は持たない。Timer の残りの割合を見て、% の文字と10本のバーを更新するだけ。
/// バーの Image に絵を入れれば、そのまま絵が使われる（減ったバーは薄くなる）
/// </summary>
public class Battery : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Timer _timer;

    [Header("表示")]
    [SerializeField] private TextMeshProUGUI _percentText;
    [SerializeField] private Image[] _bars;

    [Header("満タンのときに出す %（バーの本数と同じにする）")]
    [SerializeField] private int _startPercent = 10;

    [Header("減ったバーの濃さと、薄くなるまでの秒数")]
    [SerializeField] private float _spentAlpha = 0.14f;
    [SerializeField] private float _fadeDuration = 0.35f;

    [Header("この%以下になったら点滅し、残りわずかの通知も出る（仕様書 3-1：5%）")]
    [SerializeField] private int _lowPercent = 5;

    [Header("5%以下の時のバッテリー点滅の秒数")]
    [SerializeField] private float _blinkDuration = 0.7f;
    [SerializeField] private float _blinkInterval = 0.3f;

    private int _shownPercent = -1;

    private Tween _blinkTween;

    /// <summary>
    /// 今表示している %
    /// </summary>
    public int Percent => _shownPercent;

    /// <summary>
    /// Timer から計算した、今この瞬間の %（表示の更新を待たない）
    /// </summary>
    public int CurrentPercent => CalculatePercent();

    /// <summary>
    /// 残りわずかか（_lowPercent 以下。0% は除く）。% の点滅と、PhoneEffects の通知の両方がこれを見る
    /// </summary>
    public bool IsLow => IsLowPercent(CurrentPercent);

    /// <summary>
    /// 最初の表示をすぐに出す（アニメーションなし）
    /// </summary>
    private void Start()
    {
        if (_timer == null)
        {
            Debug.LogWarning($"[Battery] {name} に Timer がつながっていません");
            enabled = false;
            return;
        }

        Refresh(CalculatePercent(), false);
    }

    /// <summary>
    /// % が変わったときだけ表示を更新する（再起動で満タンに戻ったときも、ここで戻る）
    /// </summary>
    private void Update()
    {
        int percent = CalculatePercent();

        if (percent != _shownPercent)
        {
            Refresh(percent, true);
        }
    }

    /// <summary>
    ///Barが5本以下の時に表示%の点滅を行う
    /// </summary>
    public void Blink()
    {
        // 2回呼ばれても点滅が重ならないように、前の点滅を止めてから始める
        _blinkTween?.Kill();
        _blinkTween = DOTween.Sequence()
            .Append(_percentText.DOFade(0f, _blinkDuration))
            .Append(_percentText.DOFade(1f, _blinkDuration))
            .AppendInterval(_blinkInterval)
            .SetLoops(-1)
            .SetLink(_percentText.gameObject);
    }

    /// <summary>
    /// 保存されてるブリンクのTweenをKillしてAlphaを1に設定
    /// </summary>
    public void StopBlink()
    {
        _blinkTween?.Kill();
        _blinkTween = null;

        _percentText.SetAlpha(1f);
    }

    /// <summary>
    /// 残りの割合を % にする。0% になるのは時間切れのときだけにしたいので切り上げる
    /// </summary>
    private int CalculatePercent()
    {
        return Mathf.CeilToInt(_timer.RemainingRate * _startPercent);
    }

    /// <summary>
    /// その % が残りわずかか（0% は除く）
    /// </summary>
    private bool IsLowPercent(int percent)
    {
        return percent > 0 && percent <= _lowPercent;
    }

    /// <summary>
    /// % の文字とバーの濃さを変える
    /// </summary>
    private void Refresh(int percent, bool isAnimated)
    {
        _shownPercent = percent;

        if (_percentText != null)
        {
            _percentText.text = $"{percent}%";
        }

        for (int i = 0; i < _bars.Length; i++)
        {
            float alpha = i < percent ? 1f : _spentAlpha;
            Image bar = _bars[i];
            bar.DOKill();

            if (isAnimated)
            {
                bar.DOFade(alpha, _fadeDuration).SetLink(bar.gameObject);
            }
            else
            {
                bar.SetAlpha(alpha);
            }
        }

        UpdateBlink(percent);
    }

    /// <summary>
    /// 5%以下（0%は除く）なら点滅させ、それより多ければ止める（再起動して満タンに戻ったときも止まる）
    /// </summary>
    private void UpdateBlink(int percent)
    {
        if (_percentText == null)
        {
            return;
        }

        bool isLow = IsLowPercent(percent);

        if (isLow && _blinkTween == null)
        {
            Blink();
        }
        else if (!isLow && _blinkTween != null)
        {
            StopBlink();
        }
    }
}
