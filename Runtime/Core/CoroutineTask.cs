using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace general.view
{
    public class CoroutineTask
    {
        public bool IsOpen;

        public ViewBase viewBase;

        public Coroutine ViewEngineCoroutine;

        public Coroutine WorkingCoroutine;

        public float CoroutineTime;

        public bool Finished;
    }
}
