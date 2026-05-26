using System.Collections;
using UnityEngine;

namespace general.view
{
    public class ViewTestRunner : MonoBehaviour
    {
        [SerializeField]
        private ViewController controller;

        [SerializeField]
        private TestViewAssets testAssets;

        [SerializeField]
        private bool runOnStart = true;

        public ViewController Controller => controller;

        private IEnumerator Start()
        {
            EnsureController();

            if (runOnStart)
            {
                yield return RunOpenCloseTest();
            }
        }

        [ContextMenu("Run Open Close Test")]
        public void RunFromContextMenu()
        {
            EnsureController();
            StartCoroutine(RunOpenCloseTest());
        }

        public IEnumerator RunOpenCloseTest()
        {
            var aView = controller.CreateStaticView(TestViewIds.A, new TestViewData("open A")) as AView;
            yield return null;

            var bView = controller.CreateDynamicView(TestViewIds.B, new TestViewData("open B")) as BView;
            yield return null;

            if (aView != null)
                aView.OpenBView(new TestViewData("A switches to B"));

            yield return null;

            if (bView != null)
                bView.OpenAView(new TestViewData("B switches to A"));

            yield return null;

            controller.viewEngine.CloseView(TestViewIds.A);
            controller.viewEngine.CloseView(TestViewIds.B);
        }

        private void EnsureController()
        {
            if (controller == null)
                controller = GeneralViewManager.CreateGeneralView();

            if (testAssets == null)
                testAssets = controller.GetComponent<TestViewAssets>();

            if (testAssets == null)
                testAssets = controller.gameObject.AddComponent<TestViewAssets>();

            testAssets.Rebuild();
            controller.Setup(testAssets);
        }
    }
}
