using UnityEngine;

[RequireComponent(typeof(Health))]
public class OverheadHealthDisplay : MonoBehaviour
{
    [Header("Display Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.8f, 0f);
    [SerializeField] private Color textColor = Color.white;
    [SerializeField] private int fontSize = 48;
    [SerializeField] private float characterSize = 0.08f;

    private Health health;
    private Camera mainCam;
    private TextMesh healthTextMesh;
    private Transform textTransform;

    void Awake()
    {
        health = GetComponent<Health>();
        mainCam = Camera.main;

        // Create a child object to display floating 3D text above the character
        GameObject textObject = new GameObject("HealthText");
        textObject.transform.SetParent(transform, false);
        textTransform = textObject.transform;

        healthTextMesh = textObject.AddComponent<TextMesh>();
        healthTextMesh.anchor = TextAnchor.MiddleCenter;
        healthTextMesh.alignment = TextAlignment.Center;
        healthTextMesh.fontSize = fontSize;
        healthTextMesh.characterSize = characterSize;
        healthTextMesh.color = textColor;
    }

    void OnEnable()
    {
        health.OnHealthChanged += UpdateHealthText;
    }

    void OnDisable()
    {
        health.OnHealthChanged -= UpdateHealthText;
    }

    void Start()
    {
        UpdateHealthText(health.CurrentHealth, health.MaxHealth);
    }

    void LateUpdate()
    {
        if (textTransform == null || mainCam == null) return;

        // Keep the text floating above the character and always facing the camera (Billboard)
        textTransform.position = transform.position + offset;
        textTransform.rotation = mainCam.transform.rotation;
    }

    private void UpdateHealthText(int current, int max)
    {
        if (healthTextMesh != null)
        {
            healthTextMesh.text = $"{current}/{max}";
        }
    }
}
