using UnityEngine;

namespace general.view
{
    public interface IViewLanguage
    {

        public string GetLanguageText(uint uid);

        public int GetLanguageType();

        public Material GetMaterial(int index = 0);
    }
}


