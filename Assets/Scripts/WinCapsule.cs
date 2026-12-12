using System;
using UnityEngine;

namespace PuzzleGame
{
    /// <summary>
    /// Detects when the player collects this capsule, hides the capsule, and reveals the win UI.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class WinCapsule : MonoBehaviour
    {
        [SerializeField] private GameObject winUI;

        private bool collected;

        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }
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
            if (collected || other == null)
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

            collected = true;

            if (player != null)
            {
                player.SetCanMove(false);
            }

            if (winUI != null)
            {
                winUI.SetActive(true);
            }

            gameObject.SetActive(false);
        }
    }
}
