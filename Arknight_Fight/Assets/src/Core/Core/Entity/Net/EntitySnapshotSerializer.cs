using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Pool;

namespace Core.Core.Attack
{
    public struct EntitySnapshot
    {
        public bool IsBoss;
        public ulong ArchetypeTokenId;
        public bool EnablePhysics;
        public Vector3 Position;
        public Quaternion Rotation;
        public NetEntityToken NetToken;
        public List<ComponentSnapshotRegistry.ComponentSnapshot> Components;
    }

    public static class EntitySnapshotSerializer
    {
        public const ushort SchemaVersion = 1;

        public static byte[] Serialize(IReadOnlyList<EntitySnapshot> snapshots)
        {
            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);

            bw.Write(SchemaVersion);
            bw.Write(snapshots?.Count ?? 0);

            if (snapshots != null)
            {
                foreach (var snap in snapshots)
                {
                    bw.Write(snap.IsBoss);
                    bw.Write(snap.ArchetypeTokenId);
                    bw.Write(snap.EnablePhysics);

                    bw.Write(snap.Position.x);
                    bw.Write(snap.Position.y);
                    bw.Write(snap.Position.z);

                    bw.Write(snap.Rotation.x);
                    bw.Write(snap.Rotation.y);
                    bw.Write(snap.Rotation.z);
                    bw.Write(snap.Rotation.w);

                    bw.Write(snap.NetToken.Value);

                    List<ComponentSnapshotRegistry.ComponentSnapshot> comps = snap.Components;

                    if (snap.Components == null || snap.Components.Count == 0)
                    {
                        comps = ListPool<ComponentSnapshotRegistry.ComponentSnapshot>.Get();
                    }
                    
                    bw.Write(comps.Count);
                    foreach (var comp in comps)
                    {
                        bw.Write(comp.TypeId);
                        bw.Write(comp.Data?.Length ?? 0);
                        if (comp.Data is { Length: > 0 })
                        {
                            bw.Write(comp.Data);
                        }
                    }
                    if (snap.Components == null || snap.Components.Count == 0)
                    {
                        ListPool<ComponentSnapshotRegistry.ComponentSnapshot>.Release(comps);
                    }
                }
            }

            return ms.ToArray();
        }

        public static List<EntitySnapshot> Deserialize(ReadOnlySpan<byte> data)
        {
            var list = new List<EntitySnapshot>();
            if (data.Length == 0) return list;

            using var ms = new MemoryStream(data.ToArray());
            using var br = new BinaryReader(ms);

            var version = br.ReadUInt16(); // currently unused but kept for forward compatibility
            var count = br.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                var snap = new EntitySnapshot
                {
                    IsBoss = br.ReadBoolean(),
                    ArchetypeTokenId = br.ReadUInt64(),
                    EnablePhysics = br.ReadBoolean(),
                    Position = new Vector3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle()),
                    Rotation = new Quaternion(br.ReadSingle(), br.ReadSingle(), br.ReadSingle(), br.ReadSingle()),
                    NetToken = NetEntityToken.FromRaw(br.ReadUInt64()),
                    Components = new List<ComponentSnapshotRegistry.ComponentSnapshot>()
                };

                var compCount = br.ReadInt32();
                for (int c = 0; c < compCount; c++)
                {
                    var typeId = br.ReadUInt32();
                    var len = br.ReadInt32();
                    var bytes = len > 0 ? br.ReadBytes(len) : Array.Empty<byte>();
                    snap.Components.Add(new ComponentSnapshotRegistry.ComponentSnapshot
                    {
                        TypeId = typeId,
                        Data = bytes
                    });
                }

                list.Add(snap);
            }

            return list;
        }
    }
}
