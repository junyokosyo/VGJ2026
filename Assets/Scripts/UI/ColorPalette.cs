using UnityEngine;

/// <summary>
/// ゲーム全体で使う色（Assets/Data/ColorPalette）。
/// 同じ色を、スクリプトごとにインスペクターで別々に持たないよう、ここに1つだけ置く。
/// 色を変えたいときは、このアセットをインスペクターで書き換えれば、使っている場所すべてに反映される
/// </summary>
[CreateAssetMenu(fileName = "ColorPalette", menuName = "Scriptable Objects/ColorPalette")]
public class ColorPalette : ScriptableObject
{
    [Header("アクセントのピンク（Email の下書き・点滅する線、Memo が正しく並んだときのふち など）")]
    public Color Accent = new Color32(0xFF, 0x9B, 0xE9, 0xFF);

    /// <summary>
    /// アクセントの色を、濃さ（alpha）だけ変えて返す
    /// </summary>
    public Color AccentWithAlpha(float alpha)
    {
        Color color = Accent;
        color.a = alpha;
        return color;
    }
}
