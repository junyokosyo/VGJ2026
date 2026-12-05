using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// 3D Bird Model アプリ（仕様書 v0.2 の5-4）。
/// 鳥の模型をドラッグで回して見る。鳥がくわえている手紙の裏がこちらを 0.3 秒向いたら「見つけた」ことにして、
/// 下に「手紙の裏に書かれた数字」を出す（これがロッカーの番号）。
/// 下の数字は、アプリを開くたびに消える。開くたびに鳥を回して、もう一度見つけると出る（何回でも見られる）
/// 手紙の裏の数字は、_showFromPhase（妻からロッカーの話を聞いたあと）になるまで書かれていない
/// 鳥のカメラ・回す軸・手紙の裏の文字はシーンの 3D の置き場（ModelStage）にあるので、起動時に PhoneNavigator から受け取る
/// </summary>
public class BirdModelApp : AppBase
{
    [Header("くるくる回す画面")]
    [SerializeField] private ModelViewer _viewer;

    [Header("手紙の裏（番号の文字。文字の読める面が手紙の裏の面）")]
    [SerializeField] private TextMeshPro _letterNumberText;

    [Header("見つけたあとに出す、下の数字の表示")]
    [SerializeField] private GameObject _readout;
    [SerializeField] private TextMeshProUGUI _readoutNumberText;

    [Header("見つけたときに光る、表示枠のふち（空なら光らない）")]
    [SerializeField] private UnityEngine.UI.Graphic _foundFrame;
    [SerializeField] private float _foundFrameSeconds = 1.2f;

    [Header("どれだけ正面を向いたら・何秒向いたら見つけたことにするか")]
    [SerializeField] private float _facingThreshold = 0.75f;
    [SerializeField] private float _foundSeconds = 0.3f;

    [Header("手紙の裏に数字が出るフェーズ（それより前は何も書かれていない）")]
    [SerializeField] private GamePhase _showFromPhase = GamePhase.FindNumber;

    private float _facingTime;
    private bool _isShown;
    private bool _isNumberWritten;

    /// <summary>
    /// 開いたら、向きを戻して番号を書き込み、下の数字は消しておく（もう一度見つけたら出る）
    /// </summary>
    protected override void OnOpened()
    {
        // まだそのフェーズでなければ、手紙の裏には何も書かない（見つけることもできない）
        string number = GameProgress.Codes.LetterNumber;
        _isNumberWritten = GamePhases.HasReached(_showFromPhase) || GameProgress.HasFlag(ProgressFlag.LetterNumberFound);
        _letterNumberText.text = _isNumberWritten ? string.Join(" ", number.ToCharArray()) : string.Empty;
        _readoutNumberText.text = number;
        _readout.SetActive(false);

        if (_foundFrame != null)
        {
            _foundFrame.DOKill();
            _foundFrame.gameObject.SetActive(false);
        }
        _isShown = false;

        _viewer.SnapToBase();
        _facingTime = 0f;
    }

    /// <summary>
    /// シーンの 3D の置き場（ModelStage）を PhoneNavigator から受け取り、カメラと回す軸を画面につなぐ
    /// </summary>
    protected override void OnInit()
    {
        ModelStage stage = Navigator.BirdStage;

        if (stage == null)
        {
            Debug.LogError("[BirdModelApp] PhoneNavigator に Bird Stage（ModelStage）がつながっていません", this);
            return;
        }

        _viewer.Bind(stage.ViewCamera, stage.Pivot);

        if (_letterNumberText == null)
        {
            _letterNumberText = stage.LetterBack;
        }
    }

    /// <summary>
    /// 手紙の裏がこちらを向いている時間を数える
    /// </summary>
    private void Update()
    {
        if (_letterNumberText == null || _isShown || !_isNumberWritten)
        {
            return;
        }

        if (IsLetterBackFacingCamera())
        {
            _facingTime += Time.deltaTime;

            if (_facingTime >= _foundSeconds)
            {
                Find();
            }
        }
        else
        {
            _facingTime = 0f;
        }
    }

    /// <summary>
    /// 手紙の裏の面が、カメラの方を向いているか。
    /// 文字（TextMeshPro）は transform.forward の反対側から読めるので、その向きとカメラへの向きを比べる
    /// </summary>
    private bool IsLetterBackFacingCamera()
    {
        Transform back = _letterNumberText.transform;
        Vector3 toCamera = (_viewer.ViewCamera.transform.position - back.position).normalized;
        return Vector3.Dot(-back.forward, toCamera) > _facingThreshold;
    }

    /// <summary>
    /// 番号を見つけた：進行状況に残して（1回目だけ。謎が解けた音もこのとき）、下に数字を出す
    /// </summary>
    private void Find()
    {
        _isShown = true;

        if (!GameProgress.HasFlag(ProgressFlag.LetterNumberFound))
        {
            GameProgress.SetFlag(ProgressFlag.LetterNumberFound);
        }

        _readout.SetActive(true);
        _readout.transform.localScale = Vector3.one * 0.9f;
        _readout.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack).SetLink(_readout);
        FlashFrame();
    }

    /// <summary>
    /// 表示枠のふちをピンクに光らせて、ゆっくり消す（デモと同じ合図）
    /// </summary>
    private void FlashFrame()
    {
        if (_foundFrame == null)
        {
            return;
        }

        _foundFrame.DOKill();
        _foundFrame.gameObject.SetActive(true);
        Color color = _foundFrame.color;
        color.a = 1f;
        _foundFrame.color = color;
        _foundFrame.DOFade(0f, _foundFrameSeconds).SetEase(Ease.OutCubic).SetLink(_foundFrame.gameObject);
    }
}
