using System.Collections;
using UnityEngine;

namespace SpinMotion
{
    public class DynamicMusicManager : MonoBehaviour
    {
        [Header("Game Events Reference")]
        public GameEvents gameEvents;
        
        [Header("8-Track Music System")]
        [Tooltip("8 WAV tracks that play simultaneously. Track 1 starts at 100%, others fade in with checkpoints.")]
        public AudioClip[] musicTracks = new AudioClip[8];
        public float fadeInDuration = 2f; // 2000ms fade in duration
        
        [Header("Audio Sources")]
        public AudioSource checkpointSfxSource; // AudioSource for checkpoint sounds
        
        [Header("Checkpoint Sound Effects")]
        [Tooltip("Sounds to play when crossing each checkpoint. Index 0 = Checkpoint 1, Index 1 = Checkpoint 2, etc.")]
        public AudioClip[] checkpointSounds = new AudioClip[10]; // Support up to 10 checkpoints
        [Range(0f, 1f)] public float checkpointSoundVolume = 0.8f;
        public bool playCheckpointSounds = true;
        
        [Header("Volume Control")]
        [Range(0f, 1f)] public float masterVolume = 1f;
        
        [Header("Debug")]
        public bool enableDebugLogs = true;
        
        // Private variables
        private AudioSource[] trackAudioSources = new AudioSource[8];
        private float[] trackVolumes = new float[8]; // Current volume of each track
        private int currentCheckpoint = 0;
        private bool musicStarted = false;
        
        private void Awake()
        {
            if (gameEvents != null)
            {
                gameEvents.RaceStartedEvent.AddListener(OnRaceStarted);
                gameEvents.CheckpointPassedEvent.AddListener(OnCheckpointPassed);
                gameEvents.RestartRaceEvent.AddListener(OnRestartRace);
            }
            
            SetupAudioSources();
        }
        
        private void OnDestroy()
        {
            if (gameEvents != null)
            {
                gameEvents.RaceStartedEvent.RemoveListener(OnRaceStarted);
                gameEvents.CheckpointPassedEvent.RemoveListener(OnCheckpointPassed);
                gameEvents.RestartRaceEvent.RemoveListener(OnRestartRace);
            }
        }
        
