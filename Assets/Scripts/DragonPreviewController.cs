
using UnityEngine;

public class DragonPreviewController : MonoBehaviour
{
    [Header("Preview References")]
    [SerializeField] private Camera previewCamera;
    [SerializeField] private Transform previewSpawnPoint;
    [SerializeField] private DragonCollectionManager collectionManager;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 30f;
    [SerializeField] private float dragRotationSpeed = 0.3f;
    [SerializeField] private bool autoRotate = true;

    private GameObject previewDragon;
    private bool isDragging;
    private float previousPointerX;
    [SerializeField] private DragonPreviewController dragonPreviewController;
[SerializeField] private GameObject shopPanel;
[SerializeField] private GameObject mainMenuPanel;
public void RefreshEquippedDragon()
{
    if (collectionManager == null)
        collectionManager = DragonCollectionManager.Instance;

    if (collectionManager == null)
    {
        Debug.LogError("DragonCollectionManager missing!");
        return;
    }

    ShowPreview(collectionManager.SelectedDragon);

    Debug.Log("Main Menu preview restored to equipped dragon: " +
              collectionManager.SelectedDragon.dragonName);
}
public void CloseShop()
{
    if (dragonPreviewController != null)
        dragonPreviewController.RefreshEquippedDragon();

    shopPanel.SetActive(false);
    mainMenuPanel.SetActive(true);
}
    private void OnEnable()
    {
        if (collectionManager == null)
            collectionManager = DragonCollectionManager.Instance;

        if (collectionManager != null)
            collectionManager.OnDragonSelected += HandleDragonSelected;
    }

    private void Start()
    {
        if (collectionManager == null)
            collectionManager = DragonCollectionManager.Instance;

        if (collectionManager == null)
        {
            Debug.LogError("DragonCollectionManager missing!");
            return;
        }

        ShowPreview(collectionManager.SelectedDragon);
    }

    private void HandleDragonSelected(DragonData dragon)
    {
        ShowPreview(dragon);
    }

    // Can display locked dragons without equipping them.
    public void ShowPreview(DragonData dragonData)
    {
        CreatePreview(dragonData);
    }

    private void CreatePreview(DragonData dragonData)
    {
        if (dragonData == null || previewSpawnPoint == null)
        {
            Debug.LogError("Preview data or spawn point missing!");
            return;
        }

        if (dragonData.dragonPrefab == null)
        {
            Debug.LogError("Dragon prefab missing: " + dragonData.dragonName);
            return;
        }

        if (previewDragon != null)
            Destroy(previewDragon);

        GameObject stagingRoot =
            new GameObject("DragonPreviewStaging");

        stagingRoot.SetActive(false);

        previewDragon = Instantiate(
            dragonData.dragonPrefab,
            stagingRoot.transform
        );

        previewDragon.name = "DragonShopPreview";

        DisableGameplayComponents();
        SetPreviewLayer(previewDragon);
        ConfigurePreviewAnimation();
        DisablePreviewAudioListeners();

        previewDragon.transform.SetParent(null);

        previewDragon.transform.SetPositionAndRotation(
            previewSpawnPoint.position,
            previewSpawnPoint.rotation
        );

        Destroy(stagingRoot);

        isDragging = false;

        Debug.Log("Preview updated: " + dragonData.dragonName);
    }

    private void DisableGameplayComponents()
    {
        MonoBehaviour[] scripts =
            previewDragon.GetComponentsInChildren<MonoBehaviour>(true);

        foreach (MonoBehaviour script in scripts)
        {
            if (script != null)
                script.enabled = false;
        }

        Rigidbody[] rigidbodies =
            previewDragon.GetComponentsInChildren<Rigidbody>(true);

        foreach (Rigidbody body in rigidbodies)
        {
            body.isKinematic = true;
            body.detectCollisions = false;
        }

        Collider[] colliders =
            previewDragon.GetComponentsInChildren<Collider>(true);

        foreach (Collider col in colliders)
            col.enabled = false;
    }

    private void ConfigurePreviewAnimation()
    {
        Animator[] animators =
            previewDragon.GetComponentsInChildren<Animator>(true);

        foreach (Animator animator in animators)
        {
            animator.enabled = true;
            animator.applyRootMotion = false;
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }
    }

    private void DisablePreviewAudioListeners()
    {
        AudioListener[] listeners =
            previewDragon.GetComponentsInChildren<AudioListener>(true);

        foreach (AudioListener listener in listeners)
            listener.enabled = false;
    }

    private void SetPreviewLayer(GameObject dragon)
    {
        int previewLayer = LayerMask.NameToLayer("ShopPreview");

        if (previewLayer == -1)
        {
            Debug.LogError("ShopPreview layer not found!");
            return;
        }

        foreach (Transform child in
                 dragon.GetComponentsInChildren<Transform>(true))
        {
            child.gameObject.layer = previewLayer;
        }
    }

    private void Update()
    {
        if (previewDragon == null)
            return;

        HandleDragRotation();

        if (autoRotate && !isDragging)
        {
            previewDragon.transform.Rotate(
                Vector3.up,
                rotationSpeed * Time.unscaledDeltaTime,
                Space.World
            );
        }
    }

    private void HandleDragRotation()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            previousPointerX = Input.mousePosition.x;
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            float currentPointerX = Input.mousePosition.x;
            float deltaX = currentPointerX - previousPointerX;

            previewDragon.transform.Rotate(
                Vector3.up,
                -deltaX * dragRotationSpeed,
                Space.World
            );

            previousPointerX = currentPointerX;
        }

        if (Input.GetMouseButtonUp(0))
            isDragging = false;
    }

    private void OnDisable()
    {
        if (collectionManager != null)
            collectionManager.OnDragonSelected -= HandleDragonSelected;
    }

    private void OnDestroy()
    {
        if (previewDragon != null)
            Destroy(previewDragon);
    }
}
