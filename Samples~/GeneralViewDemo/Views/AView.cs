using System.Collections;
using UnityEngine;

namespace general.view
{
    public class AView : ViewBase
    {
        public IViewData LastViewData { get; private set; }
        public int OpenCount { get; private set; }
        public int CloseCount { get; private set; }

        protected override void OnOpenView(IViewData viewData)
        {
            LastViewData = viewData;
            OpenCount++;
            Debug.Log($"[AView] Open {ViewId}");
        }

        protected override IEnumerator OnViewOpening(IViewData viewData)
        {
            yield return null;
        }

        protected override void OnOpenViewEnd(ViewResult viewResult)
        {
            Debug.Log($"[AView] OpenEnd success={viewResult.Success}");
        }

        protected override IEnumerator OnViewClosing()
        {
            yield return null;
        }

        protected override void OnCloseView()
        {
            CloseCount++;
            Debug.Log($"[AView] Close {ViewId}");
        }

        protected override void OnCloseViewEnd(ViewResult viewResult)
        {
            Debug.Log($"[AView] CloseEnd success={viewResult.Success}");
        }

        public void OpenBView(IViewData viewData = null)
        {
            var bView = mViewEngine.GetViewById(TestViewIds.B);
            if (bView == null)
            {
                Debug.LogWarning("[AView] BView has not been created yet.");
                return;
            }

            ChangeViewTo(bView, viewData);
        }
    }
}
