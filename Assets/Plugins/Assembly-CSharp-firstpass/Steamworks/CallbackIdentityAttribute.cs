using System;
using System.Runtime.CompilerServices;

namespace Steamworks
{
	[AttributeUsage(AttributeTargets.Struct, AllowMultiple = false)]
	internal class CallbackIdentityAttribute : Attribute
	{
		public int Identity
		{
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public CallbackIdentityAttribute(int callbackNum)
		{
		}
	}
}
