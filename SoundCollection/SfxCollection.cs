/* ------------------------------------
 |
 |   A SoundCollection variant that contains a few features useful for managing/playing sound effects, including:
 |   - Randomly setting the volume and pitch of audio clips, to provide a bit more variety within the same sfx.
 |   - Waiting a certain amount of clips before playing a clip again, to avoid repetition.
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

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;

namespace SC {
    [CreateAssetMenu(menuName = "Sound Collection/SFX Sound Collection")]
    public class SfxCollection : SoundCollection {
        [Min(0), Tooltip("How many other clips must be played before a clip can be repeated when randomly playing clips.")]
        public int SequentialDelay = 1;

        [Range(0f, 1f), Tooltip("The minimum volume for the paramaterless function.")]
        public float MinVolume = 0.9f;

        [Range(0f, 1f), Tooltip("The maximum volume for the paramaterless function.")]
        public float MaxVolume = 1f;

        [Min(-3f), Tooltip("The minimum pitch for the paramaterless function.")]
        public float MinPitch = 0.9f;

        [Min(-3f), Tooltip("The maximum pitch for the paramaterless function.")]
        public float MaxPitch = 1.1f;

        // Put the clips on timeout.
        // Don't ask why I did it like this. The vibes told me to. If you have a better solution, hmu.
        private Queue<int> delayedClips = new();
        private HashSet<int> delayedSet = new();

        /// <summary>
        /// Plays a sound from the collection given ranges for volume & pitch.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="index">The index of the sound in the collection.</param>
        /// <param name="minVolume">The minimum volume, inclusive.</param>
        /// <param name="maxVolume">The maximum volume, inclusive.</param>
        /// <param name="minPitch">The minimum pitch, inclusive.</param>
        /// <param name="maxPitch">The maximum pitch, inclusive.</param>
        public void PlaySound(AudioSource source, int index, float minVolume, float maxVolume = 1f, float minPitch = 0.9f, float maxPitch = 1.1f) {
            // Null check. Make sure you provide a source...
            if (source == null)
                return;

            // Ensure length.
            if (index < 0 || index >= clips.Count)
                return;

            // Add to queue and set
            if (!delayedSet.Contains(index)) {
                delayedClips.Enqueue(index);
                delayedSet.Add(index);
            }

            // If queue is too large, remove the oldest item.
            if (delayedClips.Count > SequentialDelay)
                delayedSet.Remove(delayedClips.Dequeue());

            // Play a random clip at a random pitch and volume.
            source.pitch = Random.Range(minPitch, maxPitch);
            source.PlayOneShot(clips[index], Random.Range(minVolume, maxVolume));
        }

        /// <summary>
        /// Plays a sound from the collection given ranges for volume & pitch.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="index">The index of the sound in the collection.</param>
        /// <param name="mixer">The audio mixer group to set the audiosource to.</param>
        /// <param name="minVolume">The minimum volume, inclusive.</param>
        /// <param name="maxVolume">The maximum volume, inclusive.</param>
        /// <param name="minPitch">The minimum pitch, inclusive.</param>
        /// <param name="maxPitch">The maximum pitch, inclusive.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void PlaySound(AudioSource source, int index, AudioMixerGroup mixer, float minVolume, float maxVolume = 1f, float minPitch = 0.9f, float maxPitch = 1.1f) {
            // Null check. Make sure you provide a mixer...
            if (mixer == null)
                return;

            // Set the mixer group
            source.outputAudioMixerGroup = mixer;

            // Play the sound
            PlaySound(source, index, minVolume, maxVolume, minPitch, maxPitch);
        }

        /// <summary>
        /// Plays a random sound from the collection given ranges for volume & pitch.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="minVolume">The minimum volume, inclusive.</param>
        /// <param name="maxVolume">The maximum volume, inclusive.</param>
        /// <param name="minPitch">The minimum pitch, inclusive.</param>
        /// <param name="maxPitch">The maximum pitch, inclusive.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void PlayRandomSound(AudioSource source, float minVolume, float maxVolume = 1f, float minPitch = 0.9f, float maxPitch = 1.1f) =>
            PlaySound(source, SelectRandomClip(), minVolume, maxVolume, minPitch, maxPitch);

        /// <summary>
        /// Plays a random sound from the collection given ranges for volume & pitch.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="mixer">The audio mixer group to set the audiosource to.</param>
        /// <param name="minVolume">The minimum volume, inclusive.</param>
        /// <param name="maxVolume">The maximum volume, inclusive.</param>
        /// <param name="minPitch">The minimum pitch, inclusive.</param>
        /// <param name="maxPitch">The maximum pitch, inclusive.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void PlayRandomSound(AudioSource source, AudioMixerGroup mixer, float minVolume, float maxVolume = 1f, float minPitch = 0.9f, float maxPitch = 1.1f) =>
            PlaySound(source, SelectRandomClip(), mixer, minVolume, maxVolume, minPitch, maxPitch);


        // And override the original ones, so they all have the random range.
        // I can't just give minVolume a default assignment, otherwise it'll be ambiguous paramaterless 

        /// <summary>
        /// Plays a sound from the collection with the set pitch & volume ranges.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="index">The index of the sound in the collection.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void PlaySound(AudioSource source, int index) =>
            PlaySound(source, index, MinVolume, MaxVolume, MinPitch, MaxPitch);

        /// <summary>
        /// Sets the mixer group and plays a sound from the collection with the set pitch & volume ranges.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="index">The index of the sound in the collection.</param>
        /// <param name="mixer">The audio mixer group to set the audiosource to.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void PlaySound(AudioSource source, int index, AudioMixerGroup mixer) =>
            PlaySound(source, index, mixer, MinVolume, MaxVolume, MinPitch, MaxPitch);

        /// <summary>
        /// Plays a random sound from the collection with the set pitch & volume ranges.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void PlayRandomSound(AudioSource source) =>
            PlaySound(source, SelectRandomClip(), MinVolume, MaxVolume, MinPitch, MaxPitch);

        /// <summary>
        /// Sets the mixer group and plays a random sound from the collection with the set pitch & volume ranges.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="mixer">The audio mixer group to set the audiosource to.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void PlayRandomSound(AudioSource source, AudioMixerGroup mixer) =>
            PlaySound(source, SelectRandomClip(), mixer, MinVolume, MaxVolume, MinPitch, MaxPitch);

        private int SelectRandomClip() {
            int availableCount = clips.Count - delayedSet.Count;

            // All clips are on cooldown, just pick any.
            // You shouldn't do this btw.
            if (availableCount <= 0)
                return Random.Range(0, clips.Count);

            // Pick a random index from available clips
            int randomChoice = Random.Range(0, availableCount);

            // Map it to actual index, skipping delayed ones
            int index = 0;
            for (int i = 0; i < clips.Count; i++) {
                // Skip delayed things 
                if (delayedSet.Contains(i))
                    continue;

                // If we're at the correct index with the exclusions, that's that.
                if (index == randomChoice)
                    return i;

                // Otherwise, increment.
                index++;
            }

            // Shouldn't happen.
            return 0;
        }
    }
}