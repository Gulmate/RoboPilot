using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

public class STLImporter : ReadFileAbstract
{
    [SerializeField] private float scale = 1f;


    public override void ReadFile(string file, string path)
    {
        LoadFile(path);
    }
    //TODO: Move LoadFile to other class
    public GameObject LoadFile(string path)
    {
        if (!string.Equals(Path.GetExtension(path), ".stl",
                StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        if (!File.Exists(path))
        {
            Debug.LogError("STLImporter: File does not exist: " + path, this);
            return null;
        }
        try
        {
            var name = Path.GetFileNameWithoutExtension(path);
            byte[] data = File.ReadAllBytes(path);

            return CreatePart(data, name);
        }
        catch (Exception exception)
        {
            Debug.LogError("STLImporter: Could not read file: " + exception.Message, this);
        }
        return null;
    }
    public GameObject CreatePart(byte[] data, string name)
    {
        GameObject gameobject = null;
        try
        {
            var (vertices, triangles) = ReadBinary(data);

            Mesh mesh = CreateMesh(vertices, triangles);
            mesh.name = name;

            gameobject = new GameObject(name);

            var targetMeshFilter = gameobject.GetComponent<MeshFilter>();

            if (targetMeshFilter != null)
            {
                if (targetMeshFilter.mesh != null)
                {
                    targetMeshFilter.mesh.Clear();
                }

            }
            else
            {
                targetMeshFilter = gameobject.AddComponent<MeshFilter>();
            }

            if(gameobject.GetComponent<MeshRenderer>() == null)
            {
                gameobject.AddComponent<MeshRenderer>();
            }

            targetMeshFilter.mesh = mesh;
        }
        catch (Exception exception)
        {
            Debug.LogError("STLImporter: Could not crate part: " + exception.Message, this);
        }
        return gameobject;

    }

    private (List<Vector3>, List<int>) ReadBinary(byte[] data)
    {
        int triangleCount = BitConverter.ToInt32(data, 80);
        if (triangleCount < 0 ||
            data.Length < 84L + triangleCount * 50L)
        {
            throw new Exception("Binary length not matching with triangle count.");
        }

        var vertices = new List<Vector3>(triangleCount * 3);
        var triangles = new List<int>(triangleCount * 3);
        int offset = 84;

        for (int triangle = 0; triangle < triangleCount; triangle++)
        {
            offset += 12;
            for (int vertex = 0; vertex < 3; vertex++)
            {
                vertices.Add(new Vector3(
                    BitConverter.ToSingle(data, offset),
                    BitConverter.ToSingle(data, offset + 4),
                    BitConverter.ToSingle(data, offset + 8))
                );
                triangles.Add(vertices.Count - 1);
                offset += 12;
            }

            offset += 2;
        }

        return (vertices, triangles);
    }

    private Mesh CreateMesh(List<Vector3> vertices, List<int> triangles)
    {
        var mesh = new Mesh();
        if (vertices.Count > 65535)
        {
            mesh.indexFormat = IndexFormat.UInt32;
        }

        for (int i = 0; i < vertices.Count; i++)
        {
            vertices[i] *= scale;
        }

        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        return mesh;
    }
}
