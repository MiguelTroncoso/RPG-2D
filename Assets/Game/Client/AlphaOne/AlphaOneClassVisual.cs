using UnityEngine;

namespace Lumbre.Game.Client.AlphaOne
{
    /// <summary>
    /// Chooses the class silhouette from the local session. Sprites are scene
    /// configuration; the selected class is runtime state and is never serialized.
    /// </summary>
    public sealed class AlphaOneClassVisual : MonoBehaviour
    {
        [SerializeField] private Sprite guardian;
        [SerializeField] private Sprite ranger;
        [SerializeField] private Sprite arcanist;
        [SerializeField] private Sprite stalker;
        private SpriteRenderer target;

        public void Configure(Sprite guardianSprite, Sprite rangerSprite, Sprite arcanistSprite,
            Sprite stalkerSprite, SpriteRenderer renderer)
        {
            guardian = guardianSprite;
            ranger = rangerSprite;
            arcanist = arcanistSprite;
            stalker = stalkerSprite;
            target = renderer;
            Apply();
        }

        private void Awake()
        {
            target ??= GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            Apply();
        }

        private void Apply()
        {
            target ??= GetComponent<SpriteRenderer>();
            if (target == null)
            {
                return;
            }

            var classId = AlphaOneSessionRuntime.Ensure().ClassId;
            target.sprite = classId switch
            {
                "ranger" => ranger ?? guardian,
                "arcanist" => arcanist ?? guardian,
                "stalker" => stalker ?? guardian,
                _ => guardian
            };
        }
    }
}
