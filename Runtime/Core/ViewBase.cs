using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

namespace general.view
{
    public class ViewBase : MonoBehaviour , IViewer
    {
        [System.Serializable]
        public class ViewEventHandle
        {
            public ViewEventHandle(ViewState viewState, UnityEvent handle)
            {
                ViewState = viewState;
                EvnetHandle = handle;
            }

            public ViewState ViewState;
            public UnityEvent EvnetHandle;
            public UnityEvent EventHandle
            {
                get => EvnetHandle;
                set => EvnetHandle = value;
            }
        }

        private bool doNotDestroy;

        public bool DoNotDestroy
        {
            get => doNotDestroy;
            protected set => doNotDestroy = value;
        }

        public ViewInstance viewInstance { get; private set; }

        public ViewLevel viewLevel { get; private set; }

        public ViewState viewState { get; private set; }

        public ViewId ViewId => viewInstance == null ? default : viewInstance.ViewId;

        [SerializeField] private List<ViewEventHandle> _viewEvnetListener = new List<ViewEventHandle>();

        public ViewEngine mViewEngine { get; private set; }

        public bool LimitAction { get; private set; }

        private void SetState(ViewState _nextState)
        {
            if (viewState.Equals(_nextState))
                return;
            viewState = _nextState;
            OnTriggerEvent(_nextState);
        }

        public void OpenView(IViewData viewData)
        {
            if (mViewEngine == null)
            {
                Debug.LogError("[ViewBase]: ViewEngine is null. ViewInit must be called before opening views.");
                return;
            }

            SetState(ViewState.Open);
            mViewEngine.OpenView(this, viewData);
        }

        public void CloseView()
        {
            if (mViewEngine == null)
            {
                Debug.LogError("[ViewBase]: ViewEngine is null. ViewInit must be called before closing views.");
                return;
            }

            SetState(ViewState.Close);
            mViewEngine.CloseView(this);
        }

        public void OpenViewEnd(ViewResult viewResult)
        {
            SetState(ViewState.Opened);
            OnOpenViewEnd(viewResult);
        }

        public void CloseViewEnd(ViewResult viewResult)
        {
            SetState(ViewState.Closed);
            OnCloseViewEnd(viewResult);
        }

        protected virtual void OnOpenView(IViewData viewData) { }

        protected virtual void OnCloseView() { }

        protected virtual void OnOpenViewEnd(ViewResult viewResult) { }

        protected virtual void OnCloseViewEnd(ViewResult viewResult) { }

  

        private void OnTriggerEvent(ViewState state)
        {
            foreach (var eventhandle in _viewEvnetListener)
            {
                if (eventhandle.ViewState == state)
                {
                    eventhandle.EvnetHandle.Invoke();
                    break;
                }
            }
        }

        public void AddEventTrigger(ViewState state , UnityAction handle)
        {
            foreach(var eventhandle in _viewEvnetListener)
            {
                if(eventhandle.ViewState == state)
                {
                    eventhandle.EvnetHandle.AddListener(handle);
                    return;
                }
            }
            ViewEventHandle eventHandle = new ViewEventHandle(state, new UnityEvent());
            eventHandle.EvnetHandle.AddListener(handle);
            _viewEvnetListener.Add(eventHandle);
        }

        public IEnumerator ViewOpening(IViewData viewData)
        {
            SetState(ViewState.Opening);
            OnOpenView(viewData);
            yield return StartCoroutine(OnViewOpening(viewData));
        }

        protected virtual IEnumerator OnViewOpening(IViewData viewData)
        {
            yield return new WaitForEndOfFrame();
        }

        public IEnumerator ViewClosing( )
        {
            SetState(ViewState.Closing);
            yield return StartCoroutine(OnViewClosing());
            OnCloseView();
        }

        protected virtual IEnumerator OnViewClosing()
        {
            yield return new WaitForEndOfFrame();
        }

        public ViewEngine GetViewEngine()
        {
            return mViewEngine;
        }

        protected T GetAsset<T>(string name) where T : Object
        {
            var assets = mViewEngine?.mController?.Assets;
            if (assets == null)
            {
                Debug.LogError("[ViewBase]: Assets is null. Call ViewController.Setup before requesting assets.");
                return null;
            }

            return assets.GetAsset<T>(name);
        }

        protected bool TryGetAsset<T>(string name , out T t) where T : Object
        {
            t = null;
            var assets = mViewEngine?.mController?.Assets;
            if (assets == null)
            {
                Debug.LogError("[ViewBase]: Assets is null. Call ViewController.Setup before requesting assets.");
                return false;
            }

            return assets.TryGetAsset<T>(name , out t);
        }

        public string GetLanguageString(uint uid)
        {
            var language = mViewEngine?.mController?.Language;
            if (language == null)
            {
                Debug.LogWarning("[ViewBase]: Language service is null.");
                return string.Empty;
            }

            return language.GetLanguageText(uid);
        }

        public void TriggerAudioEffect(string name)
        {
            var sound = mViewEngine?.mController?.Sound;
            if (sound == null)
            {
                Debug.LogWarning("[ViewBase]: Sound service is null.");
                return;
            }

            sound.TriggerAudioEffect(name ,false);
        }

        public void TriggerAudioEffectLoop(string name)
        {
            var sound = mViewEngine?.mController?.Sound;
            if (sound == null)
            {
                Debug.LogWarning("[ViewBase]: Sound service is null.");
                return;
            }

            sound.TriggerAudioEffect(name, true);
        }

        public void StopAudioEffect(string name)
        {
            var sound = mViewEngine?.mController?.Sound;
            if (sound == null)
            {
                Debug.LogWarning("[ViewBase]: Sound service is null.");
                return;
            }

            var audio = sound.GetTriggerAudio(name);
            if(audio)
            {
                audio.Stop();
            }
        }


        public virtual void ChangeViewTo(ViewBase _nextView, IViewData _viewData = null)
        {
            if (mViewEngine == null)
            {
                Debug.LogError("[ViewBase]: ViewEngine is null. ViewInit must be called before changing views.");
                return;
            }

            if (viewInstance == null)
            {
                Debug.LogError("[ViewBase]: ViewInstance is null. ViewInit must be called before changing views.");
                return;
            }

            if (_nextView == null)
            {
                Debug.LogWarning("[ViewBase]: Cannot change view because next view is null.");
                return;
            }

            mViewEngine.CloseView(viewInstance.ViewId);
            mViewEngine.OpenView(_nextView, _viewData);
        }

        public IViewLanguage GetIViewLanguage()
        {
            return mViewEngine?.mController?.Language;
        }

        public void ViewInit(ViewId _viewId, ViewLevel _level, ViewEngine _viewEngine)
        {
            viewInstance = new ViewInstance();
            viewInstance.OnViewInit(_viewId, gameObject);
            viewLevel = _level;
            mViewEngine = _viewEngine;
            viewState = ViewState.None;
        }

        public void ViewRelease()
        {
            SetState(ViewState.Release);
            OnViewRelease();
        }

        protected virtual void OnViewRelease() { }

    }
}
