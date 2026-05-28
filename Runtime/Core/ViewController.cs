using System;
using System.Collections.Generic;
using UnityEngine;

namespace general.view
{
    public class ViewController : MonoBehaviour
    {
        private string LogTag = "[View System]:";

        public int ViewCount => viewBases == null ? 0 : viewBases.Count;

        public ViewEngine viewEngine { get; private set; }

        public Camera Camera;

        public IViewAssets Assets { get; private set; }

        public IViewSound Sound { get; private set; }

        public IViewLanguage Language { get; private set; }

        public ViewAssets assets { get; private set; }

        [SerializeField]
        private List<ViewBase> viewBases;

        [SerializeField, Min(0f)]
        private float viewCoroutineTimeLimit = ViewEngine.DefaultViewIEnumeratorTimeLimit;

        public float ViewCoroutineTimeLimit
        {
            get => viewCoroutineTimeLimit;
            set
            {
                viewCoroutineTimeLimit = Mathf.Max(0f, value);
                if (viewEngine != null)
                    viewEngine.ViewIEnumeratorTimeLimit = viewCoroutineTimeLimit;
            }
        }

        public void SetAsset(ViewAssets _assets)
        {
            if (_assets == null)
            {
                Debug.LogError(LogTag + "ViewAssets is null.");
                return;
            }

            if (assets != null)
            {
                assets.DestroyViewEventHandle.RemoveListener(DestroyView);
            }

            assets = _assets;
            InitAssetsPool(ViewLevel.Static);
            InitAssetsPool(ViewLevel.Dynamic);
            InitAssetsPool(ViewLevel.WorldSpace);
            assets.DestroyViewEventHandle.AddListener(DestroyView);
        }

        public void Setup(IViewAssets asset, IViewSound sound = null, IViewLanguage language = null)
        {
            Assets = asset;
            Language = language;
            Sound = sound;
        }

        private void InitAssetsPool(ViewLevel _viewLevel)
        {
            if (assets == null)
                return;

            GameObject poolObj = new GameObject();
            poolObj.transform.SetParent(this.transform);
            poolObj.transform.localPosition = Vector3.zero;
            poolObj.name = _viewLevel.ToString() + "CanvasPool";
            switch(_viewLevel)
            {
                case ViewLevel.Static:
                    assets.SystemCanvasPool = poolObj;
                    break;
                case ViewLevel.Dynamic:
                    assets.DynamicCanvasPool = poolObj;
                    break;
                case ViewLevel.WorldSpace:
                    assets.WorldCanvasPool = poolObj;
                    break;
            }
        }

        public ViewBase CreateStaticView(ViewId _viewId , IViewData _viewData = null)
        {
            return CreateViewIEnumerator(ViewLevel.Static, _viewId, _viewData);
        }

        ViewBase CreateViewIEnumerator(ViewLevel _viewLevel, ViewId _viewId, IViewData _viewData)
        {
            ViewBase view;
            view = FindSameViewBase(_viewId);
            //yield return new WaitForEndOfFrame();
            if (view == null)
            {
                //Debug.Log("[thisBase == null]");
                view = CreateView(_viewLevel, _viewId , _viewData);
                if (view == null)
                    return null;
            }
            else
            {
                view.ViewRelease();
            }
            viewEngine.OpenView(view, _viewData);
            PutAssetInPool(_viewLevel, view.gameObject);
            return view;
        }

        public ViewBase CreateDynamicView(ViewId _viewId  , IViewData _viewData = null)
        {
            return CreateViewIEnumerator(ViewLevel.Dynamic, _viewId, _viewData);
        }

        public ViewBase CreateWorldSpaceView(ViewId _viewId , IViewData _viewData = null)
        {
            return CreateViewIEnumerator(ViewLevel.WorldSpace, _viewId, _viewData);
        }

        public void ClearAllViews()
        {
            ClearViews(ViewLevel.Static);
            ClearViews(ViewLevel.Dynamic);
            ClearViews(ViewLevel.WorldSpace);
        }

        private void ClearViews(ViewLevel _viewLevel)
        {
            if (assets == null)
            {
                Debug.LogWarning(LogTag + "Cannot clear views because ViewAssets is null.");
                return;
            }

            assets.Clear(_viewLevel);
        }

