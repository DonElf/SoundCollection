/* ------------------------------------
 |
 |   A SoundCollection variant that contains a few features useful for managing/playing music, including:
 |   - Stopping tracks early, at any time
 |   - Fading tracks in & out
 |   - Playing audio tracks sequentially
 |   - Playing audio tracks automatically with a delay
 |   By Don_Elf
 |   https://github.com/DonElf/SoundCollection
 |
 |   ©2025 Don_Elf
 |   Some Rights Reserved.
 |
 |
 |   Licensed under the Apache License, Version 2.0 (the "License"); you may not use this file except in compliance with the License. You may obtain a copy of the License at
 |   http://www.apache.org/licenses/LICENSE-2.0
 |
 |   Unless required by applicable law or agreed to in writing, software distributed under the License is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied. 
 |   See the License for the specific language governing permissions and limitations under the License.
 | 
------------------------------------ */

using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;

namespace SC {
    [CreateAssetMenu(menuName = "Sound Collection/Music Sound Collection")]
    public class MusicCollection : SoundCollection {
        [Range(0f, 1f), Tooltip("Default volume for music playback.")]
        public float DefaultVolume = 1f;

        [Min(0f), Tooltip("Default fade in duration in seconds.")]
        public float DefaultFadeInDuration = 1f;

        [Min(0f), Tooltip("Default fade out duration in seconds.")]
        public float DefaultFadeOutDuration = 1f;

        [Tooltip("Automatically play the next track when the current one ends.")]
        public bool AutoPlayNext = false;

        [Tooltip("If true, autoplaying tracks play in order.")]
        public bool PlaySequentially = true;

        [Min(0f), Tooltip("Minimum delay in seconds before autoplaying the next track.")]
        public float AutoPlayMinDelay = 0f;

        [Min(0f), Tooltip("Maximum delay in seconds before autoplaying the next track.")]
        public float AutoPlayMaxDelay = 5f;

        [Tooltip("Loop back to the start when reaching the end of the playlist.")]
        public bool LoopPlaylist = true;


        private int currentTrackIndex = -1;
        private Coroutine fadeCoroutine;
        private Coroutine autoPlayCoroutine;


        /// <summary>
        /// Gets the index of the currently playing track, or -1 if none.
        /// </summary>
        public int CurrentTrackIndex => currentTrackIndex;

        /// <summary>
        /// Plays a track with optional fade in.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="index">The index of the sound in the collection.</param>
        /// <param name="fadeInDuration">Duration of fade in.</param>
        public void PlaySound(AudioSource source, int index, float fadeInDuration = -1f) {
            if (source == null) return;
            if (index < 0 || index >= clips.Count) return;

            // Stop any ongoing fades
            if (fadeCoroutine != null) 
                source.Stop(); // Stop the coroutine's MonoBehaviour

            // Set the track
            currentTrackIndex = index;
            source.clip = clips[index];

            // Use default fade duration if not specified
            if (fadeInDuration < 0f) 
                fadeInDuration = DefaultFadeInDuration;

            if (fadeInDuration > 0f) {
                // Start with volume at 0 and fade in
                source.volume = 0f;
                source.Play();
                fadeCoroutine = source.GetComponent<MonoBehaviour>()?.StartCoroutine(FadeVolume(source, 0f, DefaultVolume, fadeInDuration));
            } else {
                // Play immediately at full volume
                source.volume = DefaultVolume;
                source.Play();
            }

            // Handle auto-play if enabled
            if (AutoPlayNext) {
                if (autoPlayCoroutine != null) 
                    source.GetComponent<MonoBehaviour>()?.StopCoroutine(autoPlayCoroutine);

                autoPlayCoroutine = source.GetComponent<MonoBehaviour>()?.StartCoroutine(HandleAutoPlay(source));
            }
        }

        /// <summary>
        /// Plays a track with optional fade in and mixer group.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="index">The index of the sound in the collection.</param>
        /// <param name="mixer">The audio mixer group to set the audiosource to.</param>
        /// <param name="fadeInDuration">Duration of fade in.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void PlaySound(AudioSource source, int index, AudioMixerGroup mixer, float fadeInDuration = -1f) {
            // Null check. Make sure you provide a mixer...
            if (mixer == null)
                return;

            // Set the mixer group
            source.outputAudioMixerGroup = mixer;

            // Play the sound
            PlaySound(source, index, fadeInDuration);
        }

        // Override base methods
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void PlaySound(AudioSource source, int index) =>
            PlaySound(source, index, DefaultFadeInDuration);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void PlaySound(AudioSource source, int index, AudioMixerGroup mixer) =>
            PlaySound(source, index, mixer, DefaultFadeInDuration);
        

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void PlayRandomSound(AudioSource source) =>
            PlaySound(source, Random.Range(0, clips.Count), DefaultFadeInDuration);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void PlayRandomSound(AudioSource source, AudioMixerGroup mixer) =>
            PlaySound(source, Random.Range(0, clips.Count), mixer, DefaultFadeInDuration);


