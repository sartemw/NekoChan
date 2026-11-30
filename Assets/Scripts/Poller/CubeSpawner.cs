using UnityEngine;

namespace Poller
{
	public class CubeSpawner : MonoBehaviour {

		ObjectPooler objectPooler;

		void Start () {
			objectPooler = ObjectPooler.Instance;
		}

		private void FixedUpdate()
		{
			objectPooler.SpawnFromPool("Cube", transform.position, Quaternion.identity);
		}

	}
}
