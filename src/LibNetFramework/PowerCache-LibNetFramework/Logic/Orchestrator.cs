using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PowerCache.Abstractions;
using PowerCache.Common;
using Timer = System.Timers.Timer;

namespace PowerCache.Logic {
	/// <summary>
	/// Class Orchestrator.
	/// Implements the <see cref="IOrchestrator" />
	/// </summary>
	/// <seealso cref="IOrchestrator" />
	public class Orchestrator : IOrchestrator {
		/// <summary>
		/// The is disposed
		/// </summary>
		private bool _isDisposed;

		/// <summary>
		/// The self
		/// </summary>
#nullable enable
		private static IOrchestrator? _self;

		/// <summary>
		/// The runner timer
		/// </summary>
		private readonly Timer _runnerTimer = new(Constants.DefaultInterval);

		/// <summary>
		/// The work items
		/// </summary>
		public Dictionary<string, CacheItem> WorkItems => _pendingWorkItems;

		/// <summary>
		/// The pending work items
		/// </summary>
		private static readonly Dictionary<string, CacheItem> _pendingWorkItems = new();

		/// <summary>
		/// Gets or sets the interval.
		/// </summary>
		/// <value>The interval.</value>
		public double Interval {
			get {
				return _runnerTimer.Interval;
			}
			set {
				_runnerTimer.Stop();
				_runnerTimer.Interval = value;
				_runnerTimer.Start();
			}
		}

		/// <summary>
		/// Gets the cache MGR.
		/// </summary>
		/// <value>The cache MGR.</value>
#nullable enable
		public ICacheManager? CacheMgr {
			get;
		} = CacheManager.CreateOrRetrieveExisting();

		/// <summary>
		/// Gets the current.
		/// </summary>
		/// <value>The current.</value>
		public static IOrchestrator Current {
			get {
				return _self ??= new Orchestrator();
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="Orchestrator"/> class.
		/// </summary>
		protected Orchestrator() {
			_runnerTimer.Elapsed += async (a, b) => {
				_runnerTimer.Enabled = false;
				await CheckForPendingWorkItems();
				_runnerTimer.Enabled = true;
			};

			_runnerTimer.Start();
		}

		/// <summary>
		/// Adds the item to cache.
		/// </summary>
		/// <param name="item">The item.</param>
#nullable enable
		public void AddItemToCache(CacheItem? item) {
			if ((bool)item?.IsValid! && !WorkItems.ContainsKey(item.Name!)) {
				this.SafelyRunCallback(() => {
					item.Data = item.RefreshFunction!.Invoke();
					CacheMgr![item.Name!] = item.Data;
					WorkItems.Add(item.Name!, item);
				});
			}
		}

		/// <summary>
		/// Checks for pending work items.
		/// </summary>
		/// <returns>Task.</returns>
		private Task CheckForPendingWorkItems() {
			return Task.Run(async () => {
				var wi = await GetPendingWorkItems();

				wi?.ForEach(r => {
					r.SafelyRunCallback(() => {
						r.Data = r.RefreshFunction!.Invoke();
						CacheMgr![r.Name!] = r.Data;
						var updated = WorkItems[r.Name!];
						updated.UpdateNextRefresh();
						WorkItems[r.Name!] = updated;
					});
				});
			});
		}

		/// <summary>
		/// Gets the pending work items.
		/// </summary>
		/// <returns>Task&lt;IEnumerable&lt;CacheItem&gt;&gt;.</returns>
		private Task<List<CacheItem>?> GetPendingWorkItems() {
			return Task.Run(() => {
				var now = DateTime.Now;
				var wi = WorkItems.Where(r => r.Value.IsValid &&
												  now.Subtract(r.Value.NextRefresh!.Value).Seconds <= 30)?
												  .Select(r => r.Value).ToList();

				return wi;
			});
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources.
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		protected virtual void Dispose(bool disposing) {
			if (!_isDisposed) {
				if (disposing) {
					_runnerTimer?.Stop();
					_runnerTimer?.Dispose();
					CacheMgr?.Dispose();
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