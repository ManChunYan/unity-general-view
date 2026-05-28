using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace general.view
{
    public class ViewEngine : ISystemBase
    {
        private string LogTag = "[ViewEngine]:";

        public EngineState engineState { get; private set; }

        public ViewController mController { get; private set; }

        public List<ViewBase> viewList { get; private set; }

        private List<CoroutineTask> ViewEngineCoroutines;

        public const float DefaultViewIEnumeratorTimeLimit = 10f;

        public float ViewIEnumeratorTimeLimit { get; set; } = DefaultViewIEnumeratorTimeLimit;

        public void AddView(ViewBase _viewbase, IViewData _viewData)
        {
            if (engineState == EngineState.Stop)
                return;
            if (_viewbase == null)
                return;
            if (viewList.Contains(_viewbase))
                return;
            viewList.Add(_viewbase);
        }

        public void OpenView(ViewBase _viewbase, IViewData _viewData)
        {
            if (_viewbase == null || _viewbase.viewInstance == null)
                return;
            _viewbase.viewInstance.SetDisplay(true);
            removeCoroutineTask(_viewbase);
            ViewEngineCoroutines.Add(
                CreateCoroutineTask(true, _viewbase, _viewData
                ));
        }

        CoroutineTask CreateCoroutineTask(bool _isOpen, ViewBase _viewbase , IViewData _viewData)
        {
            CoroutineTask coroutineTask = new CoroutineTask();
            coroutineTask.IsOpen = _isOpen;
            coroutineTask.viewBase = _viewbase;
            coroutineTask.Finished = false;
            coroutineTask.CoroutineTime = 0f;
            coroutineTask.ViewEngineCoroutine = mController.StartCoroutine(ViewIEnumerator(coroutineTask, _viewData));
            return coroutineTask;
        }

        void removeCoroutineTask(ViewBase _viewBase)
        {
            if (_viewBase == null || _viewBase.viewInstance == null)
                return;
            for(int vcl = ViewEngineCoroutines.Count - 1; vcl >= 0; vcl--)
            {
                CoroutineTask task = ViewEngineCoroutines[vcl];
                if(task.viewBase != null && task.viewBase.viewInstance != null && task.viewBase.viewInstance.ViewId.Equals(_viewBase.viewInstance.ViewId))
                {
                    if(task.Finished == false)
                    {
                        if (task.ViewEngineCoroutine != null)
                            mController.StopCoroutine(task.ViewEngineCoroutine);
                        if (task.WorkingCoroutine != null)
                            mController.StopCoroutine(task.WorkingCoroutine);
                        task.viewBase.ViewRelease();
                    }
                    ViewEngineCoroutines.RemoveAt(vcl);
                    break;
                }
            }
        }

        public void CloseView(ViewBase _viewbase)
        {
            //if (_viewbase.name == "View_PC_FrontSight")Debug.Log("whos call");
            if (_viewbase == null || _viewbase.viewInstance == null)
                return;
            if (_viewbase.viewInstance.DisplayView == false)
                return;
            removeCoroutineTask(_viewbase);
            ViewEngineCoroutines.Add(
              CreateCoroutineTask(false, _viewbase, null
              ));
        }

        public void CloseView(ViewId _viewId)
        {
            var view = GetView(_viewId);
            view?.CloseView();
        }

        /// <summary>
        /// ViewInstance open & close works flow enumerator
        /// </summary>
        /// <param name="_isOpen"></param>
        /// <param name="_viewbase"></param>
        /// <param name="viewData"></param>
        /// <returns></returns>
        IEnumerator ViewIEnumerator(CoroutineTask task, IViewData viewData = null)
        {
            if (task.IsOpen)
                task.WorkingCoroutine = mController.StartCoroutine(task.viewBase.ViewOpening(viewData));
            else
                task.WorkingCoroutine = mController.StartCoroutine(task.viewBase.ViewClosing());
            yield return task.WorkingCoroutine;
            ViewResult viewResult = new ViewResult();
            viewResult.Success = true;
            if (task.IsOpen)
            {
                task.viewBase.OpenViewEnd(viewResult);
            }
            else
            {
                task.viewBase.CloseViewEnd(viewResult);
                task.viewBase.viewInstance.SetDisplay(false);
            }
            task.Finished = true;
            removeCoroutineTask(task.viewBase);
        }

        bool WaitingCoroutune(int _tl)
        {
            if (ViewEngineCoroutines[_tl].CoroutineTime >= ViewIEnumeratorTimeLimit)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        void EngineUpdateEvent()
        {
            for (int vetl = ViewEngineCoroutines.Count - 1; vetl >= 0; vetl--)
            {
                ViewEngineCoroutines[vetl].CoroutineTime += Time.deltaTime;
                if (WaitingCoroutune(vetl))
                {
                    CoroutineOutTime(vetl);
                }
            }
        }

        /// <summary>
        /// CorortineOutTime Event
        /// </summary>
        void CoroutineOutTime(int _vetl)
        {
            CoroutineTask task = ViewEngineCoroutines[_vetl];
            if (task.ViewEngineCoroutine != null)
                mController.StopCoroutine(task.ViewEngineCoroutine);
            if(task.WorkingCoroutine != null)
                mController.StopCoroutine(task.WorkingCoroutine);
            ViewResult viewResult = new ViewResult();
            viewResult.Success = false;
            viewResult.ErrorMessage = "TimeOut";
            if(task.IsOpen)
            {
                task.viewBase?.OpenViewEnd(viewResult);
            }
            else
            {
                task.viewBase?.CloseViewEnd(viewResult);
            }
            task.Finished = true;
            ViewEngineCoroutines.RemoveAt(_vetl);
        }

        public ViewBase GetViewById(ViewId _viewId)
        {
            if (viewList == null)
                return null;
            if (viewList.Count == 0)
                return null;
            for (int vl = 0; vl < viewList.Count; vl++)
            {
                if(viewList[vl] != null && viewList[vl].viewInstance != null && viewList[vl].viewInstance.ViewId.Equals(_viewId))
                    return viewList[vl];
            }
            return null;
        }

        public void SystemContinue()
        {
            ChangeState(EngineState.Run);
        }

        public void SystemPause()
        {
            ChangeState(EngineState.Stop);
        }

        public void SystemRelease()
        {
            ChangeState(EngineState.Stop);
        }

        public void SystemUpdate()
        {
            if(engineState == EngineState.Stop || engineState == EngineState.Init)
                return;
            EngineUpdateEvent();
        }

        private void ChangeState(EngineState _engineState)
        {
            if (engineState.Equals(_engineState))
                return;
            switch(_engineState)
            {
                case EngineState.Init:
                    break;
                case EngineState.Run:
                    break;
                case EngineState.Stop:
                    break;
            }
            engineState = _engineState;
        }

        public void ChangeViewTo(ViewBase _orginView, ViewBase _nextView , IViewData _data)
        {
            if (_orginView == null)
            {
                Debug.LogWarning(LogTag + "Cannot change view because origin view is null.");
                return;
            }

            if (_nextView == null || _nextView.viewInstance == null)
            {
                Debug.LogWarning(LogTag + "Cannot change view because next view is null or has not been initialized.");
                return;
            }

            Debug.Log("ChangeViewTo " + _nextView.viewInstance.ViewId);
            _orginView.CloseView();
            ViewBase nextView = GetView(_nextView.viewInstance.ViewId);
            if(nextView == null)
            {
                Debug.LogWarning(LogTag + "Cannot change view. View is not registered: " + _nextView.viewInstance.ViewId);
                return;
            }
            nextView.OpenView(_data);
        }

        public ViewBase GetView(ViewId _viewId)
        {
            if (viewList == null)
                return null;
            for (int vl = 0; vl < viewList.Count; vl++)
            {
                if (viewList[vl] != null && viewList[vl].viewInstance != null && viewList[vl].viewInstance.ViewId.Equals(_viewId))
                {
                    return viewList[vl];
                }
            }
            return null;
        }

        private void SetViewsDisplay(ViewLevel _viewlevel ,bool _enable)
        {
            if (viewList == null)
                return;

            for (int vl = 0; vl < viewList.Count; vl++)
            {
                if (viewList[vl] != null && viewList[vl].viewInstance != null && viewList[vl].viewLevel.Equals(_viewlevel))
                    viewList[vl].viewInstance.SetDisplay(_enable);
            } 
        }

        private void DestroyViews(ViewLevel _viewlevel)
        {
            if (viewList == null)
                return;

            for (int vl = viewList.Count - 1; vl >= 0; vl--)
            {
                if (viewList[vl] != null && viewList[vl].viewInstance != null && viewList[vl].viewLevel.Equals(_viewlevel))
                {
                    viewList[vl].viewInstance.Display(false);
                    viewList.RemoveAt(vl);
                }
            }
        }

        void ISystemBase.ChangeState(EngineState _engineState) => ChangeState(_engineState);

        public void SystemBegin(ViewController _mController)
        {
            ChangeState(EngineState.Init);
            viewList = new List<ViewBase>();
            ViewEngineCoroutines = new List<CoroutineTask>();
            mController = _mController;
            ChangeState(EngineState.Run);
        }
    }
}
