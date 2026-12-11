using System.Collections.Generic;
using UnityEngine;

namespace CollectionAsset {
	public interface ICollectionAsset<T> where T : Object {
		IList<T> list { get; }
	}
}