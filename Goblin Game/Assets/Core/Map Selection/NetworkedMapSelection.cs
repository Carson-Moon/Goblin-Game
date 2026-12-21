using System;
using Unity.Netcode;
using UnityEngine;

public class NetworkedMapSelection : NetworkBehaviour
{
    [SerializeField] MapSelectionManager mapSelectionManager;


    public void StartMapSelectionServer(Action<MapOption> onSelected)
    {
        mapSelectionManager.Show();
        mapSelectionManager.OnMapSelectionLockedIn += onSelected;
    }

    // [ClientRpc]
    // private void StartMapSelectionClientRpc()
    // {

    // }

    // [ServerRpc(RequireOwnership = false)]
    // private void SendMyMapSelectionServerRpc(ulong playerID, )
    // {

    // }
}
