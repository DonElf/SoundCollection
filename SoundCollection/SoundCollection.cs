/* ------------------------------------
 |
 |   A scriptable object to hold and play audio clips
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
    [CreateAssetMenu(menuName = "Sound Collection/Basic Sound Collection")]
    public partial class SoundCollection : ScriptableObject {
        [Tooltip("The clips in the collection")]
        public List<AudioClip> clips = new();

        // Virtual, so they can be overridden in the variants. I understand this incurs a performance overhead, and messes with the compilers ability to inline.

        /// <summary>
        /// Plays a sound from the collection.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="index">The index of the sound in the collection.</param>
        public virtual void PlaySound(AudioSource source, int index) {
            // Null check. Make sure you provide a source...
            if (source == null)
                return;

            // Ensure length.
            if (index < 0 || index >= clips.Count)
                return;

            // Play the selected clip
            source.PlayOneShot(clips[index]);
        }

        /// <summary>
        /// Sets the mixer group and plays a sound from the collection.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="index">The index of the sound in the collection.</param>
        /// <param name="mixer">The audio mixer group to set the audiosource to.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)] // I don't know how well this works with virtual.
        public virtual void PlaySound(AudioSource source, int index, AudioMixerGroup mixer) {
            // Null check. Make sure you provide a mixer...
            if (mixer == null)
                return;

            // Set the mixer group
            source.outputAudioMixerGroup = mixer;

            // Play the sound
            PlaySound(source, index);
        }

        /// <summary>
        /// Plays a random sound from the collection.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public virtual void PlayRandomSound(AudioSource source) =>
            PlaySound(source, Random.Range(0, clips.Count));

        /// <summary>
        /// Sets the mixer group and plays a random sound from the collection.
        /// </summary>
        /// <param name="source">The audiosource to play from.</param>
        /// <param name="mixer">The audio mixer group to set the audiosource to.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public virtual void PlayRandomSound(AudioSource source, AudioMixerGroup mixer) =>
            PlaySound(source, Random.Range(0, clips.Count), mixer);
    }
}
