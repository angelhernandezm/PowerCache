using System;
using Newtonsoft.Json;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text;

namespace PowerCache_WinForm {
	internal class SQLData {
		/// <summary>
		/// Gets all customers.
		/// </summary>
		/// <returns>System.Byte[].</returns>
#nullable enable
		public static byte[] GetAllCustomers() {
			var ds = new DataSet();
			byte[]? retval = null;
			var sw = new Stopwatch();
			sw.Start();

			try {
				using var conn = new SqlConnection(@"Server=testdbserverangelh.database.windows.net,1433;User ID=;Password=;Initial Catalog=testdb;");
				using var cmd = new SqlCommand("SELECT * FROM dbo.Customers", conn);
				using var adapter = new SqlDataAdapter(cmd);
				adapter.Fill(ds);
				var json = JsonConvert.SerializeObject(ds.Tables[0].Rows);
				retval = Encoding.UTF8.GetBytes(json);
				sw.Stop();
				var executionTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", sw.Elapsed.Hours, sw.Elapsed.Minutes, sw.Elapsed.Seconds, sw.Elapsed.Milliseconds / 10);
				Debug.WriteLine($"NON-CACHED ===> SQLData.GetAllCustomers() took {executionTime}");

			} catch(Exception ex) {
				Debug.WriteLine(ex.Message);
			}
			

			return retval;
		}
	}
}
