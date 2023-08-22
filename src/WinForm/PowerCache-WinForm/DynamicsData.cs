using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Tooling.Connector;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;

namespace PowerCache_Win {
	internal class DynamicsData {
#nullable enable
		public static byte[] GetAllActivities() {
			byte[]? retval = null;
			var sw = new Stopwatch();
			sw.Start();
			using var client = new CrmServiceClient("AuthType=Office365;Url=https://angelrnd.crm.dynamics.com;Username=me@angelhernandezm.com");

			var query = @"<fetch version='1.0'   output-format='xml-platform'   mapping='logical'  >
						  <entity name='activitypointer'  >
						    <attribute name='subject'   />
						    <order attribute='scheduledend'   descending='false'   />
						    <attribute name='ownerid'   />
						    <attribute name='prioritycode'   />
						    <attribute name='regardingobjectid'   />
						    <attribute name='activitytypecode'   />
						    <attribute name='statecode'   />
						    <attribute name='scheduledstart'   />
						    <attribute name='scheduledend'   />
						    <attribute name='activityid'   />
						    <attribute name='instancetypecode'   />
						    <attribute name='community'   />
						    <attribute name='senton'   />
						    <attribute name='statuscode'   />
						    <filter type='and'  >
						      <condition attribute='isregularactivity'  operator='eq'   value='1'   />
						    </filter>
						    <link-entity alias='activitypointerowningusersystemusersystemuserid'   name='systemuser'   from='systemuserid'   to='owninguser'   link-type='outer'   visible='false'  >
						      <attribute name='internalemailaddress'   />
						    </link-entity>
						    <link-entity name='email'   from='activityid'   to='activityid'   alias='email_engagement'   link-type='outer'   visible='false'  >
						      <attribute name='isemailfollowed'   />
						      <attribute name='lastopenedtime'   />
						      <attribute name='delayedemailsendtime'   />
						    </link-entity>
						  </entity>
						</fetch>";

			var fetchquery = new FetchExpression(query);
			var results = client.RetrieveMultiple(fetchquery);
			var json = JsonConvert.SerializeObject(results);
			retval = Encoding.UTF8.GetBytes(json);
			sw.Stop();
			var executionTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", sw.Elapsed.Hours, sw.Elapsed.Minutes, sw.Elapsed.Seconds, sw.Elapsed.Milliseconds / 10);
			Debug.WriteLine($"NON-CACHED ===> DynamicsData.GetAllActivities() took {executionTime}");

			return retval;

		}

	}
}
