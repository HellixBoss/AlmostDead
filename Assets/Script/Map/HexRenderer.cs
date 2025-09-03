using NUnit.Framework;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent (typeof(MeshRenderer))]
public class HexRenderer : MonoBehaviour
{
  private MeshFilter meshFilter;
  private MeshRenderer meshRenderer;
  private Mesh mesh;
  private List<Face> meshFaces;

  public float innerSize = 0.5f;
  public float outerSize = 1f;
  public float height = 0f;
  public bool isFlatToopped = false;

  [SerializeField] private Material meshMaterial;

  private void Awake()
  {
    meshFilter = GetComponent<MeshFilter>();
    meshRenderer = GetComponent<MeshRenderer>();

    mesh = new Mesh();
    mesh.name = "Hex";

    meshFilter.mesh = mesh;
    meshRenderer.material = meshMaterial;
  }

  private void OnEnable()
  {
    //DrawMesh();
  }

  public void OnValidate() //When make changes in Inspector
  {
    //if (Application.isPlaying) DrawMesh();
  }

  public void DrawMesh()
  {
    DrawFaces();
    CombineFaces();
  }

  private void DrawFaces()
  {
    meshFaces = new List<Face>();

    //Top faces
    for (int point = 0; point< 6; point++)
    {
      meshFaces.Add(CreateFace(innerSize, outerSize, height / 2f, height / 2f, point));
    }

    //Bottom faces
    for (int point = 0; point < 6; point++)
    {
      meshFaces.Add(CreateFace(innerSize, outerSize, -height / 2f, -height / 2f, point, true));
    }

    //Outher faces
    for (int point = 0; point < 6; point++)
    {
      meshFaces.Add(CreateFace(outerSize, outerSize, height / 2f, -height / 2f, point, true));
    }

    //Inner faces
    for (int point = 0; point < 6; point++)
    {
      meshFaces.Add(CreateFace(innerSize, innerSize, height / 2f, -height / 2f, point, false));
    }
  }

  private void CombineFaces()
  {
    List<Vector3> vertices = new List<Vector3>();
    List<int> triangles = new List<int>();
    List<Vector2> uvs = new List<Vector2>();

    for (int i = 0; i < meshFaces.Count; i++)
    {
      //Add the vertieces
      vertices.AddRange(meshFaces[i].vertices);
      uvs.AddRange(meshFaces[i].uvs);

      //Offset the triangles
      int offset = (4 * i);
      foreach (int triangle in meshFaces[i].triangles) triangles.Add(triangle + offset);
    }

    mesh.vertices = vertices.ToArray();
    mesh.triangles = triangles.ToArray();
    mesh.uv = uvs.ToArray();
    mesh.RecalculateNormals();
  }

  public void SetMaterial(Material material)
  {
    if (material == null) meshMaterial = material;
  }

  private Face CreateFace(float innerRad, float outerRad, float heightA, float heightB, int point, bool reverse = false)
  {
    Vector3 pointA = GetPoint(innerRad, heightB, point);
    Vector3 pointB = GetPoint(innerRad, heightB, (point < 5) ? point + 1 : 0);
    Vector3 pointC = GetPoint(outerRad, heightA, (point < 5) ? point + 1 : 0);
    Vector3 pointD = GetPoint(outerRad, heightA, point);

    List<Vector3> vertices = new List<Vector3>() { pointA, pointB, pointC, pointD};
    List<int> triangles = new List<int>() { 0, 1, 2, 2, 3, 0};
    List<Vector2> uvs = new List<Vector2>() { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };

    if (reverse) vertices.Reverse();

    return new Face(vertices, triangles, uvs);
  }

  private Vector3 GetPoint(float size, float height, int index)
  {
    float angleDeg = isFlatToopped ? 60 * index : 60 * index - 30;
    float angleRad = Mathf.PI / 180f * angleDeg;
    return new Vector3((size * Mathf.Cos(angleRad)), height, size*Mathf.Sin(angleRad));
  }
}
