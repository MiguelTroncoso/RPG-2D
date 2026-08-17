using Lumbre.Game.Client.Player;
using Lumbre.Game.Domain.Constants;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lumbre.Game.Client.AlphaOne
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    public sealed class AlphaOnePlayerController : MonoBehaviour
    {
        [System.NonSerialized] private H3PlayerInputReader inputReader;
        [System.NonSerialized] private Rigidbody2D body;
        [System.NonSerialized] private Vector2 currentVelocity;
        [System.NonSerialized] private Vector2 lookDirection = Vector2.right;
        [System.NonSerialized] private AlphaOneSceneRuntime sceneRuntime;
        [SerializeField, Min(0.1f)] private float movementSpeed = 3.2f;
        [SerializeField, Min(0.1f)] private float acceleration = 18f;
        [SerializeField, Min(0.1f)] private float deceleration = 24f;
        [SerializeField] private Transform respawnPoint;
        [SerializeField] private float worldMargin = 1.25f;

        public Vector2 CurrentLookDirection => lookDirection;
        public Vector2 CurrentVelocity => currentVelocity;
        public bool IsMoving => currentVelocity.sqrMagnitude > 0.01f;
        public Transform RespawnPoint
        {
            get => respawnPoint;
            set => respawnPoint = value;
        }

        public void Configure(H3PlayerInputReader reader, Transform spawn, float speed)
        {
            inputReader = reader;
            respawnPoint = spawn;
            movementSpeed = Mathf.Max(0.1f, speed);
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            inputReader ??= GetComponent<H3PlayerInputReader>();
            sceneRuntime = FindFirstObjectByType<AlphaOneSceneRuntime>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        private void Start()
        {
            if (respawnPoint != null && body != null)
            {
                Respawn();
            }
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                Respawn();
            }

            if (sceneRuntime != null && IsOutsideWorld(transform.position))
            {
                Respawn();
            }
        }

        private void FixedUpdate()
        {
            if (body == null)
            {
                return;
            }

            var movement = inputReader == null
                ? new Lumbre.Game.Domain.Movement.MovementIntent(0f, 0f)
                : inputReader.ReadIntent(0.1f, ProjectConstants.PlayerMovementAnalogResponse);
            var desired = H3PlayerController.ToWorldVector(movement.X, movement.Y);
            if (desired.sqrMagnitude > 1f)
            {
                desired.Normalize();
            }

            var targetVelocity = desired * movementSpeed;
            var rate = targetVelocity.sqrMagnitude > 0.0001f ? acceleration : deceleration;
            currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, rate * Time.fixedDeltaTime);
            if (currentVelocity.sqrMagnitude > 0.0001f)
            {
                lookDirection = currentVelocity.normalized;
            }

            body.MovePosition(body.position + currentVelocity * Time.fixedDeltaTime);
        }

        public void Respawn()
        {
            if (body == null || respawnPoint == null)
            {
                return;
            }

            var position = respawnPoint.position;
            body.position = position;
            body.linearVelocity = Vector2.zero;
            currentVelocity = Vector2.zero;
            transform.position = new Vector3(position.x, position.y, transform.position.z);
        }

        private bool IsOutsideWorld(Vector3 position)
        {
            var half = sceneRuntime.WorldSize * 0.5f;
            var center = Vector2.zero;
            return position.x < center.x - half.x - worldMargin
                || position.x > center.x + half.x + worldMargin
                || position.y < center.y - half.y - worldMargin
                || position.y > center.y + half.y + worldMargin;
        }
    }
}
