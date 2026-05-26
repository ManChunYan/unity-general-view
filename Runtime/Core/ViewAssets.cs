using UnityEngine;
using UnityEngine.Events;

namespace general.view
{

    public class ViewAssets : MonoBehaviour
    {
        public GameObject SystemCanvasPool;
        public GameObject DynamicCanvasPool;
        public GameObject WorldCanvasPool;

        public class DestroyViewEvent : UnityEvent<ViewBase>
        {

        }

        public DestroyViewEvent DestroyViewEventHandle = new DestroyViewEvent();

        public void Clear(ViewLevel level)
        {
            switch(level)
            {
                case ViewLevel.Static:
                    DestroyChild(SystemCanvasPool);
                    break;
                case ViewLevel.Dynamic:
                    DestroyChild(DynamicCanvasPool);
                    break;
                case ViewLevel.WorldSpace:
                    DestroyChild(WorldCanvasPool);
                    break;
            }
        }

        public void Clear()
        {
            DestroyChild(SystemCanvasPool);
            DestroyChild(DynamicCanvasPool);
            DestroyChild(WorldCanvasPool);
        }

        private void DestroyChild(GameObject parentObj)
        {
            if (parentObj == null)
                return;
            Transform parent = parentObj.transform;
            var childCount = parent.childCount;

            for(int i = 0 ; i < childCount; i++)
            {
                GameObject obj = parent.GetChild(i).gameObject;
                if(obj.TryGetComponent<ViewBase>(out var view))
                {
                    if (view.DoNotDestroy == false)
                    {
                        if (view.viewInstance != null && view.viewInstance.DisplayView)
                            view.ViewRelease();
                        DestroyViewEventHandle.Invoke(view);
                    }
                }
            }
        }
    }
}