        private void SetupAudioSources()
        {
            // Create 8 AudioSources for the music tracks
            for (int i = 0; i < 8; i++)
            {
                trackAudioSources[i] = gameObject.AddComponent<AudioSource>();
                trackAudioSources[i].playOnAwake = false;
                trackAudioSources[i].loop = true;
                trackAudioSources[i].spatialBlend = 0f; // 2D sound
                
                // Assign the audio clip if available
                if (i < musicTracks.Length && musicTracks[i] != null)
                {
                    trackAudioSources[i].clip = musicTracks[i];
                }
                
                // Initialize volumes: Track 1 at 100%, others at 0%
                trackVolumes[i] = (i == 0) ? 1f : 0f;
                trackAudioSources[i].volume = trackVolumes[i] * masterVolume;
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
            if (enableDebugLogs) Debug.Log("Race started - Starting 8-track music system!");
            
            // Start all tracks simultaneously
            for (int i = 0; i < trackAudioSources.Length; i++)
            {
                if (trackAudioSources[i] != null && trackAudioSources[i].clip != null)
                {
                    trackAudioSources[i].Play();
                }
            }
            
            musicStarted = true;
            currentCheckpoint = 0;
        }
        
        private void OnRestartRace()
        {
            // Reset all tracks to initial state
            for (int i = 0; i < trackVolumes.Length; i++)
            {
                trackVolumes[i] = (i == 0) ? 1f : 0f;
                if (trackAudioSources[i] != null)
                {
                    trackAudioSources[i].volume = trackVolumes[i] * masterVolume;
                }
            }
            
            currentCheckpoint = 0;
            
            if (enableDebugLogs) Debug.Log("Race restarted - Music tracks reset to initial state");
        }
        
        private void OnCheckpointPassed(int carRacePositionIndex, int checkpointNumber)
        {
            if (!musicStarted || carRacePositionIndex != 0) return;
            
            currentCheckpoint++;
            
            if (enableDebugLogs) Debug.Log($"Player checkpoint {currentCheckpoint} passed! (Checkpoint #{checkpointNumber})");
            
            // Play checkpoint sound effect
            PlayCheckpointSound(checkpointNumber);
            
            // Fade in the next track (if available)
            if (currentCheckpoint <= 7) // We have tracks 0-7, so checkpoint 1-7 fade in tracks 1-7
            {
                StartCoroutine(FadeInTrack(currentCheckpoint, $"Track {currentCheckpoint + 1}"));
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
        
        private IEnumerator FadeInTrack(int trackIndex, string trackName)
        {
            if (trackIndex >= trackVolumes.Length || trackAudioSources[trackIndex] == null)
            {
                if (enableDebugLogs)
                    Debug.LogWarning($"Cannot fade in {trackName} - track index {trackIndex} is invalid or AudioSource is null");
                yield break;
            }
            
            if (enableDebugLogs) Debug.Log($"Fading in {trackName}...");
            
            float startVolume = trackVolumes[trackIndex];
            float targetVolume = 1f;
            float elapsedTime = 0f;
            
            while (elapsedTime < fadeInDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / fadeInDuration;
                float currentVolume = Mathf.Lerp(startVolume, targetVolume, progress);
                
                trackVolumes[trackIndex] = currentVolume;
                trackAudioSources[trackIndex].volume = currentVolume * masterVolume;
                
                yield return null;
            }
            
            trackVolumes[trackIndex] = targetVolume;
            trackAudioSources[trackIndex].volume = targetVolume * masterVolume;
            
            if (enableDebugLogs) Debug.Log($"{trackName} fully faded in!");
        }
        
        // Public methods for manual control
        public void StopAllMusic()
        {
            for (int i = 0; i < trackAudioSources.Length; i++)
            {
                if (trackAudioSources[i] != null)
                {
                    trackAudioSources[i].Stop();
                }
            }
            musicStarted = false;
        }
        
        public void SetMasterVolume(float volume)
        {
            masterVolume = volume;
            UpdateAllTrackVolumes();
        }
        
        private void UpdateAllTrackVolumes()
        {
            for (int i = 0; i < trackAudioSources.Length; i++)
            {
                if (trackAudioSources[i] != null)
                {
                    trackAudioSources[i].volume = trackVolumes[i] * masterVolume;
                }
            }
        }
        
        // Testing methods
        [ContextMenu("Test Track 1")]
        public void TestTrack1()
        {
            StartCoroutine(FadeInTrack(0, "Track 1"));
        }
        
        [ContextMenu("Test Track 2")]
        public void TestTrack2()
        {
            StartCoroutine(FadeInTrack(1, "Track 2"));
        }
        
        [ContextMenu("Test Track 3")]
        public void TestTrack3()
        {
            StartCoroutine(FadeInTrack(2, "Track 3"));
        }
        
        [ContextMenu("Test Track 4")]
        public void TestTrack4()
        {
            StartCoroutine(FadeInTrack(3, "Track 4"));
        }
        
        [ContextMenu("Test Track 5")]
        public void TestTrack5()
        {
            StartCoroutine(FadeInTrack(4, "Track 5"));
        }
        
        [ContextMenu("Test Track 6")]
        public void TestTrack6()
        {
            StartCoroutine(FadeInTrack(5, "Track 6"));
        }
        
        [ContextMenu("Test Track 7")]
        public void TestTrack7()
        {
            StartCoroutine(FadeInTrack(6, "Track 7"));
        }
        
        [ContextMenu("Test Track 8")]
        public void TestTrack8()
        {
            StartCoroutine(FadeInTrack(7, "Track 8"));
        }
        
        [ContextMenu("Reset All Tracks")]
        public void ResetAllTracks()
        {
            for (int i = 0; i < trackVolumes.Length; i++)
            {
                trackVolumes[i] = (i == 0) ? 1f : 0f;
                if (trackAudioSources[i] != null)
                {
                    trackAudioSources[i].volume = trackVolumes[i] * masterVolume;
                }
            }
            currentCheckpoint = 0;
            Debug.Log("All tracks reset to initial state");
        }
        
        // For testing in inspector
        private void OnValidate()
        {
            if (Application.isPlaying)
            {
                UpdateAllTrackVolumes();
            }
        }
    }
}