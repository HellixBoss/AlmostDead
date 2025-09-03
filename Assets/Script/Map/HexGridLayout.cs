using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class HexGridLayout : MonoBehaviour
{
  [Header("Grid Settings")]
  [SerializeField] private Vector2Int gridSize;

  [Header("Tile Settings")]
  [SerializeField] private float innerSize = 0.5f;
  [SerializeField] private float outerSize = 1f;
  [SerializeField] private float height = 1f;
  [SerializeField] private Material material;
  [SerializeField] private bool isFlatTooped = false;

  [ContextMenu("Regenerate Grid")]
  public void RegenerateGrid()
  {
    LayoutGrid();
  }
  private void OnEnable()
  {
    LayoutGrid();
  }

  

  private void LayoutGrid()
  {
    ClearGrid();
    for (int y = 0; y < gridSize.y; y++)
    {
      for (int x = 0; x < gridSize.x; x++)
      {
        GameObject tile = new GameObject($"Hex {x},{y}");
        tile.transform.position = GetPositionForHexFromCoordinate(new Vector2Int(x, y));

        HexRenderer hexRenderer = tile.AddComponent<HexRenderer>();
        hexRenderer.outerSize = outerSize;
        hexRenderer.innerSize = innerSize;
        hexRenderer.height = height;
        hexRenderer.SetMaterial(material);
        hexRenderer.DrawMesh();

        tile.transform.SetParent(transform, true );
      }
    } 
  }

  public Vector3 GetPositionForHexFromCoordinate(Vector2Int coordinate)
  {
    int column = coordinate.x;
    int row = coordinate.y;
    float width;
    float height;
    float xPosition;
    float yPosition;
    bool shouldOffset;
    float horizontalDistance;
    float verticalDistance;
    float offset = 0;
    float size = outerSize;

    if (!isFlatTooped)
    {
      shouldOffset = (row % 2) == 0;
      width = Mathf.Sqrt(3) * size;
      height = 2f * size;

      horizontalDistance = width;
      verticalDistance = height * (3f/4f);

      offset = (shouldOffset) ? width/2 : 0;

      xPosition = (column * (horizontalDistance)) + offset;
      yPosition = (row * (verticalDistance));

      return new Vector3(xPosition, 0, -yPosition);
    }
    else return new Vector3(0, 0, 0);
  }

  private void ClearGrid()
  {
    var children = new List<Transform>();

    foreach (Transform child in transform)
    {
      if (child.name.StartsWith("Hex "))
      {
        children.Add(child);
      }
    }

    foreach (Transform child in children)
    {
#if UNITY_EDITOR
      DestroyImmediate(child.gameObject);
#else
        Destroy(child.gameObject);
#endif
    }
  }
}
