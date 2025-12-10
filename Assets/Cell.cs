using UnityEngine;

public class Cell : MonoBehaviour
{
    [Header("Grid coords")]
    public int x, y;
    public bool isWall = false;

    // --- A* Costs ---
    public int gCost = int.MaxValue;
    public int hCost = 0;
    public int fCost => gCost + hCost;

    private Renderer rend;

    // Texts (style Code Monkey)
    private TextMesh fCostText; // centre, gros
    private TextMesh gCostText; // bas gauche
    private TextMesh hCostText; // bas droite

    [Header("Colors")]
    public Color baseColor   = new Color32(235, 235, 240, 255);
    public Color wallColor   = new Color32(35, 35, 40, 255);
    public Color startColor  = new Color32(0, 190, 255, 255);
    public Color endColor    = new Color32(255, 200, 0, 255);
    public Color openColor   = new Color32(130, 210, 140, 255);
    public Color closedColor = new Color32(120, 160, 230, 255);
    public Color pathColor   = new Color32(255, 245, 120, 255);
    public Color hoverColor  = new Color32(210, 225, 255, 255);

    private Color currentLogicalColor;

    void Awake()
    {
        rend = GetComponent<Renderer>();

        CreateTextObjects();
        ClearCosts();

        SetBase();
    }

    void LateUpdate()
    {
        // Les textes regardent toujours la caméra
        if (Camera.main != null)
        {
            Vector3 camDir = Camera.main.transform.forward;
            transform.rotation = Quaternion.LookRotation(camDir, Vector3.up);
        }
    }

    // ---------------------------------------------------------
    //  CRÉATION DES TEXTMESHS
    // ---------------------------------------------------------
    void CreateTextObjects()
    {
        fCostText = CreateText("fCostText",
            new Vector3(0f, 0.01f, -0.02f),
            0.14f, 95, TextAnchor.MiddleCenter);

        gCostText = CreateText("gCostText",
            new Vector3(-0.32f, -0.26f, -0.02f),
            0.11f, 85, TextAnchor.LowerLeft);

        hCostText = CreateText("hCostText",
            new Vector3(0.32f, -0.26f, -0.02f),
            0.11f, 85, TextAnchor.LowerRight);
    }

    TextMesh CreateText(string name, Vector3 localPos, float scale, int fontSize, TextAnchor anchor)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one * scale;

        TextMesh tm = go.AddComponent<TextMesh>();
        tm.text = "";
        tm.fontSize = fontSize;
        tm.characterSize = 0.20f;
        tm.anchor = anchor;
        tm.alignment = TextAlignment.Center;
        tm.color = Color.black;
        return tm;
    }

    // ---------------------------------------------------------
    //   Update text
    // ---------------------------------------------------------
    public void UpdateCostTexts()
    {
        if (gCost == int.MaxValue)
        {
            fCostText.text = "";
            gCostText.text = "";
            hCostText.text = "";
            return;
        }

        fCostText.text = fCost.ToString();
        gCostText.text = gCost.ToString();
        hCostText.text = hCost.ToString();
    }

    public void ClearCosts()
    {
        gCost = int.MaxValue;
        hCost = 0;
        if (fCostText != null) fCostText.text = "";
        if (gCostText != null) gCostText.text = "";
        if (hCostText != null) hCostText.text = "";
    }

    // ---------------------------------------------------------
    //   COULEURS LOGIQUES
    // ---------------------------------------------------------
    public void SetBase()
    {
        isWall = false;
        SetLogicalColor(baseColor);
    }

    public void SetWall()
    {
        isWall = true;
        SetLogicalColor(wallColor);
    }

    public void SetAsStart() => SetLogicalColor(startColor);
    public void SetAsEnd()   => SetLogicalColor(endColor);
    public void SetAsOpen()  { if (!isWall) SetLogicalColor(openColor); }
    public void SetAsClosed(){ if (!isWall) SetLogicalColor(closedColor); }
    public void SetAsPath()  { if (!isWall) SetLogicalColor(pathColor); }

    void SetLogicalColor(Color c)
    {
        currentLogicalColor = c;
        ApplyColor(c);
    }

    void ApplyColor(Color c)
    {
        if (rend != null)
            rend.material.color = c;
    }

    // ---------------------------------------------------------
    //   HOVER VISUEL
    // ---------------------------------------------------------
    void OnMouseEnter()
    {
        if (!isWall)
            ApplyColor(hoverColor);
    }

    void OnMouseExit()
    {
        ApplyColor(currentLogicalColor);
    }

    // ---------------------------------------------------------
    //   MUR TOGGLE
    // ---------------------------------------------------------
    public void ToggleWall()
    {
        if (isWall)
        {
            SetBase();
        }
        else
        {
            SetWall();
        }
    }
}
