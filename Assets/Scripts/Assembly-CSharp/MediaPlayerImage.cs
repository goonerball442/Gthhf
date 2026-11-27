using UnityEngine;
using UnityEngine.UI;

public class MediaPlayerImage : Image
{
	public enum ButtonType
	{
		Play = 0,
		Pause = 1,
		FastForward = 2,
		Rewind = 3,
		SkipForward = 4,
		SkipBack = 5,
		Stop = 6
	}

	[SerializeField]
	private ButtonType m_ButtonType;

	public ButtonType buttonType
	{
		get
		{
			return default(ButtonType);
		}
		set
		{
		}
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
	}
}
