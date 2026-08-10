using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class LockTarget : MonoBehaviour
{
    public KeyCode lockKey = KeyCode.LeftAlt;
    public float lockRange = 20f;
    public LayerMask enemyLayer;
    public float rotateSpeed = 10f;

    public Transform playerTransform;
    public Image targetUIImage; // UI image di canvas
    public Sprite defaultSprite; // Sprite kosong/default saat tidak ada target

    private List<Transform> enemiesInRange = new List<Transform>();
    private int currentTargetIndex = -1;
    private Transform currentTarget;

    private Camera mainCamera;
    private PlayerInputBattle playerInputBattle;
    CharacterHandler characterHandler;
    public bool isLockingTarget = false;
    private void Awake()
    {
        playerInputBattle = GetComponent<PlayerInputBattle>();
        if (playerTransform == null)
        {
            playerTransform = transform; // Gunakan transform ini jika tidak ada playerTransform yang ditentukan
        }

        if (targetUIImage == null)
        {
            Debug.LogError("Target UIImage belum diatur! Pastikan untuk menghubungkan UI Image di Inspector.");
        }
    }

    void Start()
    {
        mainCamera = Camera.main; // ambil main camera sekali saja
    }

    void Update()
    {
        if (isLockingTarget && (currentTarget == null || !currentTarget.gameObject.activeInHierarchy))
        {
            ResetTarget();
            return;
        }

        if (Input.GetKeyDown(lockKey) && playerInputBattle.isSwordEquipped)
        {
            FindEnemiesInRange();

            if (enemiesInRange.Count == 0)
            {
                ResetTarget();
                if (playerInputBattle.isLockingOn)
                {
                    playerInputBattle.NotLockingOnEnemy(); // Aktifkan locking on saat ada target
                }
                return;
            }

            if (currentTargetIndex == enemiesInRange.Count - 1)
            {
                ResetTarget();
                return;
            }

            currentTargetIndex = (currentTargetIndex + 1) % enemiesInRange.Count;
            currentTarget = enemiesInRange[currentTargetIndex];
            isLockingTarget = true;
            UpdateTargetImage();
        }
        else if (currentTarget != null && !playerInputBattle.isSwordEquipped)
        {
            ResetTarget();
        }


        if (currentTarget != null && playerTransform != null)
        {
            // Rotate player to face target
            Vector3 direction = currentTarget.position - playerTransform.position;
            direction.y = 0;

            if (direction.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                playerTransform.rotation = Quaternion.Slerp(playerTransform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
            }

            if (!playerInputBattle.isLockingOn)
            {
                playerInputBattle.isLockingOnEnemy(); // Aktifkan locking on saat ada target
            }

            // Update posisi targetUIImage mengikuti posisi musuh di layar
            UpdateTargetImagePosition();
        }
        else
        {
            // Kalau gak ada target, sembunyikan image
            if (targetUIImage != null)
            {
                targetUIImage.enabled = false;
            }
        }
    }

    void ResetTarget()
    {
        currentTargetIndex = -1;
        currentTarget = null;
        if (targetUIImage != null)
        {
            targetUIImage.sprite = defaultSprite;
            targetUIImage.enabled = false;  // sembunyikan icon saat reset
        }

        if (playerInputBattle.isLockingOn)
        {
            playerInputBattle.NotLockingOnEnemy();
        }
        isLockingTarget = false;
    }

    void FindEnemiesInRange()
    {
        enemiesInRange.Clear();
        Collider[] colliders = Physics.OverlapSphere(transform.position, lockRange, enemyLayer);

        foreach (Collider col in colliders)
        {
            enemiesInRange.Add(col.transform);
        }

        enemiesInRange.Sort((a, b) =>
            Vector3.Distance(transform.position, a.position).CompareTo(
            Vector3.Distance(transform.position, b.position)));
    }

    void UpdateTargetImage()
    {
        if (targetUIImage != null && currentTarget != null)
        {
            EnemyData enemy = currentTarget.GetComponent<EnemyData>();
            if (enemy != null && enemy.enemyIcon != null)
            {
                targetUIImage.sprite = enemy.enemyIcon;
                targetUIImage.enabled = true; // tampilkan icon
            }
            else
            {
                targetUIImage.sprite = defaultSprite;
                targetUIImage.enabled = false;
            }
        }
    }

    void UpdateTargetImagePosition()
    {
        if (targetUIImage == null || currentTarget == null) return;

        Vector3 screenPos = mainCamera.WorldToScreenPoint(currentTarget.position + Vector3.up * 2f); // offset icon sedikit ke atas
        targetUIImage.transform.position = screenPos;

        // Jika target di belakang kamera, sembunyikan icon
        if (screenPos.z < 0)
        {
            targetUIImage.enabled = false;
        }
        else
        {
            targetUIImage.enabled = true;
        }
    }
}
