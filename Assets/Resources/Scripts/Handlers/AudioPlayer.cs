using UnityEngine;
using UnityEngine.Audio;

using System;
using System.Collections.Generic;


[Serializable]
public class AudioDict
{
    public List<string> names = new List<string>();
    public List<AudioClip> clips = new List<AudioClip>();
    public Dictionary<string, AudioClip> pairs = new Dictionary<string, AudioClip>();

    public AudioDict(List<string> names, List<AudioClip> clips)
    {
        this.names = names;
        this.clips = clips;
    }

    public void InitalizeDict()
    {
        Dictionary<string, AudioClip> temp = new Dictionary<string, AudioClip>();

        for (int i = 0; i < names.Count; i++)
        {
            temp.Add(names[i], clips[i]);
        }

        this.pairs = temp;
    }
}
public class AudioPlayer : MonoBehaviour
{
    [SerializeField] private AudioMixer audio_mixer;
    [SerializeField] private AudioDict audio_dict;

    void Awake()
    {
        audio_dict.InitalizeDict();
    }

    public void PlaySFX(Vector3 pos, string audio_name)
    {
        try
        {
            audio_mixer.GetFloat("SFXVolume", out float volume);
            AudioSource.PlayClipAtPoint(audio_dict.pairs[audio_name], pos, volume + 15f);
        }
        catch (Exception)
        {
            Debug.Log("Error playing sfx!");
        }
    }
}
