using System.Collections.Generic;

namespace Util {
	// A fast, probably not-very-collision-resistant 32-bit (int) hashing method.
	// https://codeforces.com/blog/entry/85900 Neat.
	public class CheapHash32<T> {
		private readonly int hash;
		public int Hash => hash;

		// Empty default constructor.
		public CheapHash32() {
			hash = 0;
		}

		// Int constructor
		public CheapHash32(int h) {
			hash = h;
		}

		public CheapHash32(IEnumerable<T> input) {
			foreach (var obj in input) {
				if (obj.Equals(default(T)))
					continue;

				// Use GetInstanceID for unity objects, and GetHashCode for others.
				if (obj is UnityEngine.Object uobj)
					hash ^= uobj.GetInstanceID();
				else
					hash ^= obj.GetHashCode();
			}
		}

		public CheapHash32(T input) {
			// If its just one object, just get the instance ID or Hash Code. Kinda redundant.
			if (input is UnityEngine.Object uobj)
				hash ^= uobj.GetInstanceID();
			else
				hash ^= input.GetHashCode();
		}

		// Implicit int conversions.
		public static implicit operator CheapHash32<T>(int input) { return new(input); }
		public static implicit operator int(CheapHash32<T> hash32) { return hash32.hash; }
	}
}