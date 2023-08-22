using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Runtime.InteropServices;
using PowerCache.Abstractions;
using PowerCache.Common;
using System.Diagnostics;

namespace PowerCache.Logic {
	/// <summary>
	/// Class CacheManager.
	/// Implements the <see cref="ICacheManager" />
	/// </summary>
	/// <seealso cref="ICacheManager" />
	public class CacheManager : ICacheManager {
		/// <summary>
		/// The is disposed
		/// </summary>
		private bool _isDisposed;
		/// <summary>
		/// The self
		/// </summary>
#nullable enable
		private static ICacheManager? _self;
		/// <summary>
		/// Gets the cache identifier.
		/// </summary>
		/// <value>The cache identifier.</value>
		public Guid CacheId { get; } = Guid.NewGuid();
		/// <summary>
		/// Gets the pinned references.
		/// </summary>
		/// <value>The pinned references.</value>
		public Dictionary<string, Tuple<GCHandle, GCHandle>> PinnedReferences => _pinnedRefs;
		/// <summary>
		/// The pinned refs
		/// </summary>
		private static readonly Dictionary<string, Tuple<GCHandle, GCHandle>> _pinnedRefs = new();
		/// <summary>
		/// Gets the cache.
		/// </summary>
		/// <value>The cache.</value>
		public Dictionary<string, Tuple<MemoryMappedFile, MemoryMappedViewAccessor, int>> Cache => _cache;
		/// <summary>
		/// The cache
		/// </summary>
		private static readonly Dictionary<string, Tuple<MemoryMappedFile, MemoryMappedViewAccessor, int>> _cache = new();

		/// <summary>
		/// Creates the or retrieve existing.
		/// </summary>
		/// <returns>ICacheManager.</returns>
		public static ICacheManager CreateOrRetrieveExisting() {
			return _self ??= new CacheManager();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="CacheManager"/> class.
		/// </summary>
		protected CacheManager() {

		}

		/// <summary>
		/// Gets or sets the <see cref="byte"/> with the specified name.
		/// </summary>
		/// <param name="name">The name.</param>
		/// <returns>System.Nullable&lt;System.Byte&gt;[].</returns>
#nullable enable
		public byte[]? this[string name] {
			get {
				byte[]? retval = null;

				if (Cache.ContainsKey(name)) {
					var sw = new Stopwatch();
					sw.Start();
					var (mmf, accessor, read) = Cache[name];
					retval = new byte[read];
					accessor.ReadArray(0, retval, 0, read);
					sw.Stop();
					var executionTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", sw.Elapsed.Hours, sw.Elapsed.Minutes, sw.Elapsed.Seconds, sw.Elapsed.Milliseconds / 10);
					Debug.WriteLine($"CACHED ===> Retrieving from {name} cache took {executionTime}");
				}

				return retval;
			}

			set {
				if (!string.IsNullOrEmpty(name) && value?.Length > 0) {
					if (Cache.ContainsKey(name)) {
						var (mmf, accessor, read) = Cache[name];
						accessor.WriteArray(0, value, 0, value.Length);
					} else {
						var mmf = MemoryMappedFile.CreateNew(name, value.Length);
						var accessor = mmf.CreateViewAccessor();
						accessor.WriteArray(0, value, 0, value.Length);
						PinnedReferences.Add(name, new Tuple<GCHandle, GCHandle>(GCHandle.Alloc(mmf), GCHandle.Alloc(accessor)));
						Cache.Add(name, new Tuple<MemoryMappedFile, MemoryMappedViewAccessor, int>(mmf, accessor, value.Length));
					}
				}

			}
		}

		/// <summary>
		/// Deletes the cache.
		/// </summary>
		/// <param name="name">The name.</param>
		public void DeleteCache(string name) {
			this.SafelyRunCallback(() => {
				if (Cache.ContainsKey(name)) {
					var (mmf, accessor, read) = Cache[name];
					accessor.Dispose();
					mmf.Dispose();
					Cache.Remove(name);
					PinnedReferences[name].GcHandleDispose();
					PinnedReferences.Remove(name);
				}
			});
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources.
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		protected virtual void Dispose(bool disposing) {
			if (!_isDisposed) {
				if (disposing) {
					var caches = Cache.Keys.ToList();
					caches.ForEach(DeleteCache);
				}

				_isDisposed = true;
			}
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		public void Dispose() {
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
	}
}