        /// <summary>
        /// Creates a view instance and registers it with the view engine.
        /// </summary>
        /// <param name="_viewLevel"></param>
        /// <param name="_viewId"></param>
        /// <param name="_viewData"></param>
        /// <returns></returns>
        ViewBase CreateView(ViewLevel _viewLevel, ViewId _viewId , IViewData _viewData)
        {
            Debug.Log("CreateView " + _viewId);
            ViewBase viewBase;
            if (Assets == null)
            {
                Debug.LogError(LogTag + "Assets is null. Call Setup before creating views.");
                return null;
            }
            if (Assets.TryGetAsset<GameObject>(_viewId.ToString(),out var _viewObj))
            {
                _viewObj = Instantiate(_viewObj);
                _viewObj.name = _viewId.ToString();
                viewBase = InitViewBase(_viewId, _viewObj, _viewLevel , _viewData);
                if (viewBase == null)
                {
                    Destroy(_viewObj);
                    return null;
                }
                if(_viewObj.TryGetComponent<Canvas>(out var canvas))
                {
                    SetCamera(canvas);
                }
            }
            else
            {
                Debug.LogError("Not found ref data from Asset. - " + _viewId.ToString());
                return null;
            }
            viewBases.Add(viewBase);
            return viewBase;
        }

        private ViewBase InitViewBase(ViewId _viewId, GameObject _viewObj, ViewLevel _viewLevel, IViewData _viewData)
        {
            if (_viewObj.TryGetComponent<ViewBase>(out ViewBase _view))
            {
                _view.ViewInit(_viewId, _viewLevel, viewEngine);
                viewEngine.AddView(_view, _viewData);
                return _view;
            }
            else
            {
                Debug.LogError(LogTag + _viewObj.name + " is not ViewBase.");
                return null;
            }
        }

        public ViewBase[] GetViews(ViewLevel level , bool includeinactive = false)
        {
            if (assets == null)
                return null;

            switch(level)
            {
                case ViewLevel.Dynamic:
                    if (assets.DynamicCanvasPool == null)
                        return null;
                    return assets.DynamicCanvasPool.GetComponentsInChildren<ViewBase>(includeinactive);
                case ViewLevel.Static:
                    if (assets.SystemCanvasPool == null)
                        return null;
                    return assets.SystemCanvasPool.GetComponentsInChildren<ViewBase>(includeinactive);
                case ViewLevel.WorldSpace:
                    if (assets.WorldCanvasPool == null)
                        return null;
                    return assets.WorldCanvasPool.GetComponentsInChildren<ViewBase>(includeinactive);
                default:
                    break;
            }
            return null;
        }


        private void SetCamera(Canvas _viewCanvas)
        {
            switch (_viewCanvas.renderMode)
            {
                case RenderMode.WorldSpace:
                case RenderMode.ScreenSpaceCamera:
                    _viewCanvas.worldCamera = Camera;
                    break;
                default:
                    break;
            }
        }

        private void PutAssetInPool(ViewLevel _viewLevel, GameObject _viewObj)
        {
            if (assets == null || _viewObj == null)
                return;

            switch (_viewLevel)
            {
                case ViewLevel.Static:
                    if (assets.SystemCanvasPool == null)
                        return;
                    _viewObj.transform.SetParent(assets.SystemCanvasPool.transform);
                    break;
                case ViewLevel.Dynamic:
                    if (assets.DynamicCanvasPool == null)
                        return;
                    _viewObj.transform.SetParent(assets.DynamicCanvasPool.transform);
                    break;
                case ViewLevel.WorldSpace:
                    if (assets.WorldCanvasPool == null)
                        return;
                    _viewObj.transform.SetParent(assets.WorldCanvasPool.transform);
                    break;
            }
        }

        private ViewBase FindSameViewBase(ViewId _newViewId)
        {
            if (viewBases == null)
                return null;
            for(int cspl = 0; cspl < viewBases.Count; cspl++)
            {
                if (viewBases[cspl] != null && viewBases[cspl].viewInstance != null && viewBases[cspl].viewInstance.ViewId.Equals(_newViewId))
                    return viewBases[cspl];
            }
            return null;
        }

        public void DestroyView(ViewBase view)
        {
            if (view == null)
                return;
            if (viewBases != null && viewBases.Contains(view))
            {
                //Debug.LogError($"Destroy View failed ,{view.ViewId}");
                viewBases.Remove(view);
                //return;
            }
            if (viewEngine != null && viewEngine.viewList != null && viewEngine.viewList.Contains(view))
            {
                viewEngine.viewList.Remove(view);
            }
            if (view.gameObject != null)
                Destroy(view.gameObject);
        }

        private void Awake()
        {
            viewEngine = new ViewEngine();
            viewEngine.SystemBegin(this);
            viewEngine.ViewIEnumeratorTimeLimit = viewCoroutineTimeLimit;
            viewBases = new List<ViewBase>();
            DontDestroyOnLoad(gameObject);
        }

        // Start is called before the first frame update
        void Start()
        {
        }

        // Update is called once per frame
        void Update()
        {
            viewEngine.SystemUpdate();
        }

        private void OnEnable()
        {
            viewEngine.SystemContinue();
        }

        private void OnDisable()
        {
            viewEngine.SystemPause();
        }

        private void OnDestroy()
        {
            viewEngine.SystemRelease();
        }
    }
}
