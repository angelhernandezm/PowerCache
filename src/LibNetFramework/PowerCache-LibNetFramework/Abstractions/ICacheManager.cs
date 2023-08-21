using System;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;

namespace PowerCache.Abstractions {
	/// <summary>
	/// Interface ICacheManager
	/// Implements the <see cref="System.IDisposable" />
	/// </summary>
	/// <seealso cref="System.IDisposable" />
	public interface ICacheManager: IDisposable {
		/// <summary>
		/// Gets the cache identifier.
		/// </summary>
		/// <value>The cache identifier.</value>
		Guid CacheId { get; }
		/// <summary>
		/// Deletes the cache.
		/// </summary>
		/// <param name="name">The name.</param>
		void DeleteCache(string name);
		/// <summary>
		/// Gets or sets the <see cref="byte"/> with the specified name.
		/// </summary>
		/// <param name="name">The name.</param>
		/// <returns>System.Nullable&lt;System.Byte&gt;[].</returns>
#nullable enable
		byte[]? this[string name] { get; set; }
		/// <summary>
		/// Gets the pinned references.
		/// </summary>
		/// <value>The pinned references.</value>
		Dictionary<string, Tuple<GCHandle, GCHandle>> PinnedReferences { get; }
		/// <summary>
		/// Gets the cache.
		/// </summary>
		/// <value>The cache.</value>
		Dictionary<string, Tuple<MemoryMappedFile, MemoryMappedViewAccessor, int>> Cache { get; }
	}
}