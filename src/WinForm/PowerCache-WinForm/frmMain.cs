using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PowerCache.Abstractions;
using PowerCache_Win;
using PowerCache.Logic;

namespace PowerCache_WinForm {
	public partial class frmMain : Form {
		/// <summary>
		/// The orchestrator
		/// </summary>
		IOrchestrator _orchestrator = PowerCache.Logic.Orchestrator.Current;

		public frmMain() {
			InitializeComponent();
		}

		private void btnFetchCrmData_Click(object sender, EventArgs e) {
			_orchestrator.AddItemToCache(new CacheItem("DynamicsData", 20000, DynamicsData.GetAllActivities));
			var bytes = _orchestrator.CacheMgr["DynamicsData"];
		}


		private void btnFetchSQLData_Click(object sender, EventArgs e) {
			_orchestrator.AddItemToCache(new CacheItem("SQLData", 30000, SQLData.GetAllCustomers));
			var bytes = _orchestrator.CacheMgr["SQLData"];

		}

	}
}
