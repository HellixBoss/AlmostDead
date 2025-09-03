using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public string Face
{
    public List<Vector3> vertices { get; private set; }
public List<int> tringles { get; private set; }
public list<Vector2> uvs { get; private set; }

public Face(List<Vector3> vertices, List<int> triangels, List<Vector2> uvs)
{
  this.vertices = vertices;
  this.tringles = triangels;
  this.uvs = uvs;
}
}

[RequireComponent(typeof(MeshFilter))]
[RequireComponent (typeof(MeshRenderer))]
public class HexRenderer : MonoBehaviour
{
  

[SerializeField] private MeshFilter meshFilter;
  [SerializeField] private MeshRenderer meshRenderer;
  [SerializeField] private Mesh mesh;

  [SerializeField] private Material material;

  private void Awake()
  {
    meshRenderer = GetComponent<MeshRenderer>();
    meshFilter = GetComponent<MeshFilter>();

    mesh = new Mesh();
    mesh.name = "Hex";

    meshFilter.mesh = mesh;
    meshRenderer.material = material;
  }
}
