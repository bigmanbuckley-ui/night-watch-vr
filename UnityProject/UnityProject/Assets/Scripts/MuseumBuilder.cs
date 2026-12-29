
using UnityEngine;

public class MuseumBuilder : MonoBehaviour
{
    [Header("Museum Dimensions")]
    public float museumWidth = 60f;
    public float museumLength = 80f;
    public float wallHeight = 8f;

    [Header("Materials")]
    public Material floorMaterial;
    public Material wallMaterial;
    public Material accentMaterial;

    private void Start()
    {
        BuildMuseum();
    }

    void BuildMuseum()
    {
        CreatePart(
            "Main Floor",
            new Vector3(0, -0.25f, 0),
            new Vector3(museumWidth, 0.5f, museumLength),
            floorMaterial
        );

        CreatePart(
            "North Wall",
            new Vector3(0, wallHeight / 2, museumLength / 2),
            new Vector3(museumWidth, wallHeight, 0.5f),
            wallMaterial
        );

        CreatePart(
            "South Wall",
            new Vector3(0, wallHeight / 2, -museumLength / 2),
            new Vector3(museumWidth, wallHeight, 0.5f),
            wallMaterial
        );

        CreatePart(
            "East Wall",
            new Vector3(museumWidth / 2, wallHeight / 2, 0),
            new Vector3(0.5f, wallHeight, museumLength),
            wallMaterial
        );

        CreatePart(
            "West Wall",
            new Vector3(-museumWidth / 2, wallHeight / 2, 0),
            new Vector3(0.5f, wallHeight, museumLength),
            wallMaterial
        );

        BuildExhibitionWing(
            "West Exhibition Wing",
            new Vector3(-17f, 0, 0)
        );

        BuildExhibitionWing(
            "East Exhibition Wing",
            new Vector3(17f, 0, 0)
        );

        BuildReception();
    }

    void BuildExhibitionWing(string wingName, Vector3 position)
    {
        GameObject wing = new GameObject(wingName);
        wing.transform.position = position;

        CreatePart(
            "Exhibition Floor",
            position + new Vector3(0, 0.02f, 0),
            new Vector3(18f, 0.1f, 30f),
            accentMaterial
        );

        for (int i = 0; i < 4; i++)
        {
            Vector3 displayPosition =
                position + new Vector3(0, 0.1f, -11f + i * 7f);

            CreatePart(
                "Exhibit Platform",
                displayPosition,
                new Vector3(5f, 0.3f, 4f),
                accentMaterial
            );
        }
    }

    void BuildReception()
    {
        CreatePart(
            "Reception Desk",
            new Vector3(0, 1f, -30f),
            new Vector3(12f, 2f, 3f),
            accentMaterial
        );

        CreatePart(
            "Reception Backdrop",
            new Vector3(0, 3f, -34f),
            new Vector3(18f, 6f, 0.5f),
            wallMaterial
        );
    }

    void CreatePart(
        string partName,
        Vector3 position,
        Vector3 scale,
        Material material
    )
    {
        GameObject part = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );

        part.name = partName;
        part.transform.position = position;
        part.transform.localScale = scale;

        if (material != null)
        {
            part.GetComponent<Renderer>().material = material;
        }
    }
}
