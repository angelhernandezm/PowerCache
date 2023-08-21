using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerCache.Common;

namespace PowerCache.Logic {
	public class CacheItem {
		/// <summary>
		/// Gets or sets the name.
		/// </summary>
		/// <value>The name.</value>
#nullable enable
		public string? Name {
			get; set;
		}

		/// <summary>
		/// Gets or sets the created on.
		/// </summary>
		/// <value>The created on.</value>
		public DateTime? CreatedOn {
			get; set;
		} = DateTime.Now;

		/// <summary>
		/// Gets or sets the interval.
		/// </summary>
		/// <value>The interval.</value>
		public double Interval {
			get;
			set;
		} = Constants.DefaultInterval;

		/// <summary>
		/// Gets or sets the next refresh.
		/// </summary>
		/// <value>The next refresh.</value>
		public DateTime? NextRefresh {
			get;
			set;
		} = DateTime.Now;

		/// <summary>
		/// Gets or sets the refresh function.
		/// </summary>
		/// <value>The refresh function.</value>
		public Func<byte[]?>? RefreshFunction {
			get; set;
		}

		/// <summary>
		/// Gets or sets the data.
		/// </summary>
		/// <value>The data.</value>
		public byte[]? Data {
			get;
			set;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="CacheItem"/> class.
		/// </summary>
		public CacheItem() {
			
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="CacheItem"/> class.
		/// </summary>
		/// <param name="name">The name.</param>
		/// <param name="interval">The interval.</param>
		/// <param name="refreshFunction">The refresh function.</param>
		public CacheItem(string name, double interval, Func<byte[]?> refreshFunction): this() {
			Name = name;
			Interval = interval;
			RefreshFunction = refreshFunction;
			NextRefresh = NextRefresh?.AddMilliseconds(Interval);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="CacheItem"/> class.
		/// </summary>
		/// <param name="name">The name.</param>
		/// <param name="refreshFunction">The refresh function.</param>
		public CacheItem(string name, Func<byte[]?> refreshFunction) : this() {
			Name = name;
			RefreshFunction = refreshFunction;
			NextRefresh = NextRefresh?.AddMilliseconds(Interval);
		}

		/// <summary>
		/// Returns true if ... is valid.
		/// </summary>
		/// <value><c>true</c> if this instance is valid; otherwise, <c>false</c>.</value>
		public bool IsValid => !string.IsNullOrEmpty(Name) && CreatedOn.HasValue &&
		                       NextRefresh.HasValue && Interval > 0 && (RefreshFunction != null || Data?.Length > 0);

		/// <summary>
		/// Updates the next refresh.
		/// </summary>
		public void UpdateNextRefresh() {
			NextRefresh = NextRefresh?.AddMilliseconds(Interval);
		}
	}
}
