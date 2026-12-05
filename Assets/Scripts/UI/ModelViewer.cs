using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 3D モデルを見る画面（RawImage に付ける）。専用カメラの映像を映す。
/// 左ドラッグで回す・右ドラッグで動かす・ホイールで寄る・ダブルクリックで戻る。
/// 操作は「目標」を変えるだけで、毎フレーム目標に近づけてなめらかに動かす。
/// カメラと回す軸はシーンの物なので、BirdModelApp が起動時に Bind で渡す（つながる前は何もしない）
/// </summary>
[RequireComponent(typeof(RawImage))]
public class ModelViewer : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler, IPointerClickHandler
{
    private const int MinTextureSize = 256;

    [Header("参照（ふだんは BirdModelApp が Bind で入れる）")]
    [SerializeField] private Camera _viewCamera;
    [SerializeField] private Transform _pivot;

    [Header("なめらかさ（大きいほどきびきび）")]
    [SerializeField] private float _smoothing = 12f;

    [Header("回り方")]
    [SerializeField] private float _rotateSpeed = 0.3f;
    [SerializeField] private float _inertiaDamping = 0.9f;

    [Header("右ドラッグで動かせる範囲")]
    [SerializeField] private float _maxPanDistance = 1.5f;

    [Header("ズーム（画角。小さいほど寄る）")]
    [SerializeField] private float _zoomSpeed = 4f;
    [SerializeField] private float _minFieldOfView = 15f;
    [SerializeField] private float _maxFieldOfView = 60f;

    private RawImage _rawImage;
    private RenderTexture _renderTexture;

    private Quaternion _baseRotation;
    private Vector3 _basePosition;
    private float _baseFieldOfView;

    private Quaternion _targetRotation;
    private Vector3 _targetPosition;
    private float _targetFieldOfView;

    private Vector2 _velocity;
    private bool _isDragging;
    private bool _isPanning;

    /// <summary>
    /// モデルを撮るカメラ
    /// </summary>
    public Camera ViewCamera => _viewCamera;

    /// <summary>
    /// 回す軸（中にモデル）
    /// </summary>
    public Transform Pivot => _pivot;

    /// <summary>
    /// カメラと回す軸がつながっているか
    /// </summary>
    private bool HasStage => _viewCamera != null && _pivot != null;

    /// <summary>
    /// 自分の RawImage を覚える。カメラと軸がもうつながっていれば、最初の向きも覚える
    /// </summary>
    private void Awake()
    {
        _rawImage = GetComponent<RawImage>();

        if (HasStage)
        {
            CaptureBase();
        }
    }

    /// <summary>
    /// カメラと回す軸をつなぐ（BirdModelApp が起動時に呼ぶ）。つないだ時点の向き・位置・近さを「最初の状態」として覚える
    /// </summary>
    public void Bind(Camera viewCamera, Transform pivot)
    {
        if (viewCamera == null || pivot == null)
        {
            Debug.LogWarning("[ModelViewer] カメラか回す軸が空なので、つなげません", this);
            return;
        }

        _viewCamera = viewCamera;
        _pivot = pivot;
        CaptureBase();
    }

    /// <summary>
    /// 今の向き・位置・近さを「最初の状態」として覚えて、そこに合わせる
    /// </summary>
    private void CaptureBase()
    {
        _baseRotation = _pivot.rotation;
        _basePosition = _pivot.position;
        _baseFieldOfView = _viewCamera.fieldOfView;
        SnapToBase();
    }

    /// <summary>
    /// 表示サイズの映像を作ってカメラを動かす
    /// </summary>
    private void OnEnable()
    {
        if (!HasStage)
        {
            return;
        }

        Canvas.ForceUpdateCanvases();
        Rect rect = ((RectTransform)transform).rect;
        float scale = _rawImage.canvas != null ? _rawImage.canvas.scaleFactor : 1f;
        int width = Mathf.Max(MinTextureSize, Mathf.RoundToInt(rect.width * scale));
        int height = Mathf.Max(MinTextureSize, Mathf.RoundToInt(rect.height * scale));

        _renderTexture = new RenderTexture(width, height, 24);
        _viewCamera.targetTexture = _renderTexture;
        _viewCamera.aspect = (float)width / height;
        _rawImage.texture = _renderTexture;
        _viewCamera.enabled = true;
    }

    /// <summary>
    /// カメラを止めて映像を捨てる
    /// </summary>
    private void OnDisable()
    {
        if (!HasStage)
        {
            return;
        }

        _viewCamera.enabled = false;
        _viewCamera.targetTexture = null;
        _rawImage.texture = null;

        if (_renderTexture != null)
        {
            _renderTexture.Release();
            Destroy(_renderTexture);
            _renderTexture = null;
        }
    }

