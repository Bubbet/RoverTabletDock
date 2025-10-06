using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;
using System.Security.Permissions;
using Assets.Scripts.Objects;
using Assets.Scripts.Vehicles;
using BepInEx;
using HarmonyLib;
using JetBrains.Annotations;
using UnityEngine;

#pragma warning disable CS0618 // Type or member is obsolete
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618 // Type or member is obsolete
[module: UnverifiableCode]

namespace RoverTabletDock
{
    [BepInPlugin("dev.bubbet.rovertabletdock", "Rover Tablet Dock", "1.0.0")]
    [HarmonyPatch]
    public class RoverTabletDockPlugin : BaseUnityPlugin
    {
        public static GameObject tabletSlotCollider;

        public void Awake()
        {
            var harm = new Harmony(Info.Metadata.GUID);
            harm.PatchAll();
        }

        public static T DeepCopy<T>(T other)
        {
            using var ms = new MemoryStream();
            var formatter = new BinaryFormatter();
            formatter.Serialize(ms, other!);
            ms.Position = 0;
            return (T)formatter.Deserialize(ms);
        }

        [HarmonyPatch(typeof(Prefab), nameof(Prefab.LoadAll))]
        [HarmonyPrefix]
        public static void AddSlotToRover()
        {
            var tabletDock = WorldManager.Instance.SourcePrefabs
                .Find(thing => thing?.PrefabName == "ApplianceTabletDock") as ApplianceTabletDock;
            var rover = WorldManager.Instance.SourcePrefabs
                .Find(thing => thing?.PrefabName == "Rover_MkI") as Rover;

            if (tabletDock == null || rover == null) return;

            var tabletSlot = tabletDock.GetComponent<ApplianceTabletDock>().Slots[0];
            var collider = Instantiate(tabletSlot.Collider.gameObject);
            collider.transform.SetParent(rover.transform);
            //tabletSlotCollider = Instantiate(tabletSlot.Collider.gameObject);
            
            var newSlot = new Slot
            {
                Action = tabletSlot.Action,
                IsLocked = tabletSlot.IsLocked,
                AllowDragging = tabletSlot.AllowDragging,
                IsSwappable = tabletSlot.IsSwappable,
                IsInteractable = tabletSlot.IsInteractable,
                IsHiddenInSeat = tabletSlot.IsHiddenInSeat,
                HidesOccupant = tabletSlot.HidesOccupant,
                OccupantCastsShadows = tabletSlot.OccupantCastsShadows,
                ScaleMultiplier = tabletSlot.ScaleMultiplier,
                RealWorldScale = tabletSlot.RealWorldScale,
                UseInternalAtmosphere = tabletSlot.UseInternalAtmosphere,
                EntityControlMode = tabletSlot.EntityControlMode,
                //NewType1 = tabletSlot.NewType1,
                //NewType2 = tabletSlot.NewType2,
                SpecificTypePrefabHash = tabletSlot.SpecificTypePrefabHash,
                Type = tabletSlot.Type,
                StringHash = tabletSlot.StringHash,
                StringKey = tabletSlot.StringKey,
                SlotTypeIcon = tabletSlot.SlotTypeIcon,
                Size = tabletSlot.Size,
            };
            
            var tabletInteractable = tabletDock.Interactables[0];
            var newInteractable = new Interactable
            {
                Display = tabletInteractable.Display,
                StringKey = tabletInteractable.StringKey,
                StringHash = tabletInteractable.StringHash,
                Parent = tabletInteractable.Parent,
                Collider = collider.GetComponent<BoxCollider>(),
                FakeCollider = tabletInteractable.FakeCollider,
                Bounds = tabletInteractable.Bounds,
                Action = tabletInteractable.Action,
                Animator = tabletInteractable.Animator,
                JoinInProgressSync = tabletInteractable.JoinInProgressSync,
                Layer = tabletInteractable.Layer,
                CanKeyInteract = tabletInteractable.CanKeyInteract,
                KeyMap = tabletInteractable.KeyMap,
                Slot = newSlot,
                AssociatedAudioEvents = tabletInteractable.AssociatedAudioEvents,
                ActionName = tabletInteractable.ActionName,
                OriginalBounds = tabletInteractable.OriginalBounds,
                //State = tabletInteractable.State,
                IsDirty = tabletInteractable.IsDirty
            };
            rover.Interactables.Add(newInteractable);
            
                        
            var roverComponent = rover.GetComponent<Rover>();
            roverComponent.Slots.Add(newSlot);
            var appliance = rover.GetOrAddComponent<ApplianceRoverTabletDock>();
            
            //var collider = Instantiate(tabletSlotCollider, rover.transform);
            collider.transform.localPosition = rover.FindTransform("DashboardNoShadow").localPosition;
            newSlot.Location = collider.transform;
            newSlot.Collider = collider.GetComponent<BoxCollider>();
            
            appliance.Initialize(newSlot, roverComponent);
        }
    }

    public class ApplianceRoverTabletDock : MonoBehaviour
    {
        public Slot Slot;
        public Rover Rover;

        public void Initialize(Slot newSlot, Rover roverComponent)
        {
            Slot = newSlot;
            Rover = roverComponent;
        }

        public void Start()
        {
            /*
            var collider = Instantiate(RoverTabletDockPlugin.tabletSlotCollider, Rover.transform);
            collider.transform.localPosition = Rover.FindTransform("DashboardNoShadow").localPosition;
            Slot.Location = collider.transform;
            Slot.Collider = collider.GetComponent<BoxCollider>();
            */
        }
    }
}