        /// <summary>
        /// Stops the currently playing track with optional fade out.
        /// </summary>
        /// <param name="source">The audiosource to stop.</param>
        /// <param name="fadeOutDuration">Duration of fade out.</param>
        public void StopTrack(AudioSource source, float fadeOutDuration = -1f) {
            if (source == null) return;

            // Stop auto-play
            if (autoPlayCoroutine != null) {
                source.GetComponent<MonoBehaviour>()?.StopCoroutine(autoPlayCoroutine);
                autoPlayCoroutine = null;
            }

            // Use default fade duration if not specified
            if (fadeOutDuration < 0f)
                fadeOutDuration = DefaultFadeOutDuration;

            if (fadeOutDuration > 0f && source.isPlaying) {
                if (fadeCoroutine != null)
                    source.GetComponent<MonoBehaviour>()?.StopCoroutine(fadeCoroutine);

                fadeCoroutine = source.GetComponent<MonoBehaviour>()?.StartCoroutine(FadeOutAndStop(source, fadeOutDuration));
            } else {
                source.Stop();
                currentTrackIndex = -1;
            }
        }

        /// <summary>
        /// Crossfades from the current track to a new track.
        /// </summary>
        /// <param name="fromSource">The audiosource currently playing.</param>
        /// <param name="toSource">The audiosource to fade in.</param>
        /// <param name="toIndex">The index of the track to fade to.</param>
        /// <param name="crossfadeDuration">Duration of the crossfade.</param>
        public void CrossfadeTo(AudioSource fromSource, AudioSource toSource, int toIndex, float crossfadeDuration = -1f) {
            if (fromSource == null || toSource == null)
                return;

            if (toIndex < 0 || toIndex >= clips.Count)
                return;

            // Use default fade duration if not specified
            if (crossfadeDuration < 0f)
                crossfadeDuration = DefaultFadeOutDuration;

            // Fade out the old track
            StopTrack(fromSource, crossfadeDuration);

            // Fade in the new track
            PlaySound(toSource, toIndex, crossfadeDuration);
        }

        /// <summary>
        /// Plays the next track in the collection.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="fadeInDuration">Duration of fade in.</param>
        public void PlayNextTrack(AudioSource source, float fadeInDuration = -1f) {
            if (clips.Count == 0) 
                return;

            int nextIndex;
            if (PlaySequentially) {
                nextIndex = currentTrackIndex + 1;
                if (nextIndex >= clips.Count) {
                    if (LoopPlaylist) {
                        nextIndex = 0;
                    } else {
                        // End of playlist, stop
                        currentTrackIndex = -1;
                        return;
                    }
                }
            } else {
                // Random playback
                nextIndex = Random.Range(0, clips.Count);
            }

            PlaySound(source, nextIndex, fadeInDuration);
        }

        /// <summary>
        /// Plays the previous track in the collection (only works in sequential mode).
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="fadeInDuration">Duration of fade in.</param>
        public void PlayPreviousTrack(AudioSource source, float fadeInDuration = -1f) {
            if (clips.Count == 0 || !PlaySequentially) 
                return;

            if (currentTrackIndex == 0) {
                if (LoopPlaylist)
                    currentTrackIndex = clips.Count;
                else 
                    return;
            }

            --currentTrackIndex;

            PlaySound(source, currentTrackIndex, fadeInDuration);
        }

        /// <summary>
        /// Starts playing the collection from the beginning.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="fadeInDuration">Duration of fade in.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void PlayFromStart(AudioSource source, float fadeInDuration = -1f) =>
            PlaySound(source, 0, fadeInDuration);


        private IEnumerator FadeVolume(AudioSource source, float startVolume, float targetVolume, float duration) {
            if (source == null || duration <= 0f) 
                yield break;

            float elapsed = 0f;
            source.volume = startVolume;

            while (elapsed < duration) {
                elapsed += Time.deltaTime;
                source.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);
                yield return null;
            }

            source.volume = targetVolume;
            fadeCoroutine = null;
        }

        private IEnumerator FadeOutAndStop(AudioSource source, float duration) {
            if (source == null) 
                yield break;

            yield return FadeVolume(source, source.volume, 0f, duration);

            source.Stop();
            currentTrackIndex = -1;
            fadeCoroutine = null;
        }

        private IEnumerator HandleAutoPlay(AudioSource source) {
            if (source == null || source.clip == null) 
                yield break;

            // Wait for the current track to finish
            yield return new WaitWhile(() => source.isPlaying);

            // Wait for the delay
            if (AutoPlayMaxDelay > 0f) 
                yield return new WaitForSeconds(Random.Range(AutoPlayMinDelay, AutoPlayMaxDelay));

            autoPlayCoroutine = null;

            // Play the next track
            PlayNextTrack(source);
        }
    }
}
