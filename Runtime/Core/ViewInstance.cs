using UnityEngine;

namespace general.view
{
    public class ViewInstance : ViewInstanceInfo 
    {
        public ViewDisplay viewState { get; private set; }

        public void SetDisplay(bool _enable)
        {
            if (obj == null)
                return;
            if(_enable)
            {
                viewState = ViewDisplay.SHOW;
            }
            else
            {
                viewState = ViewDisplay.HIDE;
            }
            Display(_enable);
            obj.SetActive(_enable);
        }

        public void OnViewInit(ViewId _viewId , GameObject _obj)
        {
            SetBase(_viewId, _obj, false);
        }
    }
}
