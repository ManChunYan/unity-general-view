using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace general.view
{
    public interface IViewSound
    {
        AudioSource TriggerAudioEffect(string audioName , bool loop);

        AudioSource GetTriggerAudio(string name);

        AudioMixerGroup GetAudioMixerGroup(string name);

        AudioClip GetAudioClip(string name);

        AudioSource PlayVoice(string name);

        AudioSource PlayBGM(string audioName, bool loop = true, bool overlay = false);

        bool StopBGM(string audioName, bool recycle = false);

        bool StopVoice(string name, bool recycle = false);

    }

}