    /// <summary>
    /// 慣性で回し、目標に少しずつ近づける
    /// </summary>
    private void Update()
    {
        if (!HasStage)
        {
            return;
        }

        if (!_isDragging && _velocity.sqrMagnitude > 0.0001f)
        {
            Rotate(_velocity);
            _velocity *= Mathf.Pow(_inertiaDamping, Time.deltaTime * 60f);
        }

        // フレームの速さが変わっても同じなめらかさになる近づけ方
        float t = 1f - Mathf.Exp(-_smoothing * Time.deltaTime);
        _pivot.rotation = Quaternion.Slerp(_pivot.rotation, _targetRotation, t);
        _pivot.position = Vector3.Lerp(_pivot.position, _targetPosition, t);
        _viewCamera.fieldOfView = Mathf.Lerp(_viewCamera.fieldOfView, _targetFieldOfView, t);
    }

    /// <summary>
    /// ドラッグ開始（右クリックなら動かす、それ以外は回す）
    /// </summary>
    public void OnBeginDrag(PointerEventData eventData)
    {
        _isDragging = true;
        _isPanning = eventData.button == PointerEventData.InputButton.Right;
        _velocity = Vector2.zero;
    }

    /// <summary>
    /// ドラッグ中
    /// </summary>
    public void OnDrag(PointerEventData eventData)
    {
        if (!HasStage)
        {
            return;
        }

        if (_isPanning)
        {
            Pan(eventData.delta);
            return;
        }

        Rotate(eventData.delta);
        _velocity = eventData.delta;
    }

    /// <summary>
    /// ドラッグ終了（止まって離したときと、動かしたときは慣性なし）
    /// </summary>
    public void OnEndDrag(PointerEventData eventData)
    {
        _isDragging = false;

        if (_isPanning || eventData.delta.sqrMagnitude < 1f)
        {
            _velocity = Vector2.zero;
        }

        _isPanning = false;
    }

    /// <summary>
    /// ホイールで寄る・引く
    /// </summary>
    public void OnScroll(PointerEventData eventData)
    {
        float fieldOfView = _targetFieldOfView - eventData.scrollDelta.y * _zoomSpeed;
        _targetFieldOfView = Mathf.Clamp(fieldOfView, _minFieldOfView, _maxFieldOfView);
    }

    /// <summary>
    /// ダブルクリックで元に戻す
    /// </summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.clickCount >= 2)
        {
            ResetView();
        }
    }

    /// <summary>
    /// なめらかに元の向き・位置・近さへ戻す
    /// </summary>
    public void ResetView()
    {
        _velocity = Vector2.zero;
        _targetRotation = _baseRotation;
        _targetPosition = _basePosition;
        _targetFieldOfView = _baseFieldOfView;
    }

    /// <summary>
    /// すぐに元に戻す（アプリを開いたとき）
    /// </summary>
    public void SnapToBase()
    {
        if (!HasStage)
        {
            return;
        }

        ResetView();
        _pivot.rotation = _baseRotation;
        _pivot.position = _basePosition;
        _viewCamera.fieldOfView = _baseFieldOfView;
    }

    /// <summary>
    /// 目標の向きを回す（横は左右、縦は上下）
    /// </summary>
    private void Rotate(Vector2 delta)
    {
        Transform cameraTransform = _viewCamera.transform;
        Quaternion yaw = Quaternion.AngleAxis(-delta.x * _rotateSpeed, cameraTransform.up);
        Quaternion pitch = Quaternion.AngleAxis(delta.y * _rotateSpeed, cameraTransform.right);
        _targetRotation = yaw * pitch * _targetRotation;
    }

    /// <summary>
    /// 目標の位置を動かす（マウスと同じ量。_maxPanDistance まで）
    /// </summary>
    private void Pan(Vector2 delta)
    {
        Transform cameraTransform = _viewCamera.transform;
        float distance = Vector3.Dot(_targetPosition - cameraTransform.position, cameraTransform.forward);
        float screenHeight = _renderTexture != null ? _renderTexture.height : Screen.height;
        float worldPerPixel = _viewCamera.orthographic
            ? _viewCamera.orthographicSize * 2f / screenHeight
            : 2f * distance * Mathf.Tan(_viewCamera.fieldOfView * 0.5f * Mathf.Deg2Rad) / screenHeight;

        Vector3 move = (cameraTransform.right * delta.x + cameraTransform.up * delta.y) * worldPerPixel;
        Vector3 offset = Vector3.ClampMagnitude(_targetPosition + move - _basePosition, _maxPanDistance);
        _targetPosition = _basePosition + offset;
    }
}
