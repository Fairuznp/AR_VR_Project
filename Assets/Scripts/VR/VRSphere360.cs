using UnityEngine;

/// <summary>
/// Setup otomatis sphere 360° untuk VR.
/// Script ini membuat sphere besar, membalik normalnya agar texture
/// terlihat dari dalam, lalu assign material panoramic.
///
/// CARA PAKAI DI UNITY:
/// 1. Buat Empty GameObject → rename "VR360Sphere"
/// 2. Add Component → VRSphere360
/// 3. Assign material panoramic di field "panoramic Material"
/// 4. Play / Build → sphere terbentuk otomatis
/// </summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class VRSphere360 : MonoBehaviour
{
    [Header("Material")]
    [Tooltip("Material dengan shader Skybox/Panoramic (Double Sided). " +
             "Assign texture 360° equirectangular ke material ini.")]
    public Material panoramicMaterial;

    [Header("Sphere Settings")]
    [Tooltip("Ukuran sphere. Harus besar agar kamera selalu di dalam.")]
    public float sphereRadius = 200f;

    void Awake()
    {
        SetupSphere();
    }

    private void SetupSphere()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        MeshRenderer mr = GetComponent<MeshRenderer>();

        // Buat sphere mesh dengan normal dibalik (agar visible dari dalam)
        mf.mesh = CreateInvertedSphere(sphereRadius, 64, 32);

        // Assign material panoramic
        if (panoramicMaterial != null)
        {
            mr.material = panoramicMaterial;
        }
        else
        {
            // Fallback: buat material default unlit
            mr.material = new Material(Shader.Find("Unlit/Texture"));
            Debug.LogWarning("[VRSphere360] Tidak ada material yang di-assign! " +
                             "Assign material Skybox/Panoramic di Inspector.");
        }

        // Pastikan sphere tidak cast/receive shadow
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;

        // Sphere tidak perlu bergerak → tidak perlu physics
        gameObject.isStatic = true;

        Debug.Log("[VRSphere360] Sphere 360° berhasil di-setup!");
    }

    /// <summary>
    /// Membuat Mesh sphere dengan normal dibalik ke dalam.
    /// </summary>
    private Mesh CreateInvertedSphere(float radius, int longitudeSegments, int latitudeSegments)
    {
        Mesh mesh = new Mesh();
        mesh.name = "InvertedSphere";

        // Hitung jumlah vertex
        int vertCount = (longitudeSegments + 1) * (latitudeSegments + 1);
        Vector3[] vertices = new Vector3[vertCount];
        Vector3[] normals = new Vector3[vertCount];
        Vector2[] uvs = new Vector2[vertCount];

        int vi = 0;
        for (int lat = 0; lat <= latitudeSegments; lat++)
        {
            float theta = lat * Mathf.PI / latitudeSegments;
            float sinTheta = Mathf.Sin(theta);
            float cosTheta = Mathf.Cos(theta);

            for (int lon = 0; lon <= longitudeSegments; lon++)
            {
                float phi = lon * 2f * Mathf.PI / longitudeSegments;
                float sinPhi = Mathf.Sin(phi);
                float cosPhi = Mathf.Cos(phi);

                float x = cosPhi * sinTheta;
                float y = cosTheta;
                float z = sinPhi * sinTheta;

                vertices[vi] = new Vector3(x, y, z) * radius;

                // Normal dibalik ke dalam (negatif) agar visible dari dalam sphere
                normals[vi] = -new Vector3(x, y, z);

                // UV mapping untuk equirectangular texture
                uvs[vi] = new Vector2(1f - (float)lon / longitudeSegments,
                                      1f - (float)lat / latitudeSegments);
                vi++;
            }
        }

        // Buat triangles dengan winding order dibalik
        int triCount = longitudeSegments * latitudeSegments * 6;
        int[] triangles = new int[triCount];
        int ti = 0;

        for (int lat = 0; lat < latitudeSegments; lat++)
        {
            for (int lon = 0; lon < longitudeSegments; lon++)
            {
                int curr = lat * (longitudeSegments + 1) + lon;
                int next = curr + longitudeSegments + 1;

                // Balik urutan winding agar face menghadap ke dalam
                triangles[ti++] = curr;
                triangles[ti++] = curr + 1;
                triangles[ti++] = next;

                triangles[ti++] = next;
                triangles[ti++] = curr + 1;
                triangles[ti++] = next + 1;
            }
        }

        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();

        return mesh;
    }

#if UNITY_EDITOR
    /// <summary>
    /// Preview sphere di editor tanpa play mode
    /// </summary>
    [UnityEditor.MenuItem("CONTEXT/VRSphere360/Setup Sphere Now")]
    private static void SetupInEditor(UnityEditor.MenuCommand cmd)
    {
        VRSphere360 sphere = cmd.context as VRSphere360;
        if (sphere != null) sphere.SetupSphere();
    }
#endif
}
