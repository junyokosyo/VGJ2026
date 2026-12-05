/// <summary>
/// 今どの謎を解く段階か（フェーズ）。進み具合のフラグから決まるので、保存はいらない。
/// 「この段階になるまで出さない」をしたいときに使う（例：鳥の手紙の数字は FindNumber から）
/// </summary>
public enum GamePhase
{
    /// <summary>1. Memo のロックを開ける（写真の枚数）</summary>
    MemoLock,

    /// <summary>2. 隠された履歴を開ける（メモの並べ替え）</summary>
    HistoryLock,

    /// <summary>3. 隠された履歴を読んで、ロッカーの話を知る</summary>
    LockerHint,

    /// <summary>4. 鳥の手紙の裏の数字を見つける</summary>
    FindNumber,

    /// <summary>5. 番号を妻に送る</summary>
    SendNumber,

    /// <summary>エンディングにたどり着いた</summary>
    Ended
}

/// <summary>
/// 今のフェーズを調べる
/// </summary>
public static class GamePhases
{
    /// <summary>
    /// 今のフェーズ（まだ立っていない、いちばん最初のフラグで決まる）
    /// </summary>
    public static GamePhase Current
    {
        get
        {
            if (!GameProgress.HasFlag(ProgressFlag.MemoUnlocked))
            {
                return GamePhase.MemoLock;
            }

            if (!GameProgress.HasFlag(ProgressFlag.HiddenHistoryUnlocked))
            {
                return GamePhase.HistoryLock;
            }

            if (!GameProgress.HasFlag(ProgressFlag.LockerHintReceived))
            {
                return GamePhase.LockerHint;
            }

            if (!GameProgress.HasFlag(ProgressFlag.LetterNumberFound))
            {
                return GamePhase.FindNumber;
            }

            return GameProgress.HasFlag(ProgressFlag.Ended) ? GamePhase.Ended : GamePhase.SendNumber;
        }
    }

    /// <summary>
    /// そのフェーズまで進んでいるか（そのフェーズ以降なら true）
    /// </summary>
    public static bool HasReached(GamePhase phase)
    {
        return Current >= phase;
    }
}
