using System;

namespace general.view
{
    public class ViewInstanceInfo
    {
        public ViewId ViewId { get; private set; }

        public string UniCode { get; private set; }

        public bool DisplayView { get; private set; }

        public int SortLayer { get; private set; }

        public UnityEngine.GameObject obj { get; private set; }

        public void SetBase(ViewId _viewId, UnityEngine.GameObject _obj, bool _display)
        {
            ViewId = _viewId;
            obj = _obj;
            Display(_display);
            UniCode = Guid.NewGuid().ToString();
        }

        public void Display(bool _display)
        {
            DisplayView = _display;
        }
    }
}
