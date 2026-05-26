using System.Collections;
using UnityEngine;

namespace general.view
{
    public class BView : ViewBase
    {
        public IViewData LastViewData { get; private set; }
        public int OpenCount { get; private set; }
        public int CloseCount { get; private set; }

        protected override void OnOpenView(IViewData viewData)
        {
            LastViewData = viewData;
            OpenCount++;
            Debug.Log($"[BView] Open {ViewId}");
        }

        protected override IEnumerator OnViewOpening(IViewData viewData)
        {
            yield return null;
        }

        protected override void OnOpenViewEnd(ViewResult viewResult)
        {
            Debug.Log($"[BView] OpenEnd success={viewResult.Success}");
        }

        protected override IEnumerator OnViewClosing()
        {
            yield return null;
        }

        protected override void OnCloseView()
        {
            CloseCount++;
            Debug.Log($"[BView] Close {ViewId}");
        }

        protected override void OnCloseViewEnd(ViewResult viewResult)
        {
            Debug.Log($"[BView] CloseEnd success={viewResult.Success}");
        }

        public void OpenAView(IViewData viewData = null)
        {
            var aView = mViewEngine.GetViewById(TestViewIds.A);
            if (aView == null)
            {
                Debug.LogWarning("[BView] AView has not been created yet.");
                return;
            }

            ChangeViewTo(aView, viewData);
        }
    }
}
