using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// スマホの画面（電源オフ・ロック・ホーム・各アプリ）の切り替えを管理する。
/// 画面の切り替えはすべてここを通す
/// </summary>
public class PhoneNavigator : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private GameManager _gameManager;

    [Header("画面")]
    [SerializeField] private GameObject _powerOffScreen;
    [SerializeField] private GameObject _lockScreen;
    [SerializeField] private GameObject _homeScreen;

    [Header("アプリ（AppBase を継承したもの）")]
    [SerializeField] private List<AppBase> _apps = new();

    [Header("アプリに渡すシーンの物（アプリはプレハブなので、シーンの物はここから渡す）")]
    [SerializeField] private ModelStage _birdStage;

    private AppBase _currentApp;

    /// <summary>
    /// ゲーム全体の流れ（アプリはここから使う。例：Messaging がエンディングへ進むとき）
    /// </summary>
    public GameManager GameManager => _gameManager;

    /// <summary>
    /// 鳥の 3D の置き場（カメラ・回す軸・手紙の裏の文字）。3D Bird Model アプリが使う
    /// </summary>
    public ModelStage BirdStage => _birdStage;

    /// <summary>
    /// 今開いているアプリ（ホームやロック画面のときは null）
    /// </summary>
    public AppBase CurrentApp => _currentApp;

    /// <summary>
    /// 各アプリに自分を渡す（アプリはここからシーンの物を使う）。
    /// アプリが開かれるのは起動が終わってからなので、Awake で渡しておけば間に合う
    /// </summary>
    private void Awake()
    {
        foreach (AppBase app in _apps)
        {
            if (app != null)
            {
                app.Init(this);
            }
        }
    }

    /// <summary>
    /// GameManager のイベントを受け取れるようにして、何も出していない（黒い）画面から始める。
    /// 電池切れの画面は、本当に電源が落ちたとき（OnPoweredOff）だけ出す。
    /// 最初に出してしまうと、Title からのフェード中に起動を待つあいだ見えてしまうため
    /// </summary>
    private void Start()
    {
        _gameManager.OnBooted += ShowHomeOnBoot;
        _gameManager.OnPoweredOff += ShowPowerOffScreen;

        foreach (AppBase app in _apps)
        {
            app.gameObject.SetActive(false);
        }

        ShowOnly(null);
    }

    /// <summary>
    /// 登録を解除する
    /// </summary>
    private void OnDestroy()
    {
        if (_gameManager != null)
        {
            _gameManager.OnBooted -= ShowHomeOnBoot;
            _gameManager.OnPoweredOff -= ShowPowerOffScreen;
        }
    }

    /// <summary>
    /// ロック画面からホームへ進む。ロック画面のボタンから呼ぶ
    /// </summary>
    public void Unlock()
    {
        if (!CanOperate())
        {
            return;
        }

        ShowOnly(_homeScreen);
    }

    /// <summary>
    /// アプリを開く。アプリアイコンから呼ばれる
    /// </summary>
    public void OpenApp(AppId appId)
    {
        if (!CanOperate())
        {
            return;
        }

        AppBase app = FindApp(appId);

        if (app == null)
        {
            Debug.LogWarning($"{appId} のアプリが PhoneNavigator に登録されていません");
            return;
        }

        CloseCurrentApp();
        ShowOnly(null);
        _currentApp = app;
        _currentApp.Open();
    }

    /// <summary>
    /// 開いているアプリを閉じてホームへ戻る。各アプリの戻るボタンから呼ぶ
    /// </summary>
    public void ReturnHome()
    {
        if (!CanOperate())
        {
            return;
        }

        CloseCurrentApp();
        ShowOnly(_homeScreen);
    }

    /// <summary>
    /// 起動が終わったらホーム画面を出す（仕様書 v0.2：タイトルからも「もう一度起動する」からも、ロック画面を通らずにホームから始まる）。
    /// ロック画面はタイトルの演出でだけ使う
    /// </summary>
    private void ShowHomeOnBoot()
    {
        CloseCurrentApp();
        ShowOnly(_homeScreen);
    }

    /// <summary>
    /// 電源が落ちたら開いていたアプリを閉じ、電源ボタンの画面を出す
    /// </summary>
    private void ShowPowerOffScreen()
    {
        CloseCurrentApp();
        ShowOnly(_powerOffScreen);
    }

    /// <summary>
    /// 開いているアプリがあれば閉じる
    /// </summary>
    private void CloseCurrentApp()
    {
        if (_currentApp == null)
        {
            return;
        }

        _currentApp.Close();
        _currentApp = null;
    }

    /// <summary>
    /// 電源オフ・ロック・ホームのうち、指定した画面だけを表示する（null ならすべて隠す）
    /// </summary>
    private void ShowOnly(GameObject screen)
    {
        _powerOffScreen.SetActive(screen == _powerOffScreen);
        _lockScreen.SetActive(screen == _lockScreen);
        _homeScreen.SetActive(screen == _homeScreen);
    }

    /// <summary>
    /// 種類に合うアプリを探す
    /// </summary>
    private AppBase FindApp(AppId appId)
    {
        foreach (AppBase app in _apps)
        {
            if (app.AppId == appId)
            {
                return app;
            }
        }

        return null;
    }

    /// <summary>
    /// 操作を受け付けてよいか（起動中のみ。電源が落ちる演出中などは受け付けない）
    /// </summary>
    private bool CanOperate()
    {
        return _gameManager.CurrentState == PhoneState.Running;
    }
}
