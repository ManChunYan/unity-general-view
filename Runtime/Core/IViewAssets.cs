using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace general.view
{
    public interface IViewAssets
    {
        T GetAsset<T>(string name) where T : Object;

        bool TryGetAsset<T>(string name, out T t) where T : Object;

    }

}
