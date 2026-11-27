using GorillaLocomotion;
using Photon.Pun;
using UnityEngine;

namespace WristMenu
{
	internal class MenuPatch : MonoBehaviour
	{
		private static float timeSinceLastChange;

		private static float myVarY1;

		private static float myVarY2;

		private static bool gain;

		private static bool less;

		private static bool reset;

		private static bool fastr;

		private static bool speed1;

		private static float gainSpeed;

		private static bool down;

		private static bool no;

		private static bool yes;

		private static bool first;

		private static GameObject rightBall;

		private static GameObject leftBall;

		private static Vector3 rightOffset;

		private static Vector3 leftOffset;

		private static bool wait;

		private static bool invert;

		private static string[] buttons;

		private static bool?[] buttonsActive;

		private static bool gripDown;

		private static GameObject menu;

		private static GameObject canvasObj;

		private static GameObject referance;

		public static int framePressCooldown;

		private static bool verified;

		private static GameObject pointer;

		private static bool gravityToggled;

		private static bool flying;

		private static int btnCooldown;

		private static float? maxJumpSpeed;

		private static object index;

		public static int BlueMaterial;

		public static int LavaMaterial;

		public static int RockMaterial;

		public static int DefaultMaterial;

		public static int Redmaterial;

		public static int self;

		private static void Prefix(Player __instance)
		{
		}

		private static bool CheckVerify()
		{
			return false;
		}

		private static void AddButton(float offset, string text)
		{
		}

		public static void Draw()
		{
		}

		public static void Toggle(string relatedText)
		{
		}

		[PunRPC]
		private static void SetMat(int index)
		{
		}
	}
}
