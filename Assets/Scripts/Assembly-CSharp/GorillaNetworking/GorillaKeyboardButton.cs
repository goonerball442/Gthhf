using UnityEngine;

namespace GorillaNetworking
{
	public class GorillaKeyboardButton : GorillaTriggerBox
	{
		public string characterString;

		public GorillaComputer computer;

		public float pressTime;

		public bool functionKey;

		public bool testClick;

		public bool repeatTestClick;

		public float repeatCooldown;

		private float lastTestClick;

		private void Start()
		{
		}

		public new void Update()
		{
		}

		private void OnTriggerEnter(Collider collider)
		{
		}
	}
}
