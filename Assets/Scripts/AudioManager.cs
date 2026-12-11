using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace useless
{

    public class AudioManager : Singleton<AudioManager>
    {
        float MasterVolume = 0.1f;

        [SerializeField]
        List<Audio> audioClipList = new List<Audio>();
        public List<float> audioTypeVolume = new List<float>();

        public AudioSource audioSource;
        public AudioSource BGM;
        [SerializeField]
        int BGMqueue = 0;
        [SerializeField]
        BGMState state;
        public Coroutine BGMCoroutine;

        public struct Audio
        {
            public AudioName name;
            public AudioType type;
            public float baseVolume;
            public AudioClip audioClip;
        }
        public enum BGMState
        {
            Menu = 0,
            Gameplay,
            Battle,
            Boss,
            Win,
            Lose
        }

        public enum AudioType
        {
            Background_Music,
            Environment,
            SFX,
            UI,
            Num_AudioType
        }
        public enum AudioName
        {
            BGM_Culture = 0,  //Menu Music
            BGM_SoulMirror,
            BGM_StarrySky,
            BGM_Cloudy,
            BGM_Abandoned_Village,  //Gameplay Music
            BGM_An_Adventurous_Tale,
            BGM_Bards_Solo,
            BGM_Battle_Lost,    //Lose Music
            BGM_Final_Glorious_Triumph,   //Win Music
            BGM_Gathering_of_the_Dark_Hordes,   //Boss Music
            BGM_Time_for_Battle,    //Battle Music
            SFX_Attacked,
            SFX_Earth,
            SFX_FireExplosion,
            SFX_IceExplosion,
            SFX_LevelUp,
            SFX_Thunder,
            SFX_Water,
            SFX_Wind,
            SFX_Slash,
            Environment_GateClose,
            Environment_Footsteps,
            UI_ButtonClicked,

            Num_AudioName
        }
        protected override void Awake()
        {
            base.Awake();
            for (int i = 0; i < (int)AudioType.Num_AudioType; i++)
            {
                audioTypeVolume.Add(1f);
            }
            audioTypeVolume[(int)AudioType.Background_Music] = 0.1f;
            audioTypeVolume[(int)AudioType.SFX] = 1f;
            audioSource = gameObject.AddComponent<AudioSource>();
            BGM = gameObject.AddComponent<AudioSource>();

            //Menu Music
            LoadSound(AudioName.BGM_Culture, AudioType.Background_Music, 1f, "Audio/BackgroundMusic/MenuMusic/Culture");
            LoadSound(AudioName.BGM_SoulMirror, AudioType.Background_Music, 1f, "Audio/BackgroundMusic/MenuMusic/SoulMirror");
            LoadSound(AudioName.BGM_StarrySky, AudioType.Background_Music, 1f, "Audio/BackgroundMusic/MenuMusic/StarrySky");
            LoadSound(AudioName.BGM_Cloudy, AudioType.Background_Music, 1f, "Audio/BackgroundMusic/MenuMusic/CloudyBGM");

            //Gameplay Music
            LoadSound(AudioName.BGM_Abandoned_Village, AudioType.Background_Music, 1f, "Audio/BackgroundMusic/GameplayMusic/Abandoned_Village");
            LoadSound(AudioName.BGM_An_Adventurous_Tale, AudioType.Background_Music, 1f, "Audio/BackgroundMusic/GameplayMusic/An_Adventurous_Tale");
            LoadSound(AudioName.BGM_Bards_Solo, AudioType.Background_Music, 1f, "Audio/BackgroundMusic/GameplayMusic/Bards_Solo");
            LoadSound(AudioName.BGM_Battle_Lost, AudioType.Background_Music, 1f, "Audio/BackgroundMusic/GameplayMusic/Battle_Lost");
            LoadSound(AudioName.BGM_Final_Glorious_Triumph, AudioType.Background_Music, 1f, "Audio/BackgroundMusic/GameplayMusic/Final_Glorious_Triumph");
            LoadSound(AudioName.BGM_Gathering_of_the_Dark_Hordes, AudioType.Background_Music, 1f, "Audio/BackgroundMusic/GameplayMusic/Gathering_of_the_Dark_Hordes");
            LoadSound(AudioName.BGM_Time_for_Battle, AudioType.Background_Music, 1f, "Audio/BackgroundMusic/GameplayMusic/Time_for_Battle");

            //SFX 
            LoadSound(AudioName.SFX_Attacked, AudioType.SFX, 0.4f, "Audio/SFX/Attacked");
            LoadSound(AudioName.SFX_Earth, AudioType.SFX, 1f, "Audio/SFX/EarthShortened");
            LoadSound(AudioName.SFX_FireExplosion, AudioType.SFX, 1f, "Audio/SFX/FireExplosion");
            LoadSound(AudioName.SFX_IceExplosion, AudioType.SFX, 1f, "Audio/SFX/IceExplosion");
            LoadSound(AudioName.SFX_LevelUp, AudioType.SFX, 1f, "Audio/SFX/LevelUp");
            LoadSound(AudioName.SFX_Thunder, AudioType.SFX, 1f, "Audio/SFX/Thunder");
            LoadSound(AudioName.SFX_Water, AudioType.SFX, 1f, "Audio/SFX/Water");
            LoadSound(AudioName.SFX_Wind, AudioType.SFX, 1f, "Audio/SFX/Wind");
            LoadSound(AudioName.SFX_Slash, AudioType.SFX, 0.05f, "Audio/SFX/Slash");

            //Environment
            LoadSound(AudioName.Environment_GateClose, AudioType.Environment, 1f, "Audio/Environment/GateClose");
            LoadSound(AudioName.Environment_Footsteps, AudioType.Environment, 0.5f, "Audio/Environment/Footstep2");

            //UI
            LoadSound(AudioName.UI_ButtonClicked, AudioType.SFX, 1f, "Audio/UI/ButtonClicked");

            PlayBGM(BGMState.Menu);
        }
        public float PlaySound(AudioName name)
        {
            audioSource.PlayOneShot(audioClipList[(int)name].audioClip, GetVolume(audioClipList[(int)name]));
            return GetSoundDuration(name);
        }
        public float GetSoundDuration(AudioName name)
        {
            return audioClipList[(int)name].audioClip.length;
        }

        public void PlayBGM(BGMState newState)
        {
            if (BGMCoroutine != null)
                StopCoroutine(BGMCoroutine);
            BGMCoroutine = StartCoroutine(PlayBGMCoroutine(newState));
        }
        IEnumerator PlayBGMCoroutine(BGMState newState)
        {
            if (state != newState)
            {
                BGMqueue = 0;
                state = newState;
            }
            switch (state)
            {
                case BGMState.Menu:
                    switch (BGMqueue)
                    {
                        case 0:
                            BGM.clip = audioClipList[(int)AudioName.BGM_Culture].audioClip;
                            BGM.volume = GetVolume(audioClipList[(int)AudioName.BGM_Culture]);
                            BGM.Play();
                            break;
                        case 1:
                            BGM.clip = audioClipList[(int)AudioName.BGM_SoulMirror].audioClip;
                            BGM.volume = GetVolume(audioClipList[(int)AudioName.BGM_SoulMirror]);
                            BGM.Play();
                            break;
                        case 2:
                            BGM.clip = audioClipList[(int)AudioName.BGM_StarrySky].audioClip;
                            BGM.volume = GetVolume(audioClipList[(int)AudioName.BGM_StarrySky]);
                            BGM.Play();
                            break;
                        case 3:
                            BGM.clip = audioClipList[(int)AudioName.BGM_Cloudy].audioClip;
                            BGM.volume = GetVolume(audioClipList[(int)AudioName.BGM_Cloudy]);
                            BGM.Play();
                            break;
                        default:
                            BGMqueue = 0;
                            PlayBGM(state);
                            break;
                    }
                    break;
                case BGMState.Gameplay:
                    switch (BGMqueue)
                    {
                        case 0:
                            BGM.clip = audioClipList[(int)AudioName.BGM_Abandoned_Village].audioClip;
                            BGM.volume = GetVolume(audioClipList[(int)AudioName.BGM_Abandoned_Village]);
                            BGM.Play();
                            break;
                        case 1:
                            BGM.clip = audioClipList[(int)AudioName.BGM_An_Adventurous_Tale].audioClip;
                            BGM.volume = GetVolume(audioClipList[(int)AudioName.BGM_An_Adventurous_Tale]);
                            BGM.Play();
                            break;
                        case 2:
                            BGM.clip = audioClipList[(int)AudioName.BGM_Bards_Solo].audioClip;
                            BGM.volume = GetVolume(audioClipList[(int)AudioName.BGM_Bards_Solo]);
                            BGM.Play();
                            break;
                        default:
                            BGMqueue = 0;
                            PlayBGM(state);
                            break;
                    }
                    break;
                case BGMState.Battle:
                    switch (BGMqueue)
                    {
                        case 0:
                            BGM.clip = audioClipList[(int)AudioName.BGM_Time_for_Battle].audioClip;
                            BGM.volume = GetVolume(audioClipList[(int)AudioName.BGM_Time_for_Battle]);
                            BGM.Play();
                            break;
                        default:
                            BGMqueue = 0;
                            PlayBGM(state);
                            break;
                    }
                    break;
                case BGMState.Boss:
                    switch (BGMqueue)
                    {
                        case 0:
                            BGM.clip = audioClipList[(int)AudioName.BGM_Gathering_of_the_Dark_Hordes].audioClip;
                            BGM.volume = GetVolume(audioClipList[(int)AudioName.BGM_Gathering_of_the_Dark_Hordes]);
                            BGM.Play();
                            break;
                        default:
                            BGMqueue = 0;
                            PlayBGM(state);
                            break;
                    }
                    break;
                case BGMState.Win:
                    switch (BGMqueue)
                    {
                        case 0:
                            BGM.clip = audioClipList[(int)AudioName.BGM_Final_Glorious_Triumph].audioClip;
                            BGM.volume = GetVolume(audioClipList[(int)AudioName.BGM_Final_Glorious_Triumph]);
                            BGM.Play();
                            break;
                        default:
                            BGMqueue = 0;
                            break;
                    }
                    break;
                case BGMState.Lose:
                    switch (BGMqueue)
                    {
                        case 0:
                            BGM.clip = audioClipList[(int)AudioName.BGM_Battle_Lost].audioClip;
                            BGM.volume = GetVolume(audioClipList[(int)AudioName.BGM_Battle_Lost]);
                            BGM.Play();
                            break;
                        default:
                            BGMqueue = 0;
                            break;
                    }
                    break;
                default:
                    break;
            }
            yield return new WaitForSecondsRealtime(BGM.clip.length + 1f);
            BGMqueue++;
            PlayBGM(state);
        }
        IEnumerator DelayAndRequeueAudioSource(AudioSource audioSource)
        {
            //StartCoroutine(DelayAndRequeueAudioSource(audioSource));
            /*
            BGM.Remove(audioSource);
            BGM.Add(audioSource);*/
            yield return new WaitForSeconds(audioSource.clip.length + 0.1f);
        }
        //Load via clip
        void LoadSound(AudioName name, AudioType type, float baseVolume, AudioClip audioClip)
        {
            Audio audio = new Audio();
            audio.name = name;
            audio.type = type;
            audio.baseVolume = baseVolume;
            audio.audioClip = audioClip;
            if (audio.audioClip != null)
                audioClipList.Add(audio);
        }
        //Load via Resources
        void LoadSound(AudioName name, AudioType type, float baseVolume, string audioClip)
        {
            Audio audio = new Audio();
            audio.name = name;
            audio.type = type;
            audio.baseVolume = baseVolume;
            audio.audioClip = Resources.Load<AudioClip>(audioClip);

            if (audio.audioClip != null)
                audioClipList.Add(audio);
        }

        float GetVolume(Audio audio)
        {
            //Debug.Log(MasterVolume + " " + audioTypeVolume[(int)audio.type] + " " + audio.baseVolume +" " + audio.name);
            return MasterVolume * audioTypeVolume[(int)audio.type] * audio.baseVolume;
        }
    }
}
