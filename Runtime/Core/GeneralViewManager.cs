using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace general.view
{
    public class GeneralViewManager
    {
        public static ViewController CreateGeneralView()
        {
            GameObject viewMgrObj = new GameObject();
            viewMgrObj.name = "GeneralViewManager";
            ViewController viewController = viewMgrObj.AddComponent<ViewController>();
            viewController.SetAsset(viewMgrObj.AddComponent<ViewAssets>());
            return viewController;
        }
    }
}