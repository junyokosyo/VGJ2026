using System.Text.RegularExpressions;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Email アプリ（仕様書 v0.2 の5-1）。
/// 受信トレイと下書きのタブを切り替えられる（選んだタブは保存する）。
/// 受信メールは開けず「本文は表示できません」と出る。下書きは本文を読める（下書き2が最初の謎のヒント）
/// 下書きの中の「9月」のような月は、ヒントとして色を変えて出す
/// </summary>
public class EmailApp : AppBase
{
    private const string InboxTab = SaveData.InboxTab;
    private const string DraftsTab = SaveData.DraftsTab;
    private const float ToastDuration = 1.9f;

    [Header("データ")]
    [SerializeField] private EmailData _data;

    [Header("一覧")]
    [SerializeField] private GameObject _inboxList;
    [SerializeField] private GameObject _draftsList;
    [SerializeField] private EmailRowView[] _inboxRows;
    [SerializeField] private EmailRowView[] _draftRows;

    [Header("下書きの本文の画面")]
    [SerializeField] private GameObject _draftView;
    [SerializeField] private TextMeshProUGUI _draftSubjectText;
    [SerializeField] private TextMeshProUGUI _draftBodyText;

    [Header("下書きの中の月（ヒント）の色")]
    [SerializeField] private Color _monthColor = new Color32(0xE5, 0x48, 0x4D, 0xFF);

    [Header("タブの見た目（選んでいるタブを濃くする。空なら色は変えない）")]
    [SerializeField] private Image _inboxTabImage;
    [SerializeField] private Image _draftsTabImage;
    [SerializeField] private TextMeshProUGUI _inboxTabLabel;
    [SerializeField] private TextMeshProUGUI _draftsTabLabel;
    [SerializeField] private Color _selectedTabColor = new Color32(0x1C, 0x1C, 0x1E, 0xFF);
    [SerializeField] private Color _selectedTabTextColor = Color.white;
    [SerializeField] private Color _tabColor = Color.white;
    [SerializeField] private Color _tabTextColor = new Color32(0x3A, 0x3A, 0x3C, 0xFF);

    [Header("アクセントの色（ColorPalette）")]
    [SerializeField] private ColorPalette _palette;

    [Header("下書きのタブの文字をアクセントの色にするか（オフならふつうのタブと同じ）。デモはいつもピンク")]
    [SerializeField] private bool _isDraftsTabAccent = true;

    [Header("下書きの一覧の「下書き」の文字をアクセントの色にするか（オフなら色を変えない）")]
    [SerializeField] private bool _isDraftTagAccent = true;

    [Header("書きかけの下書きの最後で点滅する線の、点滅の間隔（秒）。色はアクセントの色")]
    [SerializeField] private float _caretBlinkSeconds = 0.52f;

    [Header("受信メールを押したときのお知らせ")]
    [SerializeField] private GameObject _toast;
    [SerializeField] private TextMeshProUGUI _toastText;

    private Tween _toastTween;
    private Tween _caretTween;

    /// <summary>
    /// アクセントの色（ColorPalette がつながっていなければ白）
    /// </summary>
    private Color AccentColor => _palette != null ? _palette.Accent : Color.white;

    /// <summary>
    /// 開いたら、前に選んでいたタブの一覧を出す
    /// </summary>
    protected override void OnOpened()
    {
        GameProgress.SetFlag(ProgressFlag.EmailSeen);
        FillRows();
        _caretTween?.Kill();
        _draftView.SetActive(false);
        _toast.SetActive(false);
        ShowTab(GameProgress.EmailTab);
    }

    /// <summary>
    /// 受信トレイのタブを押したとき
    /// </summary>
    public void ShowInbox()
    {
        ShowTab(InboxTab);
    }

    /// <summary>
    /// 下書きのタブを押したとき
    /// </summary>
    public void ShowDrafts()
    {
        ShowTab(DraftsTab);
    }

