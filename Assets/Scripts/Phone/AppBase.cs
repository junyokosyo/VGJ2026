using UnityEngine;

/// <summary>
/// スマホのアプリの共通部分。各アプリはこれを継承して作る。
/// アプリの画面（パネル）のルートのオブジェクトに付ける。
/// アプリはプレハブなので、シーンの物（GameManager や 3D の置き場）を直接つなげない。
/// シーンの物は、起動時に PhoneNavigator が Init で渡すので、Navigator から使う
/// </summary>
public abstract class AppBase : MonoBehaviour
{
    [Header("このアプリの種類")]
    [SerializeField] private AppId _appId;

    /// <summary>
    /// このアプリの種類
    /// </summary>
    public AppId AppId => _appId;

    /// <summary>
    /// このアプリを管理している PhoneNavigator（Init のあとから使える）。
    /// GameManager などシーンの物は Navigator.GameManager のように、ここから使う
    /// </summary>
    protected PhoneNavigator Navigator { get; private set; }

    /// <summary>
    /// PhoneNavigator を覚える。PhoneNavigator が起動時（Awake）に1回だけ呼ぶ
    /// </summary>
    public void Init(PhoneNavigator navigator)
    {
        Navigator = navigator;
        OnInit();
    }

    /// <summary>
    /// アプリを開く。PhoneNavigator だけが呼ぶ
    /// </summary>
    public void Open()
    {
        gameObject.SetActive(true);
        OnOpened();
    }

    /// <summary>
    /// アプリを閉じる。PhoneNavigator だけが呼ぶ（電源オフのときも呼ばれる）
    /// </summary>
    public void Close()
    {
        OnClosed();
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Init のあとに1回だけ呼ばれる。シーンの物を受け取って準備するのに使う（3D の置き場をつなぐなど）
    /// </summary>
    protected virtual void OnInit()
    {
    }

    /// <summary>
    /// 開いたときに呼ばれる。進行状況（GameProgress）に合わせて表示を更新するのに使う
    /// </summary>
    protected virtual void OnOpened()
    {
    }

    /// <summary>
    /// 閉じたときに呼ばれる。入力途中のパスワードを消すなど、画面を初期状態に戻すのに使う
    /// </summary>
    protected virtual void OnClosed()
    {
    }
}
