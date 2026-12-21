using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class LocalPlayerPointsDisplay : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI pointText;


    void Start()
    {
        pointText.text = "0";
        StartCoroutine(WaitForPointsManager());
    }

    IEnumerator WaitForPointsManager()
    {
        yield return new WaitUntil(() => NetworkedPointsManager.Instance != null);
        NetworkedPointsManager.Instance.OnPlayerPointsUpdated += OnPlayerPointsUpdated;
    }

    void OnDisable()
    {
        NetworkedPointsManager.Instance.OnPlayerPointsUpdated -= OnPlayerPointsUpdated;
    }

    private void OnPlayerPointsUpdated(ulong playerID, int points)
    {
        if(playerID == NetworkManager.Singleton.LocalClientId)
            pointText.text = points.ToString();
    }
}
