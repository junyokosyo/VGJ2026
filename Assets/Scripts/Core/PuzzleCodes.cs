using System;

/// <summary>
/// 1プレイ分の暗証番号の元になる数字（仕様書 v0.2 の3-3）。
/// 抽選は PasswordLottery、保存は GameProgress が行う。
/// ここは「入れておく場所」と「パスコードの組み立て方」だけを持つ
/// </summary>
[Serializable]
public class PuzzleCodes
{
    // ───────── 謎の決まりごと（ほかのスクリプトは、数字を直接書かずにここを使う） ─────────

    /// <summary>
    /// 最初の月（9月）。月の並び（0〜3）は、ここから順に 9・10・11・12月
    /// </summary>
    public const int FirstMonth = 9;

    /// <summary>
    /// 月の数（9月・10月・11月・12月）
    /// </summary>
    public const int MonthCount = 4;

    /// <summary>
    /// 最後の月（12月）
    /// </summary>
    public const int LastMonth = FirstMonth + MonthCount - 1;

    /// <summary>
    /// パスコードの桁数。Memo のパスコードは月の数だけ並べるので、MonthCount と同じにしておく
    /// </summary>
    public const int PasswordLength = 4;

    /// <summary>
    /// 1桁の数字の最大（メモの数字は 0〜9）
    /// </summary>
    public const int MaxDigit = 9;

    /// <summary>
    /// 写真の枚数の範囲
    /// </summary>
    public const int MinPhotoCount = 3;
    public const int MaxPhotoCount = 9;

    /// <summary>
    /// メモ4枚の id（月の並びの順に a=9月 b=10月 c=11月 d=12月）。
    /// GameProgress のメモの並び順は、この id で保存している（保存データと合わなくなるので、文字は変えない）
    /// </summary>
    public static readonly string[] MemoIds = { "a", "b", "c", "d" };

    /// <summary>
    /// 下書き2に書かれた月の順番（9月→11月→12月→10月。仕様で確定）を、月の並び（0〜3）で表したもの
    /// </summary>
    private static readonly int[] DraftOrder = { 0, 2, 3, 1 };

    /// <summary>
    /// 手紙の番号の上限（PasswordLength 桁で表せる数。4桁なら 10000）
    /// </summary>
    public static readonly int LetterNumberLimit = CalculateLetterNumberLimit();

    /// <summary>
    /// 月の並び（0〜3）から、何月か（9〜12）
    /// </summary>
    public static int MonthOf(int monthIndex)
    {
        return FirstMonth + monthIndex;
    }

    /// <summary>
    /// 下書き2に書く月の順番の文（例：「9月、11月、12月、10月」）。EmailData の文と合っているかの確認に使う
    /// </summary>
    public static string DraftOrderText
    {
        get
        {
            string[] months = new string[DraftOrder.Length];

            for (int i = 0; i < DraftOrder.Length; i++)
            {
                months[i] = $"{MonthOf(DraftOrder[i])}月";
            }

            return string.Join("、", months);
        }
    }

    /// <summary>
    /// 10 を PasswordLength 回かけた数を作る
    /// </summary>
    private static int CalculateLetterNumberLimit()
    {
        int limit = 1;

        for (int i = 0; i < PasswordLength; i++)
        {
            limit *= 10;
        }

        return limit;
    }

    // JsonUtility で保存するため public フィールドにしている（データ専用のクラス）

    /// <summary>
    /// 各月の写真の枚数（9月・10月・11月・12月の順、それぞれ3〜9）
    /// </summary>
    public int[] PhotoCounts = new int[MonthCount];

    /// <summary>
    /// 各メモのタイトルの数字（9月・10月・11月・12月のメモの順＝時系列順、それぞれ0〜9）
    /// </summary>
    public int[] MemoNumbers = new int[MonthCount];

    /// <summary>
    /// 鳥がくわえた手紙の裏の番号（"0000"〜"9999"）
    /// </summary>
    public string LetterNumber = "";

    /// <summary>
    /// Memo のパスコード（下書き2の順に写真の枚数を並べた4桁）
    /// </summary>
    public string MemoPassword
    {
        get
        {
            string password = "";

            foreach (int monthIndex in DraftOrder)
            {
                password += PhotoCounts[monthIndex].ToString();
            }

            return password;
        }
    }

    /// <summary>
    /// 隠された履歴のパスコード（メモを時系列に並べたときのタイトルの数字4桁）
    /// </summary>
    public string HistoryPassword
    {
        get
        {
            string password = "";

            foreach (int number in MemoNumbers)
            {
                password += number.ToString();
            }

            return password;
        }
    }

    /// <summary>
    /// ロッカーの番号（妻に送る番号。手紙の裏の番号と同じ）
    /// </summary>
    public string LockerPassword => LetterNumber;

    /// <summary>
    /// 仕様どおりの値が入っているか（抽選前や、保存データが壊れているときは false）
    /// </summary>
    public bool IsValid
    {
        get
        {
            if (PhotoCounts == null || PhotoCounts.Length != MonthCount || MemoNumbers == null || MemoNumbers.Length != MonthCount)
            {
                return false;
            }

            foreach (int count in PhotoCounts)
            {
                if (count < MinPhotoCount || count > MaxPhotoCount)
                {
                    return false;
                }
            }

            foreach (int number in MemoNumbers)
            {
                if (number < 0 || number > MaxDigit)
                {
                    return false;
                }
            }

            if (LetterNumber == null || LetterNumber.Length != PasswordLength || !int.TryParse(LetterNumber, out _))
            {
                return false;
            }

            // 3つのパスコードは必ず別々（仕様書 3-3）
            return MemoPassword != HistoryPassword && HistoryPassword != LockerPassword && MemoPassword != LockerPassword;
        }
    }
}
