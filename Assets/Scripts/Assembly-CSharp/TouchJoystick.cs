using UnityEngine;

public class TouchJoystick : MonoBehaviour
{
	public static bool Active;

	public static Vector2 Value;

	private Canvas canvas;

	private RectTransform padRect;

	private int activeTouchId = -1;

	private const float PadSize = 260f;

	private const float PadOffsetX = 190f;

	private const float PadOffsetY = 210f;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Bootstrap()
	{
		GameObject gameObject = new GameObject("TouchJoystick");
		Object.DontDestroyOnLoad(gameObject);
		gameObject.AddComponent<TouchJoystick>();
	}

	private void Awake()
	{
		BuildUI();
	}

	private static Sprite MakePadSprite()
	{
		int num = 256;
		Texture2D texture2D = new Texture2D(num, num, TextureFormat.RGBA32, false);
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				bool flag = i < 4 || j < 4 || i > num - 5 || j > num - 5;
				bool flag2 = Mathf.Abs(i - j) < 3 || Mathf.Abs(i + j - num) < 3;
				bool flag3 = Mathf.Abs(i - num / 2) < 3 || Mathf.Abs(j - num / 2) < 3;
				if (flag)
				{
					texture2D.SetPixel(i, j, new Color(1f, 1f, 1f, 0.85f));
				}
				else if (flag2 || flag3)
				{
					texture2D.SetPixel(i, j, new Color(1f, 1f, 1f, 0.22f));
				}
				else
				{
					texture2D.SetPixel(i, j, new Color(0f, 0f, 0f, 0.28f));
				}
			}
		}
		texture2D.Apply();
		return Sprite.Create(texture2D, new Rect(0f, 0f, num, num), new Vector2(0.5f, 0.5f), 100f);
	}

	private static Sprite MakeKnobSprite()
	{
		int num = 128;
		Texture2D texture2D = new Texture2D(num, num, TextureFormat.RGBA32, false);
		float num2 = num / 2;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				float num3 = Mathf.Sqrt((i - num2) * (i - num2) + (j - num2) * (j - num2));
				if (num3 < num2 - 4f)
				{
					texture2D.SetPixel(i, j, new Color(1f, 1f, 1f, 0.55f));
				}
				else if (num3 < num2 - 1f)
				{
					texture2D.SetPixel(i, j, new Color(1f, 1f, 1f, 0.85f));
				}
				else
				{
					texture2D.SetPixel(i, j, new Color(1f, 1f, 1f, 0f));
				}
			}
		}
		texture2D.Apply();
		return Sprite.Create(texture2D, new Rect(0f, 0f, num, num), new Vector2(0.5f, 0.5f), 100f);
	}

	private void BuildUI()
	{
		GameObject gameObject = new GameObject("JoystickCanvas");
		gameObject.transform.SetParent(base.transform, false);
		canvas = gameObject.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 500;
		UnityEngine.UI.CanvasScaler canvasScaler = gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();
		canvasScaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
		canvasScaler.referenceResolution = new Vector2(1920f, 1080f);
		canvasScaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
		canvasScaler.matchWidthOrHeight = 0.5f;
		gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();

		GameObject gameObject2 = new GameObject("Pad");
		gameObject2.transform.SetParent(gameObject.transform, false);
		UnityEngine.UI.Image image = gameObject2.AddComponent<UnityEngine.UI.Image>();
		image.sprite = MakePadSprite();
		image.type = UnityEngine.UI.Image.Type.Simple;
		image.raycastTarget = false;
		padRect = gameObject2.GetComponent<RectTransform>();
		padRect.anchorMin = Vector2.zero;
		padRect.anchorMax = Vector2.zero;
		padRect.pivot = new Vector2(0.5f, 0.5f);
		padRect.sizeDelta = new Vector2(PadSize, PadSize);
		padRect.anchoredPosition = new Vector2(PadOffsetX, PadOffsetY);

		GameObject gameObject3 = new GameObject("Knob");
		gameObject3.transform.SetParent(gameObject2.transform, false);
		UnityEngine.UI.Image image2 = gameObject3.AddComponent<UnityEngine.UI.Image>();
		image2.sprite = MakeKnobSprite();
		image2.raycastTarget = false;
		RectTransform component = gameObject3.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0.5f, 0.5f);
		component.anchorMax = new Vector2(0.5f, 0.5f);
		component.pivot = new Vector2(0.5f, 0.5f);
		component.sizeDelta = new Vector2(96f, 96f);
		component.anchoredPosition = Vector2.zero;
	}

	private void Update()
	{
		Vector2 zero = Vector2.zero;
		bool flag = false;
		int i = 0;
		while (i < Input.touchCount)
		{
			Touch touch = Input.GetTouch(i);
			Vector2 localPoint;
			bool flag2 = RectTransformUtility.ScreenPointToLocalPointInRectangle(padRect, touch.position, null, out localPoint);
			bool flag3 = flag2 && Mathf.Abs(localPoint.x) <= PadSize * 0.5f && Mathf.Abs(localPoint.y) <= PadSize * 0.5f;
			if (touch.phase == TouchPhase.Began && activeTouchId == -1 && flag3)
			{
				activeTouchId = touch.fingerId;
			}
			if (touch.fingerId != activeTouchId)
			{
				i++;
				continue;
			}
			if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
			{
				activeTouchId = -1;
			}
			else
			{
				flag = true;
				Vector2 vector = localPoint / (PadSize * 0.5f);
				zero = new Vector2(Mathf.Clamp(vector.x, -1f, 1f), Mathf.Clamp(vector.y, -1f, 1f));
			}
			i++;
		}
		if (!flag)
		{
			activeTouchId = -1;
			zero = Vector2.zero;
		}
		if (zero.sqrMagnitude < 0.04f)
		{
			zero = Vector2.zero;
		}
		else
		{
			if (Mathf.Abs(zero.x) > Mathf.Abs(zero.y))
			{
				zero = new Vector2(Mathf.Sign(zero.x), 0f);
			}
			else
			{
				zero = new Vector2(0f, Mathf.Sign(zero.y));
			}
		}
		Value = zero;
		Active = zero != Vector2.zero;
	}
}