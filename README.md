# SoundCollection
Unity C# scripts to make managing/playing audio clips from a group quick & easy.  
In addition, provides means to create collections of any assets, including custom scriptable objects.

## Setting up SoundCollections
To set up, add the contents to your project anywhere outside of an assembly. Probably within a scripts folder.  
The editor folders should to be outside of an assembly for references to Assembly-CSharp.

## Using SoundCollections
To use, first create a Sound Collection asset.  
<img width="847" height="385" alt="image" src="https://github.com/user-attachments/assets/1311e2ca-b048-4f08-ac53-b3f41e33ee56" />

Then, select the audio clips and collection, and click "Add to sound collections".  
<img width="868" height="704" alt="image" src="https://github.com/user-attachments/assets/97acc974-f91c-4385-99e0-71851ebf9d4a" />

Alternatively, clicking on the sound collection will allow you to edit the list of clips in the inspector.  
<img width="553" height="288" alt="image" src="https://github.com/user-attachments/assets/8f1a8843-a64e-4dbd-93dc-1ec4ac45685e" />

Options are available to add audio clips recursively, or to add dupliactes (just in case you need that). Recursive searching caches folders for good validation optimisation.  
<img width="785" alt="image" src="https://github.com/user-attachments/assets/4027ad40-a3f5-48e7-bf90-6968a7048db1" />  
<img width="400" alt="image" src="https://github.com/user-attachments/assets/109c2b50-a0a0-406a-bdee-b7e7099d47fc" />
<img width="400" alt="image" src="https://github.com/user-attachments/assets/a7a2173e-f83a-4291-bdf4-7107b7ff9099" />

## Making your own collections
Making your own collection is easy!  
Just implement the ICollectionAsset interface and add the CollectionMenu attribute.  

If I wanted to create a collection of a custom asset CreditDialogue:

```cs
using UnityEngine;

[CreateAssetMenu(menuName = "Credits/Credit")]
public class CreditDialogue : ScriptableObject {
	[SerializeField]
	private string assetName = "SoundCollection";
	public string AssetName => assetName;

	[SerializeField]
	private string url = "https://github.com/DonElf/SoundCollection";
	public string Url => url;
   
	[SerializeField, TextArea(1, 3)]
	private string body = "By Don_Elf";
	public string Body => body;
}
```

It would look something like this:

```cs
using CollectionAsset;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Credits/Credits Category")]
[CollectionMenu("Credits", "credits category", false)]
public class CreditsDialogueCategory : ScriptableObject, ICollectionAsset<CreditsDialogue> {
	public string categoryTitle = "Code";
	public List<CreditsDialogue> credits = new();
   public IList<CreditsDialogue> list => credits;
}
```

### Explanation
Let me explain what happens here, and why it's needed.  
The most obvious thing is the interface, `ICollectionAsset<CreditsDialogue>`:

```cs
public class CreditsDialogueCategory : ScriptableObject, ICollectionAsset<CreditsDialogue>
```

<br>
The interface just used to generically get the IList, which is implemented in this line:

```cs
public IList<CreditsDialogue> list => credits;
```

<br> 
The attribute, `CollectionMenu`, is used for generating the editor script.  

The first param, `"Credits"` is the top level under the Collections foldout in the right-click menu, where you can add groups of things.  
The second param, `"credits category"` is the name used in this menu. e.g: "Add to credits category".  
Optionally, you can add a third or fourth param.  
The third param decides whether you can use this menu to add duplicate items. This defaults to true.  
The fourth param decides whether you can add items recursively. This defaults to true, and should probably remain unchanged.  

```cs
[CollectionMenu("Credits", "credits category", false)]
```

# Licence
   Copyright 2026 Don_Elf

   Licensed under the Apache License, Version 2.0 (the "License");
   you may not use this file except in compliance with the License.
   You may obtain a copy of the License at

   http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.
