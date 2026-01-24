using System;
using Arch.Tools;
using Core.InputSystem.CharacterControlEvent;
using Core.InputSystem.Event.InteractLayerEvent;
using Events;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Test.InteractiveTest
{
    public class LocalPlayerInputTest : MonoBehaviour
    {
        GameObject cube;
        Renderer cubeRenderer;
        Vector3 defaultScale;
        Vector3 basePosition;
        Vector3 attackOffset;
        Vector3 shakeOffset;
        Vector3 aimDirection = Vector3.forward;
        Vector2 pendingLookDelta;
        Vector2 moveInput;

        bool prepareRequested;
        float prepareIntensity;

        bool blockingRequested;
        bool blockingActive;
        bool counterRequested;

        bool attackInProgress;
        float attackTimer;
        float attackPushDuration = 0.15f;
        float attackReturnDuration = 0.15f;
        float currentAttackDistance;
        Vector3 attackPeakOffset;

        const float moveSpeed = 5f;
        const float prepareShakeMax = 0.05f;
        const float aimRayLength = 6f;
        float shakeSeed;

        Color baseColor = Color.white;
        Color prepareColor = Color.red;
        Color blockColor = Color.green;

        private void Awake()
        {
            cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "LocalPlayerTestCube";
            cubeRenderer = cube.GetComponent<Renderer>();
            cubeRenderer.material = new Material(cubeRenderer.material);
            cube.transform.position = Vector3.zero;

            defaultScale = cube.transform.localScale;
            basePosition = cube.transform.position;
            shakeSeed = Random.Range(0f, 100f);
        }
        private void Start()
        {
            HU_EVENTBUS.Subscribe<LocalPlayerMoveEvent>(Move);
            HU_EVENTBUS.Subscribe<LocalPlayerAttack1Event>(Attack);
            HU_EVENTBUS.Subscribe<LocalPlayerChargeAttack1Event>(ChargeAttack);
            HU_EVENTBUS.Subscribe<LocalPlayerPrepareAttack1Event>(PrepareAttack);
            HU_EVENTBUS.Subscribe<LocalPlayerBlockingOrAimEvent>(BlockingOrAim);
            HU_EVENTBUS.Subscribe<LocalPlayerCounterattackEvent>(CounterAttack);
            HU_EVENTBUS.Subscribe<LocalPlayerLookEvent>(Look);
        }

        public void Update()
        {
            // Movement
            if (moveInput.sqrMagnitude > 0.0001f)
            {
                Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed * Time.deltaTime;
                basePosition += move;
            }

            // Prepare (grow, color, shake)
            prepareIntensity = Mathf.MoveTowards(prepareIntensity, prepareRequested ? 1f : 0f, Time.deltaTime * 2f);
            blockingActive = blockingRequested;

            cube.transform.localScale = Vector3.Lerp(defaultScale, defaultScale * 1.5f, prepareIntensity);
            Color targetColor = blockingActive ? blockColor : Color.Lerp(baseColor, prepareColor, prepareIntensity);
            cubeRenderer.material.color = targetColor;

            float shakeAmount = prepareIntensity * prepareShakeMax;
            float t = Time.time * 30f;
            float shakeX = (Mathf.PerlinNoise(shakeSeed, t) - 0.5f) * 2f * shakeAmount;
            float shakeY = (Mathf.PerlinNoise(shakeSeed + 1f, t) - 0.5f) * 2f * shakeAmount;
            float shakeZ = (Mathf.PerlinNoise(shakeSeed + 2f, t) - 0.5f) * 2f * shakeAmount;
            shakeOffset = new Vector3(shakeX, shakeY, shakeZ);

            // Blocking / aiming
            if (blockingActive && pendingLookDelta.sqrMagnitude > 0.0001f)
            {
                Vector3 lookDir = new Vector3(pendingLookDelta.x, 0f, pendingLookDelta.y);
                if (lookDir.sqrMagnitude > 0.0001f)
                {
                    aimDirection = lookDir.normalized;
                }
            }

            Vector3 flatAim = aimDirection.sqrMagnitude > 0.0001f ? new Vector3(aimDirection.x, 0f, aimDirection.z).normalized : Vector3.forward;
            if (blockingActive)
            {
                cube.transform.rotation = Quaternion.LookRotation(flatAim, Vector3.up);
                Color rayColor = counterRequested ? Color.green : Color.red;
                Debug.DrawRay(cube.transform.position, flatAim * aimRayLength, rayColor);
            }

            // Attack push/pull animation
            if (attackInProgress)
            {
                attackTimer += Time.deltaTime;
                float totalDuration = attackPushDuration + attackReturnDuration;
                if (attackTimer <= attackPushDuration)
                {
                    float pushT = attackTimer / attackPushDuration;
                    attackOffset = Vector3.Lerp(Vector3.zero, attackPeakOffset, pushT);
                }
                else if (attackTimer <= totalDuration)
                {
                    float pullT = (attackTimer - attackPushDuration) / attackReturnDuration;
                    attackOffset = Vector3.Lerp(attackPeakOffset, Vector3.zero, pullT);
                }
                else
                {
                    attackInProgress = false;
                    attackOffset = Vector3.zero;
                }
            }
            else
            {
                attackOffset = Vector3.zero;
            }

            // Apply final position with offsets
            cube.transform.position = basePosition + attackOffset + shakeOffset;

            // Clear per-frame intents
            moveInput = Vector2.zero;
            prepareRequested = false;
            blockingRequested = false;
            counterRequested = false;
            pendingLookDelta = Vector2.zero;
        }
        private void OnDestroy()
        {
            HU_EVENTBUS.Unsubscribe<LocalPlayerMoveEvent>(Move);
            HU_EVENTBUS.Unsubscribe<LocalPlayerAttack1Event>(Attack);
            HU_EVENTBUS.Unsubscribe<LocalPlayerChargeAttack1Event>(ChargeAttack);
            HU_EVENTBUS.Unsubscribe<LocalPlayerPrepareAttack1Event>(PrepareAttack);
            HU_EVENTBUS.Unsubscribe<LocalPlayerBlockingOrAimEvent>(BlockingOrAim);
            HU_EVENTBUS.Unsubscribe<LocalPlayerCounterattackEvent>(CounterAttack);
            HU_EVENTBUS.Unsubscribe<LocalPlayerLookEvent>(Look);
        }

        public void Move(LocalPlayerMoveEvent moveEvent)
        {
            moveInput = moveEvent.MoveVector;
            ArchLog.LogDebug("moving");
        }

        public void Attack(LocalPlayerAttack1Event attackEvent)
        {
            StartAttack(1.5f);
            ArchLog.LogDebug("Attack");
        }

        public void ChargeAttack(LocalPlayerChargeAttack1Event chargeAttackEvent)
        {
            StartAttack(3f);
            ArchLog.LogDebug("ChargeAttack");
        }

        public void PrepareAttack(LocalPlayerPrepareAttack1Event prepareAttackEvent)
        {
            prepareRequested = true;
            ArchLog.LogDebug("PrepareAttack");
        }

        public void Look(LocalPlayerLookEvent lookEvent)
        {
            pendingLookDelta = lookEvent.LookDelta;
            ArchLog.LogDebug("Look");
        }
        public void BlockingOrAim(LocalPlayerBlockingOrAimEvent blockingEvent)
        {
            blockingRequested = true;
            ArchLog.LogDebug("BlockingOrAim");
        }

        public void CounterAttack(LocalPlayerCounterattackEvent counterAttackEvent)
        {
            counterRequested = true;
            blockingRequested = true;
            StartAttackNoAnimation(1f);
            ArchLog.LogDebug("CounterAttack");
        }

        void StartAttackNoAnimation(float distance)
        {
            StartAttackInternal(distance, true);
        }
        
        void StartAttack(float distance)
        {
            StartAttackInternal(distance, false);
        }

        void StartAttackInternal(float distance, bool resetPrepareVisuals)
        {
            Vector3 forward = new Vector3(aimDirection.x, 0f, aimDirection.z);
            if (forward.sqrMagnitude < 0.0001f)
            {
                forward = cube.transform.forward;
            }
            forward = forward.normalized;
            currentAttackDistance = distance;
            attackPeakOffset = forward * currentAttackDistance;
            if (resetPrepareVisuals)
            {
                prepareRequested = false;
                prepareIntensity = 0f;
                shakeOffset = Vector3.zero;
            }
            attackTimer = 0f;
            attackInProgress = true;
        }
    }
}
