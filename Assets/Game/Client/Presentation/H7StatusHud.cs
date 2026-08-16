using System.Linq;
using System.Text;
using Lumbre.Game.Client.Combat;
using Lumbre.Game.Client.Missions;
using Lumbre.Game.Client.Progression;
using Lumbre.Game.Domain.Missions;
using UnityEngine;
using UnityEngine.UI;

namespace Lumbre.Game.Client.Presentation
{
    public sealed class H7StatusHud : MonoBehaviour
    {
        [SerializeField] private H4CombatHealth health;
        [SerializeField] private H4BPlayerAbilityController abilities;
        [SerializeField] private H5MissionRuntime mission;
        [SerializeField] private H6ProgressionRuntime progression;
        [SerializeField] private Text statusLabel;
        [SerializeField] private Text missionLabel;
        [SerializeField] private Slider healthBar;
        [SerializeField] private Slider heatBar;
        [SerializeField] private Slider experienceBar;
        [SerializeField] private RectTransform pulseTarget;

        private float _pulseRemaining;
        private float _refreshRemaining;
        private readonly StringBuilder _statusBuilder = new StringBuilder(160);
        private readonly StringBuilder _missionBuilder = new StringBuilder(128);

        public bool IsConfigured => health != null && abilities != null && mission != null
            && progression != null && statusLabel != null && missionLabel != null
            && healthBar != null && heatBar != null && experienceBar != null;

        public void Configure(H4CombatHealth playerHealth, H4BPlayerAbilityController playerAbilities,
            H5MissionRuntime missionRuntime, H6ProgressionRuntime progressionRuntime,
            Text status, Text missionText, Slider healthSlider, Slider heatSlider,
            Slider experienceSlider, RectTransform target)
        {
            health = playerHealth;
            abilities = playerAbilities;
            mission = missionRuntime;
            progression = progressionRuntime;
            statusLabel = status;
            missionLabel = missionText;
            healthBar = healthSlider;
            heatBar = heatSlider;
            experienceBar = experienceSlider;
            pulseTarget = target;
        }

        public void Pulse()
        {
            _pulseRemaining = 0.45f;
        }

        private void Awake()
        {
            TryResolveReferences();
        }

        private void Start()
        {
            // Render the first snapshot as soon as all scene Awakes have completed.
            // This avoids an empty HUD during bootstrap, save restore or resume.
            RefreshNow();
        }

        private void Update()
        {
            if (!TryResolveReferences() || mission.Mission == null || mission.Inventory == null
                || mission.Equipment == null)
            {
                UpdatePulse();
                return;
            }

            _refreshRemaining -= Time.unscaledDeltaTime;
            if (_refreshRemaining > 0f)
            {
                UpdatePulse();
                return;
            }

            _refreshRemaining = 0.1f;

            RefreshValues();

            UpdatePulse();
        }

        public void RefreshNow()
        {
            if (!TryResolveReferences() || mission.Mission == null || mission.Inventory == null
                || mission.Equipment == null)
            {
                return;
            }

            _refreshRemaining = 0.1f;
            RefreshValues();
            UpdatePulse();
        }

        private void RefreshValues()
        {
            healthBar.value = health.MaxHealth <= 0 ? 0f : health.CurrentHealth / (float)health.MaxHealth;
            heatBar.value = abilities.MaxHeat <= 0 ? 0f : abilities.CurrentHeat / (float)abilities.MaxHeat;
            var experience = progression.Progression;
            experienceBar.value = experience == null ? 0f : experience.Snapshot.NormalizedProgress;

            _statusBuilder.Clear();
            _statusBuilder.Append("BASTIÓN  ·  VIDA ")
                .Append(health.CurrentHealth).Append('/').Append(health.MaxHealth)
                .Append("  ·  CALOR ").Append(abilities.CurrentHeat).Append('/')
                .Append(abilities.MaxHeat).Append('\n')
                .Append("NIVEL ").Append(experience?.Snapshot.Level ?? 1)
                .Append("  ·  INVENTARIO ").Append(mission.Inventory.Count).Append('/')
                .Append(mission.Inventory.Capacity).Append("  ·  RELIQUIA ")
                .Append(mission.Equipment.EquippedItem.HasValue ? "EQUIPADA" : "VACÍA");
            statusLabel.text = _statusBuilder.ToString();

            var snapshot = mission.Mission.Snapshot;
            _missionBuilder.Clear();
            _missionBuilder.Append("NARA VELAQUIETA  •  ");
            _missionBuilder.Append(snapshot.State switch
            {
                MissionState.Available => "MISIÓN DISPONIBLE",
                MissionState.Active => "MISIÓN ACTIVA",
                MissionState.ReadyToTurnIn => "REGRESA CON NARA",
                MissionState.Completed => "MISIÓN COMPLETADA",
                _ => "MISIÓN"
            });
            _missionBuilder.Append('\n');
            _missionBuilder.Append("MORDELUZ  ").Append(snapshot.MordeluzDefeated).Append('/')
                .Append(snapshot.MordeluzRequired).Append("   •   RESONANTE  ")
                .Append(snapshot.ResonantDefeated).Append('/')
                .Append(snapshot.ResonantRequired);
            missionLabel.text = _missionBuilder.ToString();
        }

        private bool TryResolveReferences()
        {
            health ??= FindFirstObjectByType<H4CombatHealth>();
            abilities ??= FindFirstObjectByType<H4BPlayerAbilityController>();
            mission ??= FindFirstObjectByType<H5MissionRuntime>();
            progression ??= FindFirstObjectByType<H6ProgressionRuntime>();
            statusLabel ??= FindText("Status");
            missionLabel ??= FindText("Mission");
            healthBar ??= FindSlider("LifeBar");
            heatBar ??= FindSlider("HeatBar");
            experienceBar ??= FindSlider("ExperienceBar");
            pulseTarget ??= GetComponent<RectTransform>();
            return IsConfigured;
        }

        private Text FindText(string objectName)
        {
            return GetComponentsInChildren<Text>(true)
                .FirstOrDefault(text => text.name == objectName);
        }

        private Slider FindSlider(string objectName)
        {
            return GetComponentsInChildren<Slider>(true)
                .FirstOrDefault(slider => slider.name == objectName);
        }

        private void UpdatePulse()
        {
            if (pulseTarget == null)
            {
                return;
            }

            if (_pulseRemaining > 0f)
            {
                _pulseRemaining -= Time.unscaledDeltaTime;
                pulseTarget.localScale = Vector3.one * (1f + _pulseRemaining * 0.18f);
            }
            else
            {
                pulseTarget.localScale = Vector3.one;
            }
        }
    }
}
