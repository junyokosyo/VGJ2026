using System;
using System.Collections.Generic;

/// <summary>
/// ページを開き直しても残す、1プレイ分の状態（デモの S にあたる）。
/// GameProgress が JSON にして PlayerPrefs に保存する。直接さわらず、GameProgress を通して読み書きする
/// </summary>
[Serializable]
public class SaveData
{
    /// <summary>
    /// 保存形式の番号。形を変えたら上げる（古い保存データは読み込まずに新しいゲームにする）
    /// </summary>
    public const int CurrentVersion = 1;

    /// <summary>
    /// メモの最初の並び（11月・9月・12月・10月。id は PuzzleCodes.MemoIds）
    /// </summary>
    public static readonly string[] DefaultMemoOrder =
    {
        PuzzleCodes.MemoIds[2],
        PuzzleCodes.MemoIds[0],
        PuzzleCodes.MemoIds[3],
        PuzzleCodes.MemoIds[1],
    };

    /// <summary>
    /// Email のタブの名前（保存する文字）
    /// </summary>
    public const string InboxTab = "inbox";
    public const string DraftsTab = "drafts";

    // JsonUtility で保存するため public フィールドにしている（データ専用のクラス）

    public int Version = CurrentVersion;

    /// <summary>その回の暗証番号の元</summary>
    public PuzzleCodes Codes = new();

    /// <summary>達成したこと（ProgressFlag を文字列にして持つ。enum の順番を変えても壊れないように）</summary>
    public List<string> Flags = new();

    /// <summary>再起動した回数（「もう一度起動する」で1増える。クリア記録に使う）</summary>
    public int RebootCount;

    /// <summary>メモの並び順（id の並び）</summary>
    public string[] MemoOrder = (string[])DefaultMemoOrder.Clone();

    /// <summary>Email で開いていたタブ（InboxTab か DraftsTab）</summary>
    public string EmailTab = InboxTab;

    /// <summary>妻に送った番号（まだなら空）</summary>
    public string SentNumber = "";

    /// <summary>たどり着いたエンディング（EndingType を文字列で）</summary>
    public string Ending = nameof(EndingType.None);

    /// <summary>記録画面で名前を記録したエンディング（同じエンディングで二重に記録しないため）</summary>
    public string RecordedEnding = "";
}
