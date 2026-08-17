using Lumbre.Game.Client.Player;
using UnityEngine;

namespace Lumbre.Game.Client.AlphaOne
{
    public sealed class AlphaOneInteractionController : MonoBehaviour
    {
        [System.NonSerialized] private H3PlayerInputReader inputReader;
        [System.NonSerialized] private AlphaOneNpcActor lastNpc;

        public AlphaOneNpcActor LastNpc => lastNpc;

        private void Awake()
        {
            inputReader = GetComponent<H3PlayerInputReader>();
        }

        private void Update()
        {
            if (inputReader != null && inputReader.InteractPressedThisFrame)
            {
                TryInteract();
            }
        }

        public bool TryInteract()
        {
            var nearestDistance = 2.25f;
            AlphaOneNpcActor nearestNpc = null;
            foreach (var npc in FindObjectsByType<AlphaOneNpcActor>(FindObjectsSortMode.None))
            {
                if (npc == null || !npc.IsInRange(transform))
                {
                    continue;
                }

                var distance = Vector2.Distance(transform.position, npc.transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestNpc = npc;
                }
            }

            if (nearestNpc != null)
            {
                lastNpc = nearestNpc;
                FindFirstObjectByType<AlphaOneDialogueController>()?.Open(nearestNpc, transform);
                return true;
            }

            foreach (var chest in FindObjectsByType<AlphaOneChest>(FindObjectsSortMode.None))
            {
                if (chest != null && chest.IsInRange(transform))
                {
                    FindFirstObjectByType<AlphaOneDialogueController>()?.OpenMessage(
                        "Cofre", chest.Interact(transform));
                    return true;
                }
            }

            foreach (var node in FindObjectsByType<AlphaOneResourceNode>(FindObjectsSortMode.None))
            {
                if (node != null && node.IsInRange(transform))
                {
                    FindFirstObjectByType<AlphaOneDialogueController>()?.OpenMessage(
                        "Recolección", node.Interact(transform));
                    return true;
                }
            }

            return false;
        }
    }

    public sealed class AlphaOneChest : MonoBehaviour
    {
        [SerializeField] private string itemId;
        [SerializeField] private int quantity = 1;
        [SerializeField] private string chestLabel = "Cofre de frontera";
        [System.NonSerialized] private bool opened;

        public void Configure(string item, int amount, string label)
        {
            itemId = item;
            quantity = Mathf.Max(1, amount);
            chestLabel = string.IsNullOrWhiteSpace(label) ? "Cofre" : label;
        }

        public bool IsInRange(Transform interactor)
        {
            return interactor != null && Vector2.Distance(transform.position, interactor.position) <= 2f;
        }

        public string Interact(Transform interactor)
        {
            if (!IsInRange(interactor))
            {
                return "Acércate un poco más.";
            }

            if (opened)
            {
                return "El cofre está vacío.";
            }

            opened = true;
            AlphaOneSessionRuntime.Ensure().TryAddItem(itemId, quantity);
            AlphaOneSessionRuntime.Ensure().Save();
            return $"{chestLabel}: obtuviste {itemId}.";
        }
    }

    public sealed class AlphaOneResourceNode : MonoBehaviour
    {
        [SerializeField] private string itemId;
        [SerializeField] private int quantity = 1;
        [SerializeField] private string resourceLabel = "Recurso";
        [System.NonSerialized] private bool depleted;

        public void Configure(string item, int amount, string label)
        {
            itemId = item;
            quantity = Mathf.Max(1, amount);
            resourceLabel = string.IsNullOrWhiteSpace(label) ? "Recurso" : label;
        }

        public bool IsInRange(Transform interactor)
        {
            return interactor != null && Vector2.Distance(transform.position, interactor.position) <= 2f;
        }

        public string Interact(Transform interactor)
        {
            if (!IsInRange(interactor))
            {
                return "Acércate un poco más.";
            }

            if (depleted)
            {
                return "Aquí no queda nada por recoger.";
            }

            depleted = true;
            AlphaOneSessionRuntime.Ensure().TryAddItem(itemId, quantity);
            AlphaOneSessionRuntime.Ensure().Save();
            return $"{resourceLabel}: recogiste {itemId}.";
        }
    }
}
