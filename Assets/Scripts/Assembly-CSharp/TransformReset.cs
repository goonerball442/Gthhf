using UnityEngine;

public class TransformReset : MonoBehaviour
{
	private struct OriginalGameObjectTransform
	{
		private Transform _thisTransform;

		private Vector3 _thisPosition;

		private Quaternion _thisRotation;

		public Transform thisTransform
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Vector3 thisPosition
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		public Quaternion thisRotation
		{
			get
			{
				return default(Quaternion);
			}
			set
			{
			}
		}

		public OriginalGameObjectTransform(Transform constructionTransform)
		{
		}
	}

	private OriginalGameObjectTransform[] transformList;

	private OriginalGameObjectTransform[] tempTransformList;

	private void Awake()
	{
	}

	public void ReturnTransforms()
	{
	}

	public void SetScale(float ratio)
	{
	}

	public void ResetTransforms()
	{
	}
}
