using UnityEngine;
using TMPro;
using Unity.VisualScripting;
public class UIController : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI resultText;
    [SerializeField]
    private PlacementSystem placementSystem;

    [SerializeField]
    private float textOffsetX, textOffsetY;

    [SerializeField]
    Canvas canvas;
    float scaleFactor;
    private void Awake()
    {
        scaleFactor = canvas.scaleFactor;

    }
    private void OnEnable()
    {
        placementSystem.OnPlacementResult += UpdateResultText;
    }

    private void OnDisable()
    {
        placementSystem.OnPlacementResult -= UpdateResultText;
    }
    private void UpdateResultText(PlacementResult result)
    {
        switch (result)
        {
            case PlacementResult.Money:
                resultText.text = "Insufficient Funds";
                resultText.color = Color.red;
                break;
            case PlacementResult.Wall:
                resultText.text = "Cannot Place in Wall";
                resultText.color = Color.yellow;
                break;
            case PlacementResult.Occupied:
                resultText.text = "Space Occupied";
                resultText.color = Color.red;
                break;
            case PlacementResult.Power:
                resultText.text = "Insufficient Power";
                resultText.color = Color.red;
                break;
            case PlacementResult.Valid:
                resultText.text = "";
                break;
        }

    }



    private void Update()
    {


        float scale = canvas.scaleFactor;
        float width = resultText.rectTransform.rect.width * scale;
        float height = resultText.rectTransform.rect.height * scale;
        Vector2 pivot = resultText.rectTransform.pivot;

        float minX = pivot.x * width;
        float maxX = Screen.width - (1f - pivot.x) * width;
        float minY = pivot.y * height;
        float maxY = Screen.height - (1f - pivot.y) * height;

        Vector3 target = Input.mousePosition + new Vector3(textOffsetX, textOffsetY, 0f);
        Debug.Log($"preferred {resultText.preferredHeight}  rect {resultText.rectTransform.rect.height}");
        resultText.rectTransform.position = new Vector3(Mathf.Clamp(target.x, minX, maxX), Mathf.Clamp(target.y, minY, maxY), 0f);
    }
}
