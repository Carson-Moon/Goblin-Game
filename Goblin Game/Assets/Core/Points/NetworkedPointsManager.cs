using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class NetworkedPointsManager : NetworkBehaviour
{
    public static NetworkedPointsManager Instance {get; private set;}

    private Dictionary<ulong, int> playerPoints = new();

    public event Action<ulong, int> OnPlayerPointsUpdated;


    void Awake()
    {
        if(Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

        playerPoints.Clear();
    }

    [ServerRpc(RequireOwnership = false)]
    public void UpdatePlayerPointsServerRpc(ulong playerID, int pointsToAdd)
    {
        UpdatePlayerPointsClientRpc(playerID, pointsToAdd);
    }

    [ClientRpc]
    private void UpdatePlayerPointsClientRpc(ulong playerID, int pointsToAdd)
    {
        if(playerPoints.ContainsKey(playerID))
            playerPoints[playerID] += pointsToAdd;
        else
            playerPoints.Add(playerID, pointsToAdd);

        OnPlayerPointsUpdated?.Invoke(playerID, playerPoints[playerID]);
    }
}