    /// <summary>
    /// 受信メールを押したとき（本文は開けないので、お知らせを少しのあいだ出す）
    /// </summary>
    public void OpenInbox(int index)
    {
        _toastText.text = _data.CannotOpenText;
        _toast.SetActive(true);

        // 続けて押されたときは、前の「消す」予約を取り消して出し直す
        _toastTween?.Kill();
        _toastTween = DOVirtual.DelayedCall(ToastDuration, () => _toast.SetActive(false)).SetLink(gameObject);
    }

    /// <summary>
    /// 下書きを押したとき（本文の画面を開く）
    /// </summary>
    public void OpenDraft(int index)
    {
        DraftMail draft = _data.DraftMails[index];
        _draftSubjectText.text = draft.Subject;
        string body = HighlightMonths(draft.Body);
        _draftView.SetActive(true);
        _caretTween?.Kill();

        if (!draft.IsCut)
        {
            _draftBodyText.text = body;
            return;
        }

        // 書きかけの下書きは、最後にピンクの線を点滅させる（まだ書いている途中に見える）
        string caret = ColorUtility.ToHtmlStringRGB(AccentColor);
        string shown = $"{body}<color=#{caret}>{_data.CaretMark}</color>";
        string hidden = $"{body}<color=#{caret}00>{_data.CaretMark}</color>";
        bool isVisible = true;
        _draftBodyText.text = shown;
        _caretTween = DOVirtual.DelayedCall(_caretBlinkSeconds, () =>
        {
            isVisible = !isVisible;
            _draftBodyText.text = isVisible ? shown : hidden;
        }).SetLoops(-1).SetLink(gameObject);
    }

    /// <summary>
    /// 下書きの本文の画面から一覧へ戻る
    /// </summary>
    public void CloseDraft()
    {
        _caretTween?.Kill();
        _draftView.SetActive(false);
    }

    /// <summary>
    /// 「9月」「12月」のような月だけ、色を変える（TextMeshPro の color タグで囲む）
    /// </summary>
    private string HighlightMonths(string text)
    {
        string color = ColorUtility.ToHtmlStringRGB(_monthColor);
        return Regex.Replace(text, @"\d{1,2}月", match => $"<color=#{color}>{match.Value}</color>");
    }

    /// <summary>
    /// タブを切り替えて、選んだタブを保存する
    /// </summary>
    private void ShowTab(string tab)
    {
        bool isInbox = tab != DraftsTab;
        _inboxList.SetActive(isInbox);
        _draftsList.SetActive(!isInbox);
        GameProgress.SetEmailTab(isInbox ? InboxTab : DraftsTab);
        PaintTab(_inboxTabImage, _inboxTabLabel, isInbox);
        PaintTab(_draftsTabImage, _draftsTabLabel, !isInbox);
    }

    /// <summary>
    /// タブ1つの色を、選んでいるかどうかに合わせて変える
    /// </summary>
    private void PaintTab(Image image, TextMeshProUGUI label, bool isSelected)
    {
        if (image != null)
        {
            image.color = isSelected ? _selectedTabColor : _tabColor;
        }

        if (label != null)
        {
            label.color = isSelected ? _selectedTabTextColor : _tabTextColor;

            if (label == _draftsTabLabel && _isDraftsTabAccent)
            {
                label.color = AccentColor;
            }
        }
    }

    /// <summary>
    /// 一覧の各行に、データの文章を入れる
    /// </summary>
    private void FillRows()
    {
        for (int i = 0; i < _inboxRows.Length && i < _data.InboxMails.Count; i++)
        {
            InboxMail mail = _data.InboxMails[i];
            _inboxRows[i].Show(mail.From, mail.Subject);
        }

        for (int i = 0; i < _draftRows.Length && i < _data.DraftMails.Count; i++)
        {
            DraftMail draft = _data.DraftMails[i];
            string firstLine = draft.Body.Split('\n')[0];
            string tag = _isDraftTagAccent ? $"<color=#{ColorUtility.ToHtmlStringRGB(AccentColor)}>{_data.DraftTag}</color>" : _data.DraftTag;
            _draftRows[i].Show(tag + _data.DraftTagSeparator + draft.Subject, HighlightMonths(firstLine));
        }
    }
}
