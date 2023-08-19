using System.Text;
using PowerCache.Logic;

namespace PowerCache_Tests {
	/// <summary>
	/// Defines test class CacheTests.
	/// </summary>
	[TestClass]
	public class CacheTests {
		/// <summary>
		/// Defines the test method AddItemsToCache.
		/// </summary>
		[TestMethod]
		public void AddItemsToCache() {
			var cachesToCreate = Enumerable.Range(1, 20).Select(r => r * 1).ToList();
			var cache = CacheManager.CreateOrRetrieveExisting();
			var data = Encoding.UTF8.GetBytes("Hello, World!");

			cachesToCreate.ForEach(r => {
				var cacheName = $"testCache{r}";
				cache[cacheName] = data;
				Assert.IsTrue(cache.Cache.ContainsKey(cacheName));
				Assert.IsTrue(cache.PinnedReferences.ContainsKey(cacheName));
				Assert.IsTrue(cache.Cache[cacheName].Item3 == data.Length);
			});
		}

		/// <summary>
		/// Defines the test method AddItemsThroughOrchestrator.
		/// </summary>
		[TestMethod]
		public void AddItemsThroughOrchestrator() {
			byte[]? data = null;
			Orchestrator.Current.AddItemToCache(new CacheItem("testCacheAddingItems", () => (data = Encoding.UTF8.GetBytes("Hello, World!"))));
			var cache = Orchestrator.Current.CacheMgr!.Cache["testCacheAddingItems"];
			Assert.IsTrue(Orchestrator.Current.CacheMgr!.Cache.ContainsKey("testCacheAddingItems"));
			Assert.IsTrue(cache.Item3 == data?.Length);
		}


		[TestMethod]
		public void AddRefreshableItemsThroughOrchestrator() {
			byte[]? data = null;
			var ci = new CacheItem("testCacheAddingRefreshableItems", 3000, () => (data = Encoding.UTF8.GetBytes("Hello, World!")));
			Orchestrator.Current.Interval = 1500;
			Orchestrator.Current.AddItemToCache(ci);
			var cache = Orchestrator.Current.CacheMgr!.Cache["testCacheAddingRefreshableItems"];
			var current = Orchestrator.Current.WorkItems[ci.Name!].NextRefresh;
			Assert.IsTrue(Orchestrator.Current.CacheMgr!.Cache.ContainsKey("testCacheAddingRefreshableItems"));
			Assert.IsTrue(cache.Item3 == data?.Length);
			Thread.Sleep(5000);
			var updated = Orchestrator.Current.WorkItems[ci.Name!].NextRefresh;
			Assert.IsTrue(updated > current);
		}
	}
}