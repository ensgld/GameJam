using UnityEngine;
using UnityEngine.Tilemaps;

public class GroundPainter : MonoBehaviour
{
    [Header("What to paint")]
    [Tooltip("The tilemap that receives the tiles, usually Platforms.")]
    [SerializeField] Tilemap targetTilemap;
    [Tooltip("The tile to paint. Use the rule tile so that the edges look right.")]
    [SerializeField] TileBase groundTile;

    [Header("Where to paint (cell coordinates)")]
    [SerializeField] int firstColumn = -15;       // x of the leftmost column
    [SerializeField, Min(1)] int columns = 30;    // how many columns to paint
    [SerializeField] int bottomRow = -6;          // the ground is solid down to this row

    [Header("Shape of the surface")]
    [SerializeField] int startHeight = -3;        // surface row of the first column
    [SerializeField] int lowestSurface = -4;      // the surface never drops below this row
    [SerializeField] int highestSurface = 0;      // ...and never rises above this one
    [SerializeField, Min(1)] int minFlatRun = 2;  // shortest flat stretch, in columns
    [SerializeField, Min(1)] int maxFlatRun = 5;  // longest flat stretch, in columns

    [Header("Pits")]
    [Range(0f, 1f)]
    [SerializeField] float pitChance = 0.25f;     // chance of a pit after a flat stretch
    [SerializeField, Min(1)] int pitWidth = 2;    // pit width in columns

    [Header("Randomness")]
    [Tooltip("The same seed always gives the same ground.")]
    [SerializeField] int seed = 462;

    void Reset()
    {
        targetTilemap = GetComponent<Tilemap>();
    }

    [ContextMenu("Paint Ground")]
    void PaintGround()
    {
        if (!IsReady()) return;
        RecordUndo("Paint Ground");
        ClearArea();                              // start from an empty strip

        Random.InitState(seed);                   // same seed, same numbers, same ground
        int surface = Mathf.Clamp(startHeight, lowestSurface, highestSurface);
        int x = firstColumn;
        int lastColumn = firstColumn + columns - 1;

        while (x <= lastColumn)
        {
            int run = Random.Range(minFlatRun, maxFlatRun + 1);
            for (int i = 0; i < run && x <= lastColumn; i++)
            {
                FillColumn(x, surface);
                x++;
            }

            if (Random.value < pitChance && x + pitWidth < lastColumn)
            {
                x += pitWidth;
            }

            surface += Random.Range(-1, 2);
            surface = Mathf.Clamp(surface, lowestSurface, highestSurface);
        }
    }

    [ContextMenu("Clear Ground")]
    void ClearGround()
    {
        if (!IsReady()) return;
        RecordUndo("Clear Ground");
        ClearArea();
    }

    void FillColumn(int x, int surfaceRow)
    {
        for (int y = bottomRow; y <= surfaceRow; y++)
        {
            targetTilemap.SetTile(new Vector3Int(x, y, 0), groundTile);
        }
    }

    void ClearArea()
    {
        for (int x = firstColumn; x < firstColumn + columns; x++)
        {
            for (int y = bottomRow; y <= highestSurface; y++)
            {
                targetTilemap.SetTile(new Vector3Int(x, y, 0), null);
            }
        }
    }

    bool IsReady()
    {
        if (targetTilemap != null && groundTile != null) return true;
        Debug.LogWarning("GroundPainter: fill in Target Tilemap and Ground Tile.", this);
        return false;
    }

    void RecordUndo(string actionName)
    {
#if UNITY_EDITOR
        UnityEditor.Undo.RegisterCompleteObjectUndo(targetTilemap, actionName);
#endif
    }
}