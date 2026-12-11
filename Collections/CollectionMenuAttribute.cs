/* ------------------------------------
 |
 |	An attribute which is used to auto-generate the editor script for a collection asset. 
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

namespace CollectionAsset {
	[AttributeUsage(AttributeTargets.Class)]
	public class CollectionMenuAttribute : Attribute {
		public string group;
		public string label;
		public bool allowRepeats;
		public bool allowRecursive;

		public CollectionMenuAttribute(string group, string label, bool allowRepeats = true, bool allowRecursive = true) {
			this.group = group;
			this.label = label;
			this.allowRepeats = allowRepeats;
			this.allowRecursive = allowRecursive;
		}
	}
}
