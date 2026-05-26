using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace general.view
{
    public interface IViewer
    {
        void ViewInit(ViewId _viewId, ViewLevel viewLevel, ViewEngine _viewEngine);

        void ViewRelease();
    }
}