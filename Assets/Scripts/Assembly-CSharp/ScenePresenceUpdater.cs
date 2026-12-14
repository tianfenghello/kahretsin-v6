using Lachee.Discord;
using UnityEngine;

public class ScenePresenceUpdater : MonoBehaviour
{
	[SerializeField]
	private string newDetails = "";

	[SerializeField]
	private string newState = "";

	private void Start()
	{
		if (DiscordManager.current != null)
		{
			DiscordManager.current.UpdateDetails(newDetails);
			DiscordManager.current.UpdateState(newState);
		}
	}
}
