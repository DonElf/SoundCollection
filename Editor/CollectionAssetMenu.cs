/* ------------------------------------
 |
 |	The editor part of collection assets.
 |	The underlying implementation. The interface is specified through the auto-generated editor scripts.
 |	By Don_Elf
 |	https://github.com/DonElf/SoundCollection
 |
 |	©2026 Don_Elf
 |	Some Rights Reserved.
 |
 |
 |	Licensed under the Apache License, Version 2.0 (the "License"); you may not use this file except in compliance with the License. You may obtain a copy of the License at
 |	http://www.apache.org/licenses/LICENSE-2.0
 |
 |	Unless required by applicable law or agreed to in writing, software distributed under the License is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied. 
 |	See the License for the specific language governing permissions and limitations under the License.
 |
------------------------------------ */

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using Util;

namespace CollectionAsset {
	public static class CollectionAssetMenu<TCollection, T> where TCollection : UnityEngine.Object, ICollectionAsset<T> where T : UnityEngine.Object {
		// Validation functions, to grey out the option when it's not applicable.
#pragma warning disable S2743 // Static fields are not shared. I know.
		private static bool hasCached = false;
		private static CheapHash32<UnityEngine.Object> lastSelectionHash = 0; // Hash the last selection for fast comparison.
		private static bool lastResult = false; // The last result.
		private static bool lastRecursiveResult = false; // The last recursive result.
#pragma warning restore S2743

		// Whenever the asset state changes, throw away our cached result.
#pragma warning disable S3963 // Replace constructor with inline field initialisers. Not relevant.
		static CollectionAssetMenu() =>
			AssetCollectionCache.Cleared += () => hasCached = false;
#pragma warning restore S3963

		// Won't disable cognitive complexity warning; that's correct, true, and valid.
		public static void Add(bool skipDuplicates, bool recursive) {
			// Get items
			T[] selectedItems = Selection.GetFiltered<T>(recursive ? SelectionMode.DeepAssets : SelectionMode.Assets);

			// Get items collections
			TCollection[] selectedGroups = Selection.GetFiltered<TCollection>(SelectionMode.Assets);

			// Add the items to each group
			foreach (TCollection group in selectedGroups) {
				if (group.list == null)
					continue;

				// Record previous state for undo
				Undo.RecordObject(group, $"Add {typeof(T).Name}s");

				// If we're ignoring duplicates, iterate and check each clip. Otherwise, just add the range.
				if (skipDuplicates) {
					HashSet<T> existing = new(group.list);
					foreach (T clip in selectedItems) {
						if (existing.Add(clip))
							group.list.Add(clip);
					}
				} else {
					foreach (T item in selectedItems)
						group.list.Add(item);
				}

				// Mark dirty so it saves
				EditorUtility.SetDirty(group);
			}
		}

		// Check if we need to revalidate
		public static bool Validate(bool recursive) {
			// If the hashes are the same, don't recalculate.
			CheapHash32<UnityEngine.Object> hash = new(Selection.objects);

			if (!hasCached || hash != lastSelectionHash) {
				hasCached = true;

				// Set the new hash
				lastSelectionHash = hash;

				// Revalidate
				Revalidate();
			}

			// And return.
			return recursive ? lastRecursiveResult : lastResult;
		}

		// The function for revalidation.
		private static void Revalidate() {
			// Null check
			var selection = Selection.objects;
			if (selection == null || selection.Length == 0) {
				lastResult = false;
				lastRecursiveResult = false;
				return;
			}

			// Variables to check for when we loop through.
			bool hasClip = false;
			bool hasClipRecursive = false;
			bool hasCollection = false;

			// Loop through each selected object
			foreach (var obj in selection) {
				string path = AssetDatabase.GetAssetPath(obj);
				if (string.IsNullOrEmpty(path))
					continue;

				if (obj is T) {
					hasClip = true;
					hasClipRecursive = true;
				} else if (obj is TCollection) {
					hasCollection = true;
				} else if (!hasClipRecursive && Directory.Exists(path)) {
					hasClipRecursive = AssetCollectionCache.DirectoryContains(path, typeof(T));
				}

				// return early if possible.
				if (hasClip && hasCollection) {
					lastResult = true;
					lastRecursiveResult = true;
					return;
				}
			}

			// hasClip or hasCollection is false, so just check recursive.
			lastResult = false;
			lastRecursiveResult = hasCollection && hasClipRecursive;
		}
	}

	internal static class AssetCollectionCache {
		private static readonly Dictionary<(string path, Type type), bool> directoryCache = new();
		public static event Action Cleared;

		public static bool DirectoryContains(string path, Type type) {
			var key = (path, type);
			if (!directoryCache.TryGetValue(key, out bool contains)) {
				contains = AssetDatabase.FindAssets($"t:{type.Name}", new[] { path }).Length > 0;
				directoryCache[key] = contains;
			}
			return contains;
		}

		public static void Clear() {
			directoryCache.Clear();
			Cleared?.Invoke();
		}

		[InitializeOnLoadMethod]
		private static void Initialize() {
			AssetDatabase.importPackageCompleted += _ => Clear();
			AssetDatabase.importPackageFailed += (_, __) => Clear();
		}
	}


	public class CollectionAssetPostprocessor : AssetPostprocessor {
		private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths) {
			if (importedAssets.Length > 0 || deletedAssets.Length > 0 || movedAssets.Length > 0 || movedFromAssetPaths.Length > 0) {
				AssetCollectionCache.Clear();
			}
		}
	}
}