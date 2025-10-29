using Unity.Netcode;
using UnityEngine;

public class Food : NetworkBehaviour
{
    public GameObject prefab;

    private Color[] foodColors = new Color[]
    {
        Color.red,      // Color 1
        Color.magenta,    // Color 2
        Color.blue      // Color 3
    };
    
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        
        // Only the server assigns the color
        if (IsServer)
        {
            AssignRandomColor();
        }
    }

    private void AssignRandomColor()
    {
        // Pick a random color from the array
        int randomIndex = Random.Range(0, foodColors.Length);
        Color chosenColor = foodColors[randomIndex];
        
        // Apply the color to the food's sprite renderer
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = chosenColor;
        }
    }

    public void SpawnFood()
    {
        if (!NetworkObject.IsSpawned)
        {
            NetworkObject.Spawn(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("Player")) return;

        if (!NetworkManager.Singleton.IsServer) return;

        if (col.TryGetComponent<PlayerLength>(out PlayerLength playerLength))
        {
            playerLength.AddLength();
            if (NetworkObject.IsSpawned)
                NetworkObject.Despawn();
        }
        else if (col.TryGetComponent(out Tail tail))
        {
            tail.networkedOwner.GetComponent<PlayerLength>().AddLength();
            if (NetworkObject.IsSpawned)
                NetworkObjectPool.Singleton.ReturnNetworkObject(NetworkObject, prefab);
                NetworkObject.Despawn();
        }
    }
}

