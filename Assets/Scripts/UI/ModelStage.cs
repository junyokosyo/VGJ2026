using TMPro;
using UnityEngine;

/// <summary>
/// 3D モデルの置き場（シーンの BirdStage に付ける）。
/// 撮影用のカメラ・回す軸・手紙の裏の文字をまとめて持ち、PhoneNavigator からアプリへ渡される。
/// アプリはプレハブなので、シーンにあるこれらの物を名前で探さずに済むようにするための部品
/// </summary>
public class ModelStage : MonoBehaviour
{
    [Header("モデルを撮るカメラ")]
    [SerializeField] private Camera _viewCamera;

    [Header("回す軸（中にモデルが入っている）")]
    [SerializeField] private Transform _pivot;

    [Header("手紙の裏の文字（番号を書き込む TextMeshPro）")]
    [SerializeField] private TextMeshPro _letterBack;

    /// <summary>
    /// モデルを撮るカメラ
    /// </summary>
    public Camera ViewCamera => _viewCamera;

    /// <summary>
    /// 回す軸
    /// </summary>
    public Transform Pivot => _pivot;

    /// <summary>
    /// 手紙の裏の文字
    /// </summary>
    public TextMeshPro LetterBack => _letterBack;
}
