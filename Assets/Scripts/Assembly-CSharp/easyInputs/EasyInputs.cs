using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.XR;

namespace easyInputs
{
	public static class EasyInputs
	{
		[CompilerGenerated]
		private sealed class _003CVibration_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public EasyHand hand;

			public float amplitude;

			public float duration;

			private float _003CstartTime_003E5__2;

			private uint _003Cchannel_003E5__3;

			private InputDevice _003Cdevice_003E5__4;

			private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CVibration_003Ed__17(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			private void System_002EIDisposable_002EDispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			[DebuggerHidden]
			private void System_002ECollections_002EIEnumerator_002EReset()
			{
			}
		}

		public static bool GetGripButtonDown(EasyHand easyHand)
		{
			return false;
		}

		public static bool GetTriggerButtonDown(EasyHand easyHand)
		{
			return false;
		}

		public static bool GetTriggerButtonTouched(EasyHand easyHand)
		{
			return false;
		}

		public static float GetGripButtonFloat(EasyHand easyHand)
		{
			return 0f;
		}

		public static float GetTriggerButtonFloat(EasyHand easyHand)
		{
			return 0f;
		}

		public static bool GetPrimaryButtonDown(EasyHand easyHand)
		{
			return false;
		}

		public static bool GetPrimaryButtonTouched(EasyHand easyHand)
		{
			return false;
		}

		public static bool GetSecondaryButtonDown(EasyHand easyHand)
		{
			return false;
		}

		public static bool GetSecondaryButtonTouched(EasyHand easyHand)
		{
			return false;
		}

		public static bool GetThumbStickButtonDown(EasyHand easyHand)
		{
			return false;
		}

		public static bool GetThumbStickButtonTouched(EasyHand easyHand)
		{
			return false;
		}

		public static Vector2 GetThumbStick2DAxis(EasyHand easyHand)
		{
			return default(Vector2);
		}

		public static Vector3 GetDeviceVelocity(EasyHand easyHand)
		{
			return default(Vector3);
		}

		private static bool GetInputBool(EasyHand hand, InputFeatureUsage<bool> usage, out bool value)
		{
			value = default(bool);
			return false;
		}

		private static float GetInputFloat(EasyHand hand, InputFeatureUsage<float> usage, out float value)
		{
			value = default(float);
			return 0f;
		}

		private static Vector2 GetInputVector2(EasyHand hand, InputFeatureUsage<Vector2> usage, out Vector2 value)
		{
			value = default(Vector2);
			return default(Vector2);
		}

		private static Vector3 GetInputVector3(EasyHand hand, InputFeatureUsage<Vector3> usage, out Vector3 value)
		{
			value = default(Vector3);
			return default(Vector3);
		}

		[IteratorStateMachine(typeof(_003CVibration_003Ed__17))]
		public static IEnumerator Vibration(EasyHand hand, float amplitude, float duration)
		{
			return null;
		}
	}
}
