using System;
using System.Collections.Generic;
using PowerCache.Logic;

namespace PowerCache.Abstractions {
	/// <summary>
	/// Interface IOrchestrator
	/// </summary>
	public interface IOrchestrator: IDisposable {
		/// <summary>
		/// Gets or sets the interval.
		/// </summary>
		/// <value>The interval.</value>
		double Interval { get; set; }

		/// <summary>
		/// Gets the cache MGR.
		/// </summary>
		/// <value>The cache MGR.</value>
#nullable enable
		ICacheManager? CacheMgr { get; }

		/// <summary>
		/// Adds the item to cache.
		/// </summary>
		/// <param name="item">The item.</param>
#nullable enable
		void AddItemToCache(CacheItem? item);

		/// <summary>
		/// Gets or sets the work items.
		/// </summary>
		/// <value>The work items.</value>
		Dictionary<string, CacheItem> WorkItems { get; }
	}
}
