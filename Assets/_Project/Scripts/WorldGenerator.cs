using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [Header("Prefab config")]
    public GameObject TilePrefab;
    public float TileSize = 300f;

    [Header("Vision radius")]
    public float MaxViewDistance = 1500f;
    public float SafetyRadius = 600f;

    [Header("Player ref")]
    public Transform PlayerTransform;

    private Dictionary<Vector2Int, GameObject> _activeTiles = new Dictionary<Vector2Int, GameObject>();
    private Vector2Int _currentGridPos = new Vector2Int(999, 999);
    private Vector3 _lastForwardDirection;

    void Update()
    {
        if (PlayerTransform == null || TilePrefab == null) return;

        // Calculate the grid cell of the 300x300m grid where the plane is located
        int currentX = Mathf.RoundToInt(PlayerTransform.position.x / TileSize);
        int currentZ = Mathf.RoundToInt(PlayerTransform.position.z / TileSize);
        Vector2Int playerGridPos = new Vector2Int(currentX, currentZ);

        UpdateMapWithFrustum(playerGridPos);
    }

    void UpdateMapWithFrustum(Vector2Int playerGridPos)
    {
        HashSet<Vector2Int> visibleCoords = new HashSet<Vector2Int>();

        // Escaneamos una cuadrícula de bloques alrededor del jugador lo suficientemente grande 
        // para cubrir el rango de visión máximo (un radio de 5 bloques a la redonda)
        int checkRange = Mathf.CeilToInt(MaxViewDistance / TileSize) + 1;

        Vector3 planePos = PlayerTransform.position;
        Vector3 planeForward = PlayerTransform.forward;
        planeForward.y = 0f; // Aplanamos el vector para trabajar en el suelo 2D
        planeForward.Normalize();

        for (int x = -checkRange; x <= checkRange; x++)
        {
            for (int z = -checkRange; z <= checkRange; z++)
            {
                Vector2Int chunkCoord = new Vector2Int(playerGridPos.x + x, playerGridPos.y + z);
                Vector3 tileWorldPos = new Vector3(chunkCoord.x * TileSize, 0f, chunkCoord.y * TileSize);

                // Vector que va desde el avión hasta el bloque central
                Vector3 toTile = tileWorldPos - planePos;
                toTile.y = 0f;
                float distanceToTile = toTile.magnitude;

                // --- MATEMÁTICA DE TU ESQUEMA (LÍNEAS VERDES Y AZULES) ---
                bool shouldBeActive = false;

                // Regla 1: Zona Azul (Seguridad cercana/lateral)
                if (distanceToTile <= SafetyRadius)
                {
                    shouldBeActive = true;
                }
                // Regla 2: Zona Verde (Cono de visión de la cámara hacia adelante)
                else if (distanceToTile <= MaxViewDistance)
                {
                    // Usamos el producto escalar para saber si el bloque está "delante" de la mirada
                    float dotProduct = Vector3.Dot(toTile.normalized, planeForward);

                    // Si el dotProduct > 0.35f significa que el bloque entra en el campo visual frontal
                    if (dotProduct > 0.35f)
                    {
                        shouldBeActive = true;
                    }
                }

                // Si cumple tus reglas de visión, se añade a la lista de renderizado
                if (shouldBeActive)
                {
                    visibleCoords.Add(chunkCoord);

                    if (!_activeTiles.ContainsKey(chunkCoord))
                    {
                        GameObject newTile = Instantiate(TilePrefab, tileWorldPos, Quaternion.identity, transform);
                        newTile.AddComponent<TileSmoothAppearance>(); // Tu efecto de aparición suave
                        _activeTiles.Add(chunkCoord, newTile);
                    }
                }
            }
        }

        // --- ZONA ROSA: DESTRUCCIÓN INMEDIATA DE LO QUE SE DEJA ATRÁS ---
        List<Vector2Int> coordsToRemove = new List<Vector2Int>();
        foreach (var tile in _activeTiles)
        {
            if (!visibleCoords.Contains(tile.Key))
            {
                coordsToRemove.Add(tile.Key);
            }
        }

        foreach (Vector2Int coord in coordsToRemove)
        {
            Destroy(_activeTiles[coord]);
            _activeTiles.Remove(coord);
        }
    }
}

public static class MathfExtension
{
    public static int someSign(float value) => value >= 0 ? 1 : -1;
}
