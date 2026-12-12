using System;
using UnityEngine;

namespace PuzzleGame
{
    /// <summary>
    /// Moves a hazard back and forth along the X axis and shows Game Over when touched by the player.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public class DangerPatrol : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float minX = -7.5f;
        [SerializeField] private float maxX = 8.5f;
        [SerializeField] private GameObject gameOverUI;

        private Rigidbody rb;
        private bool movingRight = true;
        private bool isActive = true;
        private bool triggered;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void FixedUpdate()
        {
            if (!isActive || triggered)
            {
                return;
            }

            Vector3 pos = rb.position;
            float delta = moveSpeed * Time.fixedDeltaTime * (movingRight ? 1f : -1f);
            pos.x += delta;

            if (pos.x >= maxX)
            {
                pos.x = maxX;
                movingRight = false;
            }
            else if (pos.x <= minX)
            {
                pos.x = minX;
                movingRight = true;
            }

            rb.MovePosition(pos);
        }

        private void OnTriggerEnter(Collider other)
        {
            HandleContact(other.gameObject);
        }

        private void OnCollisionEnter(Collision collision)
        {
            HandleContact(collision.gameObject);
        }

        private void HandleContact(GameObject other)
        {
            if (triggered || other == null)
            {
                return;
            }

            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null && !player.CanMove)
            {
                return;
            }

            bool isPlayer = player != null
                || other.CompareTag("Player")
                || string.Equals(other.name, "player", StringComparison.OrdinalIgnoreCase);

            if (!isPlayer)
            {
                return;
            }

            triggered = true;
            isActive = false;

            if (player != null)
            {
                player.SetCanMove(false);
            }

            if (gameOverUI != null)
            {
                gameOverUI.SetActive(true);
            }
        }
    }
}
