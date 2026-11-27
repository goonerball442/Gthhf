using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

[DefaultMember("Item")]
public class FastList<T>
{
	public delegate int CompareFunc(T left, T right);

	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__25 : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		public FastList<T> _003C_003E4__this;

		private int _003Ci_003E5__2;

		private T System_002ECollections_002EGeneric_002EIEnumerator_003CT_003E_002ECurrent
		{
			[DebuggerHidden]
			get
			{
				return default(T);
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
		public _003CGetEnumerator_003Ed__25(int _003C_003E1__state)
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

	public T[] array;

	public int size;

	public int Count
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public T Item
	{
		get
		{
			return default(T);
		}
		set
		{
		}
	}

	public FastList()
	{
	}

	public FastList(int size)
	{
	}

	public void Add(T item)
	{
	}

	public void AddUnique(T item)
	{
	}

	public void AddRange(IEnumerable<T> items)
	{
	}

	public void Insert(int index, T item)
	{
	}

	public bool Remove(T item)
	{
		return false;
	}

	public void RemoveAt(int index)
	{
	}

	public bool RemoveFast(T item)
	{
		return false;
	}

	public void RemoveAtFast(int index)
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public T Pop()
	{
		return default(T);
	}

	public T[] ToArray()
	{
		return null;
	}

	public void Sort(CompareFunc comparer)
	{
	}

	public void InsertionSort(CompareFunc comparer)
	{
	}

	[IteratorStateMachine(typeof(FastList<>._003CGetEnumerator_003Ed__25))]
	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	public T Find(Predicate<T> match)
	{
		return default(T);
	}

	private void Allocate()
	{
	}

	private void Trim()
	{
	}

	public void Clear()
	{
	}

	public void Release()
	{
	}
}
