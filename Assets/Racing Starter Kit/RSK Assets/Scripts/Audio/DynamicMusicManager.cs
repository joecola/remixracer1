using System.Collections;
using UnityEngine;

namespace SpinMotion
{
    public class DynamicMusicManager : MonoBehaviour
    {
        [Header("Game Events Reference")]
        public GameEvents gameEvents;
        
        [Header("Music Configuration")]
        public AudioClip xmMusicFile;
        public float fadeInDuration = 2f;
        
        [Header("Audio Sources")]
        public AudioSource musicSource; // Single AudioSource for the XM file
        public AudioSource checkpointSfxSource; // AudioSource for checkpoint sounds
        
        [Header("Checkpoint Sound Effects")]
        [Tooltip("Sounds to play when crossing each checkpoint. Index 0 = Checkpoint 1, Index 1 = Checkpoint 2, etc.")]
        public AudioClip[] checkpointSounds = new AudioClip[10]; // Support up to 10 checkpoints
        [Range(0f, 1f)] public float checkpointSoundVolume = 0.8f;
        public bool playCheckpointSounds = true;
        
        [Header("Channel Volume Control")]
        [Range(0f, 1f)] public float channel1Volume = 1f; // Always on
        [Range(0f, 1f)] public float channel2Volume = 0f; // Fades in at checkpoint 1
        [Range(0f, 1f)] public float channel3Volume = 0f; // Fades in at checkpoint 2
        [Range(0f, 1f)] public float channel4Volume = 0f; // Fades in at checkpoint 3
        
        [Header("Debug")]
        public bool enableDebugLogs = true;
        
        private int currentCheckpoint = 0;
        private bool musicStarted = false;
        private float masterVolume = 1f;
        
        private void Awake()
        {
            if (gameEvents != null)
            {
                gameEvents.RaceStartedEvent.AddListener(OnRaceStarted);
                gameEvents.CheckpointPassedEvent.AddListener(OnCheckpointPassed);
            }
            
            SetupAudioSources();
        }
        
        private void OnDestroy()
        {
            if (gameEvents != null)
            {
                gameEvents.RaceStartedEvent.RemoveListener(OnRaceStarted);
                gameEvents.CheckpointPassedEvent.RemoveListener(OnCheckpointPassed);
            }
        }
        
        private void SetupAudioSources()
        {
            // Setup music source
            if (xmMusicFile != null && musicSource != null)
            {
                musicSource.clip = xmMusicFile;
                musicSource.loop = true;
                musicSource.volume = 0f; // Start silent
            }
            
            // Setup checkpoint SFX source
            if (checkpointSfxSource == null)
            {
                checkpointSfxSource = gameObject.AddComponent<AudioSource>();
            }
            
            checkpointSfxSource.playOnAwake = false;
            checkpointSfxSource.volume = checkpointSoundVolume;
            checkpointSfxSource.spatialBlend = 0f; // 2D sound
        }
        
        private void OnRaceStarted()
        {
            if (enableDebugLogs) Debug.Log("Race started - Starting music!");
            
            if (musicSource != null)
            {
                musicSource.Play();
                musicStarted = true;
                // Start with only channel 1 audible
                UpdateMusicVolume();
            }
        }
        
        private void OnCheckpointPassed(int carRacePositionIndex, int checkpointNumber)
        {
            if (!musicStarted || carRacePositionIndex != 0) return;
            
            currentCheckpoint++;
            
            if (enableDebugLogs) Debug.Log($"Player checkpoint {currentCheckpoint} passed! (Checkpoint #{checkpointNumber})");
            
            // Play checkpoint sound effect
            PlayCheckpointSound(checkpointNumber);
            
            // Fade in channels based on checkpoint
            switch (currentCheckpoint)
            {
                case 1:
                    StartCoroutine(FadeInChannel(2, "Channel 2"));
                    break;
                case 2:
                    StartCoroutine(FadeInChannel(3, "Channel 3"));
                    break;
                case 3:
                    StartCoroutine(FadeInChannel(4, "Channel 4"));
                    break;
            }
        }
        
        private void PlayCheckpointSound(int checkpointNumber)
        {
            if (!playCheckpointSounds || checkpointSfxSource == null) return;
            
            // Check if we have a sound for this checkpoint (array is 0-indexed, checkpointNumber is 1-indexed)
            int soundIndex = checkpointNumber - 1;
            
            if (soundIndex >= 0 && soundIndex < checkpointSounds.Length && checkpointSounds[soundIndex] != null)
            {
                checkpointSfxSource.clip = checkpointSounds[soundIndex];
                checkpointSfxSource.Play();
                
                if (enableDebugLogs)
                    Debug.Log($"Playing checkpoint sound for checkpoint {checkpointNumber}");
            }
            else if (enableDebugLogs)
            {
                Debug.Log($"No checkpoint sound assigned for checkpoint {checkpointNumber} (index {soundIndex})");
            }
        }
        
        private IEnumerator FadeInChannel(int channelNumber, string channelName)
        {
            if (enableDebugLogs) Debug.Log($"Fading in {channelName}...");
            
            float startVolume = GetChannelVolume(channelNumber);
            float targetVolume = 1f;
            float elapsedTime = 0f;
            
            while (elapsedTime < fadeInDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / fadeInDuration;
                float currentVolume = Mathf.Lerp(startVolume, targetVolume, progress);
                
                SetChannelVolume(channelNumber, currentVolume);
                UpdateMusicVolume();
                
                yield return null;
            }
            
            SetChannelVolume(channelNumber, targetVolume);
            UpdateMusicVolume();
            
            if (enableDebugLogs) Debug.Log($"{channelName} fully faded in!");
        }
        
        private float GetChannelVolume(int channelNumber)
        {
            return channelNumber switch
            {
                1 => channel1Volume,
                2 => channel2Volume,
                3 => channel3Volume,
                4 => channel4Volume,
                _ => 0f
            };
        }
        
        private void SetChannelVolume(int channelNumber, float volume)
        {
            switch (channelNumber)
            {
                case 1:
                    channel1Volume = volume;
                    break;
                case 2:
                    channel2Volume = volume;
                    break;
                case 3:
                    channel3Volume = volume;
                    break;
                case 4:
                    channel4Volume = volume;
                    break;
            }
        }
        
        private void UpdateMusicVolume()
        {
            if (musicSource != null)
            {
                // Calculate combined volume from all active channels
                float combinedVolume = (channel1Volume + channel2Volume + channel3Volume + channel4Volume) / 4f;
                musicSource.volume = combinedVolume * masterVolume;
            }
        }
        
        // Public methods for manual control
        public void StopMusic()
        {
            if (musicSource != null)
                musicSource.Stop();
        }
        
        public void SetMasterVolume(float volume)
        {
            masterVolume = volume;
            UpdateMusicVolume();
        }
        
        // Public method to manually test checkpoint sounds
        [ContextMenu("Test Checkpoint Sound 1")]
        public void TestCheckpointSound1()
        {
            PlayCheckpointSound(1);
        }
        
        [ContextMenu("Test Checkpoint Sound 2")]
        public void TestCheckpointSound2()
        {
            PlayCheckpointSound(2);
        }
        
        [ContextMenu("Test Checkpoint Sound 3")]
        public void TestCheckpointSound3()
        {
            PlayCheckpointSound(3);
        }
        
        // For testing in inspector
        private void OnValidate()
        {
            UpdateMusicVolume();
        }
    }